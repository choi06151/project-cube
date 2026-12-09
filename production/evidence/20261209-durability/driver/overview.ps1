# 캐릭터 주변만 잘라 네 장을 한 장으로.
Add-Type -AssemblyName System.Drawing
$dir = Split-Path -Parent $PSScriptRoot
$names = 'pips-full','pips-low','break','after-break'
$sheet = New-Object System.Drawing.Bitmap 1440, 1080
$g = [System.Drawing.Graphics]::FromImage($sheet); $g.InterpolationMode = 'NearestNeighbor'
$font = New-Object System.Drawing.Font 'Consolas', 16
for ($i = 0; $i -lt 4; $i++) {
    $image = [System.Drawing.Image]::FromFile("$dir\$($names[$i]).png")
    $x = ($i % 2) * 720; $y = [math]::Floor($i / 2) * 540
    $src = New-Object System.Drawing.Rectangle (($image.Width / 2) - 360), (($image.Height / 2) - 270), 720, 540
    $g.DrawImage($image, (New-Object System.Drawing.Rectangle $x, $y, 720, 540), $src, 'Pixel')
    $g.FillRectangle([System.Drawing.Brushes]::Black, $x, $y, 200, 26)
    $g.DrawString($names[$i], $font, [System.Drawing.Brushes]::White, $x + 4, $y + 2); $image.Dispose()
}
$sheet.Save("$dir\sheet.png"); $g.Dispose(); $sheet.Dispose()
