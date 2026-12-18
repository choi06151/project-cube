// T2 2회차 ⑥: 면 모서리 이동 시나리오의 시작점을 시드만으로 결정한다(변경 전후 같은 점). 읽기 전용(게임 상태를 바꾸지 않는다).
// 인자: 없음. 반환: 시나리오 8개(u/v 최대·최소 모서리를 각각 두 화면 방향으로 넘는 경로)와 면 폭, 각 시작점의 높이·덮임·해안 여부.
using System;
using System.Collections.Generic;
using System.Reflection;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

var fl = BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance;
var view = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = view.ActiveExplorer;
var surface = (DetailSurface)e.GetType().GetField("_surface", fl).GetValue(e);
int W = surface.Width;
// 화면 방향 → (du,dv): 위=(+u,+v), 오른쪽=(+u,-v), 아래=(-u,-v), 왼쪽=(-u,+v) (SlotExplorer.Walk)
var dirs = new Dictionary<string, (Vector2 screen, int du, int dv)>
{
    ["up"] = (new Vector2(0, 1), 1, 1), ["right"] = (new Vector2(1, 0), 1, -1), ["down"] = (new Vector2(0, -1), -1, -1), ["left"] = (new Vector2(-1, 0), -1, 1),
};
// (이름, 화면 방향, 기준점 u, 기준점 v, 모서리까지 이동 방향을 따라 옆으로 밀어 볼 축: 'u' 또는 'v')
var specs = new[]
{
    ("uMax-right", "right", W - 10, W / 2, 'v'), ("uMax-up", "up", W - 10, W / 2, 'v'),
    ("uMin-down", "down", 10, W / 2, 'v'), ("uMin-left", "left", 10, W / 2, 'v'),
    ("vMax-up", "up", W / 2, W - 10, 'u'), ("vMax-left", "left", W / 2, W - 10, 'u'),
    ("vMin-right", "right", W / 2, 10, 'u'), ("vMin-down", "down", W / 2, 10, 'u'),
};
bool Walkable(int u, int v, int feetNow, out int h)
{
    h = surface.HeightAt(u, v);
    return u >= 0 && v >= 0 && u < W && v < W && !surface.IsCovered(u, h, v) && !surface.IsShoreAt(u, v);
}
var rows = new List<object>();
foreach (var (name, dn, bu, bv, axis) in specs)
{
    var d = dirs[dn]; object chosen = null;
    for (int k = 0; k < 400 && chosen == null; k++)
    {
        int off = ((k % 2 == 0) ? 1 : -1) * ((k + 1) / 2) * 8;           // 0, -8, +8, -16, +16, ...
        int su = bu + (axis == 'u' ? off : 0), sv = bv + (axis == 'v' ? off : 0);
        if (su < 4 || sv < 4 || su > W - 4 || sv > W - 4) continue;
        bool ok = true; int prev = surface.HeightAt(su, sv); int maxStep = 0;
        // 모서리까지 경로를 1칸씩 확인: 덮임·해안 없음, 인접 높이차 2 이하
        for (int t = 0; t <= 14 && ok; t++)
        {
            int pu = su + d.du * t, pv = sv + d.dv * t;
            if (pu < 0 || pv < 0 || pu >= W || pv >= W) break;        // 모서리에 닿았다(이 너머는 이웃 면)
            if (!Walkable(pu, pv, 0, out int h)) { ok = false; break; }
            maxStep = Math.Max(maxStep, Math.Abs(h - prev)); prev = h;
            if (maxStep > 2) ok = false;
        }
        if (ok) { int feet = surface.HeightAt(su, sv); chosen = new { name, screenDir = dn, u = su + 0.5f, v = sv + 0.5f, feet, offset = off, maxStep }; }
    }
    rows.Add(chosen ?? new { name, screenDir = dn, u = -1f, v = -1f, feet = -1, offset = 0, maxStep = -1 });
}
return new { width = W, seed = view.Run.Seed, slot = e.StandingSlotId, face = $"{e.FaceNormal.X},{e.FaceNormal.Y},{e.FaceNormal.Z}", scenarios = rows };
