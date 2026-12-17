param([string]$Out,[string]$Evidence)
$root = (Get-Location).Path
function Save-Hashes($label,$paths){
  $o = Join-Path $Out "hashes-$label.sha256"
  $lines = foreach($p in $paths){ if(Test-Path $p){ Get-ChildItem $p -Recurse -File -Force -ErrorAction SilentlyContinue | Where-Object { $_.FullName -notlike "*\$Evidence\*" } | Sort-Object FullName | ForEach-Object { "{0}  {1}" -f (Get-FileHash $_.FullName -Algorithm SHA256).Hash, $_.FullName.Substring($root.Length+1) } } }
  $lines | Set-Content -Encoding utf8 $o
  "{0}: {1} files" -f $label, @($lines).Count
}
Save-Hashes 'sprite-gen' @('.agents\skills\sprite-gen')
Save-Hashes 'game' @('Assets','ProjectSettings','Packages')
Save-Hashes 'tools' @('tools')
Save-Hashes 'docs-harness-arch' @('docs\harness','docs\architecture.md','docs\architecture-v2-a1.md','docs\architecture-v2-a1-target.md','docs\architecture-v2-a1-r2.md','docs\PRD-prototype.md')
Save-Hashes 'existing-evidence' @('production\evidence')
Save-Hashes 'plan' @('outputs\cube-architecture-v2')
