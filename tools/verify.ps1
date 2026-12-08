<#
.SYNOPSIS
  Project CUBE 공통 검증 진입점 (Windows PowerShell 5.1+).

.DESCRIPTION
  모든 검사는 다음 상태 중 하나로 보고한다. 성공(PASS)이 아닌 상태는 성공으로 취급하지 않는다.
    PASS           검사를 실제로 실행했고 통과
    FAIL           검사를 실제로 실행했고 실패
    NOT_RUN        실행하지 않음(옵션 미지정 등)
    NOT_CONNECTED  필요한 대상(Unity 에디터/MCP)에 연결되지 않음
    NO_TESTS       실행할 테스트가 0개 (성공 아님)

  종료 코드: 0=요약에 FAIL/NO_TESTS/NOT_CONNECTED 없음, 1=FAIL 있음, 2=NOT_CONNECTED/NOT_RUN만 남음, 3=NO_TESTS 있음.
  (-Batch 없이 실행하면 테스트는 NOT_RUN 이므로 종료 코드는 보통 2다. 이것은 의도다.)

.PARAMETER Batch
  에디터가 열린 프로젝트는 잠겨 있으므로, 프로젝트 복사본(%LOCALAPPDATA%\cube-batch\...)에서
  Unity -batchmode -runTests(EditMode)를 실행한다. 원본 Assets/Library는 수정하지 않는다.

.PARAMETER SelfTest
  pass|fail. tools/fixtures/selftest 를 복사본에만 주입해 하네스 자체를 검증한다.
  fail 이면 의도적 실패 테스트가 FAIL 로 보고되어야 한다(종료 코드 1이 기대값).

.PARAMETER PlayMode
  PlayMode 테스트도 실행 (기본은 EditMode만).

.PARAMETER TimeoutMin
  Unity 배치 실행 제한 시간(분). 기본 25.

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch -SelfTest fail
#>
[CmdletBinding()]
param(
  [switch]$Batch,
  [ValidateSet('', 'pass', 'fail', 'judge')][string]$SelfTest = '',
  [switch]$PlayMode,
  [int]$TimeoutMin = 25,
  [string]$ProjectRoot = '',          # 격리 입력 시험용: 다른 폴더를 프로젝트 루트로 간주 (기본: 이 스크립트의 상위 폴더)
  [string]$McpProjectPath = '',       # 대화형: 에이전트가 list_instances 에서 얻은 projectPath 를 넘기면 대상 일치를 판정
  [string]$JudgeXml = '',             # -Batch 와 함께: Unity 를 실행하지 않고 이 results.xml 을 판정
  [int]$JudgeUnityExit = 0,           # -JudgeXml 과 함께 가정할 Unity 종료 코드
  [string[]]$Require = @(),           # 반드시 Passed 여야 하는 테스트 fullname (tools\required-tests.txt 에도 적을 수 있다)
  [string]$Label = ''                 # 증거 폴더 라벨 접미사
)

$ErrorActionPreference = 'Stop'
$ToolsRoot = $PSScriptRoot
$RepoRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path   # 증거·픽스처가 있는 하네스 저장 위치
$Root = if ($ProjectRoot) { (Resolve-Path $ProjectRoot).Path } else { $RepoRoot }
$Results = New-Object System.Collections.ArrayList
. (Join-Path $ToolsRoot 'lib\Judge-TestResult.ps1')

function Add-Result([string]$Name, [string]$Status, [string]$Detail) {
  [void]$Results.Add([pscustomobject]@{ Check = $Name; Status = $Status; Detail = $Detail })
}

# ---------- 1. 프로젝트 / Unity 버전 식별 ----------
$pv = Join-Path $Root 'ProjectSettings\ProjectVersion.txt'
$UnityVersion = $null
if (Test-Path $pv) {
  $m = Select-String -Path $pv -Pattern '^m_EditorVersion:\s*(\S+)' | Select-Object -First 1
  if ($m) { $UnityVersion = $m.Matches[0].Groups[1].Value }
}
if ($UnityVersion) {
  Add-Result 'project' 'PASS' "root=$Root unity=$UnityVersion"
} else {
  Add-Result 'project' 'FAIL' "ProjectSettings\ProjectVersion.txt 에서 Unity 버전을 읽지 못함 ($Root)"
}

