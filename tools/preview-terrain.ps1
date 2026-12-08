<#
.SYNOPSIS
  Unity 없이 큐브 지형을 아이소메트릭 PNG 로 그린다(개발용 확인 도구, 게임과 무관).

.EXAMPLE
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\preview-terrain.ps1 -Seed 12345
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\preview-terrain.ps1 -Seed 777 -Cut
  powershell -NoProfile -ExecutionPolicy Bypass -File tools\preview-terrain.ps1 -Seed 12345 -Rotate 'Y,2,1;X,0,-1'

.DESCRIPTION
  카메라는 게임 큐브 화면과 같은 방향이다(윗면, -X 면, -Z 면). -Cut 은 앞쪽 사분면을 도려내 동굴 단면을 보여 준다.
  -Rotate 는 "축,층,회전수" 를 ';' 로 이어 층을 돌린 배치를 그린다(예: Y,2,1).
  출력은 기본으로 production\evidence\<오늘>-terrain-preview\ 아래에 저장된다. 그림은 게임 화면이 아니라
  TerrainField 데이터의 모양이다(렌더러·조명·색은 다르다).
#>
param(
    [int]$Seed = 12345,
    [int]$Slot = 16,
    [int]$Scale = 8,
    [switch]$Cut,
    [string]$Rotate = '',
    [string]$Out = ''
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
if (-not $Out) {
    $day = Get-Date -Format 'yyyyMMdd'
    $kind = if ($Cut) { 'cut' } else { 'iso' }
    $Out = Join-Path $root "production\evidence\$day-terrain-preview\$kind-$Seed.png"
}

$arguments = @('--seed', $Seed, '--slot', $Slot, '--scale', $Scale, '--out', $Out)
if ($Cut) { $arguments += '--cut' }
if ($Rotate) { $arguments += @('--rotate', $Rotate) }
dotnet run --project (Join-Path $PSScriptRoot 'terrain-preview\TerrainPreview.csproj') --configuration Release -- @arguments
exit $LASTEXITCODE
