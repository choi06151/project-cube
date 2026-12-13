using System;
using System.Collections.Generic;
using CUBE.Combat;
using UnityEngine;

namespace CUBE.CombatView
{
    /// <summary>
    /// 주무기와 누적 아이템이 남긴 것(<see cref="FieldArts.Zones"/>)을 그린다: 부채꼴·파문·줄기, 꽂아 둔 무기, 미끼·빛·표식·웅덩이.
    /// 판정은 하지 않는다. 구역마다 그림 몇 장을 빌려 쓰고 사라지면 돌려받는다.
    /// </summary>
    public sealed class WeaponZoneView
    {
        // PROVISIONAL(확정 아님)
        private const float GroundLift = 0.03f;
        private const float DepthLift = 0.8f;
        private const float LanternHeight = 1.5f;
        private const float MarkHeight = 1.15f;
        private const float ThreadHeight = 0.5f;
        private const float IconHeight = 0.4f;
        private const float DummyHeight = 0.65f;
        private const float DummyScale = 1.8f;
        private const int SnowflakeCount = 14;

        private readonly Transform _parent;
        private readonly Func<CombatVector, float> _groundAt;
        private readonly List<SpriteRenderer> _pool = new();
        private int _used;
        private Camera _camera;
        private Quaternion _view;

        /// <param name="groundAt">그 자리 땅 높이.</param>
        public WeaponZoneView(Transform parent, Func<CombatVector, float> groundAt)
        {
            _parent = parent;
            _groundAt = groundAt;
        }

        /// <summary>이번 프레임의 구역을 모두 다시 그린다.</summary>
        public void Render(IReadOnlyList<WeaponZone> zones, Camera camera)
        {
            _camera = camera;
            _view = camera.transform.rotation;
            _used = 0;
            for (int i = 0; i < zones.Count; i++)
            {
                Draw(zones[i]);
            }

            for (int i = _used; i < _pool.Count; i++)
            {
                _pool[i].enabled = false;
            }
        }

        /// <summary>그림을 모두 없앤다.</summary>
        public void Clear()
        {
            foreach (SpriteRenderer renderer in _pool)
            {
                if (renderer != null)
                {
                    UnityEngine.Object.Destroy(renderer.gameObject);
                }
            }

            _pool.Clear();
        }

