using System.Collections.Generic;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 잘게 쪼갠 복셀(§86, Graytail 비교 시안): 블록 나무·군계 대형 오브젝트의 굵은 복셀(2블록)을 1블록 복셀 여덟 개로 나눈 뒤
    /// 겉면을 칸마다 다르게 다듬는다. 잎·버섯 갓처럼 무른 덩어리는 겉 칸을 듬성듬성 깎고 몇 칸을 밖으로 내밀어 숲 3D 수관처럼 들쭉날쭉하게,
    /// 줄기·돌·수정처럼 단단한 것은 모서리 칸만 가끔 깎는다. 명암을 주는 색(3단)은 작은 칸마다 명암이 달라진다.
    /// <see cref="GrasslandComparisonOverride.VoxelCrowns"/> 가 켜져 있을 때만 쓴다. PROVISIONAL(확정 아님): 깎기·내밀기 비율은 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private const int FineSplit = 2;

        // 겉 칸을 깎는 비율(%): 무른 덩어리 / 단단한 모서리. 밖으로 내미는 비율(%): 무른 덩어리. PROVISIONAL(확정 아님).
        private const int SoftCarve = 26;
        private const int HardChip = 12;
        private const int SoftBump = 10;

        private readonly Dictionary<Vector3Int, int> _fineVoxels = new();
        private readonly List<Vector3Int> _fineRemove = new();
        private readonly List<KeyValuePair<Vector3Int, int>> _fineAdd = new();
        private HashSet<int> _softColors;

        private void EmitFineVoxels(MeshBuilder builder, int u, int v, int ground, Dictionary<Vector3Int, int> voxels, bool shade)
        {
            _fineVoxels.Clear();
            foreach (KeyValuePair<Vector3Int, int> voxel in voxels)
            {
                Vector3Int origin = voxel.Key * FineSplit;
                for (int x = 0; x < FineSplit; x++)
                {
                    for (int y = 0; y < FineSplit; y++)
                    {
                        for (int z = 0; z < FineSplit; z++)
                        {
                            _fineVoxels[origin + new Vector3Int(x, y, z)] = voxel.Value;
                        }
                    }
                }
            }

            int salt = (u * 31) + (v * 17);
            CarveFineVoxels(salt);
            float fine = TreeScale / (float)FineSplit;
            foreach (KeyValuePair<Vector3Int, int> voxel in _fineVoxels)
            {
                Vector3Int cell = voxel.Key;
                Vector3 center = new Vector3(u, ground, v) + ((new Vector3(cell.x, cell.y, cell.z) + (Vector3.one * 0.5f)) * fine);
                int color = shade ? voxel.Value + Shade(u + cell.x, ground + cell.y, v + cell.z) : voxel.Value;
                foreach (Vector3Int direction in Directions)
                {
                    if (!_fineVoxels.ContainsKey(cell + direction))
                    {
                        builder.AddFace(ToPosition(center.x, center.y, center.z), Vector3.one * fine, direction, color, BasisAt(center.x, center.z));
                    }
                }
            }

            _fineVoxels.Clear();
        }

        // 깎기·내밀기는 다듬기 전 모양을 기준으로 정한다(깎은 자리 옆을 또 깎아 구멍이 번지지 않게).
        private void CarveFineVoxels(int salt)
        {
            _fineRemove.Clear();
            _fineAdd.Clear();
            foreach (KeyValuePair<Vector3Int, int> voxel in _fineVoxels)
            {
                Vector3Int cell = voxel.Key;
                bool soft = IsSoftColor(voxel.Value);
                int open = 0;
                bool openBelow = false;
                foreach (Vector3Int direction in Directions)
                {
                    if (!_fineVoxels.ContainsKey(cell + direction))
                    {
                        open++;
                        openBelow |= direction == Vector3Int.down;
                    }
                }

                if (open == 0 || cell.y < FineSplit)
                {
                    continue;
                }

                int roll = CrownHash(cell.x, cell.y, cell.z, salt) % 100;
                if (soft)
                {
                    // 한 면만 드러난 칸을 깎으면 안쪽 칸이 드러나 들쭉날쭉해진다. 아래가 빈 칸(처마)은 덜 깎는다.
                    if (roll < (openBelow ? SoftCarve / 2 : SoftCarve))
                    {
                        _fineRemove.Add(cell);
                    }
                    else if (roll >= 100 - SoftBump)
                    {
                        Vector3Int outward = PickOpenSide(cell, salt);
                        if (outward != Vector3Int.zero)
                        {
                            _fineAdd.Add(new KeyValuePair<Vector3Int, int>(cell + outward, voxel.Value));
                        }
                    }
                }
                else if (open >= 3 && roll < HardChip)
                {
                    // 단단한 것은 모서리·꼭짓점 칸(세 면 이상 드러난 칸)만 가끔 떨어져 나간다.
                    _fineRemove.Add(cell);
                }
            }

            foreach (Vector3Int cell in _fineRemove)
            {
                _fineVoxels.Remove(cell);
            }

            foreach (KeyValuePair<Vector3Int, int> bump in _fineAdd)
            {
                _fineVoxels.TryAdd(bump.Key, bump.Value);
            }
        }

        // 드러난 옆·윗면 하나를 골라 그쪽으로 한 칸 내민다(아래로는 내밀지 않는다).
        private Vector3Int PickOpenSide(Vector3Int cell, int salt)
        {
            int start = CrownHash(cell.x, cell.y, cell.z, salt + 5) % CrownDirections.Length;
            for (int i = 0; i < CrownDirections.Length; i++)
            {
                Vector3Int direction = CrownDirections[(start + i) % CrownDirections.Length];
                if (direction != Vector3Int.down && !_fineVoxels.ContainsKey(cell + direction))
                {
                    return direction;
                }
            }

            return Vector3Int.zero;
        }

        // 잎·수양버들·버섯 갓처럼 무른 덩어리의 색(명암 3단 색은 첫째 번호).
        private bool IsSoftColor(int color)
        {
            _softColors ??= new HashSet<int>
            {
                Leaf, LeafPine, LeafAutumn, LeafBlossom,
                PC(PropColor.WillowLeaf), PC(PropColor.WillowDark),
                PC(PropColor.CapRose), PC(PropColor.CapApricot), PC(PropColor.CapPlum),
            };
            return _softColors.Contains(color);
        }
    }
}
