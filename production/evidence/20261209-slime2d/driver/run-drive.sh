P="C:/Users/choi0/Desktop/Projects/UnityPluginTest-slime"
U() { unity command --project-path "$P" --caller plugin --skill unity-pipeline "$@" 2>&1; }
D="$P/production/evidence/20261209-slime2d"
for s in "$@"; do
  U "script run" --file production/evidence/20261209-slime2d/driver/Drive.cs --entry Drive.Run --args "[\"$s\",\"$D\"]" | head -c 900; echo
  for i in $(seq 1 25); do [ -f "$D/$s.log" ] && break; powershell -NoProfile -Command "Start-Sleep 2"; done
  echo "=== $s"; cat "$D/$s.log"
done
