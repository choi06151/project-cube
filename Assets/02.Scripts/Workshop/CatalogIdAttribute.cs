using UnityEngine;

namespace CUBE.Workshop
{
    /// <summary>문자열 칸을 실제 카탈로그에서 검색해 고르는 목록으로 보여 준다(저장되는 값은 ID 뿐이다).</summary>
    public sealed class CatalogIdAttribute : PropertyAttribute
    {
        public CatalogIdAttribute(CatalogKind kind)
        {
            Kind = kind;
        }

        public CatalogKind Kind { get; }
    }
}
