# T1 r1 캡처 구동기(검증 전용). 기준점 A·B·C 에서 run-baseline.ps1 과 같은 절차(재생 재시작 → 복원 → 이동 → 안정)로 게임 뷰를 찍는다.
# 사용: capture.ps1 -ProjectPath <프로젝트> -OutDir <폴더> -Tag before|after [-Points A,B,C]
param([Parameter(Mandatory)][string]$ProjectPath, [Parameter(Mandatory)][string]$OutDir, [Parameter(Mandatory)][string]$Tag, [string[]]$Points = @('A','B','C'))
$ErrorActionPreference = 'Stop'
$Here = 'C:\Users\choi0\Desktop\Projects\UnityPluginTest\tools\collectors'   # 수집기와 같은 바이트의 보조 스크립트
$Inv = [Globalization.CultureInfo]::InvariantCulture
$Pt = @{ A = @{u=732.634644; v=1762.51733; feet=2326}; B = @{u=731.5; v=1762.5; feet=2326}; C = @{u=704.5; v=1763.5; feet=2312} }
New-Item -ItemType Directory -Force $OutDir | Out-Null
function U([string[]]$a) { $t = & unity --no-banner --json command --project-path $ProjectPath @a | Out-String; if ($LASTEXITCODE -ne 0) { throw "unity 실패: $a`n$t" }; return ($t | ConvertFrom-Json) }
function Helper([string]$n, [hashtable]$s = @{}) { $src = [IO.File]::ReadAllText((Join-Path $Here $n)); foreach ($k in $s.Keys) { $src = $src.Replace("__${k}__", [string]$s[$k]) }
  $tmp = Join-Path $env:TEMP ("t1cap-" + [guid]::NewGuid().ToString('N') + '.cs'); [IO.File]::WriteAllText($tmp, $src, (New-Object Text.UTF8Encoding $false))
  $r = U @('script eval','--file',$tmp,'--timeout','240'); Remove-Item $tmp; if (-not $r.data.success) { throw "eval 실패 $n" }; return $r.data.result }
function Wait-Until([scriptblock]$c, [int]$sec, [string]$w) { $sw=[Diagnostics.Stopwatch]::StartNew(); while ($sw.Elapsed.TotalSeconds -lt $sec) { if (& $c) { return }; Start-Sleep -Milliseconds 700 }; throw "시간 초과: $w" }
foreach ($P in $Points) {
  U @('editor.playmode stop') | Out-Null; Start-Sleep 4
  U @('editor.playmode start') | Out-Null
  Wait-Until { try { (Helper 'helper-mode.cs').found } catch { $false } } 120 '재생'
  Start-Sleep 8; Helper 'helper-restore.cs' | Out-Null
  Wait-Until { $m = Helper 'helper-mode.cs'; $m.explorer -and $m.mode -eq 'InSlot' } 90 '슬롯'
  Wait-Until { (Helper 'helper-ready.cs').grounded } 60 '착지'; Start-Sleep 3
  $pos = $Pt[$P]
  Helper 'helper-set-position.cs' @{ MODE='setup'; U=$pos.u.ToString('R',$Inv); V=$pos.v.ToString('R',$Inv); FEET=$pos.feet } | Out-Null
  $ok=0; $prev=$null; $sw=[Diagnostics.Stopwatch]::StartNew()
  while ($sw.Elapsed.TotalSeconds -lt 180 -and $ok -lt 5) { $r = Helper 'helper-ready.cs'; $same = ($prev -ne $null -and $prev.cam -eq $r.cam -and $prev.follow -eq $r.follow); if ($r.stable -and $r.grounded -and $same) { $ok++ } else { $ok = 0 }; $prev = $r; Start-Sleep -Milliseconds 300 }
  if ($ok -lt 5) { throw "안정 대기 실패 $P" }
  Helper 'helper-time.cs' @{ MODE='freeze' } | Out-Null; Start-Sleep -Milliseconds 800
  foreach ($src in 'camera','screen') {
    $out = Join-Path $OutDir "$P-$Tag-$src.png"
    $r = U @('game_view','--source',$src,'--width','1280','--height','720','--output-path',$out)
    "$P $Tag $src -> $out : $($r.data.success)"
  }
  $m = Helper 'helper-ready.cs'; ($m | ConvertTo-Json -Compress) | Set-Content (Join-Path $OutDir "$P-$Tag-ready.json")
  Helper 'helper-time.cs' @{ MODE='thaw' } | Out-Null
}
U @('editor.playmode stop') | Out-Null
