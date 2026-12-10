# 후보 시트를 8배로 키워 두 배경(풀밭색·어두운색) 위에 놓고 실제 크기(2배) 줄도 붙인다.
# 사용: preview.ps1 -Sheet <sheet.png> -Out <preview.png>
param([Parameter(Mandatory)][string]$Sheet, [Parameter(Mandatory)][string]$Out, [int]$Scale = 8)
Add-Type -AssemblyName System.Drawing
$src = [System.Drawing.Image]::FromFile((Resolve-Path $Sheet))
$w = $src.Width * $Scale; $h = $src.Height * $Scale
$small = 2
$bmp = New-Object System.Drawing.Bitmap $w, ($h * 2 + $src.Height * $small + 16)
$g = [System.Drawing.Graphics]::FromImage($bmp)
$g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
$g.Clear([System.Drawing.Color]::FromArgb(172, 222, 142))
$g.DrawImage($src, 0, 0, $w, $h)
$dark = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(34, 36, 48))
$g.FillRectangle($dark, 0, $h, $w, $h)
$g.DrawImage($src, 0, $h, $w, $h)
$g.FillRectangle((New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(172, 222, 142))), 0, $h * 2, $w, $src.Height * $small + 16)
$g.DrawImage($src, 8, $h * 2 + 8, $src.Width * $small, $src.Height * $small)
$bmp.Save($Out)
$g.Dispose(); $bmp.Dispose(); $src.Dispose()
