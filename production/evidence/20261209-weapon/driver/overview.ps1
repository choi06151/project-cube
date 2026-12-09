Add-Type -AssemblyName System.Drawing
$dir = Split-Path -Parent $PSScriptRoot
$names = 'pickup-0-ground','pickup-1-prompt','pickup-2-equipped','reach-bare-swing','reach-branch-swing','frame-0-3'
$sheet = New-Object System.Drawing.Bitmap 1920, 1620
$g = [System.Drawing.Graphics]::FromImage($sheet); $g.InterpolationMode = 'NearestNeighbor'
$font = New-Object System.Drawing.Font 'Consolas', 14
for ($i = 0; $i -lt $names.Count; $i++) {
    $image = [System.Drawing.Image]::FromFile("$dir\$($names[$i]).png")
    $x = ($i % 2) * 960; $y = [math]::Floor($i / 2) * 540
    $g.DrawImage($image, $x, $y, 960, 540); $g.FillRectangle([System.Drawing.Brushes]::Black, $x + 700, $y, 260, 24)
    $g.DrawString($names[$i], $font, [System.Drawing.Brushes]::White, $x + 704, $y + 2); $image.Dispose()
}
$sheet.Save("$dir\sheet-play.png"); $g.Dispose(); $sheet.Dispose()
