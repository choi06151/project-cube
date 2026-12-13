using System;
using System.Threading;

namespace CUBE.World
{
    /// <summary>
    /// 초원·숲의 작은 연못(디렉터 결정 2026-12-12: 가끔 있으면 좋겠다). 걸어 들어갈 수 있는 얕은 물이라 호수 얕은 물가와 같은 규칙만 받는다.
    /// 면을 격자로 나눠 칸마다 연못 하나를 둘지 정하고, 둘레가 평평하고 수레길이 없는 곳에만 고이게 한다.
    /// PROVISIONAL(확정 아님): 간격·확률·크기·평평함 문턱은 시험값이다.
    /// </summary>
    public sealed partial class TerrainField
    {
        private const int SaltPond = 62;

        // 격자 한 칸에 연못 하나까지. 연못과 물가는 칸 안에 들어가므로 한 점은 제 칸의 연못만 보면 된다.
        private const int PondSpacing = 120;
        private const int PondChancePermille = 360;
        private const int PondMinRadius = 7;
        private const int PondMaxRadius = 14;

        // 연못 둘레 표본의 높이 차가 이보다 크면 비탈이라 물이 고이지 않는다.
        private const int PondFlatness = 2;

        // 물가 띠(칸). 둑이 물보다 낮지 않게 이 띠는 수면 높이 아래로 내려가지 않는다.
        private const double PondShoreCells = 2.5;

        // 가운데의 조금 깊은 곳(여전히 얕은 물, 수심 2).
        private const double PondDeepReach = 0.55;

        private readonly object _pondLock = new object();
        private readonly PondPlan[][] _ponds = new PondPlan[FaceSlots.FaceCount][];

        // 표면 점의 연못 상태(LakeStateAt 과 같은 값): 1 = 마른 땅, 2 = 물가, 3 이상 = 2 + 수심.
        private int PondStateAt(Int3 point, int face)
        {
            PondPlan pond = PondAround(point, face);
            if (pond == null)
            {
                return LakeDryState;
            }

            double reach = PondReach(pond, point, face);
            return reach < PondDeepReach ? LakeShoreState + 2
                : reach < 1.0 ? LakeShoreState + 1
                : reach < 1.0 + (PondShoreCells / pond.Radius) ? LakeShoreState
                : LakeDryState;
        }

        // 표면 점이 연못이나 그 물가에 있으면 그 연못.
        private PondPlan PondOn(Int3 point)
        {
            int face = SurfaceFaceOf(point);
            return face >= 0 && HasPonds(face) ? PondAround(point, face) : null;
        }

        // 연못이 있는 면인가(초원·숲).
        private bool HasPonds(int face)
        {
            BiomeKind biome = _biomes.FaceBiomes[face];
            return biome == BiomeKind.Grass || biome == BiomeKind.Forest;
        }

        // 점이 든 격자 칸의 연못. 없으면 null.
        private PondPlan PondAround(Int3 point, int face)
        {
            int axis = face / 2;
            int gridU = Coordinate(point, (axis + 1) % 3) / PondSpacing;
            int gridV = Coordinate(point, (axis + 2) % 3) / PondSpacing;
            int count = WorldSize / PondSpacing;
            if (gridU >= count || gridV >= count)
            {
                return null;
            }

            PondPlan[] plans = PondPlansOf(face, count);
            PondPlan plan = plans[(gridU * count) + gridV];
            return plan.Exists ? plan : null;
        }

        // 연못 가운데에서의 거리(반지름 = 1). 물가가 둥근 원으로 굳지 않게 잔 노이즈로 휜다.
        private double PondReach(PondPlan pond, Int3 point, int face)
        {
            int axis = face / 2;
            double du = Coordinate(point, (axis + 1) % 3) - pond.U;
            double dv = Coordinate(point, (axis + 2) % 3) - pond.V;
            double along = ((du * pond.Cos) + (dv * pond.Sin)) / pond.Stretch;
            double across = ((dv * pond.Cos) - (du * pond.Sin)) * pond.Stretch;
            FacePosition(point, face, out double s, out double t);
            double wobble = Fractal(face, 12, WorldSize / 26.0, 2, s, t) * 0.25;
            return (Distance(along, across) / pond.Radius) + wobble;
        }

