using System.Reflection; using CUBE.World; using CUBE.WorldSelect; using UnityEngine;
var w = UnityEngine.Object.FindFirstObjectByType<WorldSelectView>();
var e = w.ActiveExplorer; var fl = BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Public;
object G(string n){var f=e.GetType().GetField(n,fl); return f==null?("nofield "+n):f.GetValue(e);}
var motor=G("_motor"); 
return new { mode=w.Mode.ToString(), slot=e.StandingSlotId, faceUp=e.FaceUpVector.ToString("F3"), view=e.ViewRotation.eulerAngles.ToString("F2"), viewVersion=e.ViewVersion, u=G("_u"), v=G("_v"), feet=G("_feet"), shownFeet=G("_shownFeet"), grounded=motor.GetType().GetProperty("Grounded").GetValue(motor), motorPos=motor.GetType().GetProperty("Position")?.GetValue(motor)?.ToString(), localFocus=e.GetType().GetProperty("LocalFocus",fl)?.GetValue(e)?.ToString(), frame=Time.frameCount };
