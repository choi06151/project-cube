using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>나무 배치(격자 칸마다 하나 이하)와 블록 나무 모양.</summary>
    public sealed partial class DetailWorld
    {
        private readonly struct PlacedTree
        {
            public PlacedTree(Vector2Int position, TreeKind kind, Biome biome)
            {
                Position = position;
                Kind = kind;
                Biome = biome;
            }

            public Vector2Int Position { get; }

            public TreeKind Kind { get; }

            public Biome Biome { get; }
        }

        // 격자 한 칸에 나무가 있으면 그 줄기 열. 지대가 종류와 밀도를 정하고, 평평한 땅에만 선다.
        private PlacedTree? TreeIn(Vector2Int grid)
        {
            if (_trees.TryGetValue(grid, out PlacedTree? cached))
            {
                return cached;
            }

            PlacedTree? tree = null;
            int centerU = (grid.x * TreeGrid) + (TreeGrid / 2);
            int centerV = (grid.y * TreeGrid) + (TreeGrid / 2);
            if (centerU < _surface.Width - (3 * PropScale) && centerV < _surface.Width - (3 * PropScale))
            {
                int hash = Hash(_surface.SourceColumn(centerU, centerV), 1);
                int jitterStep = Mathf.Max(1, PropScale / 2);
                int u = centerU + ((((hash >> 8) % 3) - 1) * jitterStep);
                int v = centerV + ((((hash >> 16) % 3) - 1) * jitterStep);
                int height = _surface.HeightAt(u, v);
                bool walkableGround = height > 0 && height <= _surface.RockHeight && !_surface.IsWaterAt(u, v);
                // 시안 v3 의 두툼한 절벽 단에서는 줄기 발치가 단 경계에 걸쳐 공중에 뜨지 않게 거의 평평한 땅만 쓴다.
                // 숲도 같다(디렉터 2026-12-20 "공중에 떠 있는 나무"): 기존 허용 폭 PropScale(4)이면 4x4 발치 한쪽이 최대 4칸 낮은 비탈에도 서서 줄기가 허공에 뜬다
                // (측정: 숲 나무 138그루 중 발치 높이 차 2칸 이상이 45그루). PROVISIONAL(확정 아님).
                bool terraceLook = _lookProfile != null && _lookProfile.Terrace != null
                    && _lookProfile.ContainsOnFace(_surface.FaceNormal, u, v);
                bool forestGround = _biomes != null && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Forest;
                int footTolerance = terraceLook || forestGround ? 1 : PropScale;
                for (int du = 0; du < PropScale && walkableGround; du++)
                {
                    for (int dv = 0; dv < PropScale && walkableGround; dv++)
                    {
                        walkableGround = Mathf.Abs(_surface.HeightAt(u + du, v + dv) - height) <= footTolerance
                            && !_surface.IsWaterAt(u + du, v + dv);
                    }
                }

                if (walkableGround)
                {
                    Int3 source = _surface.SourceColumn(u, v);
                    Biome scatterBiome = _scatter.BiomeAt(source);
                    TreeKind kind;
                    if (_biomes != null)
                    {
                        BiomeKind slotBiome = SlotBiomeAt(source);
                        kind = _scatter.TreeAt(source, slotBiome, _surface.ZoneAt(u, v), _surface.CoverPlaceAt(u, v));
                    }
                    else
                    {
                        kind = _scatter.TreeAt(source, scatterBiome);
                    }

                    if (kind != TreeKind.None)
                    {
                        tree = new PlacedTree(new Vector2Int(u, v), kind, scatterBiome);
                    }
                }
            }

            _trees[grid] = tree;
            return tree;
        }

        // 나무: 지형 블록 1칸 단위 복셀로 쌓는다(디렉터 요청 2026-12-09: 레퍼런스처럼 가는 줄기와 좁은 수관, 캐릭터의 3~4배 키).
        // 줄기는 2x2 칸이고 층 폭은 줄기 기준 reach 만큼 사방으로 넓어진다. 소나무는 뾰족한 층층, 키 큰 나무는 긴 줄기, 벚꽃은 넓은 수관이다.
        private void AddTree(MeshBuilder builder, int u, int v)
        {
            PlacedTree tree = TreeIn(new Vector2Int(u / TreeGrid, v / TreeGrid)).Value;
            int ground = _surface.HeightAt(u, v);
            if (!IsBiomeLarge(tree.Kind) && UseMeadow(u, v, _surface.SourceColumn(u, v)))
            {
                AddMeadowTree(builder, u, v, ground, tree.Kind);
                return;
            }

            // 주인공을 가릴 때 한 그루만 반투명하게 하려고 청크와 따로 담는다.
            MeshBuilder treeBuilder = BeginFadeTree(builder);
            BuildBlockTree(treeBuilder, u, v, ground, tree);
            FinishBlockFadeTree(treeBuilder);
        }

        // 복셀로 쌓는 나무·대형 오브젝트의 면을 채운다(초원·숲의 시안 나무는 제외).
        private void BuildBlockTree(MeshBuilder builder, int u, int v, int ground, PlacedTree tree)
        {
            if (IsBiomeLarge(tree.Kind))
            {
                if (tree.Kind == TreeKind.ObsidianPillar && UseShapedLandmarks)
                {
                    AddBasaltPillar(builder, u, v, ground, Hash(new Int3(u, v, 9), 6));
                    return;
                }

                // 군계 전용 대형 오브젝트(수양버들·기둥선인장·거대 우산버섯·수정 스파이어·유빙 갈빗대·흑요석 기둥·탄화 고사목).
                var large = new Dictionary<Vector3Int, int>();
                BuildBiomeLarge(large, tree.Kind, Hash(new Int3(u, v, 9), 6));
                _fineJagged = tree.Kind == TreeKind.CrystalSpire || tree.Kind == TreeKind.SandstonePillar || tree.Kind == TreeKind.ObsidianPillar;
                EmitVoxels(builder, u, v, ground, large, false, BuildPurpose.Screen);
                _fineJagged = false;
                return;
            }

            int leaf = LeafOf(tree.Biome, tree.Kind);
            var voxels = new Dictionary<Vector3Int, int>();
            if (tree.Kind == TreeKind.Pine && SlotBiomeAt(_surface.SourceColumn(u, v)) == BiomeKind.Snow)
            {
                if (UseSnowLook(u, v))
                {
                    AddSnowFir(builder, u, v, ground, Hash(new Int3(u, v, 9), 6));
                    return;
                }

                BuildSnowPine(voxels, Hash(new Int3(u, v, 9), 6));
                EmitVoxels(builder, u, v, ground, voxels, true, BuildPurpose.Screen);
                return;
            }

            int trunk = tree.Kind == TreeKind.Tall ? 6 : 3;
            for (int i = 0; i < trunk; i++)
            {
                for (int du = 0; du < TrunkVoxels; du++)
                {
                    for (int dv = 0; dv < TrunkVoxels; dv++)
                    {
                        voxels[new Vector3Int(du, i, dv)] = Wood;
                    }
                }
            }

            switch (tree.Kind)
            {
                case TreeKind.Pine:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    voxels[new Vector3Int(0, trunk + 4, 0)] = leaf;
                    break;
                case TreeKind.Tall:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    voxels[new Vector3Int(0, trunk + 4, 0)] = leaf;
                    break;
                case TreeKind.Blossom:
                    AddLayer(voxels, trunk, 2, true, leaf);
                    AddLayer(voxels, trunk + 1, 2, true, leaf);
                    AddLayer(voxels, trunk + 2, 1, true, leaf);
                    AddLayer(voxels, trunk + 3, 0, false, leaf);
                    break;
                default:
                    AddLayer(voxels, trunk, 1, true, leaf);
                    AddLayer(voxels, trunk + 1, 1, false, leaf);
                    AddLayer(voxels, trunk + 2, 0, false, leaf);
                    break;
            }

            EmitVoxels(builder, u, v, ground, voxels, true, BuildPurpose.Screen);
        }

        // 한 층의 잎. 줄기(2x2) 둘레로 reach 칸씩 넓어진 정사각형이고, roundCorners 면 네 모서리를 뺀다.
        private static void AddLayer(Dictionary<Vector3Int, int> voxels, int h, int reach, bool roundCorners, int color)
        {
            int last = TrunkVoxels - 1 + reach;
            for (int du = -reach; du <= last; du++)
            {
                for (int dv = -reach; dv <= last; dv++)
                {
                    bool cornerU = du == -reach || du == last;
                    bool cornerV = dv == -reach || dv == last;
                    if (roundCorners && reach > 0 && cornerU && cornerV)
                    {
                        continue;
                    }

                    voxels[new Vector3Int(du, h, dv)] = color;
                }
            }
        }
    }
}
