// 검증 전용(Assets 밖). 실제 Play 루프에서 씨앗꽃 전투를 진행하고 기록·캡처한다. 이동·공격은 입력 이벤트 주입, 위치 잡기는 순간이동.
using System.Collections.Generic;
using System.IO;
using System.Text;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.PlayerView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public static class FlowerDrive
{
    static CombatArena arena; static FlowerActor flower; static PlayerController player; static Camera cam;
    static string dir, scenario; static StringBuilder log = new StringBuilder();
    static EnemyPhase last; static float phaseStart, start, clickReady, sideTime; static int lastHp, lastHits, lastShots, cycle;
    static bool clickDown, placed; static CombatVector lockedDir, origin; static HashSet<string> shots = new HashSet<string>();

    public static string Run(string name, string outDir)
    {
        scenario = name; dir = outDir;
        arena = Object.FindFirstObjectByType<CombatArena>(); flower = Object.FindFirstObjectByType<FlowerActor>();
        player = Object.FindFirstObjectByType<PlayerController>(); cam = Camera.main;
        var s = InputSystem.settings;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        arena.ResetArena();
        var offset = new Vector3(1f, 0f, -1f).normalized * 4.4f;
        if (name.StartsWith("angle"))
        {
            float a = int.Parse(name.Substring(5)) * Mathf.Deg2Rad;
            offset = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 3.5f;
        }
        if (name == "chase") offset = new Vector3(1f, 0f, -1f).normalized * 1.5f;
        Place(offset);
        log.Clear(); shots.Clear(); cycle = 0; clickDown = false; clickReady = 0; placed = false; sideTime = 0;
        last = flower.Brain.Phase; start = phaseStart = Time.time; lastHp = flower.Brain.Health.Current; lastHits = 0; lastShots = 0;
        File.Delete(dir + "/" + scenario + ".log");
        InputSystem.onBeforeUpdate += Tick;
        return "started " + name;
    }

    // 플레이어를 꽃 기준 위치에 놓고 카메라도 같이 옮긴다.
    static void Place(Vector3 offset)
    {
        var at = new Vector3(flower.Brain.Position.X, 0f, flower.Brain.Position.Z) + offset;
        cam.transform.position += at - player.transform.position;
        player.transform.position = at;
    }

    static void Log(string m) => log.AppendLine($"{Time.time - start,6:0.000}s  {m}");
    static Vector2 Screen2(CombatVector v) => new Vector2((v.X - v.Z) * 0.7071f, (v.X + v.Z) * 0.7071f);
    static void Shot(string n) { if (shots.Add(n)) { ScreenCapture.CaptureScreenshot($"{dir}/{scenario}-{n}.png"); Log("capture " + n); } }

    static void Tick()
    {
        if (InputState.currentUpdateType != InputUpdateType.Dynamic) return;
        if (!Application.isPlaying) { InputSystem.onBeforeUpdate -= Tick; return; }
        var b = flower.Brain;
        var p = new CombatVector(player.transform.position.x, player.transform.position.z);
        var to = b.Position - p; float dist = to.Length;
        if (b.Phase != last)
        {
            Log($"{last} -> {b.Phase}  (prev lasted {Time.time - phaseStart:0.000}s) dist={dist:0.00} flower={b.Position} player={p} attackDir={b.AttackDirection} hp={b.Health.Current} hitsTaken={arena.HitsTaken}");
            if (b.Phase == EnemyPhase.Telegraph) { lockedDir = b.AttackDirection; origin = b.Position; sideTime = 0; cycle++; placed = false; }
            last = b.Phase; phaseStart = Time.time;
        }
        if (b.Health.Current != lastHp) { Log($"flower hp {lastHp} -> {b.Health.Current} during {b.Phase} (phaseTime={b.PhaseTime:0.000})"); lastHp = b.Health.Current; }
        if (arena.ShotsInFlight != lastShots)
        {
            var seed = GameObject.Find("Seed");
            Log($"seeds in flight {lastShots} -> {arena.ShotsInFlight} flowerPhase={b.Phase}" + (seed ? $" seedBodyAt={seed.transform.GetChild(1).position}" : ""));
            lastShots = arena.ShotsInFlight;
        }
        if (arena.HitsTaken != lastHits) { Log($"PLAYER HIT -> hitsTaken={arena.HitsTaken} during flower {b.Phase}"); lastHits = arena.HitsTaken; }

        var keys = new List<Key>(); bool click = false; Vector2 move = Vector2.zero; float t = b.PhaseTime;
        float elapsed = Time.time - start; bool done = elapsed > 30f;
        Vector2 toward = Screen2(to).normalized; Vector2 side = Screen2(new CombatVector(-lockedDir.Z, lockedDir.X)).normalized;
        bool canClick = Time.time >= clickReady && player.Motion.Action != CUBE.Player.PlayerAction.Attack;

        if (scenario == "sidestep")
        {
            if (b.Phase == EnemyPhase.Telegraph && cycle == 1) { if (t > 0.2f && sideTime < 0.45f) { move = side; sideTime += Time.deltaTime; } if (t > 0.1f) Shot("telegraph-early"); if (t > 0.72f) Shot("telegraph-after-sidestep"); }
            if (b.Phase == EnemyPhase.Attack && t > 0.2f) Shot("seed-flying");
            if (b.Phase == EnemyPhase.Recover) { if (t > 0.15f) Shot("seed-past"); if (t > 0.5f) Shot("recover-wilt"); if (t > 0.9f) done = true; }
        }
        else if (scenario == "stand")
        {
            if (b.Phase == EnemyPhase.Attack && t > 0.2f && cycle == 1) Shot("seed-flying");
            if (b.Phase == EnemyPhase.Recover && t > 1.0f && cycle >= 2) done = true;
        }
        else if (scenario == "chase")
        {
            if (b.Phase == EnemyPhase.Approach) { move = toward; if (elapsed > 0.4f) Shot("retreating"); }
            if (b.Phase == EnemyPhase.Telegraph) { Shot("telegraph"); done = true; }
        }
        else if (scenario.StartsWith("angle"))
        {
            if (b.Phase == EnemyPhase.Telegraph && t > 0.6f) Shot("telegraph");
            if (b.Phase == EnemyPhase.Recover && t > 0.5f) { Shot("recover"); done = true; }
        }
        else if (scenario == "hit")
        {
            if (b.Phase == EnemyPhase.Telegraph && cycle == 1)
            {
                // 예고가 시작되면 옆으로 붙어 한 번 때린다(방향이 따라오지 않는지도 본다).
                if (!placed && t > 0.05f) { Place(new Vector3(-lockedDir.Z, 0f, lockedDir.X) * 1.2f); placed = true; }
                else if (placed && canClick && b.Health.Current == b.Health.Max) click = true;
                if (b.HitFlashRemaining > 0) Shot("telegraph-hitflash");
                if (t > 0.65f) Shot("telegraph-after-hit");
            }
            done |= b.Phase == EnemyPhase.Recover && t > 0.4f;
        }
        else if (scenario == "kill")
        {
            if (b.Phase == EnemyPhase.Recover && b.Health.Current > 1)
            {
                if (dist > 1.3f) Place(new Vector3(lockedDir.Z, 0f, -lockedDir.X) * 1.2f); else if (canClick) click = true;
            }
            if (b.Phase == EnemyPhase.Telegraph && b.Health.Current == 1)
            {
                if (!placed && t > 0.05f) { Place(new Vector3(-lockedDir.Z, 0f, lockedDir.X) * 1.2f); placed = true; Shot("telegraph-before-kill"); }
                else if (placed && canClick) click = true;
            }
            if (b.Phase == EnemyPhase.Dead)
            {
                if (t > 0.1f) Shot("dying");
                if (t > 1.5f) { Shot("dead-after"); done = true; Log($"after death: seedsInFlight={arena.ShotsInFlight} hitsTaken={arena.HitsTaken}"); }
            }
        }
        else if (scenario == "persist")
        {
            // 씨앗이 나간 직후 꽃을 처치한다(근접으로는 4.4m 밖에서 동시에 할 수 없어 전투 코드의 TakeDamage 를 직접 부른다).
            if (b.Phase == EnemyPhase.Attack && arena.ShotsInFlight > 0) { b.TakeDamage(99); Log($"flower killed with seedsInFlight={arena.ShotsInFlight}"); }
            if (b.Phase == EnemyPhase.Dead)
            {
                if (t > 0.2f) Shot("flower-dead-seed-flying");
                if (t > 1.5f) { Shot("after"); done = true; Log($"after: seedsInFlight={arena.ShotsInFlight} hitsTaken={arena.HitsTaken} playerHp={arena.PlayerHealth.Current}"); }
            }
        }

        if (move.x > 0.38f) keys.Add(Key.D); if (move.x < -0.38f) keys.Add(Key.A);
        if (move.y > 0.38f) keys.Add(Key.W); if (move.y < -0.38f) keys.Add(Key.S);
        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys.ToArray()));
        var mouse = new MouseState { position = cam.WorldToScreenPoint(new Vector3(b.Position.X, 0f, b.Position.Z)) };
        if (click && !clickDown) { mouse = mouse.WithButton(MouseButton.Left); clickReady = Time.time + 0.45f; clickDown = true; Log($"click (dist={dist:0.00}, phase={b.Phase})"); }
        else clickDown = false;
        InputSystem.QueueStateEvent(Mouse.current, mouse);

        if (done)
        {
            Log($"END elapsed={elapsed:0.00} timeout={elapsed > 30f} phase={b.Phase} flowerHp={b.Health.Current} playerHp={arena.PlayerHealth.Current} hitsTaken={arena.HitsTaken}");
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            InputSystem.onBeforeUpdate -= Tick;
            File.WriteAllText(dir + "/" + scenario + ".log", log.ToString());
        }
    }
}
