param([string]$PathX,[string]$PathY)
Add-Type -AssemblyName System.Drawing
$a=[Drawing.Bitmap]::FromFile($PathX);$b=[Drawing.Bitmap]::FromFile($PathY);$n=0;$big=0
for($y=0;$y -lt $a.Height;$y+=2){for($x=0;$x -lt $a.Width;$x+=2){$p=$a.GetPixel($x,$y);$q=$b.GetPixel($x,$y);$d=[math]::Abs($p.R-$q.R)+[math]::Abs($p.G-$q.G)+[math]::Abs($p.B-$q.B);if($d -gt 0){$n++};if($d -gt 60){$big++}}}
$t=($a.Height/2)*($a.Width/2);"{0} vs {1}: differing(sampled) {2:P2}, strong(>60) {3:P2}" -f (Split-Path $PathX -Leaf),(Split-Path $PathY -Leaf),($n/$t),($big/$t);$a.Dispose();$b.Dispose()
