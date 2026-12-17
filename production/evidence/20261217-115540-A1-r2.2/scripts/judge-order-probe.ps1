# A1 r2.2: 기존 tools\lib\Judge-TestResult.ps1 의 판정 순서를 실제로 실행해 확인한다(읽기 전용: 도구·픽스처를 수정하지 않는다).
$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..\..\..\..')
. (Join-Path $root 'tools\lib\Judge-TestResult.ps1')
$fx = Join-Path $root 'tools\fixtures\results'
$cases = @(
  @{ id = 'zero+required';            xml = 'zero.xml';    exit = 0; to = $false; req = @('Fx.T.Missing') },
  @{ id = 'zero+required+unityExit1'; xml = 'zero.xml';    exit = 1; to = $false; req = @('Fx.T.Missing') },
  @{ id = 'zero+no-required';         xml = 'zero.xml';    exit = 0; to = $false; req = @() },
  @{ id = 'pass+required-missing';    xml = 'pass.xml';    exit = 0; to = $false; req = @('Fx.T.Missing') },
  @{ id = 'partial+required-skipped'; xml = 'partial.xml'; exit = 0; to = $false; req = @('Fx.T.C') },
  @{ id = 'fail+required-missing';    xml = 'fail.xml';    exit = 2; to = $false; req = @('Fx.T.Missing') },
  @{ id = 'pass+unityExit1+required-missing'; xml = 'pass.xml'; exit = 1; to = $false; req = @('Fx.T.Missing') },
  @{ id = 'timeout+zero';             xml = 'zero.xml';    exit = 0; to = $true;  req = @('Fx.T.Missing') },
  @{ id = 'no-xml+required';          xml = '';            exit = 3; to = $false; req = @('Fx.T.Missing') },
  @{ id = 'broken-xml+required';      xml = 'broken.xml';  exit = 0; to = $false; req = @('Fx.T.Missing') }
)
foreach ($c in $cases) {
  $p = if ($c.xml) { Join-Path $fx $c.xml } else { '' }
  $v = Get-TestVerdict -XmlPath $p -UnityExit $c.exit -TimedOut:$c.to -Required $c.req
  $ex = Get-VerifyExitCode -Results @([pscustomobject]@{ Check = 'unity-tests'; Status = $v.Status }) -Batch
  '{0,-36} status={1,-10} exit={2} | {3}' -f $c.id, $v.Status, $ex, $v.Detail
}
# 집계 우선순위(1 > 3 > 2 > 0)
foreach ($pair in @(@('NO_TESTS','FAIL'), @('NO_TESTS','INCOMPLETE'), @('INCOMPLETE','PASS'), @('FAIL','INCOMPLETE'))) {
  $res = @(); $i = 0; foreach ($s in $pair) { $res += [pscustomobject]@{ Check = "c$i"; Status = $s }; $i++ }
  '집계 {0} -> exit {1}' -f ($pair -join '+'), (Get-VerifyExitCode -Results $res -Batch)
}