        private void Draw(WeaponZone zone)
        {
            Color color = zone.ItemId != null ? ItemZoneArt.ColorOf(zone.ItemId) : WeaponVisualCatalog.ColorOf(zone.Weapon);
            float fade = Mathf.Clamp01(zone.Remaining * 2f);
            float beat = Mathf.Repeat(Time.time * 1.6f, 1f);
            switch (zone.Kind)
            {
                case WeaponZoneKind.Slash:
                    Facing(PixelShapes.Fan(zone.Radius, zone.HalfAngleDegrees), zone.Position, zone.Direction, Faded(color, 1f - zone.Progress), 4);
                    break;
                case WeaponZoneKind.EchoMark:
                    // 모래가 떨어질수록 자국이 짙어져 다음 베기가 언제인지 보인다.
                    Facing(
                        PixelShapes.Fan(zone.Radius, zone.HalfAngleDegrees), zone.Position, zone.Direction,
                        Faded(color, 0.25f + (0.55f * zone.Progress)), 3);
                    break;
                case WeaponZoneKind.Ripple:
                    float grown = 1f - ((1f - zone.Progress) * (1f - zone.Progress));
                    Flat(PixelShapes.Ring(zone.Radius * Mathf.Max(0.12f, grown), 4), zone.Position, Faded(color, 1f - zone.Progress), 4);
                    Flat(PixelShapes.Ring(zone.Radius * Mathf.Max(0.1f, grown * 0.6f), 2), zone.Position, Faded(color, 0.7f * (1f - zone.Progress)), 4);
                    break;
                case WeaponZoneKind.Beam:
                    float width = Mathf.Max(0.07f, zone.Radius * 2f * (1f - zone.Progress));
                    GroundLine(zone.Position, zone.End, width, Faded(color, 0.5f * (1f - zone.Progress)), 4);
                    GroundLine(zone.Position, zone.End, width * 0.2f, Color.Lerp(color, Color.white, 0.6f), 5);
                    break;
                case WeaponZoneKind.Furrow:
                    GroundLine(zone.Position, zone.End, 0.2f, Faded(new Color(0.36f, 0.24f, 0.14f), fade), 2);
                    GroundLine(zone.Position, zone.End, 0.07f, Faded(color, fade), 3);
                    break;
                case WeaponZoneKind.GrowthRing:
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, fade), 3);
                    Flat(PixelShapes.Ring(zone.Radius * 0.66f, 2), zone.Position, Faded(color, 0.8f * fade), 3);
                    Flat(PixelShapes.Ring(zone.Radius * 0.33f, 2), zone.Position, Faded(color, 0.6f * fade), 3);
                    break;
                case WeaponZoneKind.Blizzard:
                    DrawBlizzard(zone, color, fade);
                    break;
                case WeaponZoneKind.Anchor:
                    ThreadLine(zone.Position, zone.End, 0.2f, ThreadHeight, color, 2f);
                    Standing(zone, 0f, 0.35f);
                    break;
                case WeaponZoneKind.SeaAnchor:
                    // 꽂힌 닻: 손까지 이어진 사슬과 둘레의 물 고리.
                    ThreadLine(zone.Position, zone.End, 0.2f, ThreadHeight, new Color(0.35f, 0.38f, 0.42f), 2f);
                    Flat(PixelShapes.Ring(1f + (0.2f * beat), 2), zone.Position, Faded(new Color(0.45f, 0.75f, 1f), 0.8f * fade), 3);
                    Standing(zone, 0f, 0.35f);
                    break;
                case WeaponZoneKind.SandSoldier when zone.Weapon != null && zone.Weapon.Id == "W053":
                    // 버섯 병사(환각 피리): 하얀 대에 붉은 갓.
                    Flat(PixelShapes.Ring(0.45f, 2), zone.Position, Faded(new Color(0.85f, 0.5f, 0.9f), 0.8f * fade), 3);
                    Upright(PixelShapes.Ball(12), zone.Position, 0.3f, Faded(new Color(0.95f, 0.9f, 0.8f), fade), 0f);
                    Upright(PixelShapes.Ball(18), zone.Position, 0.7f, Faded(new Color(0.85f, 0.2f, 0.25f), fade), 0f);
                    break;
                case WeaponZoneKind.SporeCloud:
                    // 포자 구름: 숨 쉬듯 일렁이는 연보랏빛 원판과 테두리.
                    Flat(PixelShapes.Disc(zone.Radius), zone.Position, Faded(new Color(0.7f, 0.55f, 0.85f), (0.35f + (0.15f * beat)) * fade), 2);
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(new Color(0.85f, 0.75f, 0.95f), 0.7f * fade), 3);
                    break;
                case WeaponZoneKind.Mushroom:
                    // 자라는 버섯: 시간이 갈수록 부풀다가 터진다.
                    float swell = 0.7f + (0.3f * beat);
                    Flat(PixelShapes.Ring(0.5f, 2), zone.Position, Faded(new Color(0.6f, 0.9f, 0.4f), 0.8f), 3);
                    Upright(PixelShapes.Ball(10), zone.Position, 0.25f, new Color(0.92f, 0.88f, 0.78f), 0f);
                    Upright(PixelShapes.Ball(18), zone.Position, 0.55f, new Color(0.55f, 0.85f, 0.35f), 0f).transform.localScale = Vector3.one * swell;
                    break;
                case WeaponZoneKind.SandSoldier:
                    // 모래 병사: 발밑 모래 고리와 서 있는 모래빛 몸(머리·몸통).
                    Flat(PixelShapes.Ring(0.45f, 2), zone.Position, Faded(new Color(0.95f, 0.8f, 0.45f), 0.8f * fade), 3);
                    Upright(PixelShapes.Ball(15), zone.Position, 0.35f, Faded(new Color(0.78f, 0.62f, 0.32f), fade), 0f);
                    Upright(PixelShapes.Ball(10), zone.Position, 0.75f, Faded(new Color(0.9f, 0.76f, 0.45f), fade), 0f);
                    break;
                case WeaponZoneKind.Whirlpool:
                    // 소용돌이: 짙은 물 원판 위에서 고리가 안쪽으로 줄어든다.
                    Flat(PixelShapes.Disc(zone.Radius), zone.Position, Faded(new Color(0.2f, 0.5f, 0.9f), 0.75f * fade), 2);
                    Flat(PixelShapes.Ring(zone.Radius * (1f - beat), 2), zone.Position, Faded(new Color(0.75f, 0.92f, 1f), fade), 3);
                    break;
                case WeaponZoneKind.EmberPool:
                    Flat(PixelShapes.Glow(zone.Radius * Flicker()), zone.Position, Faded(color, fade), 2);
                    Standing(zone, 0f, 0.3f);
                    break;
                case WeaponZoneKind.LightPool:
                    Flat(PixelShapes.Glow(zone.Radius * Flicker()), zone.Position, Faded(color, fade), 2);

