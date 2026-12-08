<#
.SYNOPSIS
  Meshy 유료 작업의 중복 제출을 막는 로컬 원장(production\meshy\ledger.jsonl). Meshy API/MCP를 호출하지 않는다.

.DESCRIPTION
  Plan     같은 (Tool, Input 해시)가 이미 있으면 기존 항목을 돌려주고(재제출 금지), 없으면 request_id 를 만들어 planned 로 기록
  Submit   request_id 에 task_id 를 연결 (status=submitted)
  Complete request_id 에 결과 파일 경로를 연결 (status=succeeded). 결과 파일이 실제로 있어야 한다.
  Fail     status=failed 와 사유 기록 (같은 request_id 로 재시도 가능)
  List     원장 출력

  InputText 는 프롬프트 문자열이거나 파일 경로다. 파일이면 내용 해시를 쓴다.
#>
[CmdletBinding()]
param(
  [Parameter(Mandatory)][ValidateSet('Plan', 'Submit', 'Complete', 'Fail', 'List')][string]$Action,
  [string]$Name, [string]$Tool, [string]$InputText, [string]$RequestId, [string]$TaskId,
  [string]$Result, [string]$Reason
)
$ErrorActionPreference = 'Stop'
$Root = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
$Dir = Join-Path $Root 'production\meshy'
$Ledger = Join-Path $Dir 'ledger.jsonl'
New-Item -ItemType Directory -Force $Dir | Out-Null
if (-not (Test-Path $Ledger)) { New-Item -ItemType File $Ledger | Out-Null }

function Read-Ledger {
  $rows = @()
  foreach ($l in (Get-Content $Ledger -Encoding UTF8)) { if ($l.Trim()) { $rows += ($l | ConvertFrom-Json) } }
  return , $rows
}
function Write-Ledger($rows) {
  $lines = $rows | ForEach-Object { $_ | ConvertTo-Json -Compress -Depth 5 }
  [IO.File]::WriteAllLines($Ledger, [string[]]$lines, [Text.UTF8Encoding]::new($false))
}
function Get-InputHash([string]$s) {
  $bytes = if (Test-Path -LiteralPath $s -PathType Leaf) { [IO.File]::ReadAllBytes((Resolve-Path $s).Path) } else { [Text.Encoding]::UTF8.GetBytes($s) }
  $sha = [Security.Cryptography.SHA256]::Create()
  return ([BitConverter]::ToString($sha.ComputeHash($bytes)) -replace '-', '').Substring(0, 24).ToLower()
}
function Find-Row($rows, [string]$id) {
  $r = $rows | Where-Object { $_.request_id -eq $id } | Select-Object -First 1
  if (-not $r) { throw "request_id 를 원장에서 찾지 못함: $id" }
  return $r
}

$rows = Read-Ledger
switch ($Action) {
  'Plan' {
    if (-not $Tool -or -not $InputText -or -not $Name) { throw 'Plan 에는 -Name -Tool -InputText 이 필요하다.' }
    $h = Get-InputHash $InputText
    $dup = $rows | Where-Object { $_.tool -eq $Tool -and $_.input_hash -eq $h -and $_.status -ne 'failed' } | Select-Object -First 1
    if ($dup) {
      Write-Host "[meshy-ledger] DUPLICATE: 이미 있는 작업이다. 새로 제출하지 말고 이 request_id/task_id 로 get_task(무료)를 호출하라."
      $dup | ConvertTo-Json -Depth 5
      exit 10
    }
    $new = [ordered]@{
      request_id = [guid]::NewGuid().ToString(); name = $Name; tool = $Tool; input_hash = $h
      input_ref = $(if (Test-Path -LiteralPath $InputText -PathType Leaf) { (Resolve-Path $InputText).Path } else { $InputText.Substring(0, [Math]::Min(200, $InputText.Length)) })
      status = 'planned'; task_id = $null; result_file = $null; created = (Get-Date).ToString('s'); updated = (Get-Date).ToString('s')
    }
    $rows += [pscustomobject]$new; Write-Ledger $rows
    Write-Host "[meshy-ledger] planned. 이 request_id 를 도구 호출에 그대로 사용하라:"; Write-Host $new.request_id
  }
  'Submit' {
    $r = Find-Row $rows $RequestId; if (-not $TaskId) { throw 'Submit 에는 -TaskId 가 필요하다.' }
    $r.task_id = $TaskId; $r.status = 'submitted'; $r.updated = (Get-Date).ToString('s'); Write-Ledger $rows; Write-Host '[meshy-ledger] submitted'
  }
  'Complete' {
    $r = Find-Row $rows $RequestId
    if (-not $Result -or -not (Test-Path -LiteralPath $Result -PathType Leaf)) { throw "결과 파일이 실제로 있어야 Complete 가능: $Result" }
    $r.result_file = (Resolve-Path $Result).Path; $r.status = 'succeeded'; $r.updated = (Get-Date).ToString('s'); Write-Ledger $rows; Write-Host '[meshy-ledger] succeeded'
  }
  'Fail' {
    $r = Find-Row $rows $RequestId
    $r.status = 'failed'; $r | Add-Member -NotePropertyName reason -NotePropertyValue $Reason -Force; $r.updated = (Get-Date).ToString('s'); Write-Ledger $rows; Write-Host '[meshy-ledger] failed (같은 request_id 로 재시도 가능)'
  }
  'List' { $rows | Format-Table request_id, name, tool, status, task_id, result_file -AutoSize }
}
