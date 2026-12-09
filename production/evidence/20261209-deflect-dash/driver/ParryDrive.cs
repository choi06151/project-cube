// 검증 전용(Assets 밖). 실제 Play 루프에 입력을 주입해 씨앗 쳐내기와 WASD 대시를 확인한다.
using System.Collections.Generic;
using System.IO;
using System.Text;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.PlayerView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public static class ParryDrive
{
    static CombatArena arena; static FlowerActor flower; static PlayerController player; static Camera cam;
    static string dir, scenario; static StringBuilder log = new StringBuilder();
    static float start, shotTime, knockedAt; static int lastHits, lastKnocked, frames; static bool clicked; static Vector3 dashFrom;

    public static string Run(string name, string outDir)
    {
        scenario = name; dir = outDir;
        arena = Object.FindFirstObjectByType<CombatArena>(); flower = Object.FindFirstObjectByType<FlowerActor>();
        player = Object.FindFirstObjectByType<PlayerController>(); cam = Camera.main;
        var s = InputSystem.settings;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        arena.ResetArena();
        if (!name.StartsWith("dash"))
        {
            var at = new Vector3(flower.Brain.Position.X, 0f, flower.Brain.Position.Z) + new Vector3(1f, 0f, -1f).normalized * 4.4f;
            cam.transform.position += at - player.transform.position;
            player.transform.position = at;
        }
        log.Clear(); clicked = false; shotTime = -1f; lastHits = 0; lastKnocked = 0; frames = 0; start = Time.time;
        File.Delete(dir + "/" + scenario + ".log");
        InputSystem.onBeforeUpdate += Tick;
        return "started " + name;
    }

    static void Log(string m) => log.AppendLine($"{Time.time - start,6:0.000}s  {m}");
    static void Shot(string n) { ScreenCapture.CaptureScreenshot($"{dir}/{scenario}-{n}.png"); Log("capture " + n); }
    static readonly HashSet<string> taken = new HashSet<string>();
    static void Once(string n) { if (taken.Add(scenario + n + start)) Shot(n); }

    static void Tick()
    {
        if (InputState.currentUpdateType != InputUpdateType.Dynamic) return;
        if (!Application.isPlaying) { InputSystem.onBeforeUpdate -= Tick; return; }
        float elapsed = Time.time - start; bool done = elapsed > 10f; frames++;
        var keys = new List<Key>();
        var mouse = new MouseState { position = cam.WorldToScreenPoint(flower.transform.position) };

        if (scenario.StartsWith("dash"))
        {
            // 커서는 항상 화면 오른쪽 아래에 둔다. 대시가 커서를 따르면 이동 방향이 오른쪽 아래가 된다.
            mouse.position = new Vector2(cam.pixelWidth * 0.9f, cam.pixelHeight * 0.1f);
            if (scenario == "dash-w") keys.Add(Key.W);
            if (scenario == "dash-a") keys.Add(Key.A);
            if (scenario == "dash-wd") { keys.Add(Key.W); keys.Add(Key.D); }
            if (scenario == "dash-none" && elapsed < 0.15f) keys.Add(Key.A);
            if (elapsed > 0.4f && !clicked) { mouse = mouse.WithButton(MouseButton.Right); clicked = true; dashFrom = player.transform.position; Log($"right click, keys=[{string.Join(",", keys)}]"); }
            if (clicked && elapsed > 0.5f) keys.Clear();
            if (clicked && elapsed > 1.2f)
            {
                Vector3 moved = player.transform.position - dashFrom;
                float x = Vector3.Dot(moved, new Vector3(1f, 0f, -1f).normalized), y = Vector3.Dot(moved, new Vector3(1f, 0f, 1f).normalized);
                Log($"moved screen=({x:0.00}, {y:0.00}) facing={player.Motion.Facing}");
                done = true;
            }
        }
        else
        {
            var seed = GameObject.Find("Seed");
            if (seed != null && shotTime < 0f) shotTime = Time.time;
            var body = seed ? seed.transform.GetChild(1).position : Vector3.zero;
            float distance = seed ? Vector2.Distance(new Vector2(body.x, body.z), new Vector2(player.transform.position.x, player.transform.position.z)) : -1f;
            // parry: 날아오는 씨앗을 보고 공격. away: 반대쪽을 보고 공격.
            if (scenario == "away") mouse.position = cam.WorldToScreenPoint(player.transform.position * 2f - flower.transform.position);
            if (seed && !clicked && distance < 2.8f) { mouse = mouse.WithButton(MouseButton.Left); clicked = true; Log($"left click with seed {distance:0.00}m away"); }
            if (arena.ShotsDeflected != lastKnocked) { lastKnocked = arena.ShotsDeflected; knockedAt = Time.time; Log($"KNOCKED (seed {distance:0.00}m, player {player.Motion.Action} frame {player.Motion.Frame} facing {player.Motion.Facing})"); frames = 0; }
            if (lastKnocked > 0 && frames == 2) Once("knocked");
            if (lastKnocked > 0 && knockedAt > 0f && Time.time - knockedAt > 0.17f) Once("knocked-flying");
            if (arena.HitsTaken != lastHits) { lastHits = arena.HitsTaken; Log("PLAYER HIT"); }
            if (shotTime > 0f && Time.time - shotTime > 1.2f) { Log($"result: knocked={arena.ShotsDeflected} hitsTaken={arena.HitsTaken} seedsInFlight={arena.ShotsInFlight} seedObjectLeft={seed != null}"); done = true; }
        }

        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys.ToArray()));
        InputSystem.QueueStateEvent(Mouse.current, mouse);

        if (done)
        {
            Log($"END timeout={elapsed > 10f}");
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            InputSystem.onBeforeUpdate -= Tick;
            File.WriteAllText(dir + "/" + scenario + ".log", log.ToString());
        }
    }
}