# ---------- 2. 설치된 에디터 ----------
$UnityExe = $null
if ($UnityVersion) {
  $cands = @(
    "C:\Program Files\Unity\Hub\Editor\$UnityVersion\Editor\Unity.exe",
    (Join-Path $env:LOCALAPPDATA "Programs\Unity\Hub\Editor\$UnityVersion\Editor\Unity.exe")
  )
  # Hub 의 보조 설치 경로(secondaryInstallPath.json)와 UNITY_EDITOR_EXE 환경변수도 후보로 쓴다(D: 등 다른 드라이브 설치).
  if ($env:UNITY_EDITOR_EXE) { $cands += $env:UNITY_EDITOR_EXE }
  $secondary = Join-Path $env:APPDATA 'UnityHub\secondaryInstallPath.json'
  if (Test-Path $secondary) {
    try {
      $sec = (Get-Content $secondary -Raw | ConvertFrom-Json)
      if ($sec) { $cands += (Join-Path ([string]$sec) "$UnityVersion\Editor\Unity.exe") }
    } catch { }
  }
  $UnityExe = $cands | Where-Object { Test-Path $_ } | Select-Object -First 1
}
if ($UnityExe) { Add-Result 'editor-install' 'PASS' $UnityExe }
else { Add-Result 'editor-install' 'FAIL' "Unity $UnityVersion 설치 경로를 찾지 못함" }

