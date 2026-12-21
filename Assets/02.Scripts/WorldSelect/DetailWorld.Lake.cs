using System.Collections.Generic;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 호수 깊이 표현(디렉터 요청 2026-12-19): 화면에서만 호수 바닥을 파내고, 원래 수면 높이에 반투명 물 면을 별도 메시로 얹는다.
    /// 충돌은 그대로라 몸은 수면에 뜬다. PROVISIONAL(확정 아님): 투명도·바닥 어둡기는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // PROVISIONAL(확정 아님): 물 면 투명도(얕음/깊음).
        private const float LakeWaterAlphaShallow = 0.50f;
        private const float LakeWaterAlphaDeep = 0.56f;
        private const float LakeBedDarken = 0.78f;

        private readonly MeshBuilder _voxelWaterBuilder = new(ExtendedPaletteCount);
        private readonly List<int> _voxelWaterUsed = new();
        private readonly Dictionary<Material, Material> _voxelWaterMaterials = new();
        private readonly Dictionary<Material, Material> _voxelBedMaterials = new();

        // 호수 재질 사본은 구획이 공유하므로 월드를 닫을 때 한 번에 지운다.
        private void ReleaseLakeMaterials()
        {
            foreach (Material copy in _voxelWaterMaterials.Values)
            {
                UnityEngine.Object.Destroy(copy);
            }

            foreach (Material copy in _voxelBedMaterials.Values)
            {
                UnityEngine.Object.Destroy(copy);
            }

            _voxelWaterMaterials.Clear();
            _voxelBedMaterials.Clear();
        }

        // 깊은 호수 바닥 재질: 깊은 물색 재질의 사본을 어둡게 해 깊이가 더 읽히게 한다.
        private Material LakeBedMaterial(Material source)
        {
            if (!_voxelBedMaterials.TryGetValue(source, out Material copy) || copy == null)
            {
                copy = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                _voxelBedMaterials[source] = copy;
            }

            copy.CopyPropertiesFromMaterial(source);
            Color tint = source.GetColor(ShaderIds.BaseColor);
            copy.SetColor(ShaderIds.BaseColor, new Color(tint.r * LakeBedDarken, tint.g * LakeBedDarken, tint.b * LakeBedDarken, tint.a));
            return copy;
        }

        // 이 구획 캐시(둘레 1칸 포함)에 호수 바닥을 파낼 칸이 있는가.
        private bool LakeCarveTouches()
        {
            for (int i = 0; i < VoxelCacheSide; i++)
            {
                for (int j = 0; j < VoxelCacheSide; j++)
                {
                    for (int k = 0; k < VoxelCacheSide; k++)
                    {
                        if (_surface.IsLakeCarvedCell(new Int3(_voxelCacheMin.X + i, _voxelCacheMin.Y + j, _voxelCacheMin.Z + k), out _))
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        // 렌더 캐시에서 호수 바닥으로 파낼 칸을 비운다(충돌 캐시는 건드리지 않는다).
        private void ApplyLakeBedToCache()
        {
            for (int i = 0; i < VoxelCacheSide; i++)
            {
                for (int j = 0; j < VoxelCacheSide; j++)
                {
                    for (int k = 0; k < VoxelCacheSide; k++)
                    {
                        int index = (((i * VoxelCacheSide) + j) * VoxelCacheSide) + k;
                        if ((_voxelSolid[index] || _voxelSkinWork[index] != 0)
                            && _surface.IsLakeCarvedCell(new Int3(_voxelCacheMin.X + i, _voxelCacheMin.Y + j, _voxelCacheMin.Z + k), out _))
                        {
                            _voxelSolid[index] = false;
                            _voxelSkinWork[index] = 0;
                        }
                    }
                }
            }
        }

        // 물 칸의 어느 가장자리가 마른 땅·징검돌과 맞닿았는가: 비트 1 = 면 오른쪽(+), 2 = 왼쪽(-), 4 = 앞쪽(+), 8 = 뒤쪽(-).
        // 셰이더가 이 비트로 해안선을 따라 이어지는 거품 띠를 그린다(셰이더의 faceR·faceF 와 같은 축).
        private int LakeShoreEdgeMask(Int3 face)
        {
            Vector3 right = ToVector(_faceFrame.Right);
            Vector3 forward = ToVector(_faceFrame.Forward);
            int mask = 0;
            for (int i = 0; i < 4; i++)
            {
                int du = i == 0 ? 1 : i == 1 ? -1 : 0;
                int dv = i == 2 ? 1 : i == 3 ? -1 : 0;
                if (_surface.LakeCarveAt(face.X + du, face.Z + dv) != 0)
                {
                    continue;
                }

                Int3 a = _surface.FaceCellToWorldCell(face);
                Int3 b = _surface.FaceCellToWorldCell(new Int3(face.X + du, face.Y, face.Z + dv));
                var step = new Vector3(b.X - a.X, b.Y - a.Y, b.Z - a.Z);
                float r = Vector3.Dot(step, right);
                float f = Vector3.Dot(step, forward);
                mask |= r > 0.5f ? 1 : r < -0.5f ? 2 : 0;
                mask |= f > 0.5f ? 4 : f < -0.5f ? 8 : 0;
            }

            return mask;
        }

        private static VoxelFaceDirection VoxelDirectionOf(Int3 n)
        {
            return n.X > 0 ? VoxelFaceDirection.PosX
                : n.X < 0 ? VoxelFaceDirection.NegX
                : n.Y > 0 ? VoxelFaceDirection.PosY
                : n.Y < 0 ? VoxelFaceDirection.NegY
                : n.Z > 0 ? VoxelFaceDirection.PosZ
                : VoxelFaceDirection.NegZ;
        }

        // 물 면 재질: 시안 수면 재질의 사본을 알파 블렌딩으로 바꾼다(바닥이 비쳐 보인다).
        private Material LakeWaterMaterial(Material source, bool deep)
        {
            if (!_voxelWaterMaterials.TryGetValue(source, out Material copy) || copy == null)
            {
                copy = new Material(source) { hideFlags = HideFlags.HideAndDontSave };
                _voxelWaterMaterials[source] = copy;
            }

            copy.CopyPropertiesFromMaterial(source);
            float alpha = deep ? LakeWaterAlphaDeep : LakeWaterAlphaShallow;
            copy.SetFloat(ShaderIds.SrcBlend, (float)BlendMode.SrcAlpha);
            copy.SetFloat(ShaderIds.DstBlend, (float)BlendMode.OneMinusSrcAlpha);
            copy.SetFloat(ShaderIds.ZWrite, 0f);
            if (copy.HasProperty("_FadeAlpha"))
            {
                copy.SetFloat("_FadeAlpha", alpha);
            }
            else
            {
                Color tint = copy.GetColor(ShaderIds.BaseColor);
                tint.a = alpha;
                copy.SetColor(ShaderIds.BaseColor, tint);
                copy.SetFloat(ShaderIds.Surface, 1f);
                copy.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
            }

            copy.renderQueue = (int)RenderQueue.Transparent;
            return copy;
        }

        // 구획 안의 파낸 물 칸 맨 위(원래 수면 높이)마다 윗면 하나를 별도 메시로 만든다. 렌더 캐시가 이미 파낸 뒤라야 한다.
        private void BuildLakeWaterLayer(GameObject chunk, int x0, int y0, int z0, int x1, int y1, int z1, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward)
        {
            MeshBuilder water = _voxelWaterBuilder;
            water.Clear();
            water.UvScale = _voxelBuilder.UvScale;
            water.BlockUvFirst = _voxelBuilder.BlockUvFirst;
            water.BlockUvLast = _voxelBuilder.BlockUvLast;
            water.UseSecondUv = _voxelBuilder.UseSecondUv;
            water.UseVertexAo = false;
            VoxelFaceDirection up = VoxelDirectionOf(_voxelKeyMine);
            int quads = 0;
            for (int x = x0; x <= x1; x++)
            {
                for (int y = y0; y <= y1; y++)
                {
                    for (int z = z0; z <= z1; z++)
                    {
                        var cell = new Int3(x, y, z);
                        if (!_surface.IsLakeCarvedCell(cell, out bool isSurface) || !isSurface)
                        {
                            continue;
                        }

                        int key = VoxelFaceKey(x, y, z, up);
                        if (key < 0)
                        {
                            continue;
                        }

                        int color = key & VoxelKeyColorMask;
                        int place = (key >> VoxelKeyPlaceShift) & VoxelKeyPlaceMask;
                        // 기포는 파지 않는 칸(마른 땅·물가·징검돌)과 맞닿은 물 칸 전부에 일정하게 단다.
                        Int3 face = _surface.WorldCellToFaceCell(cell);
                        int edgeMask = LakeShoreEdgeMask(face);
                        bool foam = edgeMask != 0;
                        int waterKind = _surface.WaterDepthAt(face.X * Refine, face.Z * Refine) > 2 ? 2 : 1;
                        float depth01 = (_surface.LakeCarveAt(face.X, face.Z) - 1) / (float)(DetailSurface.LakeCarveMaxCells - 1);
                        water.ColorOffset = ((key >> VoxelKeyColorBits) & VoxelKeyBiomeMask) * CompCount;
                        AddVoxelRect(water, new VoxelQuad(cell, up, 1, 1, key), color, place, 0, foam, true, offset, frameRight, frameUp, frameForward, 1f, waterKind, depth01, edgeMask);
                        quads++;
                    }
                }
            }

            water.ColorOffset = 0;
            if (quads == 0)
            {
                return;
            }

            var layer = new GameObject("LakeWater");
            layer.transform.SetParent(chunk.transform, false);
            var mesh = new Mesh { name = "LakeWaterLayer", indexFormat = IndexFormat.UInt32 };
            water.Build(mesh, _voxelWaterUsed);
            layer.AddComponent<MeshFilter>().sharedMesh = mesh;
            var materials = new Material[_voxelWaterUsed.Count];
            for (int i = 0; i < _voxelWaterUsed.Count; i++)
            {
                int color = _voxelWaterUsed[i];
                materials[i] = LakeWaterMaterial(ResolveMaterial(color), color == WaterDeep);
            }

            var renderer = layer.AddComponent<MeshRenderer>();
            renderer.sharedMaterials = materials;
            renderer.shadowCastingMode = ShadowCastingMode.Off;
        }
    }
}
