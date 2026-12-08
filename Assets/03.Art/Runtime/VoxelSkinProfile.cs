using UnityEngine;

namespace CUBE.Art
{
    /// <summary>외관 종류별 KUBIKOS 프리팹 목록. 메뉴 <c>CUBE/Art/Rebuild Skin Profile</c>로 만든다.</summary>
    public sealed class VoxelSkinProfile : ScriptableObject
    {
        private const float Overlap = 1.04f;

        [SerializeField] private GameObject[] _grass;
        [SerializeField] private GameObject[] _soil;
        [SerializeField] private GameObject[] _deepSoil;
        [SerializeField] private GameObject[] _rock;
        [SerializeField] private GameObject[] _snow;
        [SerializeField] private GameObject[] _trees;
        [SerializeField] private GameObject[] _flowers;
        [SerializeField] private GameObject[] _tufts;
        [SerializeField] private GameObject[] _stones;
        [SerializeField] private Material[] _originalMaterials;
        [SerializeField] private Material[] _softMaterials;

        /// <summary>복셀 위치에 세울 나무.</summary>
        public GameObject[] Trees => _trees;

        /// <summary>꽃.</summary>
        public GameObject[] Flowers => _flowers;

        /// <summary>풀 포기.</summary>
        public GameObject[] Tufts => _tufts;

        /// <summary>작은 바위.</summary>
        public GameObject[] Stones => _stones;

        /// <summary>
        /// 1x1x1 큐브 렌더러에 KUBIKOS 메시·머티리얼을 입힌다. 렌더러를 새로 만들지 않으므로 컷어웨이 같은 기존 참조가 유지된다.
        /// KUBIKOS 큐브는 바닥 중앙 피벗이라 위치를 반 칸 내린다. 같은 렌더러에 두 번 호출하지 않는다.
        /// </summary>
        /// <returns>입혔으면 true. 대상 종류가 아니면 false.</returns>
        public bool Dress(Renderer voxel, SkinKind kind, int hash)
        {
            GameObject[] set = kind switch
            {
                SkinKind.Grass => _grass,
                SkinKind.Soil => _soil,
                SkinKind.DeepSoil => _deepSoil,
                SkinKind.Rock => _rock,
                SkinKind.Snow => _snow,
                _ => null,
            };
            if (set == null || set.Length == 0)
            {
                return false;
            }

            GameObject source = set[(hash & 0x7fffffff) % set.Length];
            voxel.GetComponent<MeshFilter>().sharedMesh = source.GetComponentInChildren<MeshFilter>().sharedMesh;
            voxel.sharedMaterial = Soft(source.GetComponentInChildren<MeshRenderer>().sharedMaterial);
            // 둥근 모서리 틈으로 속이 비치지 않게 살짝 키운다. 윗면 높이는 원래 칸과 같게 둔다.
            voxel.transform.position += Vector3.up * (0.5f - Overlap);
            voxel.transform.localScale = Vector3.one * Overlap;
            return true;
        }

        /// <summary>원본 KUBIKOS 머티리얼에 대응하는 부드러운 복사본. 없으면 원본을 돌려준다.</summary>
        public Material Soft(Material original)
        {
            int index = _originalMaterials == null ? -1 : System.Array.IndexOf(_originalMaterials, original);
            return index < 0 ? original : _softMaterials[index];
        }
    }
}
