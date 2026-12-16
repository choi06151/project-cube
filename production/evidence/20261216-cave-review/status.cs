using System.Linq;
using CUBE.WorldSelect;
using UnityEngine;
var views=UnityEngine.Object.FindObjectsByType<WorldSelectView>(FindObjectsInactive.Include,FindObjectsSortMode.None);
return views.Select(w=>new{w.name,active=w.gameObject.activeInHierarchy,mode=w.Mode.ToString(),explorer=w.ActiveExplorer!=null,seed=w.Run==null?0:w.Run.Seed}).ToArray();
