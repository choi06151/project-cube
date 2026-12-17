# T1 r2 R1-1: H5 단면 전환 OFF→ON→OFF 실측 구동기(검증 전용, 게임 코드·씬·설정 무변경).
# 한 세션: Play 재시작 → 복원 → 점 B(지붕 아래, 자연 ON) 이동 → 안정 → [S0 자연] → OFF1 → ON → OFF2 → R(자연 복원). 각 단계를 설정 직후부터 매 프레임 기록하고,
# 안정화(연속 60프레임) 후 기존 화면 수집기(tools\collectors\screen-collector.cs, 바이트 불변)·게임 뷰 캡처를 남긴다. 전환 중에는 연속 캡처도 남긴다.
# 사용: h5-run.ps1 -OutDir <폴더> [-Point B] [-Tag s1]
param([Parameter(Mandatory)][string]$OutDir, [ValidateSet('A','B','C')][string]$Point = 'B', [string]$Tag = 's1', [int]$TransShots = 6)
$ErrorActionPreference = 'Stop'
$Here = 'C:\Users\choi0\Desktop\Projects\UnityPluginTest\tools\collectors'
$Mine = $PSScriptRoot
$ProjectPath = 'C:\Users\choi0\Desktop\Projects\UnityPluginTest'
$Inv = [Globalization.CultureInfo]::InvariantCulture
$Pt = @{ A = @{u=732.634644; v=1762.51733; feet=2326}; B = @{u=731.5; v=1762.5; feet=2326}; C = @{u=704.5; v=1763.5; feet=2312} }
$Raw = Join-Path $OutDir "raw-$Point-$Tag"; $Cap = Join-Path $OutDir "captures-$Point-$Tag"; $Run = Join-Path $OutDir "run-tmp-$Point-$Tag"
foreach ($d in $Raw, $Cap, $Run) { New-Item -ItemType Directory -Force $d | Out-Null }
$script:Cnt = 0
function Slash([string]$p) { $p.Replace('\', '/') }
function Log([string]$m) {
    $l = "[{0}] {1}" -f (Get-Date -Format 'HH:mm:ss'), $m; Write-Host $l
    for ($i = 0; $i -lt 40; $i++) { try { Add-Content (Join-Path $OutDir "h5-run-$Point-$Tag.log") $l -Encoding UTF8 -ErrorAction Stop; return } catch [IO.IOException] { Start-Sleep -Milliseconds 250 } }
}
function Save([object]$o, [string]$p) {
    $t = $o | ConvertTo-Json -Depth 8
    for ($i = 0; $i -lt 40; $i++) { try { Set-Content $p $t -Encoding UTF8 -ErrorAction Stop; return } catch [IO.IOException] { Start-Sleep -Milliseconds 250 } }
    throw "쓰기 실패 $p"
}
function U([string[]]$a) {
    $t = & unity --no-banner --json command --project-path $ProjectPath @a | Out-String
    if ($LASTEXITCODE -ne 0) { throw "unity 실패($LASTEXITCODE): $a`n$t" }
    return ($t | ConvertFrom-Json)
}
function EvalFile([string]$f, [int]$to = 240) {
    $r = U @('script eval', '--file', $f, '--timeout', "$to")
    if (-not $r.data.success) { throw "eval 실패 $f : $($r | ConvertTo-Json -Depth 6 -Compress)" }
    return $r.data.result
}
function Helper([string]$dir, [string]$n, [hashtable]$s = @{}) {
    $src = [IO.File]::ReadAllText((Join-Path $dir $n), [Text.Encoding]::UTF8)
    foreach ($k in $s.Keys) { $src = $src.Replace("__${k}__", [string]$s[$k]) }
    $script:Cnt++
    $tmp = Join-Path $Run ("{0:D3}-{1}.cs" -f $script:Cnt, [IO.Path]::GetFileNameWithoutExtension($n))
    [IO.File]::WriteAllText($tmp, $src, (New-Object Text.UTF8Encoding $false))
    return (EvalFile $tmp)
}
function Sha([string]$f) { (Get-FileHash -Algorithm SHA256 -LiteralPath $f).Hash.ToLowerInvariant() }
function Wait-Until([scriptblock]$c, [int]$sec, [string]$w) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $sec) { if (& $c) { return }; Start-Sleep -Milliseconds 400 }
    throw "시간 초과: $w"
}
function Collector([string]$out, [string]$label) {
    if (Test-Path $out) { throw "덮어쓰기 금지 $out" }
    $path = Join-Path $Here 'screen-collector.cs'
    Helper $Here 'helper-set-args.cs' @{ ARGS = "out=$(Slash $out);sha=$(Sha $path);label=$label" } | Out-Null
    return (EvalFile $path)
}
function Shot([string]$name, [string]$src = 'camera') {
    $out = Join-Path $Cap $name
    $r = U @('game_view', '--source', $src, '--width', '1280', '--height', '720', '--output-path', $out)
    return [pscustomobject]@{ file = $name; ok = $r.data.success; frame = (Helper $Here 'helper-ready.cs').frame }
}

