using System;
using UnityEngine;
return new { hook = AppDomain.CurrentDomain.GetData("t1r2.h5hook") != null, rec = AppDomain.CurrentDomain.GetData("t1r2.h5rec") != null, rows = AppDomain.CurrentDomain.GetData("t1r2.h5rows") != null, playing = Application.isPlaying };
