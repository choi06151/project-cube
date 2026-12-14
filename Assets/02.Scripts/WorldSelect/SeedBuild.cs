using System;
using System.Threading.Tasks;
using CUBE.World;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 새 시드의 지형·날씨·시그니처 건물과(렌더러가 있으면) 슬롯 메시 자료를 작업 스레드에서 계산한다.
    /// 처음 지형을 읽는 계산이 새 시드 시간(약 1초)의 대부분이라 메인 스레드에서 하면 화면이 그만큼 멈춘다.
    /// Unity 객체를 만지지 않으므로 작업 스레드에서 돌려도 안전하다. 결과는 같은 시드에서 항상 같다.
    /// </summary>
    internal sealed class SeedBuild
    {
        private Task _task;

        private SeedBuild(int seed)
        {
            Seed = seed;
        }

        public int Seed { get; }

        public RunLayout Layout { get; private set; }

        public TerrainField Terrain { get; private set; }

        public WeatherMap Weather { get; private set; }

        public SignatureBuildingPlan Buildings { get; private set; }

        /// <summary>렌더러를 주고 시작했을 때만 채워진다.</summary>
        public CubeTerrainRenderer.PreparedBuild Geometry { get; private set; }

        /// <summary>계산이 끝났는가(실패해도 true. 실패는 <see cref="Result"/> 가 던진다).</summary>
        public bool IsDone => _task.IsCompleted;

        /// <summary>작업을 시작한다. renderer 가 null 이면 슬롯 메시 자료는 나중에 메인 스레드가 만든다.</summary>
        public static SeedBuild Begin(int seed, bool scrambledStart, int slotCells, CubeTerrainRenderer renderer)
        {
            var build = new SeedBuild(seed);
            build._task = Task.Run(() => build.Compute(scrambledStart, slotCells, renderer));
            return build;
        }

        /// <summary>끝날 때까지 기다린 뒤 결과를 돌려준다. 계산이 실패했으면 그 예외를 그대로 던진다.</summary>
        public SeedBuild Result()
        {
            try
            {
                _task.GetAwaiter().GetResult();
            }
            catch (AggregateException exception)
            {
                throw exception.InnerException ?? exception;
            }

            return this;
        }

        private void Compute(bool scrambledStart, int slotCells, CubeTerrainRenderer renderer)
        {
            RunLayout layout = scrambledStart ? RunLayout.ForSeed(Seed) : RunLayout.CompletedForSeed(Seed);
            BiomeMap biomes = layout.Biomes;
            var terrain = new TerrainField(Seed, slotCells, biomes);
            WeatherMap weather = WeatherMap.ForSeed(Seed);
            SignatureBuildingPlan buildings = SignatureBuildingPlan.ForTerrain(terrain, biomes);
            CubeTerrainRenderer.PreparedBuild geometry = renderer?.Prepare(terrain, biomes, buildings);

            // 작업이 끝난 뒤에만 읽으므로(IsDone/Result) 여기서 한꺼번에 채워도 된다.
            Layout = layout;
            Terrain = terrain;
            Weather = weather;
            Buildings = buildings;
            Geometry = geometry;
        }
    }
}
