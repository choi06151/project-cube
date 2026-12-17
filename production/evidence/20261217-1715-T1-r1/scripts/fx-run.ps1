# T1 r1 격리 복사본 전용: 변형(v1 정상+호출 계수 / v2 충돌 분기 오연결+계수)을 적용하고 A 점 충돌 세션(K1)을 수집한 뒤 호출 계수를 읽는다.
param([Parameter(Mandatory)][ValidateSet('v1','v2')][string]$Variant, [Parameter(Mandatory)][string]$OutDir)
$ErrorActionPreference = 'Stop'
$Root = 'C:\Users\choi0\AppData\Local\cube-t1fx\UnityPluginTest-T1fx'   # 격리 복사본(게임 본 프로젝트가 아니다)
$Fx = Join-Path $PSScriptRoot '..\fixtures'
if ($Root -notlike '*cube-t1fx*') { throw '격리 복사본이 아님' }
Copy-Item (Join-Path $Fx 'DetailSurface.cs.v1-instrumented') "$Root\Assets\Game\Runtime\World\DetailSurface.cs" -Force
$wf = if ($Variant -eq 'v1') { 'DetailWorld.cs.v1-correct' } else { 'DetailWorld.cs.v2-sabotage-collision' }
Copy-Item (Join-Path $Fx $wf) "$Root\Assets\02.Scripts\WorldSelect\DetailWorld.cs" -Force
function U([string[]]$a) { $t = & unity --no-banner --json command --project-path $Root @a | Out-String; return ($t | ConvertFrom-Json) }
U @('editor.playmode stop') | Out-Null; Start-Sleep 3
$rf = Join-Path $env:TEMP 'fx-refresh.cs'; 'UnityEditor.AssetDatabase.Refresh(); return "refreshed";' | Set-Content $rf; U @('script eval','--file',$rf,'--timeout','120') | Out-Null
$r = U @('script recompile'); "recompile: $($r.data.result.status)"
for ($i = 0; $i -lt 60; $i++) { Start-Sleep 3; $s = U @('script recompile_status'); if ($s.data.result.status -in 'completed','up_to_date','idle') { break } }
New-Item -ItemType Directory -Force $OutDir | Out-Null
& powershell -NoProfile -ExecutionPolicy Bypass -File "$Root\tools\collectors\run-baseline.ps1" -Point A -Kind Collision -Session K1 -OutDir $OutDir -DumpDir (Join-Path $OutDir 'raw\mesh-dumps-A') *> (Join-Path $OutDir 'console-A-K1.txt')
"run-baseline exit=$LASTEXITCODE"
$cs = Join-Path $OutDir 'count.cs'
@'
var w = typeof(CUBE.WorldSelect.DetailWorld);
int sc = (int)w.GetField("ScreenToPositionCalls").GetValue(null);
int cc = (int)w.GetField("CollisionToPositionCalls").GetValue(null);
int gp = (int)typeof(CUBE.World.DetailSurface).GetField("GridPositionCalls").GetValue(null);
return "screenToPosition=" + sc + " collisionToPosition=" + cc + " gridPosition=" + gp;
'@ | Set-Content $cs
$c = U @('script eval','--file',$cs,'--timeout','60'); $c.data.result | Tee-Object (Join-Path $OutDir 'counters.txt')
