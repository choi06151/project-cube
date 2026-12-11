# 스크립트 새 빌드를 기다린다(DLL 이 주어진 소스보다 새로워질 때까지).
for i in $(seq 1 45); do a=$(stat -c %Y Library/ScriptAssemblies/CUBE.WorldSelect.dll); s=$(stat -c %Y "$1"); [ $a -gt $s ] && break; ping -n 2 127.0.0.1 >/dev/null; done; echo waited $i; ping -n 14 127.0.0.1 >/dev/null