$meta = [ordered]@{
    point = $Point; tag = $Tag; startedLocal = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); head = (git -C $ProjectPath rev-parse HEAD).Trim(); position = $Pt[$Point]
    screenCollectorSha = Sha (Join-Path $Here 'screen-collector.cs'); hookSha = Sha (Join-Path $Mine 'h5-hook.cs'); switchSha = Sha (Join-Path $Mine 'h5-switch.cs'); querySha = Sha (Join-Path $Mine 'h5-query.cs')
    detailSurfaceSha = Sha "$ProjectPath\Assets\Game\Runtime\World\DetailSurface.cs"; detailWorldSha = Sha "$ProjectPath\Assets\02.Scripts\WorldSelect\DetailWorld.cs"; slotExplorerSha = Sha "$ProjectPath\Assets\02.Scripts\WorldSelect\SlotExplorer.cs"
}
Save $meta (Join-Path $Raw 'meta.json')
Save (U @('console status')).data.result (Join-Path $Raw 'console-before.json')

# ---- 세션 시작 ----
U @('editor.playmode stop') | Out-Null; Start-Sleep 4; U @('editor.playmode start') | Out-Null
Wait-Until { try { (Helper $Here 'helper-mode.cs').found } catch { $false } } 120 '재생'
Start-Sleep 8; Helper $Here 'helper-restore.cs' | Out-Null
Wait-Until { $m = Helper $Here 'helper-mode.cs'; $m.explorer -and $m.mode -eq 'InSlot' } 90 '슬롯'
Wait-Until { (Helper $Here 'helper-ready.cs').grounded } 60 '착지'; Start-Sleep 3
$p = $Pt[$Point]
Helper $Here 'helper-set-position.cs' @{ MODE = 'setup'; U = $p.u.ToString('R', $Inv); V = $p.v.ToString('R', $Inv); FEET = $p.feet } | Out-Null
$ok = 0; $prev = $null; $sw = [Diagnostics.Stopwatch]::StartNew()
while ($sw.Elapsed.TotalSeconds -lt 180 -and $ok -lt 5) {
    $r = Helper $Here 'helper-ready.cs'; $same = ($prev -ne $null -and $prev.cam -eq $r.cam -and $prev.follow -eq $r.follow)
    if ($r.stable -and $r.grounded -and $same) { $ok++ } else { $ok = 0 }; $prev = $r; Start-Sleep -Milliseconds 300
}
if ($ok -lt 5) { throw '안정 대기 실패' }
Save $r (Join-Path $Raw 'ready-start.json'); Log "시작 안정: $($r | ConvertTo-Json -Compress)"
Log ("훅 설치: " + ((Helper $Mine 'h5-hook.cs') | ConvertTo-Json -Compress))
Start-Sleep -Milliseconds 800

$steps = @(@{ n = 'S0'; mode = $null }, @{ n = 'OFF1'; mode = 'off' }, @{ n = 'ON'; mode = 'on' }, @{ n = 'OFF2'; mode = 'off' }, @{ n = 'R'; mode = 'on' })
$summary = @()
foreach ($st in $steps) {
    $sn = $st.n; $info = [ordered]@{ step = $sn; mode = $st.mode }
    $fromRow = [int](Helper $Mine 'h5-query.cs' @{ CMD = 'status'; FROM = 0; OUT = 'x' }).rows
    if ($st.mode) {
        $sw2 = Helper $Mine 'h5-switch.cs' @{ MODE = $st.mode }; $info.switch = $sw2; $fromRow = [int]$sw2.rowIndexAtSet
        Save $sw2 (Join-Path $Raw "$sn-switch.json"); Log "$sn 설정: $($sw2 | ConvertTo-Json -Compress)"
        $shots = @(); for ($k = 1; $k -le $TransShots; $k++) { $shots += Shot ("$sn-trans$k.png") }
        Save $shots (Join-Path $Raw "$sn-trans-shots.json")
    } else { Log 'S0: 자연 상태(설정 없음)'; $fromRow = [Math]::Max(0, $fromRow - 90) }
    $sw3 = [Diagnostics.Stopwatch]::StartNew(); $stbl = $null
    while ($sw3.Elapsed.TotalSeconds -lt 120) {
        $q = Helper $Mine 'h5-query.cs' @{ CMD = 'status'; FROM = 0; OUT = 'x' }
        if ($q.stableRun -ge 60) { $stbl = $q; break }; Start-Sleep -Milliseconds 250
    }
    $info.settled = $stbl; $info.settleWallSec = [Math]::Round($sw3.Elapsed.TotalSeconds, 2)
    Log "$sn 안정화: $($stbl | ConvertTo-Json -Compress) wall=$($info.settleWallSec)s"
    $rowsFile = Join-Path $Raw "$sn-rows.json"; Helper $Mine 'h5-query.cs' @{ CMD = 'dump'; FROM = $fromRow; OUT = (Slash $rowsFile) } | Out-Null
    Helper $Here 'helper-time.cs' @{ MODE = 'freeze' } | Out-Null; Start-Sleep -Milliseconds 800
    $ready = Helper $Here 'helper-ready.cs'; Save $ready (Join-Path $Raw "$sn-ready.json")
    $col = Collector (Join-Path $Raw "$sn-screen.json") "h5-$Point-$sn"; $info.collector = $col
    $info.cam = Shot "$sn-camera.png"; $info.screen = Shot "$sn-screen.png" 'screen'
    Helper $Here 'helper-time.cs' @{ MODE = 'thaw' } | Out-Null
    Save $info (Join-Path $Raw "$sn-info.json"); $summary += [pscustomobject]$info
    Start-Sleep -Milliseconds 600
}
Save (U @('console status')).data.result (Join-Path $Raw 'console-after.json')
Save (U @('console get', '--tail', '30')).data.result (Join-Path $Raw 'console-tail.json')
Helper $Mine 'h5-unhook.cs' | Out-Null
U @('editor.playmode stop') | Out-Null
Save $summary (Join-Path $Raw 'summary.json'); Log '완료'
