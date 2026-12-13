using UnityEngine;

namespace CUBE.Shared
{
    /// <summary>
    /// 코드로 만드는 재질이 쓰는 URP 기본 셰이더. 이름으로 찾는 비용을 한 번만 치르고, 화면마다 흩어진 대체 셰이더 목록을 한곳에 둔다.
    /// 프로젝트는 URP 전용이라 내장 파이프라인의 "Standard" 는 대체로 쓰지 않는다(URP 에서는 분홍색 오류 셰이더로 그려진다).
    /// </summary>
    public static class PipelineShaders
    {
        private static Shader _lit;
        private static Shader _unlit;

        /// <summary>URP Lit. 찾지 못하면 null.</summary>
        public static Shader Lit => _lit != null ? _lit : _lit = Shader.Find("Universal Render Pipeline/Lit");

        /// <summary>URP Unlit. 없으면 내장 Unlit/Color, 그것도 없으면 <see cref="Lit"/>.</summary>
        public static Shader Unlit
        {
            get
            {
                if (_unlit == null)
                {
                    _unlit = Shader.Find("Universal Render Pipeline/Unlit");
                    if (_unlit == null)
                    {
                        _unlit = Shader.Find("Unlit/Color");
                    }

                    if (_unlit == null)
                    {
                        _unlit = Lit;
                    }
                }

                return _unlit;
            }
        }
    }
}
