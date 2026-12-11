// 화면 안 빌보드 수와 전체 수(성능·여백 확인용, 읽기 전용).
using UnityEngine; using System.Linq; using System.Collections.Generic;
if (!UnityEngine.Application.isPlaying) return "STOP: not playing";
var all = Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None).Where(s => s.name == "Bb").ToArray();
var cam = Camera.main; int on = 0; var d = new SortedDictionary<string,int>();
foreach (var s in all) { var p = cam.WorldToViewportPoint(s.transform.position); if (p.z > 0 && p.x >= 0 && p.x <= 1 && p.y >= 0 && p.y <= 1) { on++; var k = s.sprite.texture.width + "x" + s.sprite.texture.height; d[k] = d.TryGetValue(k, out int n) ? n + 1 : 1; } }
return $"total={all.Length} onScreen={on} " + string.Join(" ", d.Select(x => x.Key + ":" + x.Value));
