# 시트를 3배로 키워 눈으로 확인한다.
Add-Type -AssemblyName System.Drawing
$root = Resolve-Path (Join-Path $PSScriptRoot '..\..\..\..')
$source = [System.Drawing.Image]::FromFile("$root\Assets\03.Art\Flower\flower_sheet.png")
$big = New-Object System.Drawing.Bitmap ($source.Width * 3), ($source.Height * 3)
$g = [System.Drawing.Graphics]::FromImage($big)
$g.Clear([System.Drawing.Color]::FromArgb(172, 222, 142))
$g.InterpolationMode = 'NearestNeighbor'
$g.PixelOffsetMode = 'Half'
$g.DrawImage($source, 0, 0, $big.Width, $big.Height)
$big.Save("$root\production\art-candidates\flower\sheet-x3.png")
$g.Dispose(); $big.Dispose(); $source.Dispose()
