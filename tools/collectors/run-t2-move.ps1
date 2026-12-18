<#
.SYNOPSIS
  T2 2회차 ⑥ 이동·면 전환·정지 캡처 구동기(run-t2.ps1 의 함수부를 그대로 쓴다). T2 변경 전/후 측정 구동기(검증 전용, Windows PowerShell 5.1). 게임 코드·씬·설정을 바꾸지 않는다.
.DESCRIPTION
  한 번 실행 = 재생 모드 새 세션 1개. 세션 종류:
    Natural : 자연 상태 세션. 화면 수집기를 파일마다 ScreenRepeats 회(어댑터 v1·v2 비교용), 자연 충돌 캐시 읽기 전용 관찰
    Suite   : 1회용 실험 세션(t2-suite.cs): coords → order → inter → buf → coll 순서. 충돌 캐시와 화면 빌더 버퍼를 직접 건드리므로 끝난 뒤 재사용하지 않는다.
  수집기 파일은 tools\collectors\ 의 바이트 그대로 실행한다(치환 토큰 없음, 실행 전에 SHA-256 기록). 인자는 helper-set-args.cs 로 AppDomain 데이터에 쓴다.
  사용: powershell -NoProfile -ExecutionPolicy Bypass -File tools\collectors\run-t2.ps1 -Point B -Kind Suite -Session S1 -OutDir <증거폴더>
  한 파일이 실패해도(예: 변경 후 v1 수집기의 필드 없음) 세션은 계속하고 실패를 raw\fail-*.json 으로 남긴다(실패를 통과로 바꾸지 않는다).
#>
param(
    [Parameter(Mandatory)][ValidateSet('A', 'B', 'C', 'Edge')][string]$Point,
    [Parameter(Mandatory)][string]$Session,
    [Parameter(Mandatory)][string]$OutDir,
    [string[]]$Only = @(), [int]$SettlePolls = 5, [int]$MaxBlocks = 40, [int]$MaxFrames = 700
)
$ErrorActionPreference = 'Stop'
$Here = $PSScriptRoot
# 수집기·헬퍼는 v3 폴더에 있으면 그것을, 없으면 이 폴더의 것을 쓴다(과거 기준선용 상위 사본은 보존).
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


# ---------------- 세션(이동) ----------------
$Points = @{ A = @{ u = 732.634644; v = 1762.51733; feet = 2326 }; B = @{ u = 731.5; v = 1762.5; feet = 2326 }; C = @{ u = 704.5; v = 1763.5; feet = 2312 } }
$Seed = 1900592945; $Slot = 6; $Face = '0,0,-1'
$Tag = "$Point-$Session"
$head = (git -C $ProjectPath rev-parse HEAD).Trim()
$MoveSha = Get-Sha (Get-Src 't2-move.cs')
Save-Json ([ordered]@{ tag = $Tag; point = $Point; session = $Session; startedLocal = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); head = $head; project = $ProjectPath
    gitStatusShort = ((git -C $ProjectPath status --short -- Assets | Out-String).Trim()); sha = [ordered]@{ 't2-move.cs' = $MoveSha; 't2-move-pick.cs' = (Get-Sha (Get-Src 't2-move-pick.cs'))
    'DetailWorld.cs' = (Get-Sha (Join-Path $ProjectPath 'Assets\02.Scripts\WorldSelect\DetailWorld.cs')); 'DetailWorld.Collision.cs' = (Get-Sha (Join-Path $ProjectPath 'Assets\02.Scripts\WorldSelect\DetailWorld.Collision.cs')) } }) (Join-Path $Raw "meta-$Tag.json")
