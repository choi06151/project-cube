# 인자: 시나리오 이름들. Play 중이어야 한다.
P="C:/Users/choi0/Desktop/Projects/UnityPluginTest-slime"
U() { unity command --project-path "$P" --caller plugin --skill unity-pipeline "$@" 2>&1; }
D="$P/production/evidence/20261209-weapon"
for s in "$@"; do
  rm -f "$D/$s.log"
  U "script run" --file $P/production/evidence/20261209-weapon/driver/WeaponDrive.cs --entry WeaponDrive.Run --args "[\"$s\",\"$D\"]" | grep -iE "error" | head -c 900
  for i in $(seq 1 35); do [ -f "$D/$s.log" ] && break; powershell -NoProfile -Command "Start-Sleep 2"; done
  echo "=== $s"; cat "$D/$s.log" | grep -v "pose="
done
