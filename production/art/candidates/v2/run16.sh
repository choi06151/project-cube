#!/usr/bin/env bash
# specs16/*.json 중 runs16/<이름>/frame-*.png 가 없는 것만 4개씩 동시에 생성한다(16px 그림체, 디렉터 채택 2026-12-12).
# 실행: bash run16.sh [이름 접두어]
cd "$(dirname "$0")"
EXE="D:/project-cube/.agents/skills/sprite-gen/.venv/Scripts/sprite-gen.exe"
mkdir -p runs16
one() {
  n="$1"
  if ls "runs16/$n"/frame-*.png >/dev/null 2>&1; then echo "skip $n"; return; fi
  # 한도(429)로 선택만 실패한 실행은 지우지 않고 이어 받는다.
  if [ -f "runs16/$n/request.json" ]; then
    args=(--resume --out-dir "runs16/$n")
  else
    rm -rf "runs16/$n"
    args=(--spec "specs16/$n.json" --candidates 3 --out-dir "runs16/$n")
  fi
  if "$EXE" pixel-draw "${args[@]}" >> "runs16/$n.log" 2>&1; then echo "ok $n"; else echo "FAIL $n"; fi
}
export -f one; export EXE
ls specs16 | sed 's/\.json$//' | grep "^${1:-}" | xargs -P 4 -I{} bash -c 'one "$@"' _ {}
echo "done"
