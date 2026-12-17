# T1 r3 R2-1/R2-2/R2-3 격리 복사본 구동기(검증 전용, 게임 코드 무변경, 훅 없음). 같은 절차를 변경 전(before)·변경 후(after)에 그대로 쓴다.
# 사용: r3-session.ps1 -ProjectPath <격리 복사본> -Tag before|after -OutDir <증거 하위 폴더> [-Points edgeHigh,edgeLow,cornerLL] [-Props]
# 한 위치마다: Play 재시작 → 같은 시드·슬롯·방향으로 복원 → (u,v,feet) 이동 → 안정(연속 5회 같은 카메라·접지) → 시간 정지 → 게임 뷰 camera/screen 캡처
#   → 기존 화면 수집기(바이트 불변) → edge-probe(표시·물리·접지 대응) → 시간 해제. 끝나면 콘솔 상태를 남긴다.
# -Props: 안정된 Play 한 번에서 소품 생성 경로 프로브(prop-probe.cs)를 얼굴 전체에 대해 띠 단위로 실행한다(캡처 세션과 분리).
param([Parameter(Mandatory)][string]$ProjectPath, [Parameter(Mandatory)][ValidateSet('before','after')][string]$Tag, [Parameter(Mandatory)][string]$OutDir,
      [string[]]$Points = @('edgeHigh', 'edgeLow', 'cornerLL'), [switch]$Props, [int]$Strip = 96)
