<#
.SYNOPSIS
  Unity 없이 순수 로직 테스트(Assets/Game/Runtime, Assets/Game/Tests/EditMode)를 dotnet NUnit 으로 실행한다.

.DESCRIPTION
  Unity 가 설치되지 않은 컴퓨터, 또는 에디터를 건드리지 않고 빠르게(수 초) 계산 작업을 확인할 때 쓴다.
  Unity EditMode 와 같은 소스 파일을 컴파일하지만 Unity 의 실제 테스트 러너 결과가 아니다.
  따라서 이 결과는 AGENTS.md §5 의 "verify.ps1 -Batch PASS" 를 대신하지 못한다. 보고할 때 "로직 dotnet 검증"이라고 구분해 적는다.
  상태 해석은 verify.ps1 과 같다: 전부 통과해야 PASS, 하나라도 실패하면 FAIL, 0개면 NO_TESTS, 필수 케이스 누락은 FAIL.
  종료 코드: 0 전부 PASS · 1 FAIL · 2 실행 못 함/일부 skipped · 3 NO_TESTS

.PARAMETER Label
  증거 폴더 이름 꼬리표(production/evidence/<타임스탬프>-logic-<Label>).
.PARAMETER NoRequired
  tools\required-tests.txt 의 필수 케이스 검사를 건너뛴다.
#>
param(
    [string]$Label = '',
    [switch]$NoRequired
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$project = Join-Path $PSScriptRoot 'logic-tests\LogicTests.csproj'

if (-not (Get-Command dotnet -ErrorAction SilentlyContinue)) {
    Write-Output '[verify-logic] dotnet SDK 가 없다 (NOT_RUN). https://dotnet.microsoft.com/download 에서 설치한다.'
    exit 2
}

$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$name = if ($Label) { "$stamp-logic-$Label" } else { "$stamp-logic" }
$evidence = Join-Path $root "production\evidence\$name"
New-Item -ItemType Directory -Force -Path $evidence | Out-Null

dotnet test $project --configuration Release --logger 'trx;LogFileName=results.trx' --results-directory $evidence | Out-File -FilePath (Join-Path $evidence 'dotnet-test.log') -Encoding utf8
$trx = Join-Path $evidence 'results.trx'
if (-not (Test-Path $trx)) {
    Write-Output "[verify-logic] 결과 파일이 없다 (빌드 실패 가능): $evidence\dotnet-test.log"
    exit 2
}

[xml]$doc = Get-Content -Path $trx -Raw -Encoding utf8
$ns = New-Object System.Xml.XmlNamespaceManager($doc.NameTable)
$ns.AddNamespace('t', 'http://microsoft.com/schemas/VisualStudio/TeamTest/2010')
$counters = $doc.SelectSingleNode('//t:ResultSummary/t:Counters', $ns)
$total = [int]$counters.total
$passed = [int]$counters.passed
$failed = [int]$counters.failed
$notRun = $total - $passed - $failed

# testId -> 전체 이름(클래스.메서드), 결과
$names = @{}
foreach ($unit in $doc.SelectNodes('//t:UnitTest', $ns)) {
    $method = $unit.SelectSingleNode('t:TestMethod', $ns)
    $names[$unit.GetAttribute('id')] = "$($method.GetAttribute('className')).$($method.GetAttribute('name'))"
}

$outcomes = @{}
foreach ($result in $doc.SelectNodes('//t:UnitTestResult', $ns)) {
    $full = $names[$result.GetAttribute('testId')]
    # 매개변수가 있는 케이스는 이름에 (..) 가 붙는다. 필수 케이스는 접두로 비교한다.
    $outcomes[$result.GetAttribute('testId') + '/' + $result.GetAttribute('executionId')] = @{ Full = $full; Outcome = $result.GetAttribute('outcome') }
}

$missing = @()
if (-not $NoRequired) {
    $requiredFile = Join-Path $PSScriptRoot 'required-tests.txt'
    foreach ($line in (Get-Content -Path $requiredFile -Encoding utf8)) {
        $required = $line.Trim().TrimStart([char]0xFEFF)
        if (-not $required -or $required.StartsWith('#')) { continue }
        $hits = @($outcomes.Values | Where-Object { $_.Full -eq $required -or $_.Full -like "$required(*" })
        if ($hits.Count -eq 0 -or @($hits | Where-Object { $_.Outcome -ne 'Passed' }).Count -gt 0) {
            $missing += $required
        }
    }
}

$status = if ($total -eq 0) { 'NO_TESTS' }
    elseif ($failed -gt 0 -or $missing.Count -gt 0) { 'FAIL' }
    elseif ($notRun -gt 0) { 'INCOMPLETE' }
    else { 'PASS' }
$exit = switch ($status) { 'PASS' { 0 } 'FAIL' { 1 } 'NO_TESTS' { 3 } default { 2 } }

Write-Output "[verify-logic] $status  total=$total passed=$passed failed=$failed notRun=$notRun requiredMissingOrFailed=$($missing.Count)"
foreach ($item in $missing) { Write-Output "  필수 케이스 누락/실패: $item" }
if ($failed -gt 0) {
    foreach ($result in $doc.SelectNodes('//t:UnitTestResult[@outcome="Failed"]', $ns)) {
        Write-Output "  FAIL $($result.GetAttribute('testName'))"
    }
}
Write-Output "[verify-logic] 증거: $evidence  (Unity 테스트 러너 결과가 아님)"
exit $exit
