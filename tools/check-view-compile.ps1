<#
.SYNOPSIS
  Unity 없이 뷰 코드(Assets/02.Scripts/WorldSelect 등)가 컴파일되는지 확인한다(실행·동작 검증 아님).

.DESCRIPTION
  UnityEngine.Modules 2021.3 어셈블리와 Input System 최소 스텁으로 컴파일한다. 오류가 없으면 종료 0, 있으면 1(오류 목록 출력).
  Unity 6 에서만 달라지는 API, asmdef 참조 구성, 셰이더·프리팹·씬 연결은 검증하지 못한다.
  통과해도 Unity 에서 한 번 열어 콘솔 오류를 확인해야 한다(AGENTS.md §5 3항).
  검사 범위: CUBE.Runtime·Shared·WorldSelect·PlayerView·CombatView·Integrated. CUBE.Art(03.Art/Runtime)·CUBE.Workshop 은
  URP 패키지 API 를 써서 이 스텁으로 빌드하지 못하므로 Unity 재컴파일로만 확인된다.
#>
$ErrorActionPreference = 'Stop'
$project = Join-Path $PSScriptRoot 'view-compile\rest\ViewCompile.csproj'
$output = dotnet build $project --configuration Release --nologo 2>&1
$errors = @($output | Where-Object { $_ -match ' error ' } | ForEach-Object { ($_ -replace '\s*\[.*$', '') } | Sort-Object -Unique)
if ($LASTEXITCODE -ne 0 -or $errors.Count -gt 0) {
    Write-Output "[check-view-compile] FAIL  errors=$($errors.Count)"
    $errors | Select-Object -First 30 | ForEach-Object { Write-Output "  $_" }
    exit 1
}
Write-Output '[check-view-compile] PASS  errors=0 (어셈블리 경계는 검사, Art·Workshop·Unity 6 API·asmdef 파일 자체·에셋 연결은 미검증)'
exit 0
