// A2-B 정적 아키텍처 검사(A2-1 허용 참조, A2-2 역참조·순환, A2-3 Runtime 엔진 독립, A2-4 단계별 금지 규칙).
// 입력: 프로젝트 루트의 Assets 아래 *.asmdef 와 *.cs, 규칙 파일(rules/architecture-rules.json). Unity 를 실행하지 않는다.
'use strict';
const fs = require('node:fs');
const path = require('node:path');
const { check, finish } = require('./verdict.js');

const SKIP_DIRS = new Set(['Library', 'Temp', 'obj', 'node_modules', '.git', 'Logs', 'UserSettings']);

function walk(dir, onFile) {
  let entries;
  try { entries = fs.readdirSync(dir, { withFileTypes: true }); } catch { return; }
  for (const e of entries) {
    const p = path.join(dir, e.name);
    if (e.isDirectory()) { if (!SKIP_DIRS.has(e.name)) walk(p, onFile); } else onFile(p);
  }
}
const rel = (root, p) => path.relative(root, p).split(path.sep).join('/');

/** C# 소스에서 주석과 문자열 리터럴을 지운다(주석·문자열 안의 using 을 사용으로 세지 않기 위해). */
function stripCs(src) {
  let out = '', i = 0;
  const n = src.length;
  while (i < n) {
    const c = src[i], d = src[i + 1];
    if (c === '/' && d === '/') { while (i < n && src[i] !== '\n') i++; continue; }
    if (c === '/' && d === '*') { i += 2; while (i < n && !(src[i] === '*' && src[i + 1] === '/')) { if (src[i] === '\n') out += '\n'; i++; } i += 2; continue; }
    if (c === '@' && d === '"') { i += 2; while (i < n) { if (src[i] === '"' && src[i + 1] === '"') i += 2; else if (src[i] === '"') { i++; break; } else { if (src[i] === '\n') out += '\n'; i++; } } out += '""'; continue; }
    if (c === '"') { i++; while (i < n && src[i] !== '"') { if (src[i] === '\\') i++; i++; } i++; out += '""'; continue; }
    if (c === "'") { i++; while (i < n && src[i] !== "'") { if (src[i] === '\\') i++; i++; } i++; out += "''"; continue; }
    out += c; i++;
  }
  return out;
}

const ENGINE_USE = /(^|[^A-Za-z0-9_.])(using\s+(static\s+)?|global::)?Unity(Engine|Editor)\b/m;
function usesUnity(src) {
  const s = stripCs(src);
  return /\busing\s+(static\s+)?Unity(Engine|Editor)\b/.test(s) || /(^|[^A-Za-z0-9_.])Unity(Engine|Editor)\s*\./.test(s) || ENGINE_USE.test(s) && /\bUnity(Engine|Editor)\b/.test(s);
}

function loadAsmdefs(root) {
  const asms = [], parseErrors = [];
  walk(path.join(root, 'Assets'), (p) => {
    if (!p.endsWith('.asmdef')) return;
    try {
      const j = JSON.parse(fs.readFileSync(p, 'utf8').replace(/^﻿/, ''));
      if (typeof j.name !== 'string' || !j.name) throw new Error('name 없음');
      let guid = null;
      try { const m = /guid:\s*([0-9a-fA-F]{32})/.exec(fs.readFileSync(`${p}.meta`, 'utf8')); if (m) guid = m[1].toLowerCase(); } catch { /* meta 없음: GUID 참조를 해석할 수 없을 뿐 */ }
      asms.push({ name: j.name, file: p, dir: path.dirname(p), refs: Array.isArray(j.references) ? j.references : [], noEngine: j.noEngineReferences === true, guid });
    } catch (e) { parseErrors.push(`${rel(root, p)}: ${e.message}`); }
  });
  return { asms, parseErrors };
}

function findCycles(nodes, edges) {
  const color = new Map(), cycles = [], stack = [];
  const dfs = (u) => {
    color.set(u, 1); stack.push(u);
    for (const v of edges.get(u) || []) {
      if (color.get(v) === 1) cycles.push([...stack.slice(stack.indexOf(v)), v].join(' → '));
      else if (!color.has(v)) dfs(v);
    }
    stack.pop(); color.set(u, 2);
  };
  for (const n of nodes) if (!color.has(n)) dfs(n);
  return cycles;
}

