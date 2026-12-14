using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 화면 규모 지형물(<see cref="GroundFeatures"/>: 돌출 암반·바위 능선·분지·도랑)을 면에 얹는 연결부. 계산은 순수 클래스가 하고,
    /// 여기서는 지형물을 놓지 말아야 할 열(물·구역·굴 입구·건물 자리)과 군계를 알려 준다. 높이는 읽는 높이 필터가 더한다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 시그니처 건물 자리 둘레(블록 반경 제곱)에는 지형물을 놓지 않는다. 건물이 비탈·절벽 위에 걸치지 않게 한다. PROVISIONAL(확정 아님).
        private const int FeatureBuildingKeepOutSquared = 34 * 34;

        private static readonly ConditionalWeakTable<TerrainField, SignatureBuildingPlan> BuildingPlans = new();

        private GroundFeatures _features;
        private List<Vector2Int> _reservedColumns;
        private IReadOnlyList<GroundFeature> _placedFeatures;

        /// <summary>
        /// 이 면에 놓인 화면 규모 지형물 목록(지도 표시용). 높이 필터가 아직 없거나 시안을 끈 면은 빈 목록이다.
        /// 처음 부를 때 면 전체를 한 번 훑으므로 지도를 열 때만 부른다.
        /// </summary>
        public IReadOnlyList<GroundFeature> PlacedFeatures()
        {
            if (_features == null)
            {
                return Array.Empty<GroundFeature>();
            }

            _placedFeatures ??= _features.AcceptedFeatures(0, 0, _surface.Width, _surface.Width);
            return _placedFeatures;
        }

        private GroundFeatures BuildGroundFeatures(Func<int, int, int> baseAt)
        {
            int seed = unchecked(ReliefSeed() ^ 0x2F6B1A93);
            _placedFeatures = null;
            _features = new GroundFeatures(seed, _surface.Width, FeatureBiomeAt, IsFeatureBlocked, baseAt);
            return _features;
        }

        private BiomeKind FeatureBiomeAt(int u, int v)
        {
            return _biomes == null ? BiomeKind.Grass : SlotBiomeAt(_surface.SourceColumn(u, v));
        }

        // 지형물을 놓지 않는 열: 오르내림 제외 열 + 매끈한 얼음판·사구 미끄럼면(발밑 기믹이 평평해야 한다) + 건물 자리 둘레.
        private bool IsFeatureBlocked(int u, int v)
        {
            if (IsSwellExcluded(u, v))
            {
                return true;
            }

            SurfaceZone zone = _surface.ZoneAt(u, v);
            return zone == SurfaceZone.SmoothIce || zone == SurfaceZone.DuneSlip || NearReservedSite(u, v);
        }

        private bool NearReservedSite(int u, int v)
        {
            _reservedColumns ??= FindReservedColumns();
            for (int i = 0; i < _reservedColumns.Count; i++)
            {
                int du = _reservedColumns[i].x - u;
                int dv = _reservedColumns[i].y - v;
                if ((du * du) + (dv * dv) <= FeatureBuildingKeepOutSquared)
                {
                    return true;
                }
            }

            return false;
        }

        private List<Vector2Int> FindReservedColumns()
        {
            var columns = new List<Vector2Int>();
            if (_biomes == null)
            {
                return columns;
            }

            SignatureBuildingPlan plan = BuildingPlans.GetValue(_surface.Terrain, terrain => SignatureBuildingPlan.ForTerrain(terrain, _biomes));
            foreach (SignatureBuildingSpot spot in plan.Buildings)
            {
                if (_surface.TryTopColumnOfSource(spot.SourceCell, out int u, out int v))
                {
                    columns.Add(new Vector2Int(u, v));
                }
            }

            return columns;
        }
    }
}
