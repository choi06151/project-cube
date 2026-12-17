# T1 r3: 전/후 PNG 쌍의 픽셀 비교와 나란히 보기 이미지 생성(검증 전용). 사용: pixcompare.ps1 -Before a.png -After b.png -OutSbs sbs.png -OutJson stats.json [-Label 이름]
# 나란히 보기: [전 | 후 | 차이(차이 있는 픽셀을 빨강, 없는 곳은 후 이미지를 어둡게)]. 통계: 다른 픽셀 수·비율, 채널 최대 차, 강한 차(합>60) 수, 차이 외곽 상자.
param([Parameter(Mandatory)][string]$Before, [Parameter(Mandatory)][string]$After, [Parameter(Mandatory)][string]$OutSbs, [Parameter(Mandatory)][string]$OutJson, [string]$Label = '')
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @'
using System; using System.Drawing; using System.Drawing.Imaging;
public static class R3Pix {
  public static string Run(string pa, string pb, string outSbs) {
    using (var a = new Bitmap(pa)) using (var b = new Bitmap(pb)) {
      if (a.Width != b.Width || a.Height != b.Height) return "SIZE_MISMATCH " + a.Width + "x" + a.Height + " vs " + b.Width + "x" + b.Height;
      int w = a.Width, h = a.Height;
      var ra = new Rectangle(0, 0, w, h);
      var da = a.LockBits(ra, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); var db = b.LockBits(ra, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
      int n = Math.Abs(da.Stride) * h; var A = new byte[n]; var B = new byte[n];
      System.Runtime.InteropServices.Marshal.Copy(da.Scan0, A, 0, n); System.Runtime.InteropServices.Marshal.Copy(db.Scan0, B, 0, n);
      a.UnlockBits(da); b.UnlockBits(db);
      long diff = 0, strong = 0; int maxd = 0, x0 = w, y0 = h, x1 = -1, y1 = -1;
      using (var o = new Bitmap(w * 3, h, PixelFormat.Format32bppArgb)) {
        var dd = o.LockBits(new Rectangle(0, 0, w * 3, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
        int os = Math.Abs(dd.Stride); var O = new byte[os * h];
        for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
          int i = y * da.Stride + x * 4; int d0 = Math.Abs(A[i] - B[i]), d1 = Math.Abs(A[i + 1] - B[i + 1]), d2 = Math.Abs(A[i + 2] - B[i + 2]);
          int m = Math.Max(d0, Math.Max(d1, d2)); int s = d0 + d1 + d2; if (m > maxd) maxd = m;
          bool dif = s > 0; if (dif) { diff++; if (s > 60) strong++; if (x < x0) x0 = x; if (x > x1) x1 = x; if (y < y0) y0 = y; if (y > y1) y1 = y; }
          for (int c = 0; c < 4; c++) { O[y * os + x * 4 + c] = A[i + c]; O[y * os + (w + x) * 4 + c] = B[i + c]; }
          int oi = y * os + (2 * w + x) * 4;
          if (dif) { O[oi] = 0; O[oi + 1] = 0; O[oi + 2] = 255; O[oi + 3] = 255; } else { O[oi] = (byte)(B[i] / 3); O[oi + 1] = (byte)(B[i + 1] / 3); O[oi + 2] = (byte)(B[i + 2] / 3); O[oi + 3] = 255; }
        }
        System.Runtime.InteropServices.Marshal.Copy(O, 0, dd.Scan0, os * h); o.UnlockBits(dd); o.Save(outSbs, ImageFormat.Png);
      }
      return w + "x" + h + "|" + diff + "|" + strong + "|" + maxd + "|" + x0 + "," + y0 + "," + x1 + "," + y1;
    }
  }
}
'@ -ReferencedAssemblies System.Drawing
$r = [R3Pix]::Run($Before, $After, $OutSbs)
if ($r -like 'SIZE_MISMATCH*') { throw $r }
$f = $r.Split('|'); $dims = $f[0].Split('x'); $tot = [long]$dims[0] * [long]$dims[1]
$o = [ordered]@{ label = $Label; before = $Before; after = $After; width = [int]$dims[0]; height = [int]$dims[1]; differingPixels = [long]$f[1]; differingRatio = [long]$f[1] / $tot; strongPixelsSumGt60 = [long]$f[2]; maxChannelDiff = [int]$f[3]; diffBox_x0y0x1y1 = $f[4]; beforeSha = (Get-FileHash $Before).Hash.ToLower().Substring(0, 16); afterSha = (Get-FileHash $After).Hash.ToLower().Substring(0, 16) }
($o | ConvertTo-Json) | Set-Content $OutJson -Encoding UTF8; $o | ConvertTo-Json -Compress
