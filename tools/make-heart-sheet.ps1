# 체력 하트 시트 생성기 (디렉터 요청 2026-12-15: 도트 규칙에 맞는 새 하트).
# 9x8 도트 하트 3칸(0 가득 / 1 빈 / 2 반) 가로 27x8 PNG 를 Assets/03.Art/Resources/UI/heart_sheet.png 에 쓴다.
# 팔레트 HUD-Heart v1 (PROVISIONAL, 확정 아님): 외곽선 + 하이라이트/기본/음영 + 빈 칸 2색. 이 색만 쓴다. 외곽선은 커서·HUD 의 짙은 남보라 계열.
# 사용: powershell -NoProfile -ExecutionPolicy Bypass -File tools\make-heart-sheet.ps1
Add-Type -AssemblyName System.Drawing

$palette = @{
    'o' = [System.Drawing.Color]::FromArgb(255, 0x2A, 0x18, 0x40)  # 외곽선
    'L' = [System.Drawing.Color]::FromArgb(255, 0xFF, 0x9A, 0x9A)  # 하이라이트
    'R' = [System.Drawing.Color]::FromArgb(255, 0xE2, 0x3D, 0x4F)  # 기본
    'D' = [System.Drawing.Color]::FromArgb(255, 0xA6, 0x26, 0x3C)  # 음영
    'E' = [System.Drawing.Color]::FromArgb(255, 0x3B, 0x2C, 0x5C)  # 빈 칸 기본
    'h' = [System.Drawing.Color]::FromArgb(255, 0x54, 0x41, 0x7F)  # 빈 칸 하이라이트
}

$full = @(
    '.ooo.ooo.',
    'oLRRoRRDo',
    'oLRRRRRDo',
    'oRRRRRRDo',
    '.oRRRRDo.',
    '..oRRDo..',
    '...oRo...',
    '....o....'
)
$empty = @(
    '.ooo.ooo.',
    'ohEEoEEEo',
    'ohEEEEEEo',
    'oEEEEEEEo',
    '.oEEEEEo.',
    '..oEEEo..',
    '...oEo...',
    '....o....'
)
# 반 칸: 가운데 열(x=4) 기준 왼쪽은 가득, 오른쪽은 빈 칸.
$half = @()
for ($y = 0; $y -lt 8; $y++) {
    $row = ''
    for ($x = 0; $x -lt 9; $x++) {
        $row += $(if ($x -le 4) { $full[$y][$x] } else { $empty[$y][$x] })
    }
    $half += $row
}

$cells = @($full, $empty, $half)
$bmp = New-Object System.Drawing.Bitmap (9 * $cells.Count), 8, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
for ($c = 0; $c -lt $cells.Count; $c++) {
    for ($y = 0; $y -lt 8; $y++) {
        for ($x = 0; $x -lt 9; $x++) {
            $ch = [string]$cells[$c][$y][$x]
            $color = if ($ch -eq '.') { [System.Drawing.Color]::FromArgb(0, 0, 0, 0) } else { $palette[$ch] }
            $bmp.SetPixel(($c * 9) + $x, $y, $color)
        }
    }
}

$root = Split-Path -Parent $PSScriptRoot
$out = Join-Path $root 'Assets\03.Art\Resources\UI\heart_sheet.png'
$bmp.Save($out, [System.Drawing.Imaging.ImageFormat]::Png)
$bmp.Dispose()
Write-Output "wrote $out"
