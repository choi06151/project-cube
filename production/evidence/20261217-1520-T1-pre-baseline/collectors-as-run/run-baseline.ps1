<#
.SYNOPSIS
  T1 전 기준선 수집 구동기(검증 전용, Windows PowerShell 5.1). 게임 코드·씬·설정을 바꾸지 않는다.
.DESCRIPTION
  한 번 실행 = 재생 모드 새 세션 1개. 세션 종류:
    Natural   : 자연 상태 세션. 충돌 강제 수집을 하지 않는다. 자연 충돌 캐시(읽기 전용) + 화면 수집기(ScreenRepeats 회)
    Collision : 1회용 충돌 수집 세션(정본 §3.4.1 ⑪). 자연 충돌 관찰 뒤 Clear→Update→수집을 Cycles 회 연속. 이 세션에서는 다른 기준선을 재지 않는다.
  수집기 파일은 tools\collectors\ 에 있는 바이트 그대로 실행한다(치환 토큰 없음). 인자는 helper-set-args.cs 로 AppDomain 데이터에 쓴다.
  사용: powershell -NoProfile -ExecutionPolicy Bypass -File tools\collectors\run-baseline.ps1 -Point B -Kind Collision -Session K1 -OutDir <증거폴더>
#>
param(
    [Parameter(Mandatory)][ValidateSet('A', 'B', 'C')][string]$Point,
    [Parameter(Mandatory)][ValidateSet('Natural', 'Collision', 'Smoke', 'Diag')][string]$Kind,
    [Parameter(Mandatory)][string]$Session,
    [Parameter(Mandatory)][string]$OutDir,
    [int]$Cycles = 4, [int]$ScreenRepeats = 3, [string]$DumpDir = '',
    [int]$SettlePolls = 5
)
$ErrorActionPreference = 'Stop'
$Here = $PSScriptRoot
$ProjectPath = (Resolve-Path (Join-Path $Here '..\..')).Path
$Raw = Join-Path $OutDir 'raw'; $Run = Join-Path $OutDir 'run-tmp'
foreach ($d in $Raw, $Run) { New-Item -ItemType Directory -Force $d | Out-Null }
$Inv = [Globalization.CultureInfo]::InvariantCulture
$Points = @{
    A = @{ u = 732.634644; v = 1762.51733; feet = 2326 }
    B = @{ u = 731.5; v = 1762.5; feet = 2326 }
    C = @{ u = 704.5; v = 1763.5; feet = 2312 }
}
$Seed = 1900592945; $Slot = 6; $Face = '0,0,-1'
$Tag = "$Point-$Session"
$script:Counter = 0
function Slash([string]$p) { return $p.Replace('\', '/') }
# 증거 폴더가 클라우드 동기화(Desktop 업로드)에 잠길 수 있다(2026-12-17 A-K2 중단 사례): 로그 쓰기는 재시도하고, 끝내 실패해도 측정을 중단하지 않는다(콘솔에는 남는다).
function Log([string]$m) {
    $line = "[{0}] {1}" -f (Get-Date -Format 'HH:mm:ss'), $m; Write-Host $line
    for ($i = 0; $i -lt 40; $i++) {
        try { Add-Content -Path (Join-Path $OutDir "run-$Tag.log") -Value $line -Encoding UTF8 -ErrorAction Stop; return } catch [System.IO.IOException] { Start-Sleep -Milliseconds 250 }
    }
    Write-Host "경고: 로그 파일에 쓰지 못함(잠김): $line"
}
function Save-Json($Obj, [string]$Path, [int]$Depth = 5) {
    $text = $Obj | ConvertTo-Json -Depth $Depth
    for ($i = 0; $i -lt 40; $i++) { try { Set-Content -Path $Path -Value $text -Encoding UTF8 -ErrorAction Stop; return } catch [System.IO.IOException] { Start-Sleep -Milliseconds 250 } }
    throw "파일을 쓰지 못함(잠김): $Path"
}
function Invoke-Unity([string[]]$UnityArgs) {
    $text = & unity --no-banner --json command --project-path $ProjectPath @UnityArgs | Out-String
    if ($LASTEXITCODE -ne 0) { throw "unity 실패($LASTEXITCODE): $UnityArgs`n$text" }
    return ($text | ConvertFrom-Json)
}
function Invoke-EvalFile([string]$File, [int]$Timeout = 240) {
    $r = Invoke-Unity @('script eval', '--file', $File, '--timeout', "$Timeout")
    if (-not $r.data.success) { throw "script eval 실패: $File : $($r | ConvertTo-Json -Depth 6 -Compress)" }
    return $r.data.result
}
function Invoke-Helper([string]$Name, [hashtable]$Subs = @{}) {
    $src = [IO.File]::ReadAllText((Join-Path $Here $Name), [Text.Encoding]::UTF8)
    foreach ($k in $Subs.Keys) { $src = $src.Replace("__${k}__", [string]$Subs[$k]) }
    $script:Counter++
    $tmp = Join-Path $Run ("{0}-{1}-{2:D3}.cs" -f $Tag, [IO.Path]::GetFileNameWithoutExtension($Name), $script:Counter)
    [IO.File]::WriteAllText($tmp, $src, (New-Object Text.UTF8Encoding $false))
    return Invoke-EvalFile $tmp
}
function Get-Sha([string]$File) { return (Get-FileHash -Algorithm SHA256 -LiteralPath $File).Hash.ToLowerInvariant() }
# 수집기 실행: 파일은 tools\collectors 의 원본 경로를 그대로 쓴다(실행된 바이트 = 기록한 SHA-256)
function Invoke-Collector([string]$File, [string]$Out, [hashtable]$Extra) {
    if (Test-Path $Out) { throw "덮어쓰기 금지: $Out" }
    $path = Join-Path $Here $File
    $parts = @("out=$(Slash $Out)", "sha=$(Get-Sha $path)")
    foreach ($k in $Extra.Keys) { $parts += "$k=$($Extra[$k])" }
    Invoke-Helper 'helper-set-args.cs' @{ ARGS = ($parts -join ';') } | Out-Null
    return Invoke-EvalFile $path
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
    Wait-Until { try { (Invoke-Helper 'helper-mode.cs').found } catch { $false } } 120 '재생 모드 진입'
    Start-Sleep -Seconds 8
    Invoke-Helper 'helper-restore.cs' | Out-Null
    Wait-Until { $m = Invoke-Helper 'helper-mode.cs'; $m.explorer -and $m.mode -eq 'InSlot' } 90 '슬롯 진입'
    Wait-Until { (Invoke-Helper 'helper-ready.cs').grounded } 60 '착지'
    Start-Sleep -Seconds 3
}
function Wait-Settled([string]$What, [int]$Polls, [int]$TimeoutSec = 180) {
    $ok = 0; $prev = $null; $sw = [Diagnostics.Stopwatch]::StartNew(); $last = $null
    while ($sw.Elapsed.TotalSeconds -lt $TimeoutSec) {
        $r = Invoke-Helper 'helper-ready.cs'; $last = $r
        $camSame = ($prev -ne $null -and $prev.cam -eq $r.cam -and $prev.follow -eq $r.follow)
        if ($r.stable -and $r.grounded -and $camSame) { $ok++ } else { $ok = 0 }
        $prev = $r
        if ($ok -ge $Polls) { Log ("  준비 완료: {0} (frame {1}, {2:N1}s)" -f $What, $r.frame, $sw.Elapsed.TotalSeconds); return $r }
        Start-Sleep -Milliseconds 300
    }
    throw "준비 대기 시간 초과: $What. 마지막 상태: $($last | ConvertTo-Json -Compress)"
}

# ---------------- 세션 ----------------
$head = (git -C $ProjectPath rev-parse HEAD).Trim()
$meta = [ordered]@{
    tag = $Tag; point = $Point; kind = $Kind; session = $Session; startedLocal = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); head = $head
    seed = $Seed; slot = $Slot; face = $Face; position = $Points[$Point]; cycles = $Cycles; screenRepeats = $ScreenRepeats
    collisionCollectorSha = (Get-Sha (Join-Path $Here 'collision-collector.cs')); screenCollectorSha = (Get-Sha (Join-Path $Here 'screen-collector.cs'))
}
$metaFile = Join-Path $Raw "meta-$Tag.json"
if (Test-Path $metaFile) { throw "덮어쓰기 금지: $metaFile" }
Save-Json $meta $metaFile
$consoleBefore = Invoke-Unity @('console status')
Log ("콘솔 세션 전: " + ($consoleBefore.data.result.groundTruth | ConvertTo-Json -Compress))

Start-FreshSession
$p = $Points[$Point]
Log "기준점 $Point 이동: u=$($p.u) v=$($p.v) feet=$($p.feet)"
Invoke-Helper 'helper-set-position.cs' @{ MODE = 'setup'; U = $p.u.ToString('R', $Inv); V = $p.v.ToString('R', $Inv); FEET = $p.feet } | Out-Null
$ready = Wait-Settled "$Point 자연 상태(카메라 정지 포함)" $SettlePolls
Save-Json $ready (Join-Path $Raw "ready-$Tag.json")

$common = @{ point = $Point; session = $Session; expectFace = $Face; expectSeed = $Seed; expectSlot = $Slot }
if ($Kind -eq 'Smoke') {
    $o = Invoke-Collector 'collision-collector.cs' (Join-Path $Raw "smoke-$Tag-natural-collision.json") ($common + @{ label = "smoke-$Tag-natural"; mode = 'observe'; cycle = 0 })
    Log ("smoke 자연 충돌: " + ($o | ConvertTo-Json -Compress))
    $o = Invoke-Collector 'screen-collector.cs' (Join-Path $Raw "smoke-$Tag-screen.json") @{ label = "smoke-$Tag-screen" }
    Log ("smoke 화면: " + ($o | ConvertTo-Json -Compress))
}
elseif ($Kind -eq 'Diag') {
    # 기준선이 아닌 진단: 행렬 직렬화 순서 독립 확인(게임 상태를 바꾸지 않는다)
    $o = Invoke-Collector 'diag-matrix.cs' (Join-Path $Raw "diag-matrix-$Tag.json") @{ label = "diag-$Tag" }
    Log ("진단 행렬 순서: " + ($o | ConvertTo-Json -Compress))
}
elseif ($Kind -eq 'Natural') {
    Invoke-Helper 'helper-time.cs' @{ MODE = 'freeze' } | Out-Null; Start-Sleep -Milliseconds 800
    $o = Invoke-Collector 'collision-collector.cs' (Join-Path $Raw "$Tag-natural-collision.json") ($common + @{ label = "$Tag-natural-collision"; mode = 'observe'; cycle = 0 })
    Log ("자연 충돌(읽기 전용): " + ($o | ConvertTo-Json -Compress))
    for ($i = 1; $i -le $ScreenRepeats; $i++) {
        $o = Invoke-Collector 'screen-collector.cs' (Join-Path $Raw "$Tag-screen-$i.json") @{ label = "$Tag-screen-$i" }
        Log ("화면 수집 ${i}: " + ($o | ConvertTo-Json -Compress))
    }
    Invoke-Helper 'helper-time.cs' @{ MODE = 'thaw' } | Out-Null
}
else {
    # 1회용 충돌 수집 세션: 자연 충돌 관찰(읽기 전용) 뒤 강제 수집. 이 세션에서는 이후 다른 기준선을 측정하지 않는다.
    $o = Invoke-Collector 'collision-collector.cs' (Join-Path $Raw "$Tag-natural-collision.json") ($common + @{ label = "$Tag-natural-collision"; mode = 'observe'; cycle = 0 })
    Log ("자연 충돌(강제 수집 전, 읽기 전용): " + ($o | ConvertTo-Json -Compress))
    for ($i = 1; $i -le $Cycles; $i++) {
        $extra = $common + @{ label = "$Tag-cycle$i"; mode = 'force'; cycle = $i }
        if ($DumpDir -and $i -eq 1) { New-Item -ItemType Directory -Force $DumpDir | Out-Null; $extra['dumpDir'] = (Slash $DumpDir) }
        $o = Invoke-Collector 'collision-collector.cs' (Join-Path $Raw "$Tag-cycle$i.json") $extra
        Log ("강제 수집 ${i}: " + ($o | ConvertTo-Json -Compress))
    }
}
$consoleAfter = Invoke-Unity @('console status')
Log ("콘솔 세션 후: " + ($consoleAfter.data.result.groundTruth | ConvertTo-Json -Compress))
Save-Json $consoleAfter (Join-Path $Raw "console-after-$Tag.json") 8
Log '세션 완료(재생 모드는 다음 세션이 새로 시작한다)'