# 카메라가 천천히 수렴하면 문자열이 정확히 같아지지 않을 수 있다(2회차에 140초 지연 관측). 1e-3 이하 변화면 같은 상태로 본다(준비 판정일 뿐, 게임 허용 오차가 아니다).
function Same-Vec([string]$a, [string]$b) {
    $x = $a -split ','; $y = $b -split ','; if ($x.Count -ne $y.Count) { return $false }
    for ($i = 0; $i -lt $x.Count; $i++) { if ([math]::Abs([double]::Parse($x[$i], $Inv) - [double]::Parse($y[$i], $Inv)) -gt 1e-3) { return $false } }
    return $true
}
function Wait-Settled([string]$What, [int]$Polls, [int]$TimeoutSec = 180) {
    $ok = 0; $stab = 0; $prev = $null; $sw = [Diagnostics.Stopwatch]::StartNew(); $last = $null
    while ($sw.Elapsed.TotalSeconds -lt $TimeoutSec) {
        $r = Invoke-Helper 'helper-ready.cs'; $last = $r
        $camSame = ($prev -ne $null -and (Same-Vec $prev.cam $r.cam) -and (Same-Vec $prev.follow $r.follow))
        if ($r.stable -and $r.grounded -and $camSame) { $ok++ } else { $ok = 0 }
        if ($r.stable -and $r.grounded) { $stab++ } else { $stab = 0 }
        $prev = $r
        if ($ok -ge $Polls) { Log ("  준비 완료: {0} (frame {1}, {2:N1}s)" -f $What, $r.frame, $sw.Elapsed.TotalSeconds); return $r }
        # 동굴 지점은 카메라가 아주 천천히 수렴한다. 40초가 지나도 청크·접지는 안정이면 걷기에는 충분하므로 이어간다(정지 캡처는 이 경우를 로그에 남긴다).
        if ($sw.Elapsed.TotalSeconds -gt 40 -and $stab -ge 10) { Log ("  준비(카메라 미수렴, 청크·접지 안정): {0} (frame {1})" -f $What, $r.frame); $script:CamNotConverged = $true; return $r }
        Start-Sleep -Milliseconds 300
    }
    throw "준비 대기 시간 초과: $What. 마지막 상태: $($last | ConvertTo-Json -Compress)"
}
function Run-Drive([string]$Name, [hashtable]$Extra, [int]$TimeoutSec = 240) {
    $out = Join-Path $Raw "$Tag-$Name.json"
    $o = Invoke-Collector 't2-move.cs' $out ($Extra + @{ label = "$Tag-$Name" }) 120
    Log ("  $Name 구동 시작: " + ($o | ConvertTo-Json -Compress))
    Wait-Until { Test-Path $out } $TimeoutSec "구동 종료 $Name"
    Start-Sleep -Milliseconds 800
    $j = Get-Content $out -Raw -Encoding UTF8 | ConvertFrom-Json
    Log ("  $Name 끝: rows=$($j.rows.Count) walked=$($j.walkedBlocks) faceChangedAt=$($j.faceChangedAtIndex) events=" + ($j.events -join ' / '))
}
function Teleport([double]$u, [double]$v, [int]$feet) {
    Invoke-Helper 'helper-set-position.cs' @{ MODE = 'setup'; U = $u.ToString('R', $Inv); V = $v.ToString('R', $Inv); FEET = $feet } | Out-Null
    return (Wait-Settled "이동 $u,$v" $SettlePolls)
}
function Shot([string]$Name, [string]$Dir) {
    if ($script:CamNotConverged) { Log "  주의: $Name 캡처 시 카메라 미수렴(비교는 참고용)" }; $script:CamNotConverged = $false
    # 정지 캡처: 시간을 얼리고 한 장 저장
    New-Item -ItemType Directory -Force $Dir | Out-Null
    $f = Join-Path $Dir "$Name.png"; if (Test-Path $f) { throw "덮어쓰기 금지: $f" }
    Invoke-Helper 'helper-time.cs' @{ MODE = 'freeze' } | Out-Null; Start-Sleep -Milliseconds 800
    Invoke-Helper 'helper-shot.cs' @{ PATH = (Slash $f) } | Out-Null
    Wait-Until { Test-Path $f } 30 "캡처 $Name"; Start-Sleep -Milliseconds 500
    Invoke-Helper 'helper-time.cs' @{ MODE = 'thaw' } | Out-Null
}
$ShotDir = Join-Path $OutDir "captures\$Tag"
if ($Point -in @('A', 'B', 'C')) {
    $p = $Points[$Point]
    Start-FreshSession
    $null = Teleport $p.u $p.v $p.feet
    # H3: 정지 캡처 — 기준점, 그 점에서 가장 가까운 청크 경계(16 배수)
    if ($Only.Count -eq 0 -or $Only -contains 'shots') {
        Shot "static-point" $ShotDir
        $cu0 = [math]::Round($p.u / 16) * 16 + 0.5; $cv0 = [math]::Round($p.v / 16) * 16 + 0.5
        $bu = $null
        foreach ($o in @(@(0, 0), @(16, 0), @(0, 16), @(16, 16), @(-16, 0), @(0, -16))) {
            $cu = $cu0 + $o[0]; $cv = $cv0 + $o[1]
            $h = Invoke-Helper 'helper-height.cs' @{ U = $cu.ToString('R', $Inv); V = $cv.ToString('R', $Inv) }
            Log "청크 경계 후보 $cu,$cv height=$($h.height) covered=$($h.covered)"
            if ($h.covered) { continue }
            Invoke-Helper 'helper-set-position.cs' @{ MODE = 'setup'; U = $cu.ToString('R', $Inv); V = $cv.ToString('R', $Inv); FEET = $h.height } | Out-Null
            try { $null = Wait-Settled "청크 경계 $cu,$cv" $SettlePolls 45; $bu = $cu; $bv = $cv; break }
            catch { Log "  후보 준비 실패(카메라가 수렴하지 않음), 다음 후보: $cu,$cv" }
        }
        if ($null -eq $bu) { Log '청크 경계 정지 캡처 건너뜀: 준비되는 후보 없음(미검증으로 기록)'; Save-Json ([ordered]@{ skipped = 'static-chunkedge'; reason = 'no candidate settled' }) (Join-Path $Raw "$Tag-chunkedge-SKIPPED.json") }
        else { Shot "static-chunkedge" $ShotDir }
        $null = Teleport $p.u $p.v $p.feet
    }
    # H4/H3: 화면 방향 4개로 걷기(실제 프레임, 키 입력과 같은 Walk)
    if ($Only.Count -eq 0 -or $Only -contains 'walk') {
        foreach ($d in @(@('up', 0, 1), @('right', 1, 0), @('down', 0, -1), @('left', -1, 0))) {
            $null = Teleport $p.u $p.v $p.feet
            Run-Drive ("walk-" + $d[0]) @{ dx = $d[1]; dy = $d[2]; maxBlocks = $MaxBlocks; maxFrames = $MaxFrames; snaps = '0,40,80,120,160,200,240,280,320'; snapdir = (Slash (Join-Path $ShotDir ("walk-" + $d[0]))); sha = $MoveSha }
        }
    }
}
else {
    # H6: 면 모서리 넘기 8경로. 시작점은 시드만으로 정해진다(t2-move-pick.cs)
    Start-FreshSession
    $pick = Invoke-Helper 'helper-pick.cs'
    Save-Json $pick (Join-Path $Raw "$Tag-pick.json") 8
    Log ("모서리 시작점 선택: " + ($pick | ConvertTo-Json -Compress -Depth 6))
    $idx = 0
    foreach ($sc in $pick.scenarios) {
        $idx++
        if ($sc.u -lt 0) { Log "시작점 없음: $($sc.name)"; Save-Json $sc (Join-Path $Raw "$Tag-$($sc.name)-NOSTART.json"); continue }
        if ($Only.Count -gt 0 -and $Only -notcontains $sc.name) { continue }
        if ($idx -gt 1) { Start-FreshSession }
        $null = Teleport $sc.u $sc.v $sc.feet
        $dx = 0; $dy = 0
        switch ($sc.screenDir) { 'up' { $dy = 1 } 'right' { $dx = 1 } 'down' { $dy = -1 } 'left' { $dx = -1 } }
        Run-Drive ("edge-" + $sc.name) @{ dx = $dx; dy = $dy; maxBlocks = 60; maxFrames = 900; stopAfterFace = 120; snaps = '0,30,60,90,120,150,180,210,240,270,300,330,360,390,420'; snapdir = (Slash (Join-Path $ShotDir $sc.name)); sha = $MoveSha }
    }
}
$consoleAfter = Invoke-Unity @('console status')
Log ("콘솔 후: " + ((Get-ConsoleBody $consoleAfter).groundTruth | ConvertTo-Json -Compress) + " counts=" + ((Get-ConsoleBody $consoleAfter).counts | ConvertTo-Json -Compress))
Save-Json $consoleAfter (Join-Path $Raw "console-after-$Tag.json") 8
Log '세션 완료'
