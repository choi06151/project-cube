#!/bin/sh
# 사용: run.sh 'MoodDrive.Seed(3)'  → 스크래치에 스크립트를 만들어 경로를 출력한다.
d=$(dirname "$0")
out="$d/_call.cs"
cat "$d/MoodDrive.cs" > "$out"
printf '\nreturn %s;\n' "$1" >> "$out"
echo "$out"