$ErrorActionPreference = 'Stop'
if ($ProjectPath -notlike '*cube-t1r3*') { throw '격리 복사본이 아님(게임 본 프로젝트에는 쓰지 않는다)' }
$Here = 'C:\Users\choi0\Desktop\Projects\UnityPluginTest\tools\collectors'
$Mine = $PSScriptRoot
$Inv = [Globalization.CultureInfo]::InvariantCulture
$Pt = @{ propNormal = @{u='705.5'; v='1707.5'; feet=2337}; propEdgeOver = @{u='127.5'; v='2370.5'; feet=669}; propEdgeAdj = @{u='3.5'; v='891.5'; feet=2163}; propSunk = @{u='259.5'; v='305.5'; feet=2351}; propFloat = @{u='1417.5'; v='1957.5'; feet=2337}; propBuried = @{u='599.5'; v='1353.5'; feet=2337}; edgeHigh = @{u='2372.5'; v='1188.5'; feet=1943}; edgeLow = @{u='3.5'; v='1188.5'; feet=1}; cornerLL = @{u='3.5'; v='3.5'; feet=1} }
$Points = @($Points | % { $_ -split "," })
New-Item -ItemType Directory -Force $OutDir | Out-Null
$script:Cnt = 0; $Run = Join-Path $OutDir "run-tmp-$Tag"; New-Item -ItemType Directory -Force $Run | Out-Null
function Slash([string]$p) { $p.Replace('\', '/') }
function Log([string]$m) {
    $l = "[{0}] {1}" -f (Get-Date -Format 'HH:mm:ss'), $m; Write-Host $l
    for ($i = 0; $i -lt 40; $i++) { try { Add-Content (Join-Path $OutDir "run-$Tag.log") $l -Encoding UTF8 -ErrorAction Stop; return } catch [IO.IOException] { Start-Sleep -Milliseconds 250 } }
}
function Save([object]$o, [string]$p) { if (Test-Path $p) { throw "덮어쓰기 금지 $p" }; ($o | ConvertTo-Json -Depth 10) | Set-Content $p -Encoding UTF8 }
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
function Helper([string]$dir, [string]$n, [hashtable]$s = @{}, [int]$to = 240) {
    $src = [IO.File]::ReadAllText((Join-Path $dir $n), [Text.Encoding]::UTF8)
    foreach ($k in $s.Keys) { $src = $src.Replace("__${k}__", [string]$s[$k]) }
    $script:Cnt++
    $tmp = Join-Path $Run ("{0:D3}-{1}.cs" -f $script:Cnt, [IO.Path]::GetFileNameWithoutExtension($n))
    [IO.File]::WriteAllText($tmp, $src, (New-Object Text.UTF8Encoding $false))
    return (EvalFile $tmp $to)
}
function Sha([string]$f) { (Get-FileHash -Algorithm SHA256 -LiteralPath $f).Hash.ToLowerInvariant() }
function Wait-Until([scriptblock]$c, [int]$sec, [string]$w) {
    $sw = [Diagnostics.Stopwatch]::StartNew()
    while ($sw.Elapsed.TotalSeconds -lt $sec) { if (& $c) { return }; Start-Sleep -Milliseconds 500 }
    throw "시간 초과: $w"
}
function Start-Session {
    U @('editor.playmode stop') | Out-Null; Start-Sleep 4; U @('editor.playmode start') | Out-Null
    Wait-Until { try { (Helper $Here 'helper-mode.cs').found } catch { $false } } 180 '재생'
    Start-Sleep 8; Helper $Here 'helper-restore.cs' | Out-Null
    Wait-Until { $m = Helper $Here 'helper-mode.cs'; $m.explorer -and $m.mode -eq 'InSlot' } 120 '슬롯'
    Wait-Until { (Helper $Here 'helper-ready.cs').grounded } 90 '착지'; Start-Sleep 3
}
# 절차 안정 판정용 허용(2e-3): 결과 비교의 허용 오차가 아니다. 가장자리에서는 카메라 값이 1e-4 단위로 계속 떨려 비트 일치를 기다리면 끝나지 않는다.
function Near([string]$a, [string]$b) {
    $x = $a.Split(',') | % { [double]::Parse($_, [Globalization.CultureInfo]::InvariantCulture) }; $y = $b.Split(',') | % { [double]::Parse($_, [Globalization.CultureInfo]::InvariantCulture) }
    for ($i = 0; $i -lt $x.Count; $i++) { if ([Math]::Abs($x[$i] - $y[$i]) -gt 2e-3) { return $false } }; return $true
}
function Wait-Stable {
    $ok = 0; $prev = $null; $sw = [Diagnostics.Stopwatch]::StartNew(); $r = $null
    while ($sw.Elapsed.TotalSeconds -lt 240 -and $ok -lt 5) {
        $r = Helper $Here 'helper-ready.cs'; $same = ($prev -ne $null -and (Near $prev.cam $r.cam) -and (Near $prev.follow $r.follow))
        if ($r.stable -and $r.grounded -and $same) { $ok++ } else { $ok = 0 }; $prev = $r; Start-Sleep -Milliseconds 300
    }
    if ($ok -lt 5) { throw '안정 대기 실패' }
    return $r
}

$meta = [ordered]@{
    tag = $Tag; startedLocal = (Get-Date -Format 'yyyy-MM-dd HH:mm:ss'); projectPath = $ProjectPath
    detailSurfaceSha = (Sha "$ProjectPath\Assets\Game\Runtime\World\DetailSurface.cs").Substring(0, 16); detailWorldSha = (Sha "$ProjectPath\Assets\02.Scripts\WorldSelect\DetailWorld.cs").Substring(0, 16)
    collisionSha = (Sha "$ProjectPath\Assets\02.Scripts\WorldSelect\DetailWorld.Collision.cs").Substring(0, 16)
    screenCollectorSha = Sha (Join-Path $Here 'screen-collector.cs'); edgeProbeSha = Sha (Join-Path $Mine 'edge-probe.cs'); propProbeSha = Sha (Join-Path $Mine 'prop-probe.cs')
}
Save $meta (Join-Path $OutDir "meta-$Tag.json"); Log ($meta | ConvertTo-Json -Compress)
Save (U @('console status')).data.result (Join-Path $OutDir "console-before-$Tag.json")

if (-not $Props) {
    foreach ($P in $Points) {
        Log "== $P ($Tag)"
        Start-Session
        $pos = $Pt[$P]
        Helper $Here 'helper-set-position.cs' @{ MODE = 'setup'; U = $pos.u; V = $pos.v; FEET = $pos.feet } | Out-Null
        $r = Wait-Stable; Save $r (Join-Path $OutDir "$P-$Tag-ready.json"); Log "안정: $($r | ConvertTo-Json -Compress)"
        Helper $Here 'helper-time.cs' @{ MODE = 'freeze' } | Out-Null; Start-Sleep -Milliseconds 800
        foreach ($src in 'camera', 'screen') {
            $out = Join-Path $OutDir "$P-$Tag-$src.png"; if (Test-Path $out) { throw "덮어쓰기 금지 $out" }
            $x = U @('game_view', '--source', $src, '--width', '1280', '--height', '720', '--output-path', $out); Log "$P $Tag $src ok=$($x.data.success)"
        }
        $obs = Join-Path $OutDir "$P-$Tag-observation.json"; if (Test-Path $obs) { throw "덮어쓰기 금지 $obs" }
        $cp = Join-Path $Here 'screen-collector.cs'
        Helper $Here 'helper-set-args.cs' @{ ARGS = "out=$(Slash $obs);sha=$(Sha $cp);label=r3-$P-$Tag" } | Out-Null
        $c = EvalFile $cp 240; Log "수집기: $($c | ConvertTo-Json -Compress -Depth 3)"
        $ep = EvalFile (Join-Path $Mine 'edge-probe.cs') 240; Save $ep (Join-Path $OutDir "$P-$Tag-edgeprobe.json"); Log "edge-probe: grounded=$($ep.grounded) H=$($ep.H) disp=$($ep.displaySurfaceHitFeetRelBlocks) phys=$($ep.physicalSurfaceHitFeetRelBlocks)"
        $r2 = Helper $Here 'helper-ready.cs'; Save $r2 (Join-Path $OutDir "$P-$Tag-ready-end.json")
        Helper $Here 'helper-time.cs' @{ MODE = 'thaw' } | Out-Null
    }
}
else {
    Log "== 소품 프로브 ($Tag)"
    Start-Session; $r = Wait-Stable; Save $r (Join-Path $OutDir "props-$Tag-ready.json")
    $outJ = Join-Path $OutDir "props-$Tag.jsonl"; if (Test-Path $outJ) { throw "덮어쓰기 금지 $outJ" }
    $wq = Join-Path $Run 'w.cs'; 'var w=UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>(); var e=w.ActiveExplorer; var f=System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance; var wd=(CUBE.WorldSelect.DetailWorld)e.GetType().GetField("_world",f).GetValue(e); var s=(CUBE.World.DetailSurface)typeof(CUBE.WorldSelect.DetailWorld).GetField("_surface",f).GetValue(wd); return s.Width;' | Set-Content $wq -Encoding UTF8
    $W = [int](EvalFile $wq 60); Log "W=$W"
    $tot = @(); $sw = [Diagnostics.Stopwatch]::StartNew()
    for ($u0 = 0; $u0 -lt $W; $u0 += $Strip) {
        $res = Helper $Mine 'prop-probe.cs' @{ U0 = $u0; U1 = [Math]::Min($W, $u0 + $Strip); V0 = 0; V1 = $W; OUT = (Slash $outJ); FULL = 0 } 600
        $tot += $res; Log ("strip u0={0} scanned={1} placed={2} preSkip={3} t={4:N0}s" -f $u0, $res.scanned, $res.placed, $res.preSkip, $sw.Elapsed.TotalSeconds)
    }
    Save $tot (Join-Path $OutDir "props-$Tag-strips.json")
}
Save (U @('console status')).data.result (Join-Path $OutDir "console-after-$Tag.json")
Log '완료'
