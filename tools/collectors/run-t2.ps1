<#
.SYNOPSIS
  T2 변경 전/후 측정 구동기(검증 전용, Windows PowerShell 5.1). 게임 코드·씬·설정을 바꾸지 않는다.
.DESCRIPTION
  한 번 실행 = 재생 모드 새 세션 1개. 세션 종류:
    Natural : 자연 상태 세션. 화면 수집기를 파일마다 ScreenRepeats 회(어댑터 v1·v2 비교용), 자연 충돌 캐시 읽기 전용 관찰
    Suite   : 1회용 실험 세션(t2-suite.cs): coords → order → inter → buf → coll 순서. 충돌 캐시와 화면 빌더 버퍼를 직접 건드리므로 끝난 뒤 재사용하지 않는다.
  수집기 파일은 tools\collectors\ 의 바이트 그대로 실행한다(치환 토큰 없음, 실행 전에 SHA-256 기록). 인자는 helper-set-args.cs 로 AppDomain 데이터에 쓴다.
  사용: powershell -NoProfile -ExecutionPolicy Bypass -File tools\collectors\run-t2.ps1 -Point B -Kind Suite -Session S1 -OutDir <증거폴더>
  한 파일이 실패해도(예: 변경 후 v1 수집기의 필드 없음) 세션은 계속하고 실패를 raw\fail-*.json 으로 남긴다(실패를 통과로 바꾸지 않는다).
#>
param(
    [Parameter(Mandatory)][ValidateSet('A', 'B', 'C')][string]$Point,
    [Parameter(Mandatory)][ValidateSet('Natural', 'Suite')][string]$Kind,
    [Parameter(Mandatory)][string]$Session,
    [Parameter(Mandatory)][string]$OutDir,
    [string[]]$ScreenFiles = @('screen-collector.cs', 'screen-collector-t2.cs'), [string[]]$Modes = @('coords', 'order', 'inter', 'buf', 'coll'), [string]$SuiteFile = 't2-suite.cs',
    [int]$ScreenRepeats = 2, [int]$Stride = 8, [int]$SettlePolls = 5
)
$ErrorActionPreference = 'Stop'
$Here = $PSScriptRoot
# 수집기·헬퍼는 v3 폴더에 있으면 그것을, 없으면 이 폴더의 것을 쓴다(v3 가 상위 사본보다 우선).
function Get-Src([string]$Name) { $v3 = Join-Path $Here (Join-Path 'v3' $Name); if (Test-Path -LiteralPath $v3) { return $v3 } return (Join-Path $Here $Name) }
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
function Get-ConsoleBody($r) { if ($null -ne $r.PSObject.Properties['data'] -and $null -ne $r.data.PSObject.Properties['result']) { return $r.data.result } return $r }
function Invoke-EvalFile([string]$File, [int]$Timeout = 240) {
    $r = Invoke-Unity @('script eval', '--file', $File, '--timeout', "$Timeout")
    # unity CLI 1.3.0: 결과를 data 봉투 없이 그대로 출력한다. 봉투가 있으면(구버전) 벗긴다.
    if ($null -ne $r.PSObject.Properties['data'] -and $null -ne $r.data.PSObject.Properties['success']) {
    if (-not $r.data.success) { throw "script eval 실패: $File : $($r | ConvertTo-Json -Depth 6 -Compress)" }
    return $r.data.result }
    return $r
}
function Invoke-Helper([string]$Name, [hashtable]$Subs = @{}) {
    $src = [IO.File]::ReadAllText((Get-Src $Name), [Text.Encoding]::UTF8)
    foreach ($k in $Subs.Keys) { $src = $src.Replace("__${k}__", [string]$Subs[$k]) }
    $script:Counter++
    $tmp = Join-Path $Run ("{0}-{1}-{2:D3}.cs" -f $Tag, [IO.Path]::GetFileNameWithoutExtension($Name), $script:Counter)
    [IO.File]::WriteAllText($tmp, $src, (New-Object Text.UTF8Encoding $false))
    return Invoke-EvalFile $tmp
}
function Get-Sha([string]$File) { return (Get-FileHash -Algorithm SHA256 -LiteralPath $File).Hash.ToLowerInvariant() }
function Invoke-Collector([string]$File, [string]$Out, [hashtable]$Extra, [int]$Timeout = 240) {
    if (Test-Path $Out) { throw "덮어쓰기 금지: $Out" }
    $path = Get-Src $File
    $parts = @("out=$(Slash $Out)", "sha=$(Get-Sha $path)")
    foreach ($k in $Extra.Keys) { $parts += "$k=$($Extra[$k])" }
    Invoke-Helper 'helper-set-args.cs' @{ ARGS = ($parts -join ';') } | Out-Null
    return Invoke-EvalFile $path $Timeout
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
    Wait-Until { try { (Invoke-Helper 'helper-mode.cs').found } catch { $false } } 300 '재생 모드 진입'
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
# 실패해도 세션을 계속한다: 실패 내용을 파일로 남긴다
function Try-Collector([string]$File, [string]$Out, [hashtable]$Extra, [int]$Timeout = 240) {
    try { $o = Invoke-Collector $File $Out $Extra $Timeout; Log ("  {0} -> {1}" -f $File, ($o | ConvertTo-Json -Compress -Depth 4)); return $o }
    catch { $msg = $_.Exception.Message; Log ("  {0} 실패: {1}" -f $File, $msg); Save-Json ([ordered]@{ file = $File; out = $Out; error = $msg }) (Join-Path $Raw ("fail-{0}-{1}.json" -f $Tag, [IO.Path]::GetFileNameWithoutExtension($Out))); return $null }
}

# ---------------- 세션 ----------------
$head = (git -C $ProjectPath rev-parse HEAD).Trim()
$meta = [ordered]@{
    tag = $Tag; point = $Point; kind = $Kind; session = $Session; startedLocal = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); head = $head
    gitStatusShort = ((git -C $ProjectPath status --short -- Assets | Out-String).Trim())
    seed = $Seed; slot = $Slot; face = $Face; position = $Points[$Point]; screenRepeats = $ScreenRepeats; stride = $Stride
    sha = [ordered]@{
        'screen-collector.cs' = (Get-Sha (Get-Src 'screen-collector.cs')); 'screen-collector-t2.cs' = (Get-Sha (Get-Src 'screen-collector-t2.cs'))
        'collision-collector.cs' = (Get-Sha (Get-Src 'collision-collector.cs')); 't2-suite.cs' = (Get-Sha (Get-Src 't2-suite.cs')); 't2-suite2.cs' = (Get-Sha (Get-Src 't2-suite2.cs'))
        'DetailWorld.cs' = (Get-Sha (Join-Path $ProjectPath 'Assets\02.Scripts\WorldSelect\DetailWorld.cs'))
        'DetailWorld.Collision.cs' = (Get-Sha (Join-Path $ProjectPath 'Assets\02.Scripts\WorldSelect\DetailWorld.Collision.cs'))
    }
}
$metaFile = Join-Path $Raw "meta-$Tag.json"
if (Test-Path $metaFile) { throw "덮어쓰기 금지: $metaFile" }
Save-Json $meta $metaFile
$consoleBefore = Invoke-Unity @('console status')
Log ("콘솔 세션 전: " + ((Get-ConsoleBody $consoleBefore).groundTruth | ConvertTo-Json -Compress) + " counts=" + ((Get-ConsoleBody $consoleBefore).counts | ConvertTo-Json -Compress))

