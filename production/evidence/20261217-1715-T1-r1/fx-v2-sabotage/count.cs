var w = typeof(CUBE.WorldSelect.DetailWorld);
int sc = (int)w.GetField("ScreenToPositionCalls").GetValue(null);
int cc = (int)w.GetField("CollisionToPositionCalls").GetValue(null);
int gp = (int)typeof(CUBE.World.DetailSurface).GetField("GridPositionCalls").GetValue(null);
return "screenToPosition=" + sc + " collisionToPosition=" + cc + " gridPosition=" + gp;
