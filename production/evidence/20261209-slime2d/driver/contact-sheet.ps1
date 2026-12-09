# 캡처 가운데 부분을 모아 한 장으로 만든다. 인자: 출력 이름, 캡처 이름들(확장자 없이, 쉼표 구분)
param([string]$Out, [string]$Names)
Add-Type -AssemblyName System.Drawing
$dir = Split-Path -Parent $PSScriptRoot
$list = $Names -split ','
$w = 480; $h = 360
$sheet = New-Object System.Drawing.Bitmap ($w * 4), ($h * [math]::Ceiling($list.Count / 4))
$g = [System.Drawing.Graphics]::FromImage($sheet)
$g.InterpolationMode = 'NearestNeighbor'
$font = New-Object System.Drawing.Font 'Consolas', 13
for ($i = 0; $i -lt $list.Count; $i++) {
    $image = [System.Drawing.Image]::FromFile("$dir\$($list[$i]).png")
    $x = ($i % 4) * $w; $y = [math]::Floor($i / 4) * $h
    $g.DrawImage($image, (New-Object System.Drawing.Rectangle $x, $y, $w, $h), (New-Object System.Drawing.Rectangle 600, 160, 720, 540), 'Pixel')
    $g.FillRectangle([System.Drawing.Brushes]::Black, $x, $y, $w, 22)
    $g.DrawString($list[$i], $font, [System.Drawing.Brushes]::White, $x + 4, $y + 2)
    $image.Dispose()
}
$sheet.Save("$dir\$Out.png"); $g.Dispose(); $sheet.Dispose()