Start-FreshSession
$p = $Points[$Point]
Log "기준점 $Point 이동: u=$($p.u) v=$($p.v) feet=$($p.feet)"
Invoke-Helper 'helper-set-position.cs' @{ MODE = 'setup'; U = $p.u.ToString('R', $Inv); V = $p.v.ToString('R', $Inv); FEET = $p.feet } | Out-Null
$ready = Wait-Settled "$Point 자연 상태(카메라 정지 포함)" $SettlePolls
Save-Json $ready (Join-Path $Raw "ready-$Tag.json")
$common = @{ expectFace = $Face; expectSeed = $Seed; expectSlot = $Slot }

if ($Kind -eq 'Natural') {
    Invoke-Helper 'helper-time.cs' @{ MODE = 'freeze' } | Out-Null; Start-Sleep -Milliseconds 800
    $o = Try-Collector 'collision-collector.cs' (Join-Path $Raw "$Tag-natural-collision.json") ($common + @{ label = "$Tag-natural-collision"; mode = 'observe'; cycle = 0; point = $Point; session = $Session })
    foreach ($f in $ScreenFiles) {
        $short = [IO.Path]::GetFileNameWithoutExtension($f)
        for ($i = 1; $i -le $ScreenRepeats; $i++) { $null = Try-Collector $f (Join-Path $Raw "$Tag-$short-$i.json") @{ label = "$Tag-$short-$i" } }
    }
    Invoke-Helper 'helper-time.cs' @{ MODE = 'thaw' } | Out-Null
}
else {
    foreach ($m in $Modes) {
        Log "스위트 모드: $m"
        $null = Try-Collector $SuiteFile (Join-Path $Raw "$Tag-suite-$m.json") ($common + @{ label = "$Tag-suite-$m"; modes = $m; stride = $Stride }) 590
    }
}
$consoleAfter = Invoke-Unity @('console status')
Log ("콘솔 세션 후: " + ((Get-ConsoleBody $consoleAfter).groundTruth | ConvertTo-Json -Compress) + " counts=" + ((Get-ConsoleBody $consoleAfter).counts | ConvertTo-Json -Compress))
Save-Json $consoleAfter (Join-Path $Raw "console-after-$Tag.json") 8
Log '세션 완료(재생 모드는 다음 세션이 새로 시작한다)'
