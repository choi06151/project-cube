<#
 T1 전 기준선 전체 실행(검증 전용): 기준점 A·B·C 각각 자연 세션 2회(N1·N2, 화면 수집기 3회씩)와 1회용 충돌 세션 2회(K1·K2, 강제 수집 4회씩).
 세션마다 재생 모드를 새로 시작한다. 실패한 세션은 기록하고 계속한다(실패를 통과로 바꾸지 않는다).
 사용: powershell -NoProfile -ExecutionPolicy Bypass -File tools\collectors\run-all.ps1 -OutDir <증거폴더>
#>
param([Parameter(Mandatory)][string]$OutDir, [string[]]$Points = @('A', 'B', 'C'))
$ErrorActionPreference = 'Continue'
$Here = $PSScriptRoot
$plan = @(@('N1', 'Natural'), @('K1', 'Collision'), @('K2', 'Collision'), @('N2', 'Natural'))
$results = @()
foreach ($pt in $Points) {
    foreach ($s in $plan) {
        $args2 = @('-NoProfile', '-ExecutionPolicy', 'Bypass', '-File', (Join-Path $Here 'run-baseline.ps1'), '-Point', $pt, '-Kind', $s[1], '-Session', $s[0], '-OutDir', $OutDir)
        if ($s[0] -eq 'K1') { $args2 += @('-DumpDir', (Join-Path $OutDir "raw\mesh-dumps-$pt")) }
        $t0 = Get-Date
        & powershell @args2 *> (Join-Path $OutDir "console-$pt-$($s[0]).txt")
        $code = $LASTEXITCODE
        $results += [pscustomobject]@{ point = $pt; session = $s[0]; kind = $s[1]; exit = $code; seconds = [int]((Get-Date) - $t0).TotalSeconds }
        Write-Host ("{0}-{1} {2} exit={3}" -f $pt, $s[0], $s[1], $code)
    }
}
$results | ConvertTo-Json | Set-Content (Join-Path $OutDir 'run-all-results.json') -Encoding UTF8
