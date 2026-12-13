#!/usr/bin/env bash
# specs/*.json 중 runs/<이름>/frame-*.png 가 없는 것만 4개씩 동시에 생성한다. 이미 된 것은 건너뛴다.
# 실행: bash run.sh [이름 접두어]
cd "$(dirname "$0")"
EXE="D:/project-cube/.agents/skills/sprite-gen/.venv/Scripts/sprite-gen.exe"
mkdir -p runs
one() {
  n="$1"
  if ls "runs/$n"/frame-*.png >/dev/null 2>&1; then echo "skip $n"; return; fi
  rm -rf "runs/$n"
  if "$EXE" pixel-draw --spec "specs/$n.json" --out-dir "runs/$n" > "runs/$n.log" 2>&1; then echo "ok $n"; else echo "FAIL $n"; fi
}
export -f one; export EXE
ls specs | sed 's/\.json$//' | grep "^${1:-}" | xargs -P 4 -I{} bash -c 'one "$@"' _ {}
echo "done"
