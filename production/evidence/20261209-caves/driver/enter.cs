var view = UnityEngine.Object.FindFirstObjectByType<CUBE.WorldSelect.WorldSelectView>();
var f = System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance;
view.GetType().GetMethod("EnterSlot", f).Invoke(view, new object[] { CUBE.World.CubePlacement.IdOf(new CUBE.World.Int3(1, 2, 1)), UnityEngine.Vector3.up });
return "ok";
