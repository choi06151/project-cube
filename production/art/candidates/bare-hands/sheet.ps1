param([string]$Out,[int]$Scale=8)
Add-Type -AssemblyName System.Drawing
$root='C:\Users\choi0\Desktop\Projects\UnityPluginTest'
$files=@("$root\Assets\03.Art\Resources\Weapons\W002.png","$root\Assets\03.Art\Resources\Weapons\W006.png","$root\Assets\03.Art\Resources\Weapons\W010.png","$root\production\art\candidates\bare-hands\A-front.png","$root\production\art\candidates\bare-hands\B-side.png","$root\production\art\candidates\bare-hands\C-wrap.png")
$s=16*$Scale
$o=New-Object Drawing.Bitmap ($s*$files.Count),$s
$g=[Drawing.Graphics]::FromImage($o);$g.Clear([Drawing.Color]::FromArgb(86,120,60))
$g.InterpolationMode='NearestNeighbor';$g.PixelOffsetMode='Half'
for($n=0;$n -lt $files.Count;$n++){$i=[Drawing.Bitmap]::FromFile($files[$n]);$g.DrawImage($i,$n*$s,0,$s,$s)}
$o.Save($Out)
