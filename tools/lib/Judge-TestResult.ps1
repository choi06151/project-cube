# 결과 판정 라이브러리 (verify.ps1 이 dot-source). Unity 없이 XML 픽스처로 시험할 수 있다 (verify.ps1 -SelfTest judge).
#
# 판정 기준 (unity-tests):
#   FAIL        시간 초과 / 결과 XML 없음 / XML 깨짐·루트 불일치·수치 불일치 / failed>0 / Unity 종료코드≠0 / 필수 케이스가 Passed 가 아님
#   NO_TESTS    total=0
#   INCOMPLETE  failed=0 이지만 skipped 또는 inconclusive 가 있음(일부 통과·일부 미실행 포함). 각 수치를 그대로 보존한다.
#   PASS        total>0, passed==total, 필수 케이스 전부 Passed, Unity 종료코드 0
# 필수 케이스(Required): 테스트 fullname 목록. 하나라도 XML 에 없거나 Passed 가 아니면 FAIL — 일부만 통과해도 전체 PASS 로 보고하지 않는다.

function Get-TestVerdict {
  param([string]$XmlPath, [int]$UnityExit = 0, [switch]$TimedOut, [string[]]$Required = @())
  $v = [pscustomobject]@{ Status = ''; Total = $null; Passed = $null; Failed = $null; Inconclusive = $null; Skipped = $null; Detail = '' }
  function Done($st, $why) {
    $v.Status = $st
    $c = if ($null -ne $v.Total) { "total=$($v.Total) passed=$($v.Passed) failed=$($v.Failed) skipped=$($v.Skipped) inconclusive=$($v.Inconclusive) " } else { '' }
    $v.Detail = "${c}unityExit=$UnityExit reason=$why"
    return $v
  }
  if ($TimedOut) { return (Done 'FAIL' 'timeout') }
  if (-not $XmlPath -or -not (Test-Path $XmlPath)) { return (Done 'FAIL' '결과 XML 없음(컴파일 오류·크래시·비정상 종료 가능)') }
  try { $doc = [xml](Get-Content $XmlPath -Raw) } catch { return (Done 'FAIL' "XML 파싱 실패: $($_.Exception.Message)") }
  $run = $doc.'test-run'
  if (-not $run) { return (Done 'FAIL' '루트가 test-run 이 아님') }
  $names = 'total', 'passed', 'failed', 'inconclusive', 'skipped'
  foreach ($n in $names) {
    $x = 0
    if (-not [int]::TryParse([string]$run.GetAttribute($n), [ref]$x)) { return (Done 'FAIL' "test-run@$n 없음/숫자 아님") }
  }
  $v.Total = [int]$run.total; $v.Passed = [int]$run.passed; $v.Failed = [int]$run.failed
  $v.Inconclusive = [int]$run.inconclusive; $v.Skipped = [int]$run.skipped
  $cases = @($doc.SelectNodes('//test-case'))
  if (($v.Passed + $v.Failed + $v.Inconclusive + $v.Skipped) -ne $v.Total) { return (Done 'FAIL' '수치 불일치: passed+failed+inconclusive+skipped != total') }
  if ($cases.Count -ne $v.Total) { return (Done 'FAIL' "수치 불일치: test-case 요소 $($cases.Count)개 != total $($v.Total)") }
  if ($v.Total -eq 0) { return (Done 'NO_TESTS' '테스트 0개') }
  if ($v.Failed -gt 0) { return (Done 'FAIL' "실패 $($v.Failed)개") }
  if ($UnityExit -ne 0) { return (Done 'FAIL' "Unity 종료코드 $UnityExit (실패 0이어도 비정상 종료)") }
  $missing = @()
  foreach ($r in $Required) {
    $hit = $cases | Where-Object { $_.fullname -eq $r -and $_.result -eq 'Passed' }
    if (-not $hit) { $missing += $r }
  }
  if ($missing.Count -gt 0) { return (Done 'FAIL' "필수 케이스 누락/미통과: $($missing -join ', ')") }
  if ($v.Skipped -gt 0 -or $v.Inconclusive -gt 0 -or $v.Passed -ne $v.Total) { return (Done 'INCOMPLETE' "일부만 통과: passed $($v.Passed)/$($v.Total), 미실행 skipped=$($v.Skipped) inconclusive=$($v.Inconclusive)") }
  return (Done 'PASS' 'ok')
}

# 종료 코드 정책
#   무인 배치(-Batch): 종료 코드는 project/editor-install/unity-tests 로만 정한다. editor-open·unity-mcp·tests-discovered 는 별도 상태로 표시만 한다.
#   대화형(-Batch 없음): editor-open(대상 프로젝트를 연 에디터)과 unity-mcp(NOT_CONNECTED = projectPath 불일치)도 반영한다. unity-mcp NOT_RUN 은 반영하지 않는다.
#   우선순위: FAIL(1) > NO_TESTS(3) > NOT_CONNECTED/NOT_RUN/INCOMPLETE(2) > 0
function Get-VerifyExitCode {
  param($Results, [switch]$Batch, [string[]]$Skip = @())
  $skip = @('unity-mcp-notrun') + $Skip
  if ($Batch) { $skip += 'editor-open', 'unity-mcp', 'tests-discovered' }
  $st = @()
  foreach ($r in $Results) {
    if ($skip -contains $r.Check) { continue }
    if ($r.Check -eq 'unity-mcp' -and $r.Status -eq 'NOT_RUN') { continue }
    $st += $r.Status
  }
  if ($st -contains 'FAIL') { return 1 }
  if ($st -contains 'NO_TESTS') { return 3 }
  if ($st -contains 'NOT_CONNECTED' -or $st -contains 'NOT_RUN' -or $st -contains 'INCOMPLETE') { return 2 }
  return 0
}