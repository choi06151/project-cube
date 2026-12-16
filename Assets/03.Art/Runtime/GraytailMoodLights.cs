using System.Collections.Generic;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 무드 조명(F12, Graytail 비교 시안)의 국소 광원 목록. 플레이어 둘레의 발광 구역(용암 홈·수정 광맥·균사 바닥·숲 공터·숲 수관 틈)을
    /// 격자 칸으로 묶어 칸마다 광원 하나를 두고, 가까운 것부터 몇 개만 셰이더에 넘긴다. 플레이어 머리 위 약한 빛 하나는 늘 첫 칸이다.
    /// 광원은 격자 칸에 고정돼 걸어도 제자리에 남는다. PROVISIONAL(확정 아님): 색·세기·반경·격자 크기·문턱은 시험값이다.
    /// </summary>
    public sealed class GraytailMoodLights
    {
        /// <summary>셰이더에 넘길 수 있는 광원 수(GraytailAtmosphere.hlsl 의 배열 크기와 같다).</summary>
        public const int ShaderLightCount = 12;

        // 몇 초마다 둘레를 다시 훑는다.
        private const float RescanSeconds = 0.6f;
        // 둘레 몇 열까지 훑는가(세밀한 열 단위)와 광원 하나가 맡는 격자 칸 크기.
        private const int ScanRadius = 44;
        private const int CellColumns = 12;
        private const int SampleStep = 2;
        // 칸 안 표본 중 이만큼 이상이 발광 구역이어야 광원을 둔다.
        private const float MinShare = 0.10f;
        // 광원 높이(지면 위, 월드).
        private const float LiftAboveGround = 1.6f;

        // 플레이어 머리 위 약한 빛: 어두운 무드에서도 발밑과 몸이 읽히게 한다.
        private static readonly Color HeroColor = new(1.00f, 0.86f, 0.68f);
        // 디렉터 요청 2026-12-15: 플레이어를 따라다니는 스포트라이트 느낌이라 줄였다. HeroLightOn 을 false 로 두면 끈다.
        // 0번 칸은 계속 플레이어 자리로 두므로(AddLight 가정) 끌 때도 세기만 0 으로 한다.
        // 디렉터 요청 2026-12-15(재): 지상에서는 아주 약간만 켜고, 동굴 안에서는 발밑 회피 바닥이 읽히도록 부드럽게 키운다. PROVISIONAL(확정 아님).
        public bool HeroLightOn { get; set; } = true;

        /// <summary>동굴 진입 전환 정도(0 = 지상, 1 = 동굴 안). 발밑 개인 등불과 지하 통로 발광 단서를 조절한다.</summary>
        public float CaveAmount { get; set; }

        private const float HeroIntensity = 0.22f;
        private const float CaveHeroIntensity = 0.92f;
        private const float HeroRange = 7.0f;
        private const float CaveHeroRange = 11.5f;
        private const float HeroLift = 2.2f;
        private const float CaveLiftAboveFloor = 1.35f;

        // 광원이 나타나고 사라질 때 서서히 켜고 끄는 시간. 면을 넘거나 다시 훑을 때 광원이 팟 하고 바뀌는 것을 막는다. PROVISIONAL(확정 아님).
        private const float FadeSeconds = 0.7f;

        private readonly List<Candidate> _candidates = new();
        private readonly Dictionary<long, Tracked> _tracked = new();
        private readonly List<long> _expired = new();
        private Quaternion _viewRotation = Quaternion.identity;
        private int _viewVersion = -1;
        private readonly Vector4[] _positions = new Vector4[ShaderLightCount];
        private readonly Vector4[] _colors = new Vector4[ShaderLightCount];
        private float _nextScan;
        private SlotExplorer _scanned;
        private bool _scannedInCave;

        private sealed class Tracked
        {
            public Vector3 Position;
            public Color Color;
            public float Range;
            public float Fade;
            public bool Seen;
        }

        private struct Candidate
        {
            public long Key;
            public Vector3 Position;
            public Color Color;
            public float Range;
            public float Distance;
        }

        /// <summary>지금 넘길 광원 수(머리 위 빛 포함).</summary>
        public int Count { get; private set; }

        /// <summary>광원 위치(xyz)와 반경(w).</summary>
        public Vector4[] Positions => _positions;

        /// <summary>광원 색 x 세기(rgb).</summary>
        public Vector4[] Colors => _colors;

        /// <summary>
        /// 장면이 직접 켠 광원(켜진 모닥불 등)을 더한다. 칸이 다 찼으면 가장 먼 발광 구역 광원(맨 뒤)을 밀어낸다.
        /// <see cref="Tick"/> 뒤에 부른다.
        /// </summary>
        public void AddLight(Vector3 position, Color color, float range)
        {
            int slot = Count < ShaderLightCount ? Count : ShaderLightCount - 1;
            if (slot <= 0)
            {
                return;
            }

            _positions[slot] = new Vector4(position.x, position.y, position.z, range);
            _colors[slot] = new Vector4(color.r, color.g, color.b, 1f);
            Count = Mathf.Max(Count, slot + 1);
        }

        /// <summary>목록을 비운다(무드 끔, 탐험 밖).</summary>
        public void Clear()
        {
            Count = 0;
            _candidates.Clear();
            _tracked.Clear();
            _scanned = null;
            _nextScan = 0f;
            _viewVersion = -1;
        }

        /// <summary>둘레를 훑어 광원을 고르고 머리 위 빛을 플레이어에 붙인다.</summary>
        /// <param name="explorer">탐험자.</param>
        /// <param name="reserved">앞에서 이미 쓴 칸 수(초원 랜턴). 그만큼 덜 넘긴다.</param>
        public void Tick(SlotExplorer explorer, int reserved)
        {
            if (explorer == null)
            {
                Clear();
                return;
            }

            // 면을 넘으면 화면 공간이 돈다: 이미 잡은 광원을 같이 돌려 제자리에 둔다(새로 훑을 때까지 옛 좌표로 남지 않게).
            if (explorer == _scanned && explorer.ViewVersion != _viewVersion && _viewVersion >= 0)
            {
                Quaternion delta = explorer.ViewRotation * Quaternion.Inverse(_viewRotation);
                foreach (Tracked t in _tracked.Values)
                {
                    t.Position = delta * t.Position;
                }

                _nextScan = 0f;
            }

            _viewVersion = explorer.ViewVersion;
            _viewRotation = explorer.ViewRotation;
            if (explorer != _scanned || explorer.InCave != _scannedInCave || Time.unscaledTime >= _nextScan)
            {
                if (explorer != _scanned)
                {
                    _tracked.Clear();
                }

                _scanned = explorer;
                _scannedInCave = explorer.InCave;
                _nextScan = Time.unscaledTime + RescanSeconds;
                Scan(explorer);
                MergeScan();
            }

            AdvanceFades(Time.unscaledDeltaTime);
            RebuildCandidates();

            Vector3 up = explorer.SurfaceNormal;
            Vector3 hero = explorer.GroundFocus + (up * HeroLift);
            int budget = Mathf.Max(0, ShaderLightCount - reserved);
            int count = 0;
            if (budget > 0)
            {
                float cave = Mathf.Clamp01(CaveAmount);
                float heroRange = Mathf.Lerp(HeroRange, CaveHeroRange, cave);
                float heroIntensity = Mathf.Lerp(HeroIntensity, CaveHeroIntensity, cave);
                _positions[0] = new Vector4(hero.x, hero.y, hero.z, heroRange);
                Color heroColor = HeroColor * (HeroLightOn ? heroIntensity : 0f);
                _colors[0] = new Vector4(heroColor.r, heroColor.g, heroColor.b, 1f);
                count = 1;
            }

            for (int i = 0; i < _candidates.Count; i++)
            {
                Candidate c = _candidates[i];
                c.Distance = Vector3.Distance(c.Position, explorer.GroundFocus);
                _candidates[i] = c;
            }

            _candidates.Sort((a, b) => a.Distance.CompareTo(b.Distance));
            for (int i = 0; i < _candidates.Count && count < budget; i++)
            {
                Candidate c = _candidates[i];
                _positions[count] = new Vector4(c.Position.x, c.Position.y, c.Position.z, c.Range);
                _colors[count] = new Vector4(c.Color.r, c.Color.g, c.Color.b, 1f);
                count++;
            }

            Count = count;
        }

        // 새로 훑은 결과(_candidates)를 추적 목록에 합친다: 이미 있는 광원은 그대로 이어 가고, 새것은 0 에서 켜고, 안 보이는 것은 끈다.
        private void MergeScan()
        {
            foreach (Tracked t in _tracked.Values)
            {
                t.Seen = false;
            }

            foreach (Candidate c in _candidates)
            {
                if (_tracked.TryGetValue(c.Key, out Tracked t))
                {
                    t.Position = c.Position;
                    t.Color = c.Color;
                    t.Range = c.Range;
                    t.Seen = true;
                }
                else
                {
                    _tracked[c.Key] = new Tracked { Position = c.Position, Color = c.Color, Range = c.Range, Fade = 0f, Seen = true };
                }
            }
        }

        private void AdvanceFades(float deltaTime)
        {
            float step = deltaTime / FadeSeconds;
            _expired.Clear();
            foreach (KeyValuePair<long, Tracked> pair in _tracked)
            {
                Tracked t = pair.Value;
                t.Fade = Mathf.MoveTowards(t.Fade, t.Seen ? 1f : 0f, step);
                if (!t.Seen && t.Fade <= 0f)
                {
                    _expired.Add(pair.Key);
                }
            }

            foreach (long key in _expired)
            {
                _tracked.Remove(key);
            }
        }

        // 추적 중인 광원을 세기(Fade)만큼 줄여 후보 목록으로 만든다(거리순 정렬·상위 몇 개 선택은 Tick 이 한다).
        private void RebuildCandidates()
        {
            _candidates.Clear();
            foreach (KeyValuePair<long, Tracked> pair in _tracked)
            {
                Tracked t = pair.Value;
                float fade = t.Fade * t.Fade * (3f - (2f * t.Fade));
                _candidates.Add(new Candidate { Key = pair.Key, Position = t.Position, Color = t.Color * fade, Range = t.Range });
            }
        }

        private void Scan(SlotExplorer explorer)
        {
            _candidates.Clear();
            int width = explorer.FaceWidth;
            Vector2 fraction = explorer.FaceFraction;
            int cu = Mathf.FloorToInt(fraction.x * width);
            int cv = Mathf.FloorToInt(fraction.y * width);
            int cellU0 = FloorDiv(cu - ScanRadius, CellColumns);
            int cellU1 = FloorDiv(cu + ScanRadius, CellColumns);
            int cellV0 = FloorDiv(cv - ScanRadius, CellColumns);
            int cellV1 = FloorDiv(cv + ScanRadius, CellColumns);
            bool inCave = explorer.InCave;
            for (int gu = cellU0; gu <= cellU1; gu++)
            {
                for (int gv = cellV0; gv <= cellV1; gv++)
                {
                    if (inCave)
                    {
                        TryCaveCell(explorer, width, gu, gv);
                    }
                    else
                    {
                        TryCell(explorer, width, gu, gv);
                    }
                }
            }
        }

        // 동굴 내부 격자 칸: 실제 이어진 통로 바닥 높이(CaveFloorAt)에 군계별 발광 광물·이끼·포자 단서 광원을 드문드문 놓는다(Octopath II / Core Keeper 방식).
        // PROVISIONAL(확정 아님): 출현 빈도(약 1/3 칸)·색·반경.
        private void TryCaveCell(SlotExplorer explorer, int width, int gu, int gv)
        {
            int roll = Hash(gu, gv);
            if (roll % 3 != 0)
            {
                return;
            }

            int floorCount = 0;
            int sumU = 0;
            int sumV = 0;
            int pickedU = 0;
            int pickedV = 0;
            int pickedFloor = 0;
            int targetPick = (roll >> 4) % 7;
            for (int u = gu * CellColumns; u < (gu + 1) * CellColumns; u += SampleStep)
            {
                for (int v = gv * CellColumns; v < (gv + 1) * CellColumns; v += SampleStep)
                {
                    if ((uint)u >= (uint)width || (uint)v >= (uint)width)
                    {
                        continue;
                    }

                    int? floor = explorer.CaveFloorAt(u, v);
                    if (!floor.HasValue)
                    {
                        continue;
                    }

                    if (floorCount == 0 || (floorCount % 7) == targetPick)
                    {
                        pickedU = u;
                        pickedV = v;
                        pickedFloor = floor.Value;
                    }

                    floorCount++;
                    sumU += u;
                    sumV += v;
                }
            }

            if (floorCount < 3)
            {
                return;
            }

            int au = Mathf.RoundToInt((float)sumU / floorCount);
            int av = Mathf.RoundToInt((float)sumV / floorCount);
            int? centerFloor = explorer.CaveFloorAt(au, av);
            if (centerFloor.HasValue)
            {
                pickedU = au;
                pickedV = av;
                pickedFloor = centerFloor.Value;
            }

            Vector3 ground = explorer.GroundPoint(pickedU, pickedFloor, pickedV);
            Vector3 up = explorer.GroundNormalAt(pickedU, pickedV);
            CaveGlowOf(explorer.StandingBiome, explorer.ZoneAtColumn(pickedU, pickedV), roll, out Color color, out float range);
            long key = CellKey(explorer, gu, gv) ^ (1L << 50);
            _candidates.Add(new Candidate { Key = key, Position = ground + (up * CaveLiftAboveFloor), Color = color, Range = range });
        }

        private static void CaveGlowOf(BiomeKind biome, SurfaceZone zone, int roll, out Color color, out float range)
        {
            float pulse = Mathf.Lerp(0.88f, 1.15f, (roll & 0xFF) / 255f);
            if (zone == SurfaceZone.LavaGroove || biome == BiomeKind.Volcano)
            {
                color = new Color(1.00f, 0.44f, 0.16f) * (1.85f * pulse);
                range = 6.8f;
                return;
            }

            if (zone == SurfaceZone.CrystalVein || biome == BiomeKind.Crystal)
            {
                color = ((roll & 1) == 0 ? new Color(0.56f, 0.52f, 1.00f) : new Color(0.36f, 0.84f, 0.96f)) * (1.75f * pulse);
                range = 6.6f;
                return;
            }

            if (zone == SurfaceZone.MyceliumFloor || biome == BiomeKind.Mushroom)
            {
                color = ((roll & 1) == 0 ? new Color(0.28f, 0.92f, 0.78f) : new Color(0.82f, 0.44f, 0.92f)) * (1.65f * pulse);
                range = 6.2f;
                return;
            }

            switch (biome)
            {
                case BiomeKind.Ice:
                case BiomeKind.Snow:
                    color = new Color(0.46f, 0.78f, 1.00f) * (1.45f * pulse);
                    range = 6.0f;
                    break;
                case BiomeKind.Lake:
                    color = new Color(0.38f, 0.84f, 0.86f) * (1.45f * pulse);
                    range = 6.0f;
                    break;
                case BiomeKind.Desert:
                    color = new Color(1.00f, 0.72f, 0.36f) * (1.55f * pulse);
                    range = 6.2f;
                    break;
                case BiomeKind.Forest:
                    color = new Color(0.64f, 0.92f, 0.56f) * (1.40f * pulse);
                    range = 5.8f;
                    break;
                default:
                    // 초원 뿌리 동굴·개미굴: 은은한 호박빛 뿌리 반딧불/발광 이끼.
                    color = new Color(0.96f, 0.82f, 0.48f) * (1.45f * pulse);
                    range = 6.0f;
                    break;
            }
        }

        // 한 격자 칸: 발광 구역 표본을 세어 가장 많은 종류로 광원 하나를 둔다(자리는 그 구역 표본의 무게중심).
        private void TryCell(SlotExplorer explorer, int width, int gu, int gv)
        {
            int total = 0;
            int bestKind = -1;
            int bestCount = 0;
            KindTally counts = default;
            KindTally sumU = default;
            KindTally sumV = default;
            for (int u = gu * CellColumns; u < (gu + 1) * CellColumns; u += SampleStep)
            {
                for (int v = gv * CellColumns; v < (gv + 1) * CellColumns; v += SampleStep)
                {
                    if ((uint)u >= (uint)width || (uint)v >= (uint)width)
                    {
                        continue;
                    }

                    total++;
                    int kind = KindOf(explorer.ZoneAtColumn(u, v));
                    if (kind < 0)
                    {
                        continue;
                    }

                    counts[kind]++;
                    sumU[kind] += u;
                    sumV[kind] += v;
                    if (counts[kind] > bestCount)
                    {
                        bestCount = (int)counts[kind];
                        bestKind = kind;
                    }
                }
            }

            if (bestKind < 0 || total == 0 || (float)bestCount / total < MinShare)
            {
                return;
            }

            // 균사 바닥은 넓게 깔려 칸마다 빛이 서면 밋밋하다: 칸 셋 중 하나만 발광 버섯 무리로 본다.
            if (bestKind == KindMycelium && Hash(gu, gv) % 3 != 0)
            {
                return;
            }

            int au = Mathf.RoundToInt(sumU[bestKind] / bestCount);
            int av = Mathf.RoundToInt(sumV[bestKind] / bestCount);
            if (bestKind == KindCanopyGap)
            {
                // 수관 틈 햇살: 숲 전체에 빛이 서면 다시 고르게 밝아지므로 칸 셋 중 하나만, 자리는 칸 안 아무 곳(무게중심이면 줄 맞춰 선다).
                int roll = Hash(gu, gv);
                if (roll % 3 != 0)
                {
                    return;
                }

                au = (gu * CellColumns) + ((roll >> 3) % CellColumns);
                av = (gv * CellColumns) + ((roll >> 9) % CellColumns);
            }

            if (!explorer.TrySurfaceGroundPoint(au, av, out Vector3 ground))
            {
                return;
            }

            Vector3 up = explorer.GroundNormalAt(au, av);
            float share = Mathf.Clamp01((float)bestCount / total);
            LookOf(bestKind, share, out Color color, out float range);
            _candidates.Add(new Candidate { Key = CellKey(explorer, gu, gv), Position = ground + (up * LiftAboveGround), Color = color, Range = range });
        }

        private const int KindLava = 0;
        private const int KindCrystal = 1;
        private const int KindMycelium = 2;
        private const int KindClearing = 3;
        private const int KindCanopyGap = 4;

        private static int KindOf(SurfaceZone zone)
        {
            switch (zone)
            {
                case SurfaceZone.LavaGroove: return KindLava;
                case SurfaceZone.CrystalVein: return KindCrystal;
                case SurfaceZone.MyceliumFloor: return KindMycelium;
                case SurfaceZone.Clearing: return KindClearing;
                case SurfaceZone.Grove: return KindCanopyGap;
                default: return -1;
            }
        }

        // 종류별 빛. 구역이 넓을수록 조금 더 세고 넓다.
        private static void LookOf(int kind, float share, out Color color, out float range)
        {
            float grow = Mathf.Lerp(0.8f, 1.2f, Mathf.Clamp01(share * 2f));
            switch (kind)
            {
                case KindLava:
                    color = new Color(1.00f, 0.42f, 0.14f) * (2.6f * grow);
                    range = 8.5f * grow;
                    break;
                case KindCrystal:
                    color = new Color(0.62f, 0.48f, 1.00f) * (2.0f * grow);
                    range = 7.0f * grow;
                    break;
                case KindMycelium:
                    color = new Color(0.28f, 0.92f, 0.80f) * 1.5f;
                    range = 6.0f;
                    break;
                case KindCanopyGap:
                    // 빽빽한 숲 수관 틈으로 떨어지는 작은 햇살 웅덩이(연둣빛 섞인 따뜻한 빛).
                    color = new Color(1.00f, 0.94f, 0.66f) * 2.0f;
                    range = 4.5f;
                    break;
                default:
                    // 숲 공터: 수관 틈으로 떨어지는 햇살 웅덩이.
                    color = new Color(1.00f, 0.88f, 0.62f) * (2.4f * grow);
                    range = 7.0f * grow;
                    break;
            }
        }

        // 면과 격자 칸으로 광원을 구별한다(다른 면의 같은 칸 번호와 섞이지 않게).
        private static long CellKey(SlotExplorer explorer, int gu, int gv)
        {
            return ((long)explorer.StandingFace << 44) ^ ((long)(gu + 4096) << 22) ^ (long)(gv + 4096);
        }

        private static int FloorDiv(int a, int b)
        {
            return a >= 0 ? a / b : ((a + 1) / b) - 1;
        }

        private static int Hash(int x, int y)
        {
            unchecked
            {
                int h = (x * 73856093) ^ (y * 19349663);
                h ^= h >> 13;
                return h & 0x7fffffff;
            }
        }

        // 종류 5개짜리 작은 고정 배열(할당 없이 칸마다 센다).
        private struct KindTally
        {
            private float _a;
            private float _b;
            private float _c;
            private float _d;
            private float _e;

            public float this[int index]
            {
                get => index == 0 ? _a : index == 1 ? _b : index == 2 ? _c : index == 3 ? _d : _e;
                set
                {
                    switch (index)
                    {
                        case 0: _a = value; break;
                        case 1: _b = value; break;
                        case 2: _c = value; break;
                        case 3: _d = value; break;
                        default: _e = value; break;
                    }
                }
            }
        }
    }
}