function checkArchitecture({ root, rules, stage = 'A2' }) {
  const checks = [];
  const { asms, parseErrors } = loadAsmdefs(root);
  if (parseErrors.length) checks.push(check('ARCH-0.parse', 'unverified', `asmdef 읽기 실패: ${parseErrors.join('; ')}`, parseErrors.length));
  if (asms.length === 0 && parseErrors.length === 0) { checks.push(check('ARCH-0.targets', 'nosample', '검사 대상 asmdef 0개')); return finish(checks); }
  checks.push(check('ARCH-0.targets', asms.length ? 'pass' : 'nosample', '', asms.length));

  const byName = new Map(asms.map((a) => [a.name, a]));
  const byGuid = new Map(asms.filter((a) => a.guid).map((a) => [a.guid, a]));
  const external = new Set(rules.externalAllowed || []);
  const layerOf = new Map((rules.layers || []).map((n, i) => [n, i]));
  const edges = new Map(asms.map((a) => [a.name, []]));
  const violations = [], unresolved = [], noRule = [], reverse = [];

  for (const a of asms) {
    const rule = rules.assemblies && rules.assemblies[a.name];
    if (!rule) noRule.push(a.name);
    for (const raw of a.refs) {
      let target = raw, isProject = false;
      if (/^GUID:/i.test(raw)) {
        const hit = byGuid.get(raw.slice(5).toLowerCase());
        if (!hit) { unresolved.push(`${a.name} → ${raw}`); continue; }
        target = hit.name; isProject = true;
      } else if (byName.has(raw)) isProject = true;
      else if (!external.has(raw)) { unresolved.push(`${a.name} → ${raw}`); continue; }
      if (isProject) {
        edges.get(a.name).push(target);
        if (layerOf.has(a.name) && layerOf.has(target) && layerOf.get(target) > layerOf.get(a.name)) reverse.push(`${a.name} → ${target}`);
      }
      if (rule && !(rule.allowedRefs || []).includes(target)) violations.push(`${a.name} → ${target}`);
    }
  }
  if (noRule.length) checks.push(check('ARCH-1.noRule', 'incomparable', `규칙에 없는 어셈블리: ${noRule.join(', ')}`, noRule.length));
  if (unresolved.length) checks.push(check('ARCH-1.unresolved', 'incomparable', `해석할 수 없는 참조: ${unresolved.join('; ')}`, unresolved.length));
  checks.push(check('ARCH-1.allowedRefs', violations.length ? 'fail' : 'pass', violations.length ? `허용 외 참조: ${violations.join('; ')}` : '', violations.length));

  const cycles = findCycles([...edges.keys()], edges);
  checks.push(check('ARCH-2.cycle', cycles.length ? 'fail' : 'pass', cycles.join('; '), cycles.length));
  checks.push(check('ARCH-2.reverse', reverse.length ? 'fail' : 'pass', reverse.length ? `상위 계층 참조: ${reverse.join('; ')}` : '', reverse.length));

  // A2-3: engineFree 로 지정된 어셈블리
  for (const [name, rule] of Object.entries(rules.assemblies || {})) {
    if (!rule.engineFree) continue;
    const a = byName.get(name);
    if (!a) { checks.push(check('ARCH-3.runtimeEngineFree', 'incomparable', `${name} asmdef 를 찾을 수 없음`)); continue; }
    const bad = [];
    let files = 0;
    walk(a.dir, (p) => {
      if (!p.endsWith('.cs')) return;
      files++;
      if (usesUnity(fs.readFileSync(p, 'utf8'))) bad.push(rel(root, p));
    });
    if (!a.noEngine) checks.push(check('ARCH-3.runtimeEngineFree', 'fail', `${name}: noEngineReferences 가 true 가 아님`));
    else if (bad.length) checks.push(check('ARCH-3.runtimeEngineFree', 'fail', `${name}: UnityEngine/UnityEditor 사용 ${bad.join(', ')}`, bad.length));
    else if (files === 0) checks.push(check('ARCH-3.runtimeEngineFree', 'nosample', `${name}: 검사할 .cs 0개`));
    else checks.push(check('ARCH-3.runtimeEngineFree', 'pass', '', files));
  }

  // A2-4 및 단계별 금지 규칙: activeFrom 단계 이전에는 미실행(제거 예정 구조를 신규 회귀로 오판하지 않는다)
  const order = rules.stageOrder || [];
  const stageIdx = order.indexOf(stage);
  if (stageIdx < 0) checks.push(check('ARCH-0.stage', 'unverified', `알 수 없는 단계: ${stage}`));
  else for (const r of rules.stageRules || []) {
    if (stageIdx < order.indexOf(r.activeFrom)) { checks.push(check(r.id, 'notrun', `단계 ${stage} < ${r.activeFrom}: ${r.note || ''}`)); continue; }
    const re = new RegExp(r.pattern); const hit = []; let files = 0;
    for (const p of r.paths) walk(path.join(root, p), (f) => {
      if (!f.endsWith('.cs')) return;
      files++; if (re.test(stripCs(fs.readFileSync(f, 'utf8')))) hit.push(rel(root, f));
    });
    checks.push(check(r.id, files === 0 ? 'nosample' : hit.length ? 'fail' : 'pass', hit.length ? `금지 구조: ${hit.join(', ')}` : '', hit.length || files));
  }
  return finish(checks);
}

module.exports = { checkArchitecture, stripCs, usesUnity, loadAsmdefs };
