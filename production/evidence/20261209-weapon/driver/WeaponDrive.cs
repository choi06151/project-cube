// 검증 전용(Assets 밖). pickup: 걸어가 E 로 줍기(입력 주입). reach-*: 맨손/장착 사거리 비교(입력 주입).
// frames: 방향·프레임별 쥔 모습을 캡처(PlayerController 를 잠시 끄고 직접 진행).
using System.Collections.Generic;
using System.IO;
using System.Text;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.Player;
using CUBE.PlayerView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using PlayerInput = CUBE.Player.PlayerInput;

public static class WeaponDrive
{
    static CombatArena arena; static SlimeActor slime; static PlayerController player; static Camera cam; static WeaponPickup branch;
    static string dir, scenario; static StringBuilder log = new StringBuilder();
    static float start, stepTime, simulated; static int step, wait, facing, pose; static bool clicked, pressed;
    static readonly float[] Mid = { 0.035f, 0.125f, 0.2f, 0.255f, 0.335f, 0.415f };

    public static string Run(string name, string outDir)
    {
        scenario = name; dir = outDir;
        arena = Object.FindFirstObjectByType<CombatArena>(); slime = Object.FindFirstObjectByType<SlimeActor>();
        player = Object.FindFirstObjectByType<PlayerController>(); cam = Camera.main; branch = Object.FindFirstObjectByType<WeaponPickup>();
        var s = InputSystem.settings;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        player.enabled = true;
        arena.ResetArena();
        log.Clear(); clicked = pressed = false; step = 0; wait = 5; facing = 0; pose = 0; start = Time.time; stepTime = -1f;
        File.Delete(dir + "/" + scenario + ".log");
        InputSystem.onBeforeUpdate += Tick;
        return "started " + name;
    }

    static void Log(string m) => log.AppendLine($"{Time.time - start,6:0.000}s  {m}");
    static void Shot(string n) { ScreenCapture.CaptureScreenshot($"{dir}/{n}.png"); Log("capture " + n); }
    static void Teleport(Vector3 at) { cam.transform.position += at - player.transform.position; player.transform.position = at; }

    static void Tick()
    {
        if (InputState.currentUpdateType != InputUpdateType.Dynamic) return;
        if (!Application.isPlaying) { InputSystem.onBeforeUpdate -= Tick; return; }
        float elapsed = Time.time - start; bool done = elapsed > 60f;
        var keys = new List<Key>(); var mouse = new MouseState { position = new Vector2(cam.pixelWidth * 0.5f, cam.pixelHeight * 0.5f) };
        float toBranch = Vector3.Distance(player.transform.position, branch.transform.position);

        if (scenario == "pickup")
        {
            if (step == 0)
            {
                if (--wait < 0) { Shot("pickup-0-ground"); Log($"start weapon={arena.CurrentWeapon.Name} distance={toBranch:0.00}"); step = 1; }
            }
            else if (step == 1)
            {
                keys.Add(Key.S);
                if (toBranch <= 0.9f) { step = 2; stepTime = elapsed; keys.Clear(); }
            }
            else if (step == 2 && elapsed - stepTime > 0.2f) { Shot("pickup-1-prompt"); Log($"near branch distance={toBranch:0.00} weapon={arena.CurrentWeapon.Name}"); step = 3; stepTime = elapsed; }
            else if (step == 3 && elapsed - stepTime > 0.2f) { keys.Add(Key.E); step = 4; stepTime = elapsed; }
            else if (step == 4 && elapsed - stepTime > 0.4f) { Shot("pickup-2-equipped"); Log($"after E weapon={arena.CurrentWeapon.Name} onGround={branch.Available}"); step = 5; stepTime = elapsed; }
            else if (step == 5) { keys.Add(Key.D); if (elapsed - stepTime > 0.45f) { Shot("pickup-3-walking"); step = 6; stepTime = elapsed; } }
            else if (step == 6 && elapsed - stepTime > 0.3f) done = true;
        }
        else if (scenario.StartsWith("reach"))
        {
            bool armed = scenario == "reach-branch";
            if (step == 0)
            {
                Teleport(armed ? branch.transform.position : player.transform.position);
                if (armed) keys.Add(Key.E);
                step = 1; stepTime = elapsed;
            }
            else if (step == 1 && elapsed - stepTime > 0.3f)
            {
                var offset = new Vector3(-1f, 0f, 1f).normalized * 2.1f;
                Teleport(new Vector3(slime.Brain.Position.X, 0f, slime.Brain.Position.Z) + offset);
                step = 2; stepTime = elapsed;
            }
            else if (step == 2)
            {
                mouse.position = cam.WorldToScreenPoint(slime.transform.position);
                if (slime.Brain.Phase == EnemyPhase.Telegraph && !clicked) { mouse = mouse.WithButton(MouseButton.Left); clicked = true; stepTime = elapsed; Log($"click weapon={arena.CurrentWeapon.Name} distance={Vector3.Distance(player.transform.position, slime.transform.position):0.00} slimeHp={slime.Brain.Health.Current}"); }
                if (clicked && elapsed - stepTime > 0.2f && !pressed) { pressed = true; Shot(scenario + "-swing"); }
                if (clicked && elapsed - stepTime > 0.45f) { Log($"result slimeHp={slime.Brain.Health.Current}"); done = true; }
            }
        }
        else // frames
        {
            if (step == 0) { Teleport(branch.transform.position); keys.Add(Key.E); step = 1; stepTime = elapsed; }
            else if (step == 1 && elapsed - stepTime > 0.3f) { player.enabled = false; Teleport(new Vector3(0f, 0f, 3f)); step = 2; wait = 0; }
            else if (step == 2 && --wait < 0)
            {
                string[] names = { "S", "E", "N", "W" };
                Vector2[] aim = { Vector2.down, Vector2.right, Vector2.up, Vector2.left };
                if (pose == 0)
                {
                    for (int i = 0; i < 100; i++) player.Simulate(default, 0.02f);
                    player.Simulate(new PlayerInput { MoveX = aim[facing].x, MoveY = aim[facing].y }, 0.001f);
                    player.Simulate(default, 0.001f);
                    simulated = 0f;
                }
                else
                {
                    var input = pose == 1 ? new PlayerInput { Attack = true, AimX = aim[facing].x, AimY = aim[facing].y } : default;
                    player.Simulate(input, Mid[pose - 1] - simulated);
                    simulated = Mid[pose - 1];
                }
                Log($"{names[facing]} pose={pose} action={player.Motion.Action} frame={player.Motion.Frame} facing={player.Motion.Facing}");
                step = 3; wait = 2;
            }
            else if (step == 3 && --wait < 0)
            {
                ScreenCapture.CaptureScreenshot($"{dir}/frame-{facing}-{pose}.png");
                step = 4; wait = 2;
            }
            else if (step == 4 && --wait < 0)
            {
                if (++pose > 6) { pose = 0; facing++; }
                step = 2; wait = 0;
                if (facing > 3) { player.enabled = true; done = true; }
            }
        }

        InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState(keys.ToArray()));
        InputSystem.QueueStateEvent(Mouse.current, mouse);
        if (done)
        {
            Log($"END timeout={elapsed > 60f}");
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            InputSystem.onBeforeUpdate -= Tick;
            File.WriteAllText(dir + "/" + scenario + ".log", log.ToString());
        }
    }
}
