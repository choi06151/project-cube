using System;
using CUBE.Shared;
using CUBE.World;
using UnityEngine;
using UnityEngine.Rendering;

namespace CUBE.WorldSelect
{
    /// <summary>복셀 월드의 화면 메시: 구획 면 추출, 병합 키, 군계·지표에 따른 면 색.</summary>
    public sealed partial class DetailWorld
    {
        private void BuildVoxelChunk(Vector3Int key)
        {
            _voxelBuildCounts[key] = _voxelBuildCounts.TryGetValue(key, out int n) ? n + 1 : 1;
            long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
            VoxelRegion region = ActiveVoxelRegion;
            int minX = key.x * VoxelChunkCells;
            int minY = key.y * VoxelChunkCells;
            int minZ = key.z * VoxelChunkCells;
            int x0 = Mathf.Max(minX, region.Min.X);
            int y0 = Mathf.Max(minY, region.Min.Y);
            int z0 = Mathf.Max(minZ, region.Min.Z);
            int x1 = Mathf.Min(minX + VoxelChunkCells - 1, region.Max.X);
            int y1 = Mathf.Min(minY + VoxelChunkCells - 1, region.Max.Y);
            int z1 = Mathf.Min(minZ + VoxelChunkCells - 1, region.Max.Z);
            if (_voxelChunks.TryGetValue(key, out GameObject previous))
            {
                DestroyVoxelChunk(previous);
                _voxelChunks.Remove(key);
            }

            _voxelStats.Remove(key);

            if (x1 < x0 || y1 < y0 || z1 < z0)
            {
                return;
            }

            bool[] raw = EnsureVoxelRaw(key, out ushort[] skinRaw);
            _voxelCacheMin = new Int3(minX - 1, minY - 1, minZ - 1);
            if (raw == null)
            {
                // 통째로 속이 차거나 비었다. 속이 찬 구획이라도 호수 바닥을 파낸 칸이 있으면(수면 아래 구획) 메시를 만든다.
                if (!_surface.IsSolidWorldCell(new Int3(minX, minY, minZ)) || !LakeCarveTouches())
                {
                    return;
                }

                Array.Fill(_voxelSolid, true);
            }
            else
            {
                Array.Copy(raw, _voxelSolid, raw.Length);
            }

            if (skinRaw != null)
            {
                Array.Copy(skinRaw, _voxelSkinWork, skinRaw.Length);
            }
            else
            {
                Array.Clear(_voxelSkinWork, 0, _voxelSkinWork.Length);
            }

            ApplyVoxelCutToCache();
            ApplyLakeBedToCache();

            _voxelQuads.Clear();
            MeshBuilder builder = _voxelBuilder;
            builder.Clear();
            builder.UvScale = 1f / Mathf.Max(0.25f, _lookProfile != null ? _lookProfile.TileWorldSize : 4f);
            builder.BlockUvFirst = _lookProfile != null && _lookProfile.Meadow ? CompDirt : -1;
            builder.BlockUvLast = CompGrassSide + 2;
            builder.UseSecondUv = _lookProfile != null && _lookProfile.Graytail;
            // 정점 AO 는 시안 v3(Graytail) 셰이더만 읽는다. 다른 셰이더에는 정점 색이 의미 없으니 키·메시를 건드리지 않는다.
            _voxelKeyAo = _lookProfile != null && _lookProfile.Graytail;
            builder.UseVertexAo = _voxelKeyAo;
            _voxelKeyPerBiome = _lookProfile != null && _lookProfile.Graytail && _lookProfile.BiomeLooks != null;
            _voxelKeyWorld = _surface.CoarseWidthInCells;
            _voxelKeyEdge = _surface.Terrain.EdgeRadius;
            _voxelKeyMine = _surface.FaceNormal;
            _voxelSolidFn ??= VoxelCachedSolid;
            _voxelKeyFn ??= VoxelFaceKey;
            _voxelSkinFn ??= VoxelSkinAt;
            _voxelFineKeyFn ??= VoxelFineKey;
            _voxelFineQuads.Clear();
            VoxelSkinMesher.Mesh(_voxelSolidFn, _voxelSkinFn, _voxelKeyFn, _voxelFineKeyFn, new Int3(x0, y0, z0), new Int3(x1 - x0 + 1, y1 - y0 + 1, z1 - z0 + 1), _voxelQuads, _voxelFineQuads);
            float offset = (_voxelKeyWorld - 1) * 0.5f;
            int faces = 0;
            // 메시 빌더는 방향을 "면 기준"(위 = 면 바깥)으로 받아 윗면 UV·색 처리를 정한다. 칸 면 방향(큐브 좌표)을 이 면의 기준으로 바꿔 넘긴다.
            // 그러지 않으면 이 면의 지면이 옆면 취급이 되어 텍스처 없이 회색으로 그려진다(2026-12-18 확인).
            Vector3 frameRight = ToVector(_faceFrame.Right);
            Vector3 frameUp = ToVector(_faceFrame.Up);
            Vector3 frameForward = Vector3.Cross(frameRight, frameUp).normalized;
            if (Vector3.Dot(frameForward, ToVector(_faceFrame.Forward)) < 0f)
            {
                frameRight = -frameRight;
                frameForward = -frameForward;
            }

            for (int q = 0; q < _voxelQuads.Count; q++)
            {
                VoxelQuad quad = _voxelQuads[q];
                int biomeIndex = (quad.Key >> VoxelKeyColorBits) & VoxelKeyBiomeMask;
                builder.ColorOffset = biomeIndex * CompCount;
                AddVoxelQuad(builder, quad, offset, frameRight, frameUp, frameForward, 1f);
                faces += quad.Width * quad.Height;
            }

            for (int q = 0; q < _voxelFineQuads.Count; q++)
            {
                VoxelQuad quad = _voxelFineQuads[q];
                builder.ColorOffset = ((quad.Key >> VoxelKeyColorBits) & VoxelKeyBiomeMask) * CompCount;
                AddVoxelQuad(builder, quad, offset, frameRight, frameUp, frameForward, 0.5f);
                faces += quad.Width * quad.Height;
            }

            builder.ColorOffset = 0;
            AddVoxelCaveProps(builder, offset, frameRight, frameUp, frameForward);
            AddVoxelLakeKelp(builder, offset, frameRight, frameUp, frameForward);
            var chunk = new GameObject($"VoxelChunk {key.x},{key.y},{key.z}");
            chunk.transform.SetParent(_root, false);
            BuildLakeWaterLayer(chunk, x0, y0, z0, x1, y1, z1, offset, frameRight, frameUp, frameForward);
            if (faces == 0)
            {
                if (chunk.transform.childCount == 0)
                {
                    UnityEngine.Object.Destroy(chunk);
                    return;
                }

                _voxelChunks[key] = chunk; // 물 면만 있는 구획: 지형 메시는 없다
                return;
            }

            var mesh = new Mesh { name = "VoxelChunk", indexFormat = IndexFormat.UInt32 };
            builder.Build(mesh, _voxelUsed);
            chunk.AddComponent<MeshFilter>().sharedMesh = mesh;
            var materials = new Material[_voxelUsed.Count];
            for (int i = 0; i < _voxelUsed.Count; i++)
            {
                materials[i] = _voxelUsed[i] == WaterDeep ? LakeBedMaterial(ResolveMaterial(_voxelUsed[i])) : ResolveMaterial(_voxelUsed[i]);
            }

            chunk.AddComponent<MeshRenderer>().sharedMaterials = materials;
            _voxelChunks[key] = chunk;
            int triangleCount = 0;
            for (int s = 0; s < mesh.subMeshCount; s++)
            {
                triangleCount += (int)(mesh.GetIndexCount(s) / 3);
            }

            _voxelStats[key] = (faces, mesh.vertexCount, triangleCount);

            _voxelBuiltChunks++;
            _voxelBuildMilliseconds += (System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency;
        }

        private const int VoxelKeyColorBits = 10;
        private const int VoxelKeyColorMask = (1 << VoxelKeyColorBits) - 1;

        // 병합 키 구성: 색(10비트) | 군계(4비트) | 장소 비중(6비트: 그늘·턱·빈터 각 0~3 단계). 장소 비중이 다른 칸은 합치지 않는다.
        private const int VoxelKeyBiomeBits = 4;
        private const int VoxelKeyBiomeMask = (1 << VoxelKeyBiomeBits) - 1;
        private const int VoxelKeyPlaceShift = VoxelKeyColorBits + VoxelKeyBiomeBits;
        private const int VoxelPlaceOpenDefault = 3 << 4; // 장소 없음 = 빈터 3단계(0, 0, 1). 키에는 이것과 XOR 해서 담아 0 이 기본이 되게 한다.

        // 정점 AO 서명(8비트)을 장소 비중 위에 싣는다(총 28비트, 키는 음수가 되지 않는다). 서명이 같은 이웃 면만 합쳐진다.
        private const int VoxelKeyPlaceMask = (1 << 6) - 1;
        // 수면 윗면의 물가 거품 비트(1비트): 마른 땅·징검돌과 맞닿은 물 칸. 합쳐도 물가 한 줄만 거품 표식을 받는다.
        private const int VoxelKeyFoamShift = VoxelKeyPlaceShift + 6;
        private const int VoxelKeyAoShift = VoxelKeyFoamShift + 1;

        // 이번 구획에서 키에 정점 AO 서명을 싣는지. 꺼져 있으면 서명은 항상 0 이라 병합이 예전과 같다.
        private bool _voxelKeyAo;
        private Func<int, int, int, bool> _voxelFineSolidFn;

        // 하위칸(칸 좌표 x 2 + 하위 번호) 고체 판정: 스킨 칸은 하위칸 비트, 아니면 굵은 칸 판정.
        private bool VoxelFineSolid(int fx, int fy, int fz)
        {
            int cx = fx >> 1;
            int cy = fy >> 1;
            int cz = fz >> 1;
            int mask = VoxelSkinAt(cx, cy, cz);
            if (mask >= 0)
            {
                return ((mask >> ((fx & 1) | ((fy & 1) << 1) | ((fz & 1) << 2))) & 1) != 0;
            }

            return VoxelCachedSolid(cx, cy, cz);
        }

        // 병합 사각형 하나를 메시에 더한다. 정점 AO 서명이 균일하지 않으면 합쳐진 면의 보간이 틀리므로 칸 하나씩 쪼개 서명을 그대로 준다.
        private void AddVoxelQuad(MeshBuilder builder, VoxelQuad quad, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward, float unit)
        {
            int color = quad.Key & VoxelKeyColorMask;
            int place = (quad.Key >> VoxelKeyPlaceShift) & VoxelKeyPlaceMask;
            int ao = quad.Key >> VoxelKeyAoShift;
            bool foam = ((quad.Key >> VoxelKeyFoamShift) & 1) != 0;
            // 호수 바닥(위가 파낸 물 칸)은 수면이 아니므로 물결·반짝임·거품 표식을 달지 않는다. 수면은 별도 물 면 메시가 맡는다.
            Int3 upNormal = VoxelFaceMesher.Normal(quad.Direction);
            bool markWater = !_surface.IsLakeCarvedCell(new Int3(quad.Cell.X + upNormal.X, quad.Cell.Y + upNormal.Y, quad.Cell.Z + upNormal.Z), out _);
            if (!markWater)
            {
                foam = false;
            }

            if (_voxelKeyAo && quad.Width * quad.Height > 1 && !VoxelAmbientOcclusion.IsUniform(ao))
            {
                VoxelAmbientOcclusion.Axes(quad.Direction, out Int3 a, out Int3 b);
                for (int i = 0; i < quad.Width; i++)
                {
                    for (int j = 0; j < quad.Height; j++)
                    {
                        var cell = new Int3(quad.Cell.X + (a.X * i) + (b.X * j), quad.Cell.Y + (a.Y * i) + (b.Y * j), quad.Cell.Z + (a.Z * i) + (b.Z * j));
                        AddVoxelRect(builder, new VoxelQuad(cell, quad.Direction, 1, 1, quad.Key), color, place, ao, foam, markWater, offset, frameRight, frameUp, frameForward, unit);
                    }
                }

                return;
            }

            AddVoxelRect(builder, quad, color, place, ao, foam, markWater, offset, frameRight, frameUp, frameForward, unit);
        }

        // 마지막 VoxelFaceColor 호출이 정한 윗면 장소 비중(키 형식). 장소를 쓰지 않으면 0.
        private int _voxelPlace;

        // 마지막 VoxelFaceColor 호출이 정한 수면 물가 거품 여부. 수면 윗면이 아니면 false.
        private bool _voxelFoam;

        // 렌더 캐시의 세분화 칸 하위칸 비트(없으면 -1). 구획 둘레 1칸 밖은 읽지 않는다(없음 취급).
        private int VoxelSkinAt(int x, int y, int z)
        {
            int i = x - _voxelCacheMin.X;
            int j = y - _voxelCacheMin.Y;
            int k = z - _voxelCacheMin.Z;
            if ((uint)i >= VoxelCacheSide || (uint)j >= VoxelCacheSide || (uint)k >= VoxelCacheSide)
            {
                return -1;
            }

            ushort v = _voxelSkinWork[(((i * VoxelCacheSide) + j) * VoxelCacheSide) + k];
            return v == 0 ? -1 : v & 0xFF;
        }

        // 하위칸 면의 병합 키. 하위칸 좌표 (fx, fy, fz) 의 고체 하위칸이 가진 면이며, 색은 그 하위칸이 속한 큰 칸(공기였던 칸이면 담당 방향 아래 칸)으로 정한다.
        private int VoxelFineKey(int fx, int fy, int fz, VoxelFaceDirection direction)
        {
            var parent = new Int3(fx >> 1, fy >> 1, fz >> 1);
            Int3 owner = VoxelRegion.OwnerNormal(parent, _voxelKeyWorld);
            if (!owner.Equals(_voxelKeyMine))
            {
                return -1;
            }

            Int3 n = VoxelFaceMesher.Normal(direction);
            Int3 solidForColor = VoxelCachedSolid(parent.X, parent.Y, parent.Z) ? parent : new Int3(parent.X - owner.X, parent.Y - owner.Y, parent.Z - owner.Z);
            var air = new Int3(parent.X + n.X, parent.Y + n.Y, parent.Z + n.Z);
            _surface.FineColumnOf(new Int3(fx, fy, fz), out int fineU, out int fineV);
            int color = VoxelFaceColor(solidForColor, air, n, _voxelKeyEdge, _voxelKeyWorld, out BiomeKind biome, fineU, fineV);
            int ao = _voxelKeyAo ? VoxelAmbientOcclusion.Signature(_voxelFineSolidFn ??= VoxelFineSolid, fx, fy, fz, direction) : 0;
            return (ao << VoxelKeyAoShift) | ((_voxelFoam ? 1 : 0) << VoxelKeyFoamShift) | (_voxelPlace << VoxelKeyPlaceShift) | ((_voxelKeyPerBiome ? 1 + (int)biome : 0) << VoxelKeyColorBits) | color;
        }

        // 병합 키: 담당 면이 아니면 -1, 맞으면 (군계 번호 << 10) | 색 번호(색 번호는 10비트: 시안 재질 번호가 255를 넘는다). 같은 키의 이웃 노출면만 합쳐진다.
        private int VoxelFaceKey(int x, int y, int z, VoxelFaceDirection direction)
        {
            var cell = new Int3(x, y, z);
            if (!VoxelRegion.OwnerNormal(cell, _voxelKeyWorld).Equals(_voxelKeyMine))
            {
                return -1;
            }

            Int3 n = VoxelFaceMesher.Normal(direction);
            var air = new Int3(x + n.X, y + n.Y, z + n.Z);
            int color = VoxelFaceColor(cell, air, n, _voxelKeyEdge, _voxelKeyWorld, out BiomeKind biome);
            int ao = _voxelKeyAo ? VoxelAmbientOcclusion.Signature(_voxelSolidFn ??= VoxelCachedSolid, x, y, z, direction) : 0;
            return (ao << VoxelKeyAoShift) | ((_voxelFoam ? 1 : 0) << VoxelKeyFoamShift) | (_voxelPlace << VoxelKeyPlaceShift) | ((_voxelKeyPerBiome ? 1 + (int)biome : 0) << VoxelKeyColorBits) | color;
        }

        // 병합한 직사각형 면 하나를 메시에 더한다. 면 크기는 칸(=Refine 블록) 단위이고 UV 는 월드 연속이라 도트 밀도는 그대로다.
        private static void AddVoxelRect(MeshBuilder builder, VoxelQuad quad, int color, int place, int ao, bool foam, bool markWater, float offset, Vector3 frameRight, Vector3 frameUp, Vector3 frameForward, float unit, int waterKind = 0, float waterDepth01 = 0f, int edgeMask = 0)
        {
            Int3 n = VoxelFaceMesher.Normal(quad.Direction);
            var normal = new Vector3(n.X, n.Y, n.Z);
            Vector3 a = n.X != 0 ? Vector3.up : Vector3.right;
            Vector3 b = n.Z != 0 ? Vector3.up : Vector3.forward;
            if (n.Y != 0)
            {
                a = Vector3.right;
                b = Vector3.forward;
            }

            // 칸 k 의 중심은 (k + 0.5) * unit - 0.5 - offset (굵은 칸 unit = 1 이면 k - offset, 하위칸 unit = 0.5 이면 칸의 절반 크기).
            float shift = (0.5f * unit) - 0.5f - offset;
            Vector3 min = new Vector3((quad.Cell.X * unit) + shift, (quad.Cell.Y * unit) + shift, (quad.Cell.Z * unit) + shift);
            Vector3 center = min + (a * ((quad.Width - 1) * 0.5f * unit)) + (b * ((quad.Height - 1) * 0.5f * unit)) + (normal * (0.5f * unit));
            bool horizontal = Mathf.Abs(Vector3.Dot(normal, frameUp)) > 0.5f;
            Vector3 side = horizontal ? frameRight : frameUp;
            bool sideIsA = Mathf.Abs(Vector3.Dot(side, a)) > 0.5f;
            float sideLen = (sideIsA ? quad.Width : quad.Height) * unit;
            float otherLen = (sideIsA ? quad.Height : quad.Width) * unit;
            if (horizontal)
            {
                // 기존 열 경로는 윗면마다 면 정보(벽·낭떠러지 마스크)와 장소 비중을 싣는다. 합쳐진 윗면은 평평한 빈터로 읽게 한다. PROVISIONAL(확정 아님): 턱·나무 그늘 비중은 아직 없다.
                // 수면은 셰이더가 물 반짝임·거품을 읽도록 깊이 표식(소수부)을 싣는다. 물가(거품) 칸은 열 경로(WaterInfoFraction)와 같이 +0.2 다. PROVISIONAL(확정 아님)
                // waterKind: 물 면 메시는 물결 얼룩 같은 다른 색을 받은 칸에도 같은 표식을 달도록 얕음(1)·깊음(2)을 직접 준다.
                float waterMark = !markWater ? 0f
                    : waterKind == 1 ? 0.15f
                    : waterKind == 2 ? 0.25f
                    : color == WaterShallow ? 0.15f : color == WaterDeep ? 0.25f : 0f;
                if (foam && waterMark > 0f)
                {
                    waterMark += 0.2f;
                }

                // info.y: 호수 바닥 = -0.3(셰이더가 푸른 기운·빛무늬), 물 면 = 수심 0~0.4, 그 밖 = 0. 반올림하면 0 이라 기존 해석에는 영향이 없다.
                builder.Info = new Vector2(100f + edgeMask + waterMark, !markWater ? -0.3f : waterKind > 0 ? waterDepth01 * 0.4f : 0f);
                int decoded = place ^ VoxelPlaceOpenDefault;
                var weights = new Vector3((decoded & 3) / 3f, ((decoded >> 2) & 3) / 3f, ((decoded >> 4) & 3) / 3f);
                builder.SetPlaces(weights, weights, weights, weights);
            }

            if (builder.UseVertexAo)
            {
                builder.SetAo(a, b, ao);
            }

            builder.AddRect(center, normal, side, sideLen, otherLen, horizontal, color, Mathf.RoundToInt(sideLen * Refine), Mathf.RoundToInt(otherLen * Refine));
        }

        // 면의 색: 바깥 공기에 닿은 윗면은 지표색, 바깥 공기에 닿은 옆면은 깊이에 따라 풀옆·흙·돌, 굴 속은 굴 바닥·벽, 잘린 곳은 단면색.
        private int VoxelFaceColor(Int3 solid, Int3 air, Int3 normal, int edge, int world, out BiomeKind biome, int fineU = -1, int fineV = -1)
        {
            biome = BiomeKind.Grass;
            _voxelPlace = 0;
            _voxelFoam = false;
            bool cutAir = _voxelCut != null && _voxelCut.Contains(air) && _surface.IsSolidWorldCell(air);
            if (cutAir)
            {
                return CutCap;
            }

            int airDepth = _surface.DepthBelowGround(air);
            // 호수 바닥을 파낸 물 칸은 지면 아래여도 굴이 아니라 지표 공기다(바닥·벽을 굴 색으로 칠하지 않는다).
            bool carvedAir = _surface.IsLakeCarvedCell(air, out _);
            // 둥근 모서리 비탈에서는 지면 깊이 식(DepthOf - ReliefAt)이 칸 계단과 1칸쯤 어긋나므로 0~1칸은 지표 공기로 친다.
            bool outer = airDepth < VoxelCaveMinDepth || carvedAir;
            bool top = VoxelIsTop(solid, normal, edge, world);
            if (!outer)
            {
                return CaveSurfaceColor(solid, air, top);
            }

            // 열 좌표를 먼저 정한다(하위칸 면은 호출자가 준 세밀 열, 큰 칸 면은 칸의 첫 세밀 열).
            if (fineU < 0)
            {
                Int3 columnFace = _surface.WorldCellToFaceCell(solid);
                fineU = columnFace.X * Refine;
                fineV = columnFace.Z * Refine;
            }

            // 옛 열 방식은 군계·지표색을 열 꼭대기 층의 원본 칸(SourceColumn)으로 읽는다. 같은 칸을 써야 옛 지역 얼룩(장소 구분)이 그대로다.
            Int3 source = _surface.SourceColumn(fineU, fineV);

            // 군계 경계는 옛 열 방식과 같이 섞는다(디렉터 2026-12-18): 슬롯 경계는 노이즈로 옮긴 이웃 열(BlendCoords)에서 색을 읽고,
            // 모서리 띠는 모서리 너머 이웃 면 군계로 확률적으로 칠한다(TryBandMix). 높이·충돌은 원래 열 그대로다.
            BlendCoords(fineU, fineV, out int blendU, out int blendV);
            Int3 look = blendU == fineU && blendV == fineV ? source : _surface.SourceColumn(blendU, blendV);
            bool bandMixed = TryBandMix(fineU, fineV, out BiomeKind bandBiome);
            biome = _biomes == null ? BiomeKind.Grass : bandMixed ? bandBiome : SlotBiomeAt(look);

            if (top && carvedAir)
            {
                // 호수 바닥: 모두 밝은 모래색. 위에 반투명 물 면이 얹혀 물색과 깊이가 비친다(짙은 바닥은 심연처럼 보여 뺐다, 2026-12-19). PROVISIONAL(확정 아님)
                return ShoreSand;
            }

            if (top && !bandMixed)
            {
                int zoneFirst = VoxelZoneTopColor(solid, fineU, fineV);
                if (zoneFirst >= 0)
                {
                    return zoneFirst; // 윗면은 구역·물·물가가 눈·바위보다 먼저다(옛 열 방식과 같은 순서). 섞인 띠 열은 옛 방식처럼 구역색을 건너뛴다.
                }
            }

            // 시안 재질은 옛 열 방식처럼 시안 영역·시안 군계 열에서만 쓴다. 그 밖(호수 등)은 군계 지층 색을 쓴다.
            bool comp = _lookProfile != null
                && _lookProfile.ContainsOnFace(_surface.FaceNormal, fineU, fineV)
                && IsLookBiome(look);
            int columnHeight = _surface.HeightAt(fineU, fineV);
            bool volcano = biome == BiomeKind.Volcano;
            // 화산 시안 열은 옛 열 방식처럼 눈·바위 대신 시안 재질을 쓰고, 눈 높이면 재 덮개(밝은 톤)만 얹는다.
            bool ashCap = false;
            if (_surface.IsSnowHeight(columnHeight))
            {
                if (!(volcano && comp))
                {
                    return (volcano ? PC(PropColor.AshCap) : Snow) + (top ? 0 : Hash(solid, 3) % 3);
                }

                ashCap = true;
            }
            else if (columnHeight > _surface.RockHeight && !(volcano && comp))
            {
                return Rock + (top ? 0 : Hash(solid, 3) % 3);
            }

            if (top)
            {
                if (comp)
                {
                    _voxelPlace = VoxelPlaceClass(fineU, fineV, source);
                    return TexturedToneColor(fineU, fineV, _surface.ZoneAt(fineU, fineV), ashCap, CompGrass);
                }

                return SurfaceColorFor(look, _scatter.BiomeAt(look), InTreeShadow(fineU, fineV), bandMixed ? bandBiome : null);
            }

            int soil = _surface.DepthBelowGround(solid);
            if (!comp && _biomes != null)
            {
                return StratumColor(biome, Mathf.Max(0, soil) * Refine, solid.Y);
            }

            if (soil <= 0)
            {
                return comp ? CompGrassSide + (solid.Y % 3) : Dirt + (solid.Y % 3);
            }

            if (soil < SoilDepth / Refine)
            {
                return (comp ? CompDirt : Dirt) + (solid.Y % 3);
            }

            return comp ? CompStone : Stone;
        }

        // 윗면 장소 비중(그늘·턱·빈터)을 키 형식(6비트, 기본값과 XOR)으로. 옛 열 방식과 같은 함수(PlaceBlendAt)를 큰 칸의 첫 세밀 열 꼭짓점에서 읽어 3단계로 줄인다.
        // 초원은 전부, 그 밖 군계는 바닥 그늘(그늘·빈터)만 쓰는 옛 규칙을 따른다. PROVISIONAL(확정 아님): 3단계 양자화.
        private int VoxelPlaceClass(int fineU, int fineV, Int3 source)
        {
            if (_lookProfile == null || !_lookProfile.MeadowPlaces || !_lookProfile.Graytail)
            {
                return 0;
            }

            bool full = UsePlaces(fineU, fineV, source);
            if (!full && !UsePlaceGround(fineU, fineV, source))
            {
                return 0;
            }

            MeadowBlend blend = PlaceBlendAt(fineU, fineV);
            float shade = blend.Shade;
            float foot = full ? blend.Foot : 0f;
            float open = blend.Open;
            if (!full)
            {
                BiomeKind slotBiome = SlotBiomeAt(source);
                open *= slotBiome == BiomeKind.Snow || slotBiome == BiomeKind.Ice ? 0f : 1f;
            }

            int value = Quantize3(shade) | (Quantize3(foot) << 2) | (Quantize3(open) << 4);
            return value ^ VoxelPlaceOpenDefault;
        }

        private static int Quantize3(float weight)
        {
            return Mathf.Clamp(Mathf.RoundToInt(weight * 3f), 0, 3);
        }

        // 지표 윗면의 구역·물·물가 색(없으면 -1). fineU/fineV 가 음수면 큰 칸의 첫 세밀 열을 쓴다.
        private int VoxelZoneTopColor(Int3 solid, int fineU, int fineV)
        {
            bool coarse = fineU < 0;
            if (fineU < 0)
            {
                Int3 face = _surface.WorldCellToFaceCell(solid);
                fineU = face.X * Refine;
                fineV = face.Z * Refine;
            }

            fineU = Mathf.Clamp(fineU, 0, _surface.Width - 1);
            fineV = Mathf.Clamp(fineV, 0, _surface.Width - 1);
            int waterDepth = _surface.WaterDepthAt(fineU, fineV);
            int color = VoxelZoneTopColorRaw(fineU, fineV, waterDepth);

            // 수면이면(구역 색 경로로 나온 수면 포함) 물가 거품 여부를 정한다: 큰 칸은 칸 폭(Refine 열)만큼 떨어진 이웃을, 하위칸은 바로 옆 열을 본다.
            if (waterDepth > 0 && (color == WaterShallow || color == WaterDeep))
            {
                int reach = coarse ? Refine : 1;
                _voxelFoam = IsWaterEdgeNeighbor(fineU + reach, fineV) || IsWaterEdgeNeighbor(fineU - 1, fineV)
                    || IsWaterEdgeNeighbor(fineU, fineV + reach) || IsWaterEdgeNeighbor(fineU, fineV - 1);
            }

            return color;
        }

        private int VoxelZoneTopColorRaw(int fineU, int fineV, int waterDepth)
        {
            int zone = ZoneTopColor(fineU, fineV, waterDepth);
            if (zone >= 0)
            {
                return zone;
            }

            if (waterDepth > 0)
            {
                return waterDepth <= 2 ? WaterShallow : WaterDeep;
            }

            bool lake = _biomes == null || SlotBiomeAt(_surface.SourceColumn(fineU, fineV)) == BiomeKind.Lake;
            return _surface.IsShoreAt(fineU, fineV) && lake ? ShoreSand : -1;
        }

        // 면이 큐브 바깥 방향(그 칸의 "위")을 향하는가: 바깥 벡터에서 가장 큰 성분 축과 같은 방향이면 윗면이다.
        private static bool VoxelIsTop(Int3 cell, Int3 normal, int edge, int world)
        {
            int lo = edge;
            int hi = world - 1 - edge;
            int ox = cell.X < lo ? cell.X - lo : cell.X > hi ? cell.X - hi : 0;
            int oy = cell.Y < lo ? cell.Y - lo : cell.Y > hi ? cell.Y - hi : 0;
            int oz = cell.Z < lo ? cell.Z - lo : cell.Z > hi ? cell.Z - hi : 0;
            if (ox == 0 && oy == 0 && oz == 0)
            {
                Int3 owner = VoxelRegion.OwnerNormal(cell, world);
                return owner.Equals(normal);
            }

            int ax = Math.Abs(ox);
            int ay = Math.Abs(oy);
            int az = Math.Abs(oz);
            int max = Math.Max(ax, Math.Max(ay, az));
            return (normal.X != 0 && ax == max && Math.Sign(ox) == normal.X)
                || (normal.Y != 0 && ay == max && Math.Sign(oy) == normal.Y)
                || (normal.Z != 0 && az == max && Math.Sign(oz) == normal.Z);
        }
    }
}
