using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원 시안 v2(사각·굵은 도트) 비교 후보: 구역 안의 초원 군계 열에만 직육면체 덩어리 나무·바위·풀·꽃과 전용 재질을 쓴다.
    /// 지형 높이·충돌·보행 규칙은 건드리지 않는다(나무 줄기 충돌 4x4 칸, 높이 6칸 그대로). 구역 밖이나 다른 군계에는 아무것도 바뀌지 않는다.
    /// PROVISIONAL(확정 아님): 모든 크기·색·밀도는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 장식 군집 간격(블록). 4블록 = 2월드. PROVISIONAL(확정 아님).
        private const int ClusterSpacing = 4;
        private const int TreeBaseNear = 5;
        private const int TreeBaseFar = 10;

        // 지면 가까이(나무 밑·턱 가장자리) 풀 군집 확률(%). PROVISIONAL(확정 아님).
        private const int TreeBaseClusterPercent = 38;
        private const int EdgeClusterPercent = 24;

        // 꽃잎 색 번호(분홍·흰색·보라). 노랑(Flower + 1)은 중심에 쓴다.
        private static readonly int[] PetalOffsets = { 0, 2, 3 };

        /// <summary>이 열이 시안 v2 구역 안의 초원 군계이고 시안이 켜져 있는가.</summary>
        private bool UseMeadow(int u, int v, Int3 source)
        {
            // 초원 시안(색·빌보드)은 초원과 숲 열에서만 쓴다. 다른 군계는 색만 바꾼 초원 소품 대신 전용 대형 오브젝트·소품을 쓴다.
            return _comparisonOverride != null
                && _comparisonOverride.Meadow
                && _comparisonOverride.ContainsOnFace(_surface.FaceNormal, u, v)
                && IsLookBiome(source)
                && (_biomes == null || SlotBiomeAt(source) == BiomeKind.Grass || SlotBiomeAt(source) == BiomeKind.Forest);
        }

        private void ConfigureMeadowMaterials(GrasslandComparisonOverride comparison, Shader shader, Color[] tierTints, Color[] dirtTints)
        {
            Color[] lightDark = { Color.white, new(1.10f, 1.08f, 1.00f), new(0.80f, 0.86f, 0.92f) };
            for (int i = 0; i < 3; i++)
            {
                // 윗면은 큐브 한 변(월드 1.0) 격자에 맞춰 은은한 테두리를 둔다.
                foreach (int index in new[] { CompGrass + i, CompTreeShadow + i, CompPale + i })
                {
                    _materials[index].SetFloat("_VoxelStep", 1f);
                    _materials[index].SetFloat("_EdgeHighlight", comparison.TopEdgeHighlight);
                }

                ConfigureComparisonMaterial(_materials[CompGrassSide + i], shader, comparison.GrassSideTexture, dirtTints[i], 0.5f * BlockSize, comparison.BaseWorldHeight);
                ConfigureComparisonMaterial(_materials[CompBark + i], shader, comparison.BarkTexture, lightDark[i], BlockSize, comparison.BaseWorldHeight);
                ConfigureComparisonMaterial(_materials[CompLeaf + i], shader, comparison.LeafTexture, lightDark[i], BlockSize, comparison.BaseWorldHeight);
                ConfigureComparisonMaterial(_materials[CompRock + i], shader, comparison.StoneTexture, lightDark[i], BlockSize, comparison.BaseWorldHeight);
                foreach (int index in new[] { CompBark + i, CompLeaf + i, CompRock + i })
                {
                    // 덩어리 위에는 칸 격자 음영이 의미 없으므로 끈다.
                    _materials[index].SetFloat("_SideOverhangAO", 0f);
                    _materials[index].SetFloat("_SideBottomAO", 0f);
                    _materials[index].SetFloat("_EdgeHighlight", 0f);
                }
            }

            if (comparison.HighlightTint.HasValue || comparison.ShadowTint.HasValue)
            {
                for (int i = CompGrass; i < TotalPaletteCount; i++)
                {
                    if (comparison.HighlightTint.HasValue)
                    {
                        _materials[i].SetColor("_HighlightTint", comparison.HighlightTint.Value);
                    }

                    if (comparison.ShadowTint.HasValue)
                    {
                        _materials[i].SetColor("_ShadowTint", comparison.ShadowTint.Value);
                    }
                }
            }

            // 바위·절벽 돌은 햇빛 쪽 황토색과 그늘 쪽 파란색이 갈라져 보이지 않게 틴트를 중성 쪽으로 당긴다.
            if (comparison.HighlightTint.HasValue && comparison.ShadowTint.HasValue)
            {
                Color neutralLight = Color.Lerp(comparison.HighlightTint.Value, Color.white, 0.65f);
                Color neutralShade = Color.Lerp(comparison.ShadowTint.Value, new Color(0.84f, 0.84f, 0.88f), 0.6f);
                for (int i = 0; i < 3; i++)
                {
                    _materials[CompRock + i].SetColor("_HighlightTint", neutralLight);
                    _materials[CompRock + i].SetColor("_ShadowTint", neutralShade);
                }

                _materials[CompStone].SetColor("_HighlightTint", neutralLight);
                _materials[CompStone].SetColor("_ShadowTint", neutralShade);
            }

            // 옆면 재질은 타일의 한 사분면(8x8 텍셀)을 칸 하나(0.5)에 붙여 윗면(16텍셀/1.0)과 도트 크기를 맞춘다. 풀 처마는 위쪽 사분면이다.
            for (int i = 0; i < 3; i++)
            {
                Material[] sides = { _materials[CompDirt + i], _materials[CompGrassSide + i] };
                foreach (Material material in sides)
                {
                    material.SetTextureScale("_BaseMap", new Vector2(0.5f, 0.5f));
                    material.SetTextureOffset("_BaseMap", new Vector2(0f, 0.5f));
                }
            }

            _materials[CompStone].SetTextureScale("_BaseMap", new Vector2(0.5f, 0.5f));
            _materials[CompStone].SetTextureOffset("_BaseMap", new Vector2(0f, 0.5f));
        }

        // 한 열에서 (du, dv) 블록 옆, 땅에서 up 블록 위 중심의 직육면체. size 는 블록 단위.
        private void MeadowBox(MeshBuilder builder, int u, int v, int height, float du, float up, float dv, Vector3 size, int color)
        {
            if (TryCaptureBox(du, up, dv, size, color))
            {
                return;
            }

            builder.AddBox(ToPosition(u + du, height + up, v + dv), size, color, BasisAt(u + du, v + dv));
        }

        private bool InMeadowClear(int u, int v)
        {
            if (_comparisonOverride.ClearRadius <= 0)
            {
                return false;
            }

            int du = u - _comparisonOverride.ClearU;
            int dv = v - _comparisonOverride.ClearV;
            return (du * du) + (dv * dv) <= _comparisonOverride.ClearRadius * _comparisonOverride.ClearRadius;
        }

        // 나무: 줄기 충돌(4x4 칸, 높이 6칸)을 덮는 십자 밑동 + 가는 윗줄기 + 크기가 다른 수관 덩어리들. 해시로 크기·덩어리 배치가 달라진다.
        private void AddMeadowTree(MeshBuilder builder, int u, int v, int ground, TreeKind kind)
        {
            if (_comparisonOverride.Graytail)
            {
                AddGraytailTree(builder, u, v, ground, kind);
                return;
            }

            int hash = Hash(new Int3(u, v, 7), 5);
            float spread = 0.9f + ((hash % 3) * 0.12f);
            int extra = (hash >> 5) % 2;
            float mirror = ((hash >> 9) & 1) == 0 ? 1f : -1f;
            float cx = 2f;
            float cz = 2f;

            // 밑동 판과 십자 줄기(전체 폭 3.6칸, 충돌 4x4 를 거의 덮는다).
            MeadowBox(builder, u, v, ground, cx, 0.5f, cz, new Vector3(4f, 1f, 2.6f), CompBark + 2);
            MeadowBox(builder, u, v, ground, cx, 0.5f, cz, new Vector3(2.6f, 1f, 4f), CompBark + 2);
            MeadowBox(builder, u, v, ground, cx, 3.5f, cz, new Vector3(3.6f, 5f, 2.6f), CompBark);
            MeadowBox(builder, u, v, ground, cx, 3.5f, cz, new Vector3(2.6f, 5f, 3.6f), CompBark + 1);

            // 충돌 높이(6칸) 위는 줄기가 가늘어져 수관 아래가 읽힌다.
            float trunkTop = 6f + extra;
            MeadowBox(builder, u, v, ground, cx, 6f + ((trunkTop - 6f) * 0.5f) + 1.5f, cz, new Vector3(2.4f, 3f + (trunkTop - 6f), 2.4f), CompBark);

            float crownBase = trunkTop + 3f;
            int dark = CompLeaf + 2;
            int mid = CompLeaf;
            int light = CompLeaf + 1;
            if (kind == TreeKind.Blossom || kind == TreeKind.Autumn)
            {
                int flat = kind == TreeKind.Blossom ? LeafBlossom : LeafAutumn;
                dark = flat + 2;
                mid = flat;
                light = flat + 1;
            }

            // 아랫층 넓은 덩어리 → 윗층 → 꼭대기, 옆으로 튀어나온 덩어리 둘, 아래로 처진 덩어리 하나.
            MeadowBox(builder, u, v, ground, cx, crownBase + 1.5f, cz, new Vector3(9f * spread, 3f, 9f * spread), mid);
            MeadowBox(builder, u, v, ground, cx - (0.8f * mirror), crownBase + 4f, cz + 0.6f, new Vector3(6.4f * spread, 2f, 6.2f * spread), light);
            MeadowBox(builder, u, v, ground, cx + (0.4f * mirror), crownBase + 5.8f, cz - 0.4f, new Vector3(3.6f * spread, 1.6f, 3.4f * spread), light);
            MeadowBox(builder, u, v, ground, cx + (5.2f * mirror * spread), crownBase + 0.8f, cz - 2.6f, new Vector3(4.2f, 2.6f, 4.0f), dark);
            MeadowBox(builder, u, v, ground, cx - (4.8f * mirror * spread), crownBase + 1.1f, cz + 3.4f, new Vector3(3.8f, 2.4f, 3.6f), mid);
            MeadowBox(builder, u, v, ground, cx + (1.6f * mirror), crownBase - 0.6f, cz + 3.2f * spread, new Vector3(3f, 1.6f, 3f), dark);
        }

        private void AddMeadowDecoration(MeshBuilder builder, int u, int v, int height, Int3 source, Decoration kind, int hash, Biome biome)
        {
            if (InMeadowClear(u, v))
            {
                return;
            }

            if (_comparisonOverride.Graytail)
            {
                AddGraytailDecoration(builder, u, v, height, kind, hash);
                return;
            }

            int pick = (hash >> 7) % FlowerCount;
            switch (kind)
            {
                case Decoration.Flower:
                    AddMeadowFlowers(builder, u, v, height, hash, pick);
                    break;
                case Decoration.TallGrass:
                    AddMeadowGrass(builder, u, v, height, hash, 5);
                    break;
                case Decoration.SmallStone:
                    // 작은 돌은 3분의 1만 남겨 이동·전투 공간을 비운다. PROVISIONAL(확정 아님).
                    if ((hash >> 9) % 3 == 0)
                    {
                        AddMeadowRockSmall(builder, u, v, height, hash);
                    }

                    break;
                case Decoration.Boulder:
                    if (((hash >> 3) & 1) == 0)
                    {
                        AddMeadowRockTall(builder, u, v, height, hash);
                    }
                    else
                    {
                        AddMeadowRockFlat(builder, u, v, height, hash);
                    }

                    break;
                case Decoration.Bush:
                    MeadowBox(builder, u, v, height, 1f, 1.1f, 1f, new Vector3(2.8f, 2.2f, 2.6f), CompLeaf);
                    MeadowBox(builder, u, v, height, 1.5f, 1.8f, 0.7f, new Vector3(1.6f, 1.2f, 1.6f), CompLeaf + 1);
                    break;
                case Decoration.Log:
                    Vector3 size = (hash & 1) == 0 ? new Vector3(3.6f, 1.2f, 1.4f) : new Vector3(1.4f, 1.2f, 3.6f);
                    MeadowBox(builder, u, v, height, 1f, 0.6f, 1f, size, CompBark);
                    break;
                case Decoration.Mushroom:
                    MeadowBox(builder, u, v, height, 1f, 0.6f, 1f, new Vector3(0.6f, 1.2f, 0.6f), MushroomStem);
                    MeadowBox(builder, u, v, height, 1f, 1.5f, 1f, new Vector3(1.8f, 0.8f, 1.8f), MushroomCap);
                    break;
            }
        }

        // 길 가장자리(턱 위쪽 모서리)와 나무 밑동 둘레에 작은 풀·꽃 군집을 더한다. 기존 장식과 별개이며 충돌은 없다.
        private void AddMeadowClusters(MeshBuilder builder, int u, int v)
        {
            if (_comparisonOverride.Graytail)
            {
                AddGraytailClusters(builder, u, v);
                return;
            }

            if (u % ClusterSpacing != 0 || v % ClusterSpacing != 0)
            {
                return;
            }

            Int3 source = _surface.SourceColumn(u, v);
            if (!UseMeadow(u, v, source) || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f) || IsTrunk(u, v) || InMeadowClear(u, v))
            {
                return;
            }

            int height = _surface.HeightAt(u, v);
            if (height <= 0 || height > _surface.RockHeight || _surface.IsWaterAt(u, v) || MouthColorAt(u, v) != null)
            {
                return;
            }

            int hash = Hash(new Int3(u, v, 11), 17);
            if (NearTreeBase(u, v) && hash % 100 < TreeBaseClusterPercent)
            {
                AddMeadowGrass(builder, u, v, height, hash, 4);
                if ((hash >> 8) % 3 == 0)
                {
                    AddMeadowFlowers(builder, u + 2, v + 1, height, hash, (hash >> 12) % FlowerCount);
                }

                return;
            }

            if (IsTopEdge(u, v, height) && hash % 100 < EdgeClusterPercent)
            {
                AddMeadowGrass(builder, u, v, height, hash, 3);
            }
        }

        private bool IsTopEdge(int u, int v, int height)
        {
            return _surface.HeightAt(u + 1, v) < height || _surface.HeightAt(u - 1, v) < height
                || _surface.HeightAt(u, v + 1) < height || _surface.HeightAt(u, v - 1) < height;
        }

        // 근처 격자 칸의 나무 밑동(줄기 중심)에서 TreeBaseNear..TreeBaseFar 칸 떨어진 열인가.
        private bool NearTreeBase(int u, int v)
        {
            int gridU = u / TreeGrid;
            int gridV = v / TreeGrid;
            for (int du = -1; du <= 1; du++)
            {
                for (int dv = -1; dv <= 1; dv++)
                {
                    if (gridU + du < 0 || gridV + dv < 0)
                    {
                        continue;
                    }

                    PlacedTree? tree = TreeIn(new Vector2Int(gridU + du, gridV + dv));
                    if (tree == null)
                    {
                        continue;
                    }

                    float x = u - (tree.Value.Position.x + 2f);
                    float z = v - (tree.Value.Position.y + 2f);
                    float distance = Mathf.Sqrt((x * x) + (z * z));
                    if (distance >= TreeBaseNear && distance <= TreeBaseFar)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // 풀 군집: 높이·굵기가 다른 가는 덩어리 count 개를 약 3칸 안에 모아 세운다.
        private void AddMeadowGrass(MeshBuilder builder, int u, int v, int height, int hash, int count)
        {
            int blade = CompLeaf;
            for (int i = 0; i < count; i++)
            {
                int bladeHash = Hash(new Int3(hash & 0xffff, i, 3), 29);
                float du = 0.4f + ((bladeHash % 100) * 0.022f);
                float dv = 0.4f + (((bladeHash >> 7) % 100) * 0.022f);
                float tall = 1.2f + ((bladeHash >> 14) % 5) * 0.4f;
                MeadowBox(builder, u, v, height, du, tall * 0.5f, dv, new Vector3(0.6f, tall, 0.6f), blade + (i % 2 == 0 ? 1 : 0));
            }
        }

        // 작은 꽃: 가는 줄기 위에 십자 꽃잎과 노란 중심. 세 송이를 모은다.
        private void AddMeadowFlowers(MeshBuilder builder, int u, int v, int height, int hash, int pick)
        {
            for (int i = 0; i < 3; i++)
            {
                int flowerHash = Hash(new Int3(hash & 0xffff, i, 5), 31);
                float du = 0.5f + ((flowerHash % 100) * 0.018f);
                float dv = 0.5f + (((flowerHash >> 7) % 100) * 0.018f);
                float top = 1.4f + ((flowerHash >> 14) % 3) * 0.3f;
                int petal = Flower + PetalOffsets[(pick + i) % PetalOffsets.Length];
                MeadowBox(builder, u, v, height, du, top * 0.5f, dv, new Vector3(0.3f, top, 0.3f), CompLeaf + 2);
                MeadowBox(builder, u, v, height, du, top + 0.25f, dv, new Vector3(0.7f, 0.5f, 0.7f), Flower + 1);
                MeadowBox(builder, u, v, height, du + 0.5f, top + 0.25f, dv, new Vector3(0.5f, 0.4f, 0.5f), petal);
                MeadowBox(builder, u, v, height, du - 0.5f, top + 0.25f, dv, new Vector3(0.5f, 0.4f, 0.5f), petal);
                MeadowBox(builder, u, v, height, du, top + 0.25f, dv + 0.5f, new Vector3(0.5f, 0.4f, 0.5f), petal);
                MeadowBox(builder, u, v, height, du, top + 0.25f, dv - 0.5f, new Vector3(0.5f, 0.4f, 0.5f), petal);
            }
        }

        // 바위 A(높은 바위): 밑이 넓고 위로 갈수록 좁아지는 세 덩어리.
        private void AddMeadowRockTall(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float m = ((hash >> 5) & 1) == 0 ? 1f : -1f;
            MeadowBox(builder, u, v, height, 1.5f, 0.9f, 1.5f, new Vector3(3.4f, 1.8f, 3.0f), CompRock + 2);
            MeadowBox(builder, u, v, height, 1.5f + (0.3f * m), 2.4f, 1.4f, new Vector3(2.4f, 1.4f, 2.0f), CompRock);
            MeadowBox(builder, u, v, height, 1.5f - (0.2f * m), 3.5f, 1.5f, new Vector3(1.2f, 0.8f, 1.2f), CompRock + 1);
        }

        // 바위 B(낮고 넓은 바위): 납작한 판 위에 작은 덩어리 둘.
        private void AddMeadowRockFlat(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float m = ((hash >> 6) & 1) == 0 ? 1f : -1f;
            MeadowBox(builder, u, v, height, 2f, 0.5f, 1.4f, new Vector3(4.2f, 1f, 2.6f), CompRock + 2);
            MeadowBox(builder, u, v, height, 2f - (0.9f * m), 1.4f, 1.1f, new Vector3(2.2f, 0.9f, 1.8f), CompRock);
            MeadowBox(builder, u, v, height, 2f + (1.2f * m), 1.2f, 1.9f, new Vector3(1.2f, 0.6f, 1.2f), CompRock + 1);
        }

        // 바위 C(작은 돌): 덩어리 둘.
        private void AddMeadowRockSmall(MeshBuilder builder, int u, int v, int height, int hash)
        {
            float m = ((hash >> 4) & 1) == 0 ? 1f : -1f;
            MeadowBox(builder, u, v, height, 1f, 0.5f, 1f, new Vector3(1.6f, 1f, 1.4f), CompRock);
            MeadowBox(builder, u, v, height, 1f + (0.7f * m), 0.3f, 1.4f, new Vector3(0.9f, 0.6f, 0.9f), CompRock + 2);
        }
    }
}
