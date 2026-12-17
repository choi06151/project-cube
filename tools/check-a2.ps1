<#
.SYNOPSIS
  A2 최소 검증 하네스 진입점 (Windows PowerShell 5.1, Node.js 필요).

.DESCRIPTION
  tools\a2\run.js(판정 코어)를 호출하고 종료 코드·증거 폴더를 책임진다. 기존 verify.ps1 / Judge-TestResult.ps1 의 의미는 바꾸지 않는다.
  종료 코드: 0=통과, 1=실패, 2=비교 불가·미검증·미발동·원인 미확정, 3=표본 없음. 우선순위 1>3>2>0.
  "미실행(notrun)"은 코드를 내지 않으며 집계에서 빠진다. 아무것도 실행하지 못하면 2다(통과로 세지 않는다).
  Unity 를 실행하지 않는다. 게임 코드·Assets·ProjectSettings 를 읽기 전용으로만 다룬다.

.PARAMETER Suite
  selftest | arch | t0 | hash | all (쉼표로 여러 개). 기본 all.
.PARAMETER Stage
  정적 규칙의 단계 게이트(A2, T1, T2 …). 기본 A2.
.PARAMETER SelfTest
  fixtures: 합성 결함 픽스처(pass/fail/incomparable/unverified/nosample/notrun)가 각각 0/1/2/2/3/2 로 나오는지 확인.
.PARAMETER WithExisting
  verify.ps1 과 verify.ps1 -SelfTest judge 도 실행해 도구별 코드를 그대로 보고하고 합산 코드를 따로 낸다(서로 가리지 않음).

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-a2.ps1
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-a2.ps1 -SelfTest fixtures
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\check-a2.ps1 -Suite arch -Stage T2
#>
[CmdletBinding()]
param(
  [string]$Suite = 'all',
  [string]$Stage = 'A2',
  [ValidateSet('', 'fixtures')][string]$SelfTest = '',
  [switch]$WithExisting,
  [switch]$SkipDotnet,
  [string]$Label = ''
)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [System.Text.Encoding]::UTF8
$RepoRoot = Split-Path -Parent $PSScriptRoot
$A2 = Join-Path $PSScriptRoot 'a2'

function Get-CombinedCode([int[]]$codes) {
  if ($codes.Count -eq 0) { return 2 }
  if ($codes -contains 1) { return 1 }
  if ($codes -contains 3) { return 3 }
  if ($codes -contains 2) { return 2 }
  return 0
}

$node = Get-Command node -ErrorAction SilentlyContinue
if (-not $node) {
  Write-Host 'NOT_RUN: node 가 없다. 미검증(재검증: Node.js 20 이상 설치 후 다시 실행, docs/harness/setup-new-machine.md).' -ForegroundColor Yellow
  exit 2
}

$stamp = Get-Date -Format 'yyyyMMdd-HHmmss'
$lab = if ($Label) { $Label } else { 'run' }
$EvidDir = Join-Path $RepoRoot "production\evidence\$stamp-A2-$lab"
New-Item -ItemType Directory -Force -Path $EvidDir | Out-Null
$codes = @{}

# A2-12: tools 아래 모든 .ps1 이 UTF-8 BOM 인가(PS 5.1 이 한글을 깨뜨리지 않게)
$noBom = @()
Get-ChildItem -Path $PSScriptRoot -Recurse -Filter *.ps1 -File | Where-Object { ($_.FullName -notlike '*node_modules*') -and ($_.DirectoryName -notlike '*crosscheck*bin*') } | ForEach-Object {
  $b = [System.IO.File]::ReadAllBytes($_.FullName)
  if (-not ($b.Length -ge 3 -and $b[0] -eq 0xEF -and $b[1] -eq 0xBB -and $b[2] -eq 0xBF)) { $noBom += $_.FullName.Substring($RepoRoot.Length + 1) }
}
$codes['bom'] = if ($noBom.Count -gt 0) { 1 } else { 0 }
if ($noBom.Count -gt 0) { Write-Host ("FAIL bom: UTF-8 BOM 없는 .ps1 " + $noBom.Count + "개: " + ($noBom -join ', ')) -ForegroundColor Red } else { Write-Host 'PASS bom: 모든 tools\*.ps1 이 UTF-8 BOM' }

if ($SelfTest -eq 'fixtures') {
  $want = [ordered]@{ pass = 0; fail = 1; incomparable = 2; unverified = 2; nosample = 3; notrun = 2 }
  $bad = 0
  foreach ($k in $want.Keys) {
    & node (Join-Path $A2 'run.js') "fx-$k" | Out-Null
    $got = $LASTEXITCODE
    $ok = ($got -eq $want[$k])
    if (-not $ok) { $bad++ }
    Write-Host ("  fx-{0,-12} 기대={1} 실제={2} {3}" -f $k, $want[$k], $got, $(if ($ok) { 'OK' } else { 'MISMATCH' }))
  }
  $codes['selftest-fixtures'] = if ($bad -gt 0) { 1 } else { 0 }
} else {
  $runArgs = @((Join-Path $A2 'run.js'), $Suite, '--stage', $Stage, '--out', $EvidDir)
  if ($SkipDotnet) { $runArgs += '--skip-dotnet' }
  $lines = & node @runArgs
  $codes['a2'] = $LASTEXITCODE
  $lines | ForEach-Object { Write-Host $_ }
  $lines | Out-File -FilePath (Join-Path $EvidDir 'a2-output.txt') -Encoding utf8
}

if ($WithExisting) {
  $ps = (Get-Command powershell).Source
  foreach ($pair in @(@('verify-static', @()), @('verify-selftest-judge', @('-SelfTest', 'judge')))) {
    $out = & $ps -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'verify.ps1') @($pair[1]) 2>&1
    $codes[$pair[0]] = $LASTEXITCODE
    $out | Out-File -FilePath (Join-Path $EvidDir ($pair[0] + '.txt')) -Encoding utf8
  }
}

$combined = Get-CombinedCode ([int[]]($codes.Values))
$codes.GetEnumerator() | Sort-Object Name | ForEach-Object { Write-Host ("  {0,-24} exit={1}" -f $_.Name, $_.Value) }
Write-Host "A2 합산 종료 코드 $combined (0 통과, 1 실패, 2 비교 불가·미검증·미발동, 3 표본 없음). 증거: $EvidDir"
exit $combined
