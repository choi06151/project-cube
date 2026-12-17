<#
 T0 r2 측정 구동기 (PowerShell 5.1). 게임 코드·씬·설정은 바꾸지 않는다. Unity 에디터가 이 프로젝트를 열고 있어야 하며(com.unity.pipeline 필요),
 '재생 모드 새로 시작 → 복원(개요에서 EnterSlot) → 이동 → 측정' 순서를 코드로 고정한다. 출력은 이 폴더의 raw\ , captures\ 이다.
 사용: powershell -NoProfile -ExecutionPolicy Bypass -File run-r2.ps1 -Part Visual|Perf|All [-OutTag 이름]
 필요 도구: Unity 6000.3.22f1 에디터(열린 상태), `unity` CLI(Unity Hub CLI, 로컬 7800/pipeline 연결), Node.js(분석 단계 analyze-*.js).
#>
param(
    [ValidateSet('Visual', 'Perf', 'All')][string]$Part = 'All',
    [string]$OutTag = 'run1',
    [int]$Warmup = 3, [int]$Cycles = 20, [int]$IdleFrames = 600, [int]$StableFrames = 60, [int]$MaxPhaseFrames = 20000,
    [double]$EntranceU = 732.634644, [double]$EntranceV = 1762.51733, [int]$Feet = 2326,
    [double]$BelowRoofU = 731.5, [double]$BelowRoofV = 1762.5,
    [double]$AuxMinDistance = 2.5
)
$ErrorActionPreference = 'Stop'
$Scripts = $PSScriptRoot
$Ev = Split-Path $Scripts -Parent
$ProjectPath = (Resolve-Path (Join-Path $Ev '..\..\..')).Path
$Raw = Join-Path $Ev 'raw'; $Cap = Join-Path $Ev 'captures'; $Run = Join-Path $Scripts '_run'
foreach ($d in $Raw, $Cap, $Run) { New-Item -ItemType Directory -Force $d | Out-Null }
$script:Counter = 0
$Inv = [Globalization.CultureInfo]::InvariantCulture
function Slash([string]$p) { return $p.Replace('\', '/') }
function Log([string]$m) { $line = "[{0}] {1}" -f (Get-Date -Format 'HH:mm:ss'), $m; Write-Host $line; Add-Content -Path (Join-Path $Ev "run-$OutTag.log") -Value $line -Encoding UTF8 }

function Invoke-Unity([string[]]$UnityArgs) {
    $text = & unity --no-banner --json command --project-path $ProjectPath @UnityArgs | Out-String
    if ($LASTEXITCODE -ne 0) { throw "unity 실패($LASTEXITCODE): $UnityArgs`n$text" }
    return ($text | ConvertFrom-Json)
}
function Invoke-Eval([string]$Template, [hashtable]$Subs = @{}, [int]$Timeout = 180) {
    $src = [IO.File]::ReadAllText((Join-Path $Scripts $Template), [Text.Encoding]::UTF8)
    foreach ($k in $Subs.Keys) { $src = $src.Replace("__${k}__", [string]$Subs[$k]) }
    $script:Counter++
    $tmp = Join-Path $Run ("{0}-{1}-{2:D3}.cs" -f $OutTag, [IO.Path]::GetFileNameWithoutExtension($Template), $script:Counter)
    [IO.File]::WriteAllText($tmp, $src, (New-Object Text.UTF8Encoding $false))
    $r = Invoke-Unity @('script eval', '--file', $tmp, '--timeout', "$Timeout")
    if (-not $r.data.success) { throw "script eval 실패: $Template" }
    return $r.data.result
}
function Wait-Until([scriptblock]$Cond, [int]$TimeoutSec, [string]$What) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $TimeoutSec) { if (& $Cond) { return } Start-Sleep -Milliseconds 700 }
    throw "시간 초과: $What ($TimeoutSec s)"
}
function Start-FreshSession {
    Log '재생 모드 재시작(개요 상태로 되돌리기 위해)'
    Invoke-Unity @('editor.playmode stop') | Out-Null; Start-Sleep -Seconds 4
    Invoke-Unity @('editor.playmode start') | Out-Null
    Invoke-Eval '99-cleanup.cs' | Out-Null
    Wait-Until { try { (Invoke-Eval '16-mode.cs').found } catch { $false } } 120 '재생 모드 진입'
    Start-Sleep -Seconds 8
    Invoke-Eval '00-restore.cs' | Out-Null
    Wait-Until { $m = Invoke-Eval '16-mode.cs'; $m.explorer -and $m.mode -eq 'InSlot' } 90 '슬롯 진입'
    Wait-Until { (Invoke-Eval '15-ready.cs').grounded } 60 '착지'
    Start-Sleep -Seconds 3
}
# 고정 대기 시간이 아니라 상태로 판정: 연속 N회 조회에서 준비 완료(+ 필요하면 카메라 포즈가 비트 단위로 같음)
function Wait-Settled([string]$What, [int]$Polls = 4, [int]$TimeoutSec = 180, [switch]$CameraStill) {
    $ok = 0; $prev = $null; $sw = [Diagnostics.Stopwatch]::StartNew(); $last = $null
    while ($sw.Elapsed.TotalSeconds -lt $TimeoutSec) {
        $r = Invoke-Eval '15-ready.cs'; $last = $r
        $camSame = (-not $CameraStill) -or ($prev -ne $null -and $prev.cam -eq $r.cam -and $prev.follow -eq $r.follow)
        if ($r.stable -and $r.grounded -and $camSame) { $ok++ } else { $ok = 0 }
        $prev = $r
        if ($ok -ge $Polls) { Log ("  준비 완료: {0} (frame {1}, {2:N1}s)" -f $What, $r.frame, $sw.Elapsed.TotalSeconds); return $r }
        Start-Sleep -Milliseconds 300
    }
    throw "준비 대기 시간 초과: $What. 마지막 상태: $($last | ConvertTo-Json -Compress)"
}
function Save-Snapshot([string]$Label) {
    $out = Join-Path $Raw "$Label.json"
    if (Test-Path $out) { throw "덮어쓰기 금지: $out" }
    return Invoke-Eval '10-snapshot.cs' @{ LABEL = $Label; OUT = (Slash $out) }
}
function Save-Capture([string]$Label) {
    $out = Join-Path $Cap "$Label.png"
    if (Test-Path $out) { throw "덮어쓰기 금지: $out" }
    $r = Invoke-Unity @('capture game_view', '--source', 'camera', '--width', '1280', '--height', '720', '--output-path', $out)
    return $r.data.result
}
# 스냅샷 → 캡처 → 스냅샷 → 렌더 기록 을 시간 정지 안에서 묶는다. 앞뒤 스냅샷의 상태 정의 값이 같아야 캡처가 그 상태를 가리킨다.
function Invoke-Bracket([string]$Label) {
    Invoke-Eval '31-time.cs' @{ MODE = 'freeze' } | Out-Null; Start-Sleep -Milliseconds 800
    $sinceFrame = (Invoke-Eval '15-ready.cs').frame
    $a = Save-Snapshot "$Label-before"
    $c = Save-Capture $Label
    $c2 = Save-Capture "$Label-rep"
    $b = Save-Snapshot "$Label-after"
    $ring = Invoke-Eval '30-pin.cs' @{ MODE = 'ring'; OUT = (Slash (Join-Path $Raw "$Label-ring.json")); SINCE = $sinceFrame }
    Invoke-Eval '31-time.cs' @{ MODE = 'thaw' } | Out-Null
    Log ("  묶음 {0}: 스냅샷 frame {1}/{2}, 캡처 {3}, 렌더 기록 {4}건(보존 {5})" -f $Label, $a.frame, $b.frame, $c.savedPath, $ring.windowEntries, $ring.kept)
}
function Set-Position([double]$U, [double]$V, [int]$FeetBlock) {
    Invoke-Eval '30-pin.cs' @{ MODE = 'unpin'; OUT = 'x'; SINCE = 0 } | Out-Null
    Invoke-Eval '20-set.cs' @{ MODE = 'setup'; U = $U.ToString('R', $Inv); V = $V.ToString('R', $Inv); FEET = $FeetBlock } | Out-Null
}
function Set-Cutaway([string]$Mode) { return Invoke-Eval '20-set.cs' @{ MODE = $Mode; U = 0; V = 0; FEET = 0 } }

