using CUBE.Shared;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 소품·나무·절삭면 같은 단색 상자를 바닥과 같은 시안 셰이더로 그린다. 같은 해·구름 그림자·색온도를 받고,
    /// 바닥 텍스처와 같은 도트 크기의 회색 잔무늬를 깔아 "색만 칠한 상자"로 보이지 않게 한다.
    /// 시안(Graytail)이 꺼지면 원래 URP Lit 재질로 되돌린다. PROVISIONAL(확정 아님): 잔무늬 세기·분포는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        private Material[] _litLow;
        private Material[] _grainLow;
        private Material _roofGhostCustom;

        // 시안 셰이더로 옮길 단색 재질인가. 물·반투명 지붕·발광 재질은 지금 모양을 지킨다.
        private bool IsGrainable(int index)
        {
            if (index >= CompGrass || index == RoofGhost || index == WaterShallow || index == WaterDeep)
            {
                return false;
            }

            if (index == ZoneLava || index == TorchFlame || IsEmissiveProp(index))
            {
                return false;
            }

            return !(index >= StratumBase && (index - StratumBase) == ((int)BiomeKind.Volcano * BiomePalette.StratumCount) + 4);
        }

        // 수면 윗면에 쓰이는 재질인가(기본 얕은/깊은 물 + 수심 무늬 3종). 물결 연출을 받는다.
        private static bool IsWaterSurfaceMaterial(int index)
        {
            return index == WaterShallow || index == WaterDeep
                || index == PropBase + (int)PropColor.WaterShelf
                || index == PropBase + (int)PropColor.WaterAbyss
                || index == PropBase + (int)PropColor.WaterRipple;
        }

        // 수정 군계의 결정 색(디렉터 요청: 결정 광택 유지).
        private static bool IsCrystalProp(int index)
        {
            switch ((PropColor)(index - PropBase))
            {
                case PropColor.Amethyst:
                case PropColor.MintCrystal:
                case PropColor.QuartzWhite:
                case PropColor.SpireViolet:
                case PropColor.SpireLilac:
                case PropColor.SpireMint:
                case PropColor.ShardClear:
                    return index >= PropBase;
                default:
                    return false;
            }
        }

        // 시안이 켜지면 단색 재질을 잔무늬 재질로 바꾸고, 꺼지면 원래 재질로 되돌린다. _materials 가 기본 재질 배열일 때 부른다.
        private void SwapGrainMaterials(DetailLookProfile comparison)
        {
            bool grain = comparison != null && comparison.Graytail && comparison.CustomShader != null;
            if (_litLow == null)
            {
                _litLow = new Material[CompGrass];
                for (int i = 0; i < CompGrass; i++)
                {
                    _litLow[i] = _materials[i];
                }
            }

            if (grain && _grainLow == null)
            {
                PropSurfaceMaterial.Configure(
                    comparison.CustomShader,
                    comparison.GrassTexture != null ? comparison.GrassTexture.width : 64,
                    comparison.TileWorldSize,
                    BlockSize,
                    comparison.BaseWorldHeight);
                _grainLow = new Material[CompGrass];
                for (int i = 0; i < CompGrass; i++)
                {
                    if (IsGrainable(i) || IsWaterSurfaceMaterial(i))
                    {
                        _grainLow[i] = PropSurfaceMaterial.Create(_litLow[i].GetColor(ShaderIds.BaseColor), 0f, IsCrystalProp(i) ? PropSurfaceMaterial.CrystalGloss : 0f);
                        if (IsWaterSurfaceMaterial(i))
                        {
                            // 수면 윗면만 물결·반짝임·물가 거품을 그린다(셰이더가 이 값과 정점 표식을 함께 본다).
                            _grainLow[i].SetFloat("_WaterMat", 1f);
                        }
                        else if (i == CutCap)
                        {
                            // 동굴 절단면 캡은 가장 어두운 심층 암석 단면 모드로 그려 걷는 바닥과 헷갈리지 않게 한다.
                            _grainLow[i].SetFloat("_CutCap", 1f);
                        }
                    }
                }
            }

            if (grain && comparison.RoofGhostShader != null && _roofGhostCustom == null)
            {
                _roofGhostCustom = new Material(comparison.RoofGhostShader) { name = "Graytail_RoofGhost" };
                _roofGhostCustom.SetFloat("_VoxelStep", BlockSize);
            }

            for (int i = 0; i < CompGrass; i++)
            {
                if (i == RoofGhost && grain && _roofGhostCustom != null)
                {
                    _materials[i] = _roofGhostCustom;
                }
                else
                {
                    _materials[i] = grain && _grainLow[i] != null ? _grainLow[i] : _litLow[i];
                }
            }
        }

        // 시안 재질 사본은 _materials 에 들어 있지 않을 때도 있어 따로 지운다(원래 재질은 Dispose 가 _materials 로 지운다).
        private void ReleaseGrainMaterials()
        {
            for (int i = 0; _litLow != null && i < _litLow.Length; i++)
            {
                _materials[i] = _litLow[i];
                if (_grainLow?[i] != null)
                {
                    Object.Destroy(_grainLow[i]);
                }
            }

            if (_roofGhostCustom != null)
            {
                Object.Destroy(_roofGhostCustom);
                _roofGhostCustom = null;
            }
        }
    }
}
