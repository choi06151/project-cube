# 방향(행) x 자세(열) 캡처의 캐릭터 부분을 한 장으로 모은다.
Add-Type -AssemblyName System.Drawing
$dir = Split-Path -Parent $PSScriptRoot
$cw = 300; $ch = 300
$sheet = New-Object System.Drawing.Bitmap ($cw * 7), ($ch * 4)
$g = [System.Drawing.Graphics]::FromImage($sheet)
$g.InterpolationMode = 'NearestNeighbor'
for ($f = 0; $f -lt 4; $f++) { for ($p = 0; $p -lt 7; $p++) {
    $image = [System.Drawing.Image]::FromFile("$dir\frame-$f-$p.png")
    $cx = $image.Width / 2; $cy = $image.Height / 2
    $src = New-Object System.Drawing.Rectangle ($cx - 200), ($cy - 300), 400, 400
    $dst = New-Object System.Drawing.Rectangle ($p * $cw), ($f * $ch), $cw, $ch
    $g.DrawImage($image, $dst, $src, 'Pixel'); $g.DrawRectangle([System.Drawing.Pens]::DarkGreen, $dst)
    $image.Dispose()
} }
$sheet.Save("$dir\sheet-frames.png"); $g.Dispose(); $sheet.Dispose()