# ---------------- 환경 기록 ----------------
$envInfo = [ordered]@{
    runTag = $OutTag; startedLocal = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); projectPath = $ProjectPath
    head = (git -C $ProjectPath rev-parse HEAD).Trim(); gameCodeBaseline = 'c65e3333'
    entrance = @{ u = $EntranceU; v = $EntranceV; feet = $Feet }; belowRoof = @{ u = $BelowRoofU; v = $BelowRoofV; feet = $Feet }
    seed = 1900592945; slot = 6; entryDirection = @(0, 0, -1); viewHalfHeight = 6.4; capture = '1280x720 source=camera'
    params = @{ warmup = $Warmup; cycles = $Cycles; idleFrames = $IdleFrames; stableFrames = $StableFrames }
}
$envInfo | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $Raw "env-$OutTag.json") -Encoding UTF8
Invoke-Eval '99-cleanup.cs' | Out-Null
Invoke-Unity @('console clear') | Out-Null
$consoleBefore = Invoke-Unity @('console status')
Log ("콘솔 작업 전: " + ($consoleBefore.data.result.groundTruth | ConvertTo-Json -Compress))

if ($Part -in 'Visual', 'All') {
    Start-FreshSession
    # ---- 기준점 A: 실제 입구 ----
    Log '기준점 A(실제 입구) 이동'
    Invoke-Eval '50-camtrace.cs' @{ MODE = 'start'; OUT = 'x' } | Out-Null
    Set-Position $EntranceU $EntranceV $Feet
    Wait-Settled 'A 자연 상태(카메라 정지 포함)' -CameraStill -Polls 5 | Out-Null
    Invoke-Eval '30-pin.cs' @{ MODE = 'pin'; OUT = 'x'; SINCE = 0 } | Out-Null
    Invoke-Bracket "$OutTag-A-entrance-natural"
    Invoke-Eval '50-camtrace.cs' @{ MODE = 'dump'; OUT = (Slash (Join-Path $Raw "$OutTag-camtrace-A.json")) } | Out-Null
    # ---- 기준점 B: 지붕 아래, 단면 OFF → ON → OFF ----
    Log '기준점 B(지붕 아래) 이동'
    Invoke-Eval '50-camtrace.cs' @{ MODE = 'start'; OUT = 'x' } | Out-Null
    Set-Position $BelowRoofU $BelowRoofV $Feet
    Wait-Settled 'B 자연 ON(카메라 정지 포함)' -CameraStill -Polls 5 | Out-Null
    Invoke-Eval '30-pin.cs' @{ MODE = 'pin'; OUT = 'x'; SINCE = 0 } | Out-Null
    Invoke-Bracket "$OutTag-B0-natural-on"
    foreach ($step in @(@('B1-off', 'off'), @('B2-on', 'on'), @('B3-off', 'off'))) {
        $tag = $step[0]; $mode = $step[1]
        Log "전환: $tag"
        $sw = Set-Cutaway $mode
        $null = Save-Snapshot "$OutTag-$tag-switch"
        Wait-Settled $tag -Polls 4 | Out-Null
        Invoke-Bracket "$OutTag-$tag"
    }
    Invoke-Eval '50-camtrace.cs' @{ MODE = 'dump'; OUT = (Slash (Join-Path $Raw "$OutTag-camtrace-B.json")) } | Out-Null
    Invoke-Eval '50-camtrace.cs' @{ MODE = 'stop'; OUT = 'x' } | Out-Null
    # ---- 보조 측정점 C: 횃불에서 가장 가까운(최소 거리 이상) 굴 바닥. 기준점 A·B 는 그대로 둔다 ----
    Set-Cutaway 'on' | Out-Null
    $spot = Invoke-Eval '60-find-torch-spot.cs' @{ MIN = $AuxMinDistance.ToString('R', $Inv) }
    $spot | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $Raw "$OutTag-aux-spot.json") -Encoding UTF8
    if ($spot.best) {
        Log ('보조 측정점 C: ' + ($spot.best | ConvertTo-Json -Compress))
        Invoke-Eval '50-camtrace.cs' @{ MODE = 'start'; OUT = 'x' } | Out-Null
        Set-Position ([double]$spot.best.u) ([double]$spot.best.v) ([int]$spot.best.feet)
        Wait-Settled 'C 자연 ON(카메라 정지 포함)' -CameraStill -Polls 5 | Out-Null
        Invoke-Eval '30-pin.cs' @{ MODE = 'pin'; OUT = 'x'; SINCE = 0 } | Out-Null
        Invoke-Bracket "$OutTag-C0-natural-on"
        foreach ($step in @(@('C1-off', 'off'), @('C2-on', 'on'), @('C3-off', 'off'))) {
            $tag = $step[0]; Log "전환: $tag"; Set-Cutaway $step[1] | Out-Null
            Wait-Settled $tag -Polls 4 | Out-Null
            Invoke-Bracket "$OutTag-$tag"
        }
        Invoke-Eval '50-camtrace.cs' @{ MODE = 'dump'; OUT = (Slash (Join-Path $Raw "$OutTag-camtrace-C.json")) } | Out-Null
        Invoke-Eval '50-camtrace.cs' @{ MODE = 'stop'; OUT = 'x' } | Out-Null
    }
    else { Log '보조 측정점 C: 횃불/굴 바닥 후보 없음(미검증으로 기록)' }
    Invoke-Eval '30-pin.cs' @{ MODE = 'unpin'; OUT = 'x'; SINCE = 0 } | Out-Null
    Invoke-Eval '31-time.cs' @{ MODE = 'thaw' } | Out-Null
}

