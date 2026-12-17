var t = typeof(CUBE.World.DetailSurface);
var m = t.GetMethod("GridPosition");
return "GridPosition=" + (m != null) + " asm=" + t.Assembly.GetName().Name + " collisionBranch=" + System.Reflection.MethodBase.GetCurrentMethod();