                    // 갓이 뒤집혀 놓인다.
                    Standing(zone, 180f, 0.25f);
                    break;
                case WeaponZoneKind.Lantern:
                    Flat(PixelShapes.Glow(zone.Radius * Flicker()), zone.Position, Faded(color, fade), 2);
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, 0.5f * fade), 3);
                    Standing(zone, 0f, LanternHeight + (0.1f * Mathf.Sin(Time.time * 3f)));
                    break;
                case WeaponZoneKind.Decoy:
                    Flat(PixelShapes.Ring(0.25f + (beat * 0.9f), 2), zone.Position, Faded(color, (1f - beat) * fade), 3);
                    if (zone.ItemId != null)
                    {
                        Icon(zone, IconHeight, fade);
                    }
                    else if (zone.Weapon.EffectKind == WeaponEffectKind.PeckingBolt)
                    {
                        Upright(PixelShapes.Bolt(13, 3), zone.Position, 0.45f + (0.06f * Mathf.Abs(Mathf.Sin(Time.time * 18f))), color, -90f);
                    }
                    else if (zone.IsResting)
                    {
                        Standing(zone, 0f, 0.35f);
                    }

                    break;
                case WeaponZoneKind.Pool:
                    Flat(PixelShapes.Disc(zone.Radius), zone.Position, Faded(color, 0.75f * fade), 2);
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, 0.8f * fade), 3);
                    break;
                case WeaponZoneKind.Seed:
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, fade), 3);
                    Icon(zone, IconHeight * 0.6f, fade);
                    break;
                case WeaponZoneKind.Orb:
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, (0.4f + (0.4f * beat)) * fade), 3);
                    float lift = IconHeight + (0.06f * Mathf.Sin(Time.time * 4f));
                    Upright(PixelShapes.Ball(13), zone.Position, lift, Faded(Color.Lerp(color, Color.black, 0.45f), fade), 0f);
                    Upright(PixelShapes.Ball(11), zone.Position, lift, Faded(color, fade), 0f);
                    Upright(PixelShapes.Ball(3), zone.Position, lift + 0.06f, Faded(Color.white, fade), 0f);
                    break;
                case WeaponZoneKind.Dummy:
                    Flat(PixelShapes.Ring(0.25f + (beat * 0.9f), 2), zone.Position, Faded(color, (1f - beat) * fade), 3);
                    Icon(zone, DummyHeight, fade, DummyScale);
                    break;
                case WeaponZoneKind.Coin:
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, fade), 3);
                    Icon(zone, IconHeight * 0.6f, fade);
                    break;
                case WeaponZoneKind.Tag:
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, fade), 3);
                    break;
                case WeaponZoneKind.Crystal:
                    // 큰 수정(공명 대검)은 반경만큼 키운다.
                    float crystalScale = Mathf.Max(1f, zone.Radius / 0.3f);
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, fade), 3);
                    Upright(PixelShapes.Bolt(18, 7), zone.Position, 0.4f * crystalScale, color, 90f).transform.localScale = Vector3.one * crystalScale;
                    Upright(PixelShapes.Bolt(10, 3), zone.Position, 0.42f * crystalScale, Color.white, 90f).transform.localScale = Vector3.one * crystalScale;
                    break;
                case WeaponZoneKind.Puffball:
                    int size = 17 + (2 * Mathf.RoundToInt(1f + Mathf.Sin(Time.time * 4f)));
                    Upright(PixelShapes.Ball(size + 2), zone.Position, 0.35f, new Color(0.45f, 0.34f, 0.30f), 0f);
                    Upright(PixelShapes.Ball(size), zone.Position, 0.35f, color, 0f);
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, 0.6f * fade), 3);
                    break;
                case WeaponZoneKind.IceTrail:
                    Flat(PixelShapes.Disc(zone.Radius), zone.Position, Faded(new Color(0.75f, 0.92f, 1f), 0.55f * fade), 2);
                    break;
                case WeaponZoneKind.LavaPool:
                    // 용암: 검붉은 바닥에 숨 쉬듯 밝아지는 주황 테두리.
                    // 바닥 스프라이트는 장면 조명을 받아 어두워지므로 거의 불투명하게 칠하고, 가운데에 밝은 심을 둔다.
                    Flat(PixelShapes.Disc(zone.Radius), zone.Position, Faded(new Color(1f, 0.36f, 0.08f), 0.9f * fade), 2);
                    Flat(PixelShapes.Disc(zone.Radius * 0.55f), zone.Position, Faded(new Color(1f, 0.85f, 0.3f), (0.6f + (0.4f * beat)) * fade), 2);
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(new Color(1f, 0.55f, 0.15f), (0.6f + (0.4f * beat)) * fade), 3);
                    break;
                case WeaponZoneKind.HuntMark:
                    // 사냥 표식: 발밑 고리와 머리 위에서 깜박이는 점.
                    Flat(PixelShapes.Ring(0.5f, 2), zone.Position, Faded(color, fade), 3);
                    Upright(PixelShapes.Ball(5), zone.Position, MarkHeight, Faded(Color.Lerp(color, Color.white, 0.4f), 0.5f + (0.5f * beat)), 0f);
                    break;
                case WeaponZoneKind.Thorns:
                    Flat(PixelShapes.Disc(zone.Radius), zone.Position, Faded(new Color(0.16f, 0.32f, 0.12f), 0.6f * fade), 2);
                    Flat(PixelShapes.Ring(zone.Radius, 2), zone.Position, Faded(color, 0.9f * fade), 3);
                    break;
                case WeaponZoneKind.SporeMark:
                    Flat(PixelShapes.Ring(0.5f, 2), zone.Position, Faded(color, fade), 3);
                    Upright(PixelShapes.Ball(7), zone.Position, MarkHeight + (0.06f * Mathf.Sin(Time.time * 6f)), color, 0f);
                    break;
                case WeaponZoneKind.Thread:
                    Flat(PixelShapes.Ring(0.45f, 2), zone.Position, Faded(color, fade), 3);
                    if (zone.SecondTargetId >= 0)
                    {
                        Flat(PixelShapes.Ring(0.45f, 2), zone.End, Faded(color, fade), 3);
                        ThreadLine(zone.Position, zone.End, ThreadHeight, ThreadHeight, color, 2f);
                    }

                    break;
            }
        }

        private void DrawBlizzard(WeaponZone zone, Color color, float fade)
        {
            Flat(PixelShapes.Disc(zone.Radius), zone.Position, Faded(color, 0.7f * fade), 2);
            Standing(zone, 0f, 0.45f);

            // 눈발은 깃발이 펄럭이는 쪽(뽑을 때 눈이 무너질 방향)으로 흐른다.
            var side = new CombatVector(-zone.Direction.Z, zone.Direction.X);
            for (int i = 0; i < SnowflakeCount; i++)
            {
                float lane = (((i * 0.618f) % 1f) * 2f) - 1f;
                float along = (Mathf.Repeat((Time.time * 0.7f) + (i * 0.37f), 1f) * 2f) - 1f;
                float reach = Mathf.Sqrt(1f - (lane * lane)) * zone.Radius;
                CombatVector spot = zone.Position + (side * (lane * zone.Radius)) + (zone.Direction * (along * reach));
                Upright(PixelShapes.Ball(3), spot, 0.35f + (0.5f * ((i * 0.41f) % 1f)), Faded(Color.white, fade), 0f);
            }
        }

        private static float Flicker() => 0.94f + (0.06f * Mathf.Sin(Time.time * 7f));

        private static Color Faded(Color color, float alpha) => new(color.r, color.g, color.b, Mathf.Clamp01(alpha));

        private Vector3 Ground(CombatVector point) => new(point.X, _groundAt(point), point.Z);

        // 땅에 눕힌 그림.
        private void Flat(Sprite sprite, CombatVector at, Color color, int layer)
        {
            Facing(sprite, at, new CombatVector(0f, 1f), color, layer);
        }

        // 땅에 눕히고 그림 위쪽이 direction 을 보게 돌린다.
        private void Facing(Sprite sprite, CombatVector at, CombatVector direction, Color color, int layer)
        {
            SpriteRenderer renderer = Borrow(sprite, color, GroundSorting.GroundLayer + layer);
            renderer.transform.SetPositionAndRotation(
                Ground(at) + (Vector3.up * GroundLift),
                Quaternion.LookRotation(Vector3.down, new Vector3(direction.X, 0f, direction.Z)));
        }

        private void GroundLine(CombatVector from, CombatVector to, float width, Color color, int layer)
        {
            Vector3 a = Ground(from);
            Vector3 b = Ground(to);
            Vector3 along = b - a;
            along.y = 0f;
            if (along.sqrMagnitude < 0.0001f)
            {
                return;
            }

            SpriteRenderer renderer = Borrow(PixelShapes.Dot(), color, GroundSorting.GroundLayer + layer);
            renderer.transform.SetPositionAndRotation(
                ((a + b) * 0.5f) + (Vector3.up * GroundLift), Quaternion.LookRotation(Vector3.down, along.normalized));
            renderer.transform.localScale = new Vector3(width, along.magnitude, 1f) * WeaponVisualCatalog.PixelsPerUnit;
        }

        // 공중에 팽팽하게 걸린 줄.
        private void ThreadLine(CombatVector from, CombatVector to, float fromHeight, float toHeight, Color color, float pixels)
        {
            Vector3 toward = _view * (Vector3.back * DepthLift);
            Vector3 a = Ground(from) + (Vector3.up * fromHeight) + toward;
            Vector3 b = Ground(to) + (Vector3.up * toHeight) + toward;
            SpriteRenderer renderer = Borrow(PixelShapes.Dot(), color, GroundSorting.Order(Ground(from), _camera) + 1);
            PlayerProjectileView.StretchBetween(renderer, a, b, _view, pixels / WeaponVisualCatalog.PixelsPerUnit);
        }

        // 땅에 꽂히거나 떠 있는 무기 원화.
        private void Standing(WeaponZone zone, float turn, float height)
        {
            WeaponHold hold = WeaponHoldCatalog.Of(zone.Weapon);
            float degrees = hold.Style == WeaponHoldStyle.Swing ? 90f : hold.AxisDegrees + turn;
            Sprite sprite = hold.Style == WeaponHoldStyle.Swing || turn != 0f
                ? RotatedWeaponSprites.Get(zone.Weapon, degrees, false)
                : WeaponVisualCatalog.IconOf(zone.Weapon);
            Upright(sprite, zone.Position, height, Color.white, 0f);
        }

        private void Icon(WeaponZone zone, float height, float fade, float scale = 1f)
        {
            Upright(ItemZoneArt.IconOf(zone.ItemId), zone.Position, height, Faded(Color.white, fade), 0f);
            _pool[_used - 1].transform.localScale = Vector3.one * scale;
        }

        // 화면을 보고 선 그림.
        private SpriteRenderer Upright(Sprite sprite, CombatVector at, float height, Color color, float degrees)
        {
            Vector3 ground = Ground(at);
            SpriteRenderer renderer = Borrow(sprite, color, GroundSorting.Order(ground, _camera));
            renderer.transform.SetPositionAndRotation(
                ground + (Vector3.up * height) + (_view * (Vector3.back * DepthLift)), _view * Quaternion.Euler(0f, 0f, degrees));
            return renderer;
        }

        private SpriteRenderer Borrow(Sprite sprite, Color color, int order)
        {
            if (_used == _pool.Count)
            {
                var child = new GameObject("WeaponZone");
                child.transform.SetParent(_parent, false);
                _pool.Add(child.AddComponent<SpriteRenderer>());
            }

            SpriteRenderer renderer = _pool[_used++];
            renderer.enabled = true;
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = order;
            renderer.transform.localScale = Vector3.one;
            return renderer;
        }
    }
}