if ($Part -in 'Perf', 'All') {
    if ($Part -eq 'Perf') { Start-FreshSession; Set-Position $BelowRoofU $BelowRoofV $Feet }
    else { Set-Cutaway 'on' | Out-Null }
    Wait-Settled 'H7 시작 전 B 자연 ON' -CameraStill -Polls 5 | Out-Null
    Log "H7 측정 시작: 예열 $Warmup, 측정 $Cycles, 기준 $IdleFrames 프레임"
    $perfOut = Join-Path $Raw "$OutTag-h7.json"
    $start = Invoke-Eval '40-h7-run.cs' @{ OUT = (Slash $perfOut); WARMUP = $Warmup; CYCLES = $Cycles; IDLE = $IdleFrames; STABLE = $StableFrames; MAXPHASE = $MaxPhaseFrames }
    if ($start.error) { throw $start.error }
    # 측정 중에는 Unity 를 조회하지 않는다(script eval 컴파일이 메인 스레드를 막아 프레임 시간을 오염시킨다). 출력 파일이 생기기만 기다린다.
    Wait-Until { Test-Path $perfOut } 1800 'H7 측정 완료(출력 파일)'
    Start-Sleep -Seconds 3
    Log ("H7 측정 완료: $perfOut ; 상태 " + (Invoke-Eval '41-status.cs'))
}

$consoleAfter = Invoke-Unity @('console status')
Log ("콘솔 작업 후: " + ($consoleAfter.data.result.groundTruth | ConvertTo-Json -Compress))
$consoleTail = & unity --no-banner --json command --project-path $ProjectPath 'console get' --tail 60 | Out-String
[IO.File]::WriteAllText((Join-Path $Raw "$OutTag-console-tail.json"), $consoleTail, (New-Object Text.UTF8Encoding $false))
Log '완료. 다음: node analyze-visual.js / analyze-h7.js, overlay.ps1'
