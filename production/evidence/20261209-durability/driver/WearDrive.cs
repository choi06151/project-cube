// 검증 전용(Assets 밖). break: 헛스윙·명중·파손을 실제 클릭으로 확인(내구도를 2까지는 리플렉션으로 당긴다). parry: 씨앗 쳐내기의 소모.
using System.IO;
using System.Reflection;
using System.Text;
using CUBE.Combat;
using CUBE.CombatView;
using CUBE.PlayerView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;

public static class WearDrive
{
    static CombatArena arena; static SlimeActor slime; static FlowerActor flower; static PlayerController player; static Camera cam; static WeaponPickup branch;
    static string dir, scenario; static StringBuilder log = new StringBuilder();
    static float start, mark; static int step; static bool shot;

    public static string Run(string name, string outDir)
    {
        scenario = name; dir = outDir;
        arena = Object.FindFirstObjectByType<CombatArena>(); slime = Object.FindFirstObjectByType<SlimeActor>(); flower = Object.FindFirstObjectByType<FlowerActor>();
        player = Object.FindFirstObjectByType<PlayerController>(); cam = Camera.main; branch = Object.FindFirstObjectByType<WeaponPickup>();
        var s = InputSystem.settings;
        s.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
        s.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
        arena.ResetArena();
        log.Clear(); step = 0; shot = false; start = mark = Time.time;
        File.Delete(dir + "/" + scenario + ".log");
        InputSystem.onBeforeUpdate += Tick;
        return "started " + name;
    }

    static void Log(string m) => log.AppendLine($"{Time.time - start,6:0.000}s  {m}  | weapon={arena.CurrentWeapon.Name} durability={arena.WeaponDurability} slimeHp={slime.Brain.Health.Current}");
    static void Shot(string n) => ScreenCapture.CaptureScreenshot($"{dir}/{n}.png");
    static void Teleport(Vector3 at) { cam.transform.position += at - player.transform.position; player.transform.position = at; }
    static Vector3 SlimeAt => new Vector3(slime.Brain.Position.X, 0f, slime.Brain.Position.Z);
    static void Next() { step++; mark = Time.time; shot = false; }

    static void Tick()
    {
        if (InputState.currentUpdateType != InputUpdateType.Dynamic) return;
        if (!Application.isPlaying) { InputSystem.onBeforeUpdate -= Tick; return; }
        float t = Time.time - mark; bool done = Time.time - start > 30f;
        var keys = new KeyboardState();
        var mouse = new MouseState { position = cam.WorldToScreenPoint(SlimeAt) };

        if (step == 0) { Teleport(branch.transform.position); keys = new KeyboardState(Key.E); Next(); }
        else if (step == 1 && t > 0.3f) { Log("picked up"); Next(); }
        else if (scenario == "parry")
        {
            mouse.position = cam.WorldToScreenPoint(flower.transform.position);
            if (step == 2) { Teleport(new Vector3(flower.Brain.Position.X, 0f, flower.Brain.Position.Z) + new Vector3(1f, 0f, -1f).normalized * 4.4f); Next(); }
            else if (step == 3)
            {
                var seed = GameObject.Find("Seed");
                if (seed && Vector3.Distance(seed.transform.GetChild(1).position, player.transform.position) < 3f) { mouse = mouse.WithButton(MouseButton.Left); Log("click at seed"); Next(); }
            }
            else if (step == 4 && t > 0.6f) { Log($"after parry knocked={arena.ShotsDeflected} hitsTaken={arena.HitsTaken}"); Shot("parry-after"); done = true; }
        }
        else if (step == 2) { Teleport(new Vector3(0f, 0f, 5f)); mouse = mouse.WithButton(MouseButton.Left); Log("click at empty air"); Next(); }
        else if (step == 3 && t > 0.6f) { Log("after whiff"); Next(); }
        else if (step == 4 || step == 8 || step == 10)
        {
            // 슬라임이 서 있는 단계(예고·회복)에서 2.0m 왼쪽에 서서 때린다.
            if (t > 0.1f)
            {
                var phase = slime.Brain.Phase;
                if (!shot) { Teleport(SlimeAt + new Vector3(-1f, 0f, 1f).normalized * 2f); shot = true; }
                else if (phase == EnemyPhase.Telegraph || phase == EnemyPhase.Recover) { mouse.position = cam.WorldToScreenPoint(SlimeAt); mouse = mouse.WithButton(MouseButton.Left); Log("click at slime"); Next(); }
            }
        }
        else if (step == 5 && t > 0.6f)
        {
            Log("after first hit"); Shot("pips-full"); Next();
        }
        else if (step == 6 && t > 0.2f)
        {
            var slot = (WeaponSlot)typeof(CombatArena).GetField("_weapon", BindingFlags.NonPublic | BindingFlags.Instance).GetValue(arena);
            while (slot.Durability > 2) { slot.BeginSwing(); slot.RegisterHit(); }
            Next();
        }
        else if (step == 7 && t > 0.2f) { Log("worn down by reflection"); Shot("pips-low"); Next(); }
        else if (step == 9 && t > 0.6f) { Log("after second hit"); Next(); }
        else if (step == 11)
        {
            if (!shot && !arena.CurrentWeapon.Equals(Weapon.Branch)) { shot = true; mark = Time.time; Log("BROKE"); }
            else if (shot && t > 0.12f) { Shot("break"); Log("capture break"); step = 12; mark = Time.time; }
        }
        else if (step == 12 && t > 1.6f) { Log($"after break hitsTaken={arena.HitsTaken} branchOnGround={branch.Available}"); Shot("after-break"); Next(); }
        else if (step == 13 && t > 0.2f) done = true;

        InputSystem.QueueStateEvent(Keyboard.current, keys);
        InputSystem.QueueStateEvent(Mouse.current, mouse);
        if (done)
        {
            Log($"END timeout={Time.time - start > 30f}");
            InputSystem.QueueStateEvent(Keyboard.current, new KeyboardState());
            InputSystem.onBeforeUpdate -= Tick;
            File.WriteAllText(dir + "/" + scenario + ".log", log.ToString());
        }
    }
}
