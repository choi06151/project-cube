# R1-4: T1-f 독립 복원 가능성 격리 실험. 본 프로젝트에는 쓰지 않는다(읽기만). git 명령은 읽기 전용(git show)만 쓴다.
# 사용: t1f-restore-experiment.ps1 -Repo <프로젝트 루트> -Work <격리 작업 폴더> -Evidence <결과 폴더>
param([Parameter(Mandatory)][string]$Repo, [Parameter(Mandatory)][string]$Work, [Parameter(Mandatory)][string]$Evidence)
$ErrorActionPreference = 'Stop'
$Pre = Join-Path $Repo 'production\evidence\20261217-1715-T1-r1\pre'
New-Item -ItemType Directory -Force $Work, $Evidence | Out-Null
function Sha([string]$p) { if (Test-Path $p) { (Get-FileHash $p -Algorithm SHA256).Hash.ToLower() } else { 'ABSENT' } }
function New-Copy([string]$name) {
  $d = Join-Path $Work $name; if (Test-Path $d) { throw "이미 있음(덮어쓰지 않음): $d" }
  New-Item -ItemType Directory -Force "$d\Assets", "$d\tools" | Out-Null
  & robocopy (Join-Path $Repo 'Assets\Game') "$d\Assets\Game" /E /XD bin obj /NFL /NDL /NJH /NJS /NP | Out-Null
  & robocopy (Join-Path $Repo 'Assets\02.Scripts') "$d\Assets\02.Scripts" /E /NFL /NDL /NJH /NJS /NP | Out-Null
  & robocopy (Join-Path $Repo 'tools\logic-tests') "$d\tools\logic-tests" /E /XD bin obj /NFL /NDL /NJH /NJS /NP | Out-Null
  & robocopy (Join-Path $Repo 'tools\view-compile') "$d\tools\view-compile" /E /XD bin obj /NFL /NDL /NJH /NJS /NP | Out-Null
  foreach ($f in 'verify-logic.ps1', 'check-view-compile.ps1', 'required-tests.txt') { Copy-Item (Join-Path $Repo "tools\$f") "$d\tools\$f" }
  return $d
}
$rt = @('Assets\Game\Runtime\World\DetailSurface.cs', 'Assets\02.Scripts\WorldSelect\DetailWorld.cs')
$testRel = 'Assets\Game\Tests\EditMode\DetailSurfaceGridPositionTests.cs'
$log = New-Object Collections.Generic.List[string]; function L([string]$s) { $log.Add($s); Write-Output $s }
$shaOrigSurface = Sha (Join-Path $Pre 'DetailSurface.cs.orig'); $shaOrigWorld = Sha (Join-Path $Pre 'DetailWorld.cs.orig')
$headReq = & git -C $Repo show 'HEAD:tools/required-tests.txt'; $headReqFile = Join-Path $Work 'required-tests.HEAD.txt'; [IO.File]::WriteAllText($headReqFile, (($headReq -join "`n") + "`n"), (New-Object Text.UTF8Encoding $false))
L "pre-T1 기준 사본 SHA: DetailSurface.cs.orig=$shaOrigSurface DetailWorld.cs.orig=$shaOrigWorld"
L "HEAD:tools/required-tests.txt(원본 바이트가 아니라 git show 재저장본) SHA=$(Sha $headReqFile)"
# ---- 복사본 0: T1 후 상태(대조군) ----
$after = New-Copy 'state-after-T1'
L "== 대조군 state-after-T1: 런타임 SHA $(Sha (Join-Path $after $rt[0])) / $(Sha (Join-Path $after $rt[1])), 테스트 존재=$(Test-Path (Join-Path $after $testRel))"
# ---- 실험 A: 런타임 2파일만 복원 ----
$A = New-Copy 'expA-runtime-only'
Copy-Item (Join-Path $Pre 'DetailSurface.cs.orig') (Join-Path $A $rt[0]) -Force
Copy-Item (Join-Path $Pre 'DetailWorld.cs.orig') (Join-Path $A $rt[1]) -Force
L "== 실험 A 복원 후 SHA: $(Sha (Join-Path $A $rt[0])) / $(Sha (Join-Path $A $rt[1]))  (기대=orig 와 동일: $($shaOrigSurface -eq (Sha (Join-Path $A $rt[0]))) / $($shaOrigWorld -eq (Sha (Join-Path $A $rt[1]))))"
L "   GridPosition 참조: " + ((Get-ChildItem -Recurse $A\Assets -Filter *.cs | Select-String -Pattern 'GridPosition' | ForEach-Object { "$($_.Path.Substring($A.Length+1)):$($_.LineNumber)" }) -join ', ')
L "   required-tests 의 GridPosition 줄 수: $((Select-String -Path (Join-Path $A 'tools\required-tests.txt') -Pattern 'GridPosition').Count)"
# ---- 실험 B: 런타임 + 신규 테스트(+meta) + required-tests T1 추가분 복원 ----
$B = New-Copy 'expB-runtime-test-required'
Copy-Item (Join-Path $Pre 'DetailSurface.cs.orig') (Join-Path $B $rt[0]) -Force
Copy-Item (Join-Path $Pre 'DetailWorld.cs.orig') (Join-Path $B $rt[1]) -Force
Remove-Item (Join-Path $B $testRel) -Force   # 격리 복사본 안의 사본만 지운다(본 프로젝트가 아님)
if (Test-Path (Join-Path $B "$testRel.meta")) { Remove-Item (Join-Path $B "$testRel.meta") -Force }
Copy-Item $headReqFile (Join-Path $B 'tools\required-tests.txt') -Force
L "== 실험 B 복원 후 SHA: $(Sha (Join-Path $B $rt[0])) / $(Sha (Join-Path $B $rt[1])), 테스트 존재=$(Test-Path (Join-Path $B $testRel)), required GridPosition 줄=$((Select-String -Path (Join-Path $B 'tools\required-tests.txt') -Pattern 'GridPosition').Count)"
$log | Set-Content (Join-Path $Evidence 'setup.txt') -Encoding utf8
@{ after = $after; A = $A; B = $B } | ConvertTo-Json | Set-Content (Join-Path $Evidence 'paths.json') -Encoding utf8
