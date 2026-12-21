using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 호수 바닥 수초(디렉터 요청 2026-12-19): 파낸 호수 바닥 칸 위에 수초 다발을 군데군데 세운다.
    /// 소품은 화면 전용 메시로만 더하고 충돌에는 넣지 않는다. PROVISIONAL(확정 아님): 확률·크기·색은 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 바닥 칸 하나가 1000 중 이 값 미만이면 수초 다발이 선다.
        private const int LakeKelpChance = 150;

        private void AddVoxelLakeKelp(MeshBuilder builder, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward)
        {
            var basis = new MeshBasis(frameRight, frameUp, frameForward);
            for (int q = 0; q < _voxelQuads.Count; q++)
            {
                VoxelQuad quad = _voxelQuads[q];
                Int3 n = VoxelFaceMesher.Normal(quad.Direction);
                if (Vector3.Dot(new Vector3(n.X, n.Y, n.Z), frameUp) < 0.9f)
                {
                    continue; // 위를 향한 면(바닥)만
                }

                Int3 axisA = n.Y != 0 ? new Int3(1, 0, 0) : n.X != 0 ? new Int3(0, 1, 0) : new Int3(1, 0, 0);
                Int3 axisB = n.Y != 0 ? new Int3(0, 0, 1) : n.Z != 0 ? new Int3(0, 1, 0) : new Int3(0, 0, 1);
                for (int i = 0; i < quad.Width; i++)
                {
                    for (int j = 0; j < quad.Height; j++)
                    {
                        var cell = new Int3(
                            quad.Cell.X + (axisA.X * i) + (axisB.X * j),
                            quad.Cell.Y + (axisA.Y * i) + (axisB.Y * j),
                            quad.Cell.Z + (axisA.Z * i) + (axisB.Z * j));
                        if (Hash(cell, 91) % 1000 >= LakeKelpChance
                            || !_surface.IsLakeCarvedCell(new Int3(cell.X + n.X, cell.Y + n.Y, cell.Z + n.Z), out _))
                        {
                            continue;
                        }

                        var normal = new Vector3(n.X, n.Y, n.Z);
                        Vector3 point = new Vector3(cell.X - offset, cell.Y - offset, cell.Z - offset) + (normal * 0.5f);
                        BuildLakeKelp(new DecorSpot(builder, point, basis), Hash(cell, 93));
                    }
                }
            }
        }

        // 가는 줄기 셋(키가 다르다)과 끝의 밝은 잎. 칸 안에서 위치만 살짝 흔든다.
        private static void BuildLakeKelp(DecorSpot s, int variant)
        {
            float jx = Jitter(variant, 3);
            float jz = Jitter(variant, 6);
            float tall = 0.75f + (((variant >> 9) & 3) * 0.2f);
            s.Box(jx, 0f, jz, 0.14f, tall, 0.14f, PropColor.SedgeGreen);
            s.Box(jx, tall, jz, 0.20f, 0.16f, 0.20f, PropColor.PadGreen);
            s.Box(jx + 0.28f, 0f, jz - 0.12f, 0.12f, tall * 0.7f, 0.12f, PropColor.SedgeGreen);
            s.Box(jx + 0.28f, tall * 0.7f, jz - 0.12f, 0.17f, 0.14f, 0.17f, PropColor.PadGreen);
            s.Box(jx - 0.24f, 0f, jz + 0.16f, 0.12f, tall * 0.5f, 0.12f, PropColor.SedgeGreen);
            s.Box(jx - 0.24f, tall * 0.5f, jz + 0.16f, 0.17f, 0.12f, 0.17f, PropColor.PadGreen);
        }
    }
}
