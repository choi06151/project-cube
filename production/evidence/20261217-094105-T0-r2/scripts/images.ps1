<#
 T0 r2 이미지 도구 (PowerShell 5.1, System.Drawing). 원본 캡처는 건드리지 않고 captures\overlay\ 에 새 파일만 만든다.
 -Mode Diff    : 두 PNG 의 픽셀 차이(차이 이미지 ×4 증폭 + 통계 JSON). 사용: -A a.png -B b.png -OutPrefix 이름
 -Mode Overlay : 스냅샷 JSON 의 표본(뷰포트 좌표 → 픽셀)을 캡처 위에 표시하고 확대 크롭을 만든다. 사용: -Image x.png -Snapshot x-before.json -OutPrefix 이름
 뷰포트 → 픽셀: x = vx * W, y = (1 - vy) * H (캡처 1280x720, 카메라 가로세로 비 16:9 와 같음).
#>
param(
    [ValidateSet('Diff', 'Overlay')][string]$Mode,
    [string]$A, [string]$B, [string]$Image, [string]$Snapshot, [string]$OutPrefix,
    [string]$OutDir = (Join-Path (Split-Path $PSScriptRoot -Parent) 'captures\overlay')
)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
New-Item -ItemType Directory -Force $OutDir | Out-Null
function Read-Pixels([string]$path) {
    $bmp = New-Object System.Drawing.Bitmap $path
    $rect = New-Object System.Drawing.Rectangle 0, 0, $bmp.Width, $bmp.Height
    $data = $bmp.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::ReadOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $bytes = New-Object byte[] ($data.Stride * $bmp.Height)
    [System.Runtime.InteropServices.Marshal]::Copy($data.Scan0, $bytes, 0, $bytes.Length)
    $bmp.UnlockBits($data)
    return @{ W = $bmp.Width; H = $bmp.Height; Stride = $data.Stride; Bytes = $bytes; Bmp = $bmp }
}
if ($Mode -eq 'Diff') {
    $pa = Read-Pixels $A; $pb = Read-Pixels $B
    if ($pa.W -ne $pb.W -or $pa.H -ne $pb.H) { throw '크기가 다르다' }
    $W = $pa.W; $H = $pa.H
    $out = New-Object System.Drawing.Bitmap $W, $H
    $rect = New-Object System.Drawing.Rectangle 0, 0, $W, $H
    $od = $out.LockBits($rect, [System.Drawing.Imaging.ImageLockMode]::WriteOnly, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $ob = New-Object byte[] ($od.Stride * $H)
    $changed = 0; $sum = 0.0; $maxd = 0; $minX = $W; $minY = $H; $maxX = -1; $maxY = -1; $over8 = 0; $over32 = 0
    for ($y = 0; $y -lt $H; $y++) {
        $row = $y * $pa.Stride
        for ($x = 0; $x -lt $W; $x++) {
            $i = $row + $x * 4
            $d0 = [Math]::Abs([int]$pa.Bytes[$i] - [int]$pb.Bytes[$i]); $d1 = [Math]::Abs([int]$pa.Bytes[$i + 1] - [int]$pb.Bytes[$i + 1]); $d2 = [Math]::Abs([int]$pa.Bytes[$i + 2] - [int]$pb.Bytes[$i + 2])
            $m = [Math]::Max($d0, [Math]::Max($d1, $d2))
            if ($m -gt 0) { $changed++; if ($x -lt $minX) { $minX = $x }; if ($x -gt $maxX) { $maxX = $x }; if ($y -lt $minY) { $minY = $y }; if ($y -gt $maxY) { $maxY = $y } }
            if ($m -gt 8) { $over8++ }; if ($m -gt 32) { $over32++ }
            if ($m -gt $maxd) { $maxd = $m }
            $sum += ($d0 + $d1 + $d2) / 3.0
            $v = [Math]::Min(255, $m * 4)
            $ob[$i] = $v; $ob[$i + 1] = $v; $ob[$i + 2] = $v; $ob[$i + 3] = 255
        }
    }
    [System.Runtime.InteropServices.Marshal]::Copy($ob, 0, $od.Scan0, $ob.Length)
    $out.UnlockBits($od)
    $png = Join-Path $OutDir "$OutPrefix-diff.png"
    $out.Save($png, [System.Drawing.Imaging.ImageFormat]::Png)
    $stats = [ordered]@{ a = $A; b = $B; width = $W; height = $H; pixels = $W * $H; changedPixels = $changed; over8 = $over8; over32 = $over32; maxChannelDiff = $maxd; meanAbsDiff = [Math]::Round($sum / ($W * $H), 5); changedBox = @($minX, $minY, $maxX, $maxY); diffImage = $png }
    $stats | ConvertTo-Json -Depth 4 | Set-Content (Join-Path $OutDir "$OutPrefix-diff.json") -Encoding UTF8
    $stats | ConvertTo-Json -Compress
}
else {
    $snap = Get-Content $Snapshot -Raw -Encoding UTF8 | ConvertFrom-Json
    $src = New-Object System.Drawing.Bitmap $Image
    $W = $src.Width; $H = $src.Height
    $canvas = New-Object System.Drawing.Bitmap $W, $H
    $g = [System.Drawing.Graphics]::FromImage($canvas); $g.DrawImage($src, 0, 0, $W, $H)
    $font = New-Object System.Drawing.Font 'Consolas', 9
    $colors = @{ 'feet-logical' = 'Red'; 'cave-floor' = 'Yellow'; 'surface-grid' = 'Cyan'; 'far-terrain' = 'Magenta' }
    $rows = @()
    foreach ($s in $snap.samples) {
        if ($s.noFloor) { continue }
        $px = $s.viewport[0] * $W; $py = (1.0 - $s.viewport[1]) * $H
        $inside = $s.inFrustum
        $rows += [pscustomobject]@{ id = $s.id; kind = $s.kind; px = [Math]::Round($px, 1); py = [Math]::Round($py, 1); inFrustum = $inside }
        if (-not $inside) { continue }
        $pen = New-Object System.Drawing.Pen ([System.Drawing.Color]::FromName($colors[$s.kind])), 2
        $g.DrawLine($pen, [single]($px - 6), [single]$py, [single]($px + 6), [single]$py); $g.DrawLine($pen, [single]$px, [single]($py - 6), [single]$px, [single]($py + 6))
        if ($s.kind -ne 'surface-grid') { $g.DrawString($s.id, $font, [System.Drawing.Brushes]::White, [single]($px + 5), [single]($py + 3)) }
    }
    # 캐릭터 발(렌더러 경계 아래 중앙) 표시
    foreach ($r in $snap.hero.renderers) { if ($r.name -eq 'ShadowCaster') { $fx = $r.viewportFoot[0] * $W; $fy = (1.0 - $r.viewportFoot[1]) * $H; $g.DrawEllipse((New-Object System.Drawing.Pen ([System.Drawing.Color]::Lime), 2), [single]($fx - 5), [single]($fy - 5), 10, 10) } }
    $g.Dispose()
    $png = Join-Path $OutDir "$OutPrefix-overlay.png"; $canvas.Save($png, [System.Drawing.Imaging.ImageFormat]::Png)
    # 발 주변 확대 크롭(4배, 최근접)
    $feet = $snap.samples | Where-Object { $_.id -eq 'feet' } | Select-Object -First 1
    $cx = [int]($feet.viewport[0] * $W); $cy = [int]((1.0 - $feet.viewport[1]) * $H)
    $cw = 160; $ch = 120; $x0 = [Math]::Max(0, [Math]::Min($W - $cw, $cx - $cw / 2)); $y0 = [Math]::Max(0, [Math]::Min($H - $ch, $cy - $ch / 2))
    $zoom = New-Object System.Drawing.Bitmap ($cw * 4), ($ch * 4)
    $gz = [System.Drawing.Graphics]::FromImage($zoom); $gz.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $gz.PixelOffsetMode = [System.Drawing.Drawing2D.PixelOffsetMode]::Half
    $gz.DrawImage($src, (New-Object System.Drawing.Rectangle 0, 0, ($cw * 4), ($ch * 4)), (New-Object System.Drawing.Rectangle $x0, $y0, $cw, $ch), [System.Drawing.GraphicsUnit]::Pixel); $gz.Dispose()
    $zoom.Save((Join-Path $OutDir "$OutPrefix-feet-zoom4x.png"), [System.Drawing.Imaging.ImageFormat]::Png)
    # 표본 위치의 원본 픽셀 색(오버레이가 아닌 원본에서)
    $pix = Read-Pixels $Image
    $colorRows = foreach ($r in $rows) { if ($r.inFrustum -and $r.px -ge 0 -and $r.px -lt $W -and $r.py -ge 0 -and $r.py -lt $H) { $i = [int]$r.py * $pix.Stride + [int]$r.px * 4; [pscustomobject]@{ id = $r.id; px = $r.px; py = $r.py; r = $pix.Bytes[$i + 2]; g = $pix.Bytes[$i + 1]; b = $pix.Bytes[$i] } } }
    [ordered]@{ image = $Image; snapshot = $Snapshot; width = $W; height = $H; projected = $rows; sampleColors = @($colorRows); overlay = $png } | ConvertTo-Json -Depth 5 | Set-Content (Join-Path $OutDir "$OutPrefix-overlay.json") -Encoding UTF8
    "overlay: $png ; samples projected: $($rows.Count) ; in frustum: $(@($rows | Where-Object inFrustum).Count)"
}
