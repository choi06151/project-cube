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
        private readonly List<GroundFeature> _placedFeatures = new();
        private int _featureScanNext;
        private bool _featureScanDone;

        /// <summary>
        /// 이 면에 놓인 화면 규모 지형물 목록(지도 표시용). <see cref="StepFeatureScan"/>이 채우는 중이면 지금까지 찾은 것만 담긴다.
        /// 높이 필터가 아직 없거나 시안을 끈 면은 빈 목록이다.
        /// </summary>
        public IReadOnlyList<GroundFeature> PlacedFeatures()
        {
            return _placedFeatures;
        }

        /// <summary>
        /// 면 전체 지형물 훑기를 budgetMs 만큼 이어 한다(처음 읽는 칸이 비싸 한 번에 하면 십수 초 멈춘다). 다 끝났으면 true.
        /// </summary>
        public bool StepFeatureScan(float budgetMs)
        {
            if (_featureScanDone || _features == null)
            {
                return true;
            }

            int perSide = (_surface.Width + GroundFeatures.CellSize - 1) / GroundFeatures.CellSize;
            long limit = (long)(budgetMs * System.Diagnostics.Stopwatch.Frequency / 1000f);
            long start = System.Diagnostics.Stopwatch.GetTimestamp();
            while (_featureScanNext < perSide * perSide)
            {
                int cu = _featureScanNext % perSide;
                int cv = _featureScanNext / perSide;
                _featureScanNext++;
                int size = GroundFeatures.CellSize;
                _placedFeatures.AddRange(_features.AcceptedFeatures(cu * size, cv * size, size, size));
                if (System.Diagnostics.Stopwatch.GetTimestamp() - start > limit)
                {
                    return false;
                }
            }

            _featureScanDone = true;
            return true;
        }

        private GroundFeatures BuildGroundFeatures(Func<int, int, int> baseAt)
        {
            int seed = unchecked(ReliefSeed() ^ 0x2F6B1A93);
            _placedFeatures.Clear();
            _featureScanNext = 0;
            _featureScanDone = false;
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
