// 검증 전용(Assets 밖). 실제 Play 루프에 키보드·마우스 이벤트를 주입해 슬라임 전투를 진행하고 기록·캡처한다.
using System.Collections.Generic;
using System.IO;
using System.Text;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.PlayerView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public static class Drive
{
    static CombatArena arena; static SlimeActor slime; static PlayerController player; static Camera cam;
    static string dir, scenario; static StringBuilder log = new StringBuilder();
    static EnemyPhase last; static float phaseStart, scenarioStart, clickReady, sideTime; static int step, lastHp, lastHits, cycle;
    static bool clickDown; static CombatVector lockedDir, origin; static HashSet<string> shots = new HashSet<string>();

    public static string Run(string name, string outDir)
    {
        scenario = name; dir = outDir;
        arena = Object.FindFirstObjectByType<CombatArena>(); slime = Object.FindFirstObjectByType<SlimeActor>();
        player = Object.FindFirstObjectByType<PlayerController>(); cam = Camera.main;
        var s = InputSystem.settings;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        arena.ResetArena();
        if (name.StartsWith("angle"))
        {
            float a = int.Parse(name.Substring(5)) * Mathf.Deg2Rad;
            player.transform.position = new Vector3(slime.Brain.Position.X, 0f, slime.Brain.Position.Z) + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 2.1f;
        }
        if (name == "front" || name == "away")
        {
            float sign = name == "front" ? -1f : 1f;
            var at = new Vector3(slime.Brain.Position.X, 0f, slime.Brain.Position.Z) + new Vector3(1f, 0f, 1f).normalized * (2.1f * sign);
            player.transform.position = at;
        }
        log.Clear(); shots.Clear(); step = 0; cycle = 0; clickDown = false; clickReady = 0;
        last = slime.Brain.Phase; scenarioStart = phaseStart = Time.time; lastHp = slime.Brain.Health.Current; lastHits = 0;
        File.Delete(dir + "/" + scenario + ".log");
        InputSystem.onBeforeUpdate += Tick;
        return "started " + name;
    }

    static void Log(string m) => log.AppendLine($"{Time.time - scenarioStart,6:0.000}s  {m}");

    static Vector2 Screen2(CombatVector v) => new Vector2((v.X - v.Z) * 0.7071f, (v.X + v.Z) * 0.7071f);

    static void Shot(string n) { if (shots.Add(n)) { ScreenCapture.CaptureScreenshot($"{dir}/{scenario}-{n}.png"); Log("capture " + n); } }

    static void Tick()
    {
        if (InputState.currentUpdateType != InputUpdateType.Dynamic) return;
        if (!Application.isPlaying) { InputSystem.onBeforeUpdate -= Tick; return; }
        var b = slime.Brain;
        var p = new CombatVector(player.transform.position.x, player.transform.position.z);
        var to = b.Position - p; float dist = to.Length;
        if (b.Phase != last)
        {
            Log($"{last} -> {b.Phase}  (prev lasted {Time.time - phaseStart:0.000}s) dist={dist:0.00} slime={b.Position} player={p} attackDir={b.AttackDirection} hp={b.Health.Current} hitsTaken={arena.HitsTaken}");
            if (b.Phase == EnemyPhase.Telegraph) { lockedDir = b.AttackDirection; origin = b.Position; sideTime = 0; cycle++; }
            if (b.Phase == EnemyPhase.Recover)
            {
                var moved = (b.Position - origin).Normalized;
                Log($"LEAP result: lockedDir={lockedDir} movedDir={moved} dot={CombatVector.Dot(lockedDir, moved):0.0000} angleToPlayerNow={Mathf.Acos(Mathf.Clamp(CombatVector.Dot(lockedDir, (p - origin).Normalized), -1, 1)) * Mathf.Rad2Deg:0}deg hitsTaken={arena.HitsTaken}");
            }
            last = b.Phase; phaseStart = Time.time;
        }
        if (b.Health.Current != lastHp) { Log($"slime hp {lastHp} -> {b.Health.Current} during {b.Phase} (phaseTime={b.PhaseTime:0.000}) facing={b.Facing}"); lastHp = b.Health.Current; }
        if (arena.HitsTaken != lastHits) { Log($"PLAYER HIT -> hitsTaken={arena.HitsTaken} during {b.Phase}"); lastHits = arena.HitsTaken; }

        var keys = new List<Key>(); bool click = false; Vector2 move = Vector2.zero; float t = b.PhaseTime;
        float elapsed = Time.time - scenarioStart; bool done = elapsed > 40f;
        Vector2 toward = Screen2(to).normalized; Vector2 side = Screen2(new CombatVector(-lockedDir.Z, lockedDir.X)).normalized;
        bool canClick = Time.time >= clickReady && player.Motion.Action != CUBE.Player.PlayerAction.Attack;

        if (b.Phase == EnemyPhase.Wander || b.Phase == EnemyPhase.Approach) { if (dist > 2.0f && (b.Phase == EnemyPhase.Wander || elapsed < 0.2f)) move = toward; }

        if (scenario == "dodge")
        {
            if (b.Phase == EnemyPhase.Telegraph && cycle == 1) { if (t > 0.15f && sideTime < 0.38f) { move = side; sideTime += Time.deltaTime; } if (t > 0.12f) Shot("telegraph-early"); if (t > 0.58f) Shot("telegraph-after-sidestep"); }
            if (b.Phase == EnemyPhase.Attack && t > 0.18f) Shot("attack");
            if (b.Phase == EnemyPhase.Recover) { if (t > 0.25f) Shot("recover-splat"); if (t > 0.9f) Shot("recover-returning"); }
            done |= cycle >= 2;
        }
        else if (scenario == "front" || scenario == "away")
        {
            move = Vector2.zero;
            player.GetComponentInChildren<SpriteRenderer>().enabled = !(scenario == "front" && (b.Phase == EnemyPhase.Telegraph || b.Phase == EnemyPhase.Recover));
            if (b.Phase == EnemyPhase.Telegraph && t > 0.5f) Shot("telegraph");
            if (b.Phase == EnemyPhase.Recover && t > 0.3f) Shot("recover");
            if (b.Phase == EnemyPhase.Recover && t > 0.45f) { player.GetComponentInChildren<SpriteRenderer>().enabled = true; done = true; }
        }
        else if (scenario.StartsWith("angle"))
        {
            move = Vector2.zero;
            if (b.Phase == EnemyPhase.Telegraph && t > 0.5f) Shot("telegraph");
            if (b.Phase == EnemyPhase.Recover && t > 0.3f) { Shot("recover"); done = true; }
        }
        else if (scenario == "switch")
        {
            move = Vector2.zero;
            if (elapsed > 0.3f && elapsed < 0.34f) keys.Add(Key.V);
            if (elapsed > 0.8f) Shot("after-v");
            if (elapsed > 1.1f && elapsed < 1.14f) keys.Add(Key.V);
            if (elapsed > 1.6f) { Shot("after-v-again"); done = true; }
        }
        else if (scenario == "hit")
        {
            if (b.Phase == EnemyPhase.Telegraph && cycle == 1)
            {
                if (dist > 1.7f) move = toward; else if (canClick && b.Health.Current == b.Health.Max) click = true;
                if (b.Health.Current < b.Health.Max && b.HitFlashRemaining > 0) Shot("telegraph-hitflash");
                if (t > 0.55f) Shot("telegraph-after-hit");
            }
            done |= b.Phase == EnemyPhase.Recover && t > 0.4f;
        }
        else if (scenario == "kill")
        {
            if (b.Health.Current > 1)
            {
                if (b.Phase == EnemyPhase.Telegraph && t > 0.05f && sideTime < 0.36f) { move = side; sideTime += Time.deltaTime; }
                if (b.Phase == EnemyPhase.Recover) { if (dist > 1.6f) move = toward; else if (canClick) click = true; }
            }
            else if (b.Phase == EnemyPhase.Telegraph)
            {
                if (dist > 1.7f) move = toward; else if (canClick) click = true;
                if (t > 0.2f) Shot("telegraph-before-kill");
            }
            else if (b.Phase == EnemyPhase.Recover && dist > 3f) move = toward;
            if (b.Phase == EnemyPhase.Dead)
            {
                if (t > 0.15f) Shot("dying");
                if (t > 1.5f) { Shot("dead-after"); done = true; Log($"after death: slime={b.Position} telegraphOrigin={origin} hitsTaken={arena.HitsTaken}"); }
            }
        }

        if (move.x > 0.38f) keys.Add(Key.D); if (move.x < -0.38f) keys.Add(Key.A);
        if (move.y > 0.38f) keys.Add(Key.W); if (move.y < -0.38f) keys.Add(Key.S);
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys.ToArray()));
        var mouse = new MouseState { position = cam.WorldToScreenPoint(new Vector3(b.Position.X, 0f, b.Position.Z)) };
        if (click && !clickDown) { mouse = mouse.WithButton(MouseButton.Left); clickReady = Time.time + 0.5f; clickDown = true; Log($"click (dist={dist:0.00}, phase={b.Phase})"); }
        else clickDown = false;
        InputSystem.QueueStateEvent(Mouse.current, mouse);

        if (done)
        {
            Log($"END elapsed={elapsed:0.00} timeout={elapsed > 40f} phase={b.Phase} slimeHp={b.Health.Current} playerHp={arena.PlayerHealth.Current} hitsTaken={arena.HitsTaken}");
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            InputSystem.onBeforeUpdate -= Tick;
            File.WriteAllText(dir + "/" + scenario + ".log", log.ToString());
        }
    }
}