# ---------- 3. 에디터 인스턴스(이 프로젝트를 열고 있는지) ----------
# -Batch(무인) 에서는 정보 표시일 뿐 종료 코드에 반영하지 않는다. 대화형(-Batch 없음)에서는 대상 연결 확인용으로 반영한다.
$ei = Join-Path $Root 'Library\EditorInstance.json'
$EditorPid = $null
if (Test-Path $ei) {
  try {
    $j = Get-Content $ei -Raw | ConvertFrom-Json
    $p = Get-Process -Id $j.process_id -ErrorAction SilentlyContinue
    if ($p -and $p.ProcessName -like 'Unity*') { $EditorPid = $j.process_id }
  } catch { }
}
if ($EditorPid) {
  Add-Result 'editor-open' 'PASS' "이 프로젝트를 연 에디터 pid=$EditorPid (프로젝트 잠김: 배치 실행은 복사본 사용)"
} else {
  Add-Result 'editor-open' 'NOT_CONNECTED' '이 프로젝트를 연 에디터 없음 (EditorInstance.json 없음/프로세스 없음)'
}
# MCP: 스크립트는 도구 노출·인스턴스 목록을 볼 수 없다. 에이전트가 list_instances 의 projectPath 를 -McpProjectPath 로 넘기면 대상 일치만 판정한다.
if ($McpProjectPath) {
  $a = $McpProjectPath.TrimEnd('\', '/').Replace('/', '\')
  $b = $Root.TrimEnd('\', '/')
  if ($a -ieq $b) { Add-Result 'unity-mcp' 'PASS' "list_instances projectPath 가 이 프로젝트와 일치 ($a). 이것은 '인스턴스 연결'만 증명하며 테스트 성공이 아니다" }
  else { Add-Result 'unity-mcp' 'NOT_CONNECTED' "projectPath 불일치: mcp=$a 대상=$b (쓰기 작업 금지)" }
} else {
  Add-Result 'unity-mcp' 'NOT_RUN' 'MCP 도구 노출·인스턴스 연결은 에이전트가 실행 시 조회: list_instances 의 projectPath 를 -McpProjectPath 로 전달 (docs/harness/verification.md)'
}

# ---------- 4. 테스트 탐색 (정보용: 정적 추정치. 실행 결과가 아니다) ----------
$testDefs = @()
foreach ($dir in 'Assets', 'Packages') {
  $p = Join-Path $Root $dir
  if (Test-Path $p) {
    $testDefs += Get-ChildItem $p -Recurse -Filter *.asmdef -File -ErrorAction SilentlyContinue |
      Where-Object { (Get-Content $_.FullName -Raw) -match 'UnityEngine\.TestRunner|UNITY_INCLUDE_TESTS' }
  }
}
$testCount = 0
foreach ($d in $testDefs) {
  $cs = Get-ChildItem $d.DirectoryName -Recurse -Filter *.cs -File -ErrorAction SilentlyContinue
  foreach ($f in $cs) {
    $testCount += ([regex]::Matches((Get-Content $f.FullName -Raw), '\[(Test|UnityTest|TestCase)\b')).Count
  }
}
$manifest = Join-Path $Root 'Packages\manifest.json'
$hasFramework = (Test-Path $manifest) -and ((Get-Content $manifest -Raw) -match 'com\.unity\.test-framework')
if (-not $hasFramework) {
  Add-Result 'tests-discovered' 'FAIL' 'com.unity.test-framework 가 manifest 에 없음'
} elseif ($SelfTest) {
  Add-Result 'tests-discovered' 'NOT_RUN' "자체 점검 모드: 원본 프로젝트 테스트는 탐색만 함(어셈블리 $($testDefs.Count)개, 케이스 $($testCount)개). 실행 대상은 주입된 픽스처"
} elseif ($testCount -eq 0) {
  Add-Result 'tests-discovered' 'NO_TESTS' "테스트 어셈블리 $($testDefs.Count)개, 테스트 케이스 0개 (게임 기능 테스트가 아직 없음)"
} else {
  Add-Result 'tests-discovered' 'PASS' "테스트 어셈블리 $($testDefs.Count)개, 케이스 $($testCount)개"
}

# ---------- 필수 케이스 목록 ----------
$required = @($Require)
$reqFile = Join-Path $ToolsRoot 'required-tests.txt'
if ((-not $SelfTest) -and (Test-Path $reqFile)) {
  $required += Get-Content $reqFile -Encoding UTF8 | ForEach-Object { $_.Trim() } | Where-Object { $_ -and -not $_.StartsWith('#') }
}
if ($SelfTest -eq 'pass' -or $SelfTest -eq 'fail') { $required += 'HarnessSelfTest.CalcTests.Add_ReturnsSum' }

function Add-Verdict($v, [string]$xml) {
  Add-Result 'unity-tests' $v.Status "$($v.Detail) xml=$xml"
}

# ---------- 5. 배치 테스트 (복사본에서) ----------
$EvidDir = $null
if ($SelfTest -eq 'judge') {
  # 판정 로직만 XML 픽스처로 시험한다. Unity·에디터를 건드리지 않는다.
  $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
  $EvidDir = Join-Path $RepoRoot "production\evidence\$stamp-$(if ($Label) { $Label } else { 'judge' })"
  New-Item -ItemType Directory -Force $EvidDir | Out-Null
  $fxDir = Join-Path $ToolsRoot 'fixtures\results'
  $rows = Import-Csv (Join-Path $fxDir 'expectations.csv') -Encoding UTF8
  $report = New-Object System.Collections.ArrayList
  $bad = 0
  foreach ($r in $rows) {
    $xmlPath = if ($r.xml -eq '(none)') { '' } else { Join-Path $fxDir $r.xml }
    $req = if ($r.required) { @($r.required -split ';') } else { @() }
    $ti = ($r.timedOut -eq '1')
    $crash = ''
    try {
      if ($ti) { $v = Get-TestVerdict -XmlPath $xmlPath -UnityExit ([int]$r.unityExit) -TimedOut -Required $req }
      else { $v = Get-TestVerdict -XmlPath $xmlPath -UnityExit ([int]$r.unityExit) -Required $req }
    } catch {
      $crash = $_.Exception.Message
      $v = [pscustomobject]@{ Status = 'CRASH'; Total = $null; Passed = $null; Failed = $null; Inconclusive = $null; Skipped = $null; Detail = $crash }
    }
    $res = New-Object System.Collections.ArrayList
    [void]$res.Add([pscustomobject]@{ Check = 'project'; Status = 'PASS' })
    [void]$res.Add([pscustomobject]@{ Check = 'editor-install'; Status = 'PASS' })
    [void]$res.Add([pscustomobject]@{ Check = 'editor-open'; Status = $r.editor })
    [void]$res.Add([pscustomobject]@{ Check = 'unity-mcp'; Status = $r.mcp })
    [void]$res.Add([pscustomobject]@{ Check = 'tests-discovered'; Status = 'PASS' })
    [void]$res.Add([pscustomobject]@{ Check = 'unity-tests'; Status = $v.Status })
    $exitC = if ($r.mode -eq 'batch') { Get-VerifyExitCode -Results $res -Batch } else { Get-VerifyExitCode -Results $res }
    $counts = if ($null -ne $v.Total) { "$($v.Total)/$($v.Passed)/$($v.Failed)/$($v.Inconclusive)/$($v.Skipped)" } else { '' }
    $why = @()
    if ($v.Status -ne $r.expectStatus) { $why += "status 기대=$($r.expectStatus) 실제=$($v.Status)" }
    if ($r.expectCounts -and $counts -ne $r.expectCounts) { $why += "counts(total/passed/failed/inconclusive/skipped) 기대=$($r.expectCounts) 실제=$counts" }
    if ($exitC -ne [int]$r.expectExit) { $why += "exit 기대=$($r.expectExit) 실제=$exitC" }
    $ok = ($why.Count -eq 0); if (-not $ok) { $bad++ }
    [void]$report.Add([pscustomobject]@{ Case = $r.id; Result = $(if ($ok) { 'OK' } else { 'MISMATCH' }); Status = $v.Status; Counts = $counts; Exit = $exitC; Why = ($why -join ' | ') })
  }
  $report | Format-Table -AutoSize -Wrap | Out-String -Width 220 | Tee-Object -FilePath (Join-Path $EvidDir 'judge-report.txt') | Write-Host
  $line = "[verify] judge fixtures: cases=$($rows.Count) ok=$($rows.Count - $bad) mismatch=$bad"
  Write-Host $line; Add-Content -Path (Join-Path $EvidDir 'judge-report.txt') -Value $line -Encoding UTF8
  $code = if ($bad -eq 0) { 0 } else { 1 }
  Write-Host "[verify] exit=$code (0=모든 픽스처 판정이 기대와 일치, 1=불일치) 증거: $EvidDir"
  exit $code
}
elseif (-not $Batch) {
  Add-Result 'unity-tests' 'NOT_RUN' '-Batch 를 지정하지 않음'
}
elseif ($JudgeXml) {
  # Unity 없이 주어진 XML 만 판정 (무인 판정 경로 시험용)
  $v = Get-TestVerdict -XmlPath $JudgeXml -UnityExit $JudgeUnityExit -Required $required
  Add-Verdict $v $JudgeXml
}
elseif (-not $UnityExe) {
  Add-Result 'unity-tests' 'NOT_CONNECTED' 'Unity 실행 파일 없음'
}
else {
  $stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
  $lbl = if ($Label) { $Label } elseif ($SelfTest) { "selftest-$SelfTest" } else { 'project' }
  $EvidDir = Join-Path $RepoRoot "production\evidence\$stamp-$lbl"
  $evid = $EvidDir
  New-Item -ItemType Directory -Force $evid | Out-Null
  $copy = Join-Path $env:LOCALAPPDATA ('cube-batch\' + (Split-Path $Root -Leaf))
  New-Item -ItemType Directory -Force $copy | Out-Null

  # 복사본 동기화: 원본은 읽기만 한다. Temp/Logs/PixelPipelineInbox 는 제외(인박스 소비 방지).
  # 제외는 루트 기준 전체 경로로 지정한다(이름만 쓰면 Library\PackageCache 안의 동명 폴더까지 빠진다).
  $xd = 'Temp', 'Logs', 'obj', '.git', '.vs', 'tools', 'production', 'docs', 'PixelPipelineInbox', 'Builds' |
    ForEach-Object { Join-Path $Root $_ }
  $rc = & robocopy $Root $copy /MIR /NFL /NDL /NJH /NJS /NP /R:1 /W:1 /XD @xd /XF UnityLockfile *.csproj *.sln 2>&1
  if ($LASTEXITCODE -ge 8) {
    Add-Result 'unity-tests' 'FAIL' "복사본 동기화 실패 (robocopy exit $LASTEXITCODE)"
  } else {
    New-Item -ItemType Directory -Force (Join-Path $copy 'PixelPipelineInbox\Fx'), (Join-Path $copy 'PixelPipelineInbox\Parallax') | Out-Null
    if ($SelfTest) {
      # fail: 의도적 결함(Add = a-b)을 주입 → 하네스가 실제 Unity 실패를 FAIL(1)로 보고해야 한다.
      # pass: 최소 수정(Add = a+b)을 주입 → 같은 테스트가 PASS(0)로 보고되어야 한다. 둘은 같은 CalcTests.cs 를 쓰고 Calc.cs 한 줄만 다르다.
      $inj = Join-Path $copy 'Assets\_HarnessSelfTest'
      New-Item -ItemType Directory -Force $inj | Out-Null
      $fx = Join-Path $ToolsRoot 'fixtures\selftest'
      Copy-Item (Join-Path $fx 'Harness.SelfTest.asmdef') $inj -Force
      Copy-Item (Join-Path $fx 'CalcTests.cs') $inj -Force
      Copy-Item (Join-Path $fx "Calc.$SelfTest.cs.txt") (Join-Path $inj 'Calc.cs') -Force
    }
    $platform = if ($PlayMode) { 'PlayMode' } else { 'EditMode' }
    $xml = Join-Path $evid 'results.xml'
    $log = Join-Path $evid 'unity.log'
    $uargs = @('-batchmode', '-nographics', '-projectPath', $copy, '-runTests', '-testPlatform', $platform,
              '-testResults', $xml, '-logFile', $log)
    Write-Host "[verify] Unity 배치 실행 시작 (복사본: $copy)"
    $proc = Start-Process -FilePath $UnityExe -ArgumentList $uargs -PassThru -WindowStyle Hidden
    if (-not $proc.WaitForExit($TimeoutMin * 60 * 1000)) {
      Stop-Process -Id $proc.Id -Force -ErrorAction SilentlyContinue
      $v = Get-TestVerdict -XmlPath $xml -TimedOut -Required $required
      Add-Result 'unity-tests' 'FAIL' "시간 초과 ${TimeoutMin}분 (로그: $log)"
    } else {
      $v = Get-TestVerdict -XmlPath $xml -UnityExit $proc.ExitCode -Required $required
      Add-Verdict $v $xml
    }
    Add-Result 'evidence' 'PASS' $evid
  }
}

# ---------- 요약 ----------
$Results | Format-Table -AutoSize -Wrap | Out-String -Width 200 | Write-Host
# 종료 코드 정책은 lib\Judge-TestResult.ps1 의 Get-VerifyExitCode 에 있다.
$skip = @(); if ($SelfTest) { $skip += 'tests-discovered' }
$exit = if ($Batch) { Get-VerifyExitCode -Results $Results -Batch -Skip $skip } else { Get-VerifyExitCode -Results $Results -Skip $skip }
Write-Host "[verify] exit=$exit (0=전부 PASS, 1=FAIL, 2=미연결/미실행/일부 미실행, 3=NO_TESTS)"
if ($SelfTest -eq 'fail') { Write-Host "[selftest] fail 모드: 종료 코드 1이 기대값(의도적 결함이 FAIL 로 잡혀야 함). 실제=$exit → $(if ($exit -eq 1) { 'HARNESS_OK' } else { 'HARNESS_BROKEN' })" }
if ($SelfTest -eq 'pass') { Write-Host "[selftest] pass 모드: 종료 코드 0이 기대값(수정본이 PASS 로 잡혀야 함). 실제=$exit → $(if ($exit -eq 0) { 'HARNESS_OK' } else { 'HARNESS_BROKEN' })" }
exit $exit