        // 지형 칸마다 불리는 핫패스라 만든 뒤에는 잠금 없이 읽는다. 만들 때만 잠그고, 다 채운 배열을 Volatile 로 내놓는다.
        private PondPlan[] PondPlansOf(int face, int count)
        {
            PondPlan[] ready = Volatile.Read(ref _ponds[face]);
            if (ready != null)
            {
                return ready;
            }

            lock (_pondLock)
            {
                if (_ponds[face] == null)
                {
                    var plans = new PondPlan[count * count];
                    for (int i = 0; i < plans.Length; i++)
                    {
                        plans[i] = CreatePondPlan(face, i / count, i % count);
                    }

                    Volatile.Write(ref _ponds[face], plans);
                }

                return _ponds[face];
            }
        }

        private PondPlan CreatePondPlan(int face, int gridU, int gridV)
        {
            var plan = new PondPlan();
            int channel = (face * 4096) + (gridU * 64) + gridV;
            if (Lattice(SaltPond, channel, 0, 0) % 1000 >= PondChancePermille)
            {
                return plan;
            }

            plan.Radius = PondMinRadius + (Lattice(SaltPond, channel, 1, 0) % (PondMaxRadius - PondMinRadius + 1));
            plan.Stretch = 1.0 + ((Lattice(SaltPond, channel, 2, 0) % 400) / 1000.0);
            double angle = (Lattice(SaltPond, channel, 3, 0) % 1000) / 1000.0 * Turn;
            plan.Cos = Math.Cos(angle);
            plan.Sin = Math.Sin(angle);

            // 늘린 반지름·노이즈·물가까지 칸 안에 들어가게 가운데를 둔다.
            int margin = (int)Math.Ceiling((plan.Radius * plan.Stretch * 1.5) + PondShoreCells + 2);
            int room = PondSpacing - (2 * margin);
            plan.U = (gridU * PondSpacing) + margin + (Lattice(SaltPond, channel, 4, 0) % room);
            plan.V = (gridV * PondSpacing) + margin + (Lattice(SaltPond, channel, 5, 0) % room);

            // 큰 면 모서리 가까이는 옆 면과 높이가 섞여 평평함을 믿을 수 없다.
            int edge = Math.Max(_featureScale / BlendDivisor, SlotSize / FaceBlendDivisor) + margin;
            if (plan.U < edge || plan.V < edge || plan.U > WorldSize - 1 - edge || plan.V > WorldSize - 1 - edge)
            {
                return plan;
            }

            // 가운데·안쪽 고리·둑 고리의 높이로 평평한지 보고, 수면은 가장 낮은 둑보다 한 칸 아래에 둔다.
            int lowest = int.MaxValue;
            int highest = int.MinValue;
            double bank = (plan.Radius * plan.Stretch) + PondShoreCells + 3;
            for (int ring = 0; ring < 3; ring++)
            {
                int spokes = ring == 0 ? 1 : ring == 1 ? 8 : 16;
                double reach = ring == 0 ? 0.0 : ring == 1 ? plan.Radius * 0.5 : bank;
                for (int k = 0; k < spokes; k++)
                {
                    double a = k * Turn / spokes;
                    Int3 here = FacePoint(face, plan.U + (int)Math.Round(reach * Math.Cos(a)), plan.V + (int)Math.Round(reach * Math.Sin(a)));
                    if (_biomes.FaceBiomes[face] == BiomeKind.Grass && CartPathWeight(here, face) > 0.0)
                    {
                        return plan;
                    }

                    int elevation = (int)Math.Round(ElevationOf(here));
                    lowest = Math.Min(lowest, elevation);
                    highest = Math.Max(highest, elevation);
                }
            }

            if (highest - lowest > PondFlatness)
            {
                return plan;
            }

            plan.Surface = lowest;
            plan.Exists = true;
            return plan;
        }

        // 한 연못의 위치·모양. 면 좌표(칸)다.
        private sealed class PondPlan
        {
            public bool Exists { get; set; }

            public int U { get; set; }

            public int V { get; set; }

            public double Radius { get; set; }

            public double Stretch { get; set; }

            public double Cos { get; set; }

            public double Sin { get; set; }

            /// <summary>수면 높이(<see cref="ElevationAt"/> 와 같은 단위).</summary>
            public int Surface { get; set; }
        }
    }
}
