using System;

namespace CUBE.World
{
    /// <summary>
    /// 복셀 면 꼭짓점 앰비언트 오클루전(순수 계산). 면 바깥 공기 층에서 꼭짓점 둘레 세 칸(옆 둘, 모서리 하나)이 막힌 정도로 0~3 단계를 정한다.
    /// 네 꼭짓점 값은 2비트씩 8비트 서명 하나로 묶여 병합 키에 실린다. 서명이 같은 이웃 면만 합쳐지므로 열린 평지는 그대로 크게 합쳐진다.
    /// PROVISIONAL(확정 아님): 단계 수와 규칙(고전 0~3)은 시험값이다.
    /// </summary>
    public static class VoxelAmbientOcclusion
    {
        /// <summary>한 꼭짓점의 어두움 단계(0 = 열림 ~ 3 = 가장 어두움). 옆 둘이 모두 막히면 모서리 칸과 무관하게 3 이다.</summary>
        public static int CornerLevel(bool side1, bool side2, bool corner)
        {
            if (side1 && side2)
            {
                return 3;
            }

            return (side1 ? 1 : 0) + (side2 ? 1 : 0) + (corner ? 1 : 0);
        }

        /// <summary>면의 두 접선 축. 메시 생성(AddVoxelRect)이 쓰는 폭 축 a·높이 축 b 와 같다: ±X 는 (Y, Z), ±Y 는 (X, Z), ±Z 는 (X, Y).</summary>
        public static void Axes(VoxelFaceDirection direction, out Int3 a, out Int3 b)
        {
            switch (direction)
            {
                case VoxelFaceDirection.PosX:
                case VoxelFaceDirection.NegX:
                    a = new Int3(0, 1, 0);
                    b = new Int3(0, 0, 1);
                    break;
                case VoxelFaceDirection.PosY:
                case VoxelFaceDirection.NegY:
                    a = new Int3(1, 0, 0);
                    b = new Int3(0, 0, 1);
                    break;
                default:
                    a = new Int3(1, 0, 0);
                    b = new Int3(0, 1, 0);
                    break;
            }
        }

        /// <summary>
        /// 고체 칸 (x, y, z) 의 한 면의 네 꼭짓점 AO 를 8비트 서명으로 돌려준다.
        /// 비트 배치: (a-, b-) 0~1, (a+, b-) 2~3, (a+, b+) 4~5, (a-, b+) 6~7.
        /// </summary>
        public static int Signature(Func<int, int, int, bool> isSolid, int x, int y, int z, VoxelFaceDirection direction)
        {
            if (isSolid == null)
            {
                throw new ArgumentNullException(nameof(isSolid));
            }

            Int3 n = VoxelFaceMesher.Normal(direction);
            Axes(direction, out Int3 a, out Int3 b);
            int ox = x + n.X;
            int oy = y + n.Y;
            int oz = z + n.Z;

            int Level(int sa, int sb)
            {
                bool side1 = isSolid(ox + (a.X * sa), oy + (a.Y * sa), oz + (a.Z * sa));
                bool side2 = isSolid(ox + (b.X * sb), oy + (b.Y * sb), oz + (b.Z * sb));
                bool corner = isSolid(ox + (a.X * sa) + (b.X * sb), oy + (a.Y * sa) + (b.Y * sb), oz + (a.Z * sa) + (b.Z * sb));
                return CornerLevel(side1, side2, corner);
            }

            return Level(-1, -1) | (Level(1, -1) << 2) | (Level(1, 1) << 4) | (Level(-1, 1) << 6);
        }

        /// <summary>서명에서 한 꼭짓점의 단계를 읽는다.</summary>
        public static int CornerOf(int signature, bool aPlus, bool bPlus)
        {
            int slot = aPlus ? (bPlus ? 2 : 1) : (bPlus ? 3 : 0);
            return (signature >> (slot * 2)) & 3;
        }

        /// <summary>네 꼭짓점이 모두 같은 단계인가(같으면 면이 몇 칸으로 합쳐져도 보간이 맞다).</summary>
        public static bool IsUniform(int signature)
        {
            int first = signature & 3;
            return ((signature >> 2) & 3) == first && ((signature >> 4) & 3) == first && ((signature >> 6) & 3) == first;
        }
    }
}
