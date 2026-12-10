# 군계별 컨택트 시트: 아이콘 6배 확대 + 번호·이름 캡션. manifest.tsv 와 군계 폴더의 PNG 를 읽는다.
param([Parameter(Mandatory)][string]$Root, [Parameter(Mandatory)][string]$Biome, [string]$Out, [int]$Scale = 5, [int]$Cols = 5)
Add-Type -AssemblyName System.Drawing
$rows = Get-Content (Join-Path $Root 'manifest-all.tsv') -Encoding UTF8 | ForEach-Object { $p = $_ -split "`t"; [pscustomobject]@{ Biome = $p[0]; Num = $p[1]; Slug = $p[2]; Kor = $p[3] } } | Where-Object { $_.Biome -eq $Biome } | Sort-Object Num
$cell = 32 * $Scale; $capH = 22; $pad = 6
$n = $rows.Count; $r = [math]::Ceiling($n / $Cols)
$bmp = New-Object System.Drawing.Bitmap ($Cols * ($cell + $pad) + $pad), ($r * ($cell + $capH + $pad) + $pad)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.Clear([System.Drawing.Color]::FromArgb(172, 222, 142))
$g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
$font = New-Object System.Drawing.Font 'Malgun Gothic', 10
$brush = [System.Drawing.Brushes]::Black
for ($i = 0; $i -lt $n; $i++) {
  $row = $rows[$i]; $cx = $pad + ($i % $Cols) * ($cell + $pad); $cy = $pad + [math]::Floor($i / $Cols) * ($cell + $capH + $pad)
  $img = [System.Drawing.Image]::FromFile((Join-Path $Root "$Biome\$($row.Num)-$($row.Slug).png"))
  $g.DrawImage($img, $cx, $cy, $cell, $cell); $img.Dispose()
  $g.DrawString("$($row.Num) $($row.Kor)", $font, $brush, $cx, $cy + $cell + 2)
}
if (-not $Out) { $Out = Join-Path $Root "contact-$Biome.png" }
$bmp.Save($Out); $g.Dispose(); $bmp.Dispose()
