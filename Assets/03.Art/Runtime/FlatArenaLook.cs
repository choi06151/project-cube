using System;
using System.Collections.Generic;
using CUBE.Combat;
using CUBE.Shared;
using CUBE.World;
using CUBE.WorldSelect;
using UnityEngine;

namespace CUBE.Art
{
    /// <summary>
    /// 평지 한 장을 탐험의 현재 초원 화면(시안 v3)과 같은 재질·햇빛·화면 후처리로 보여 준다. 새 아트를 만들지 않고 기존 자원만 쓴다.
    /// 화면 후처리는 탐험 화면과 같은 <see cref="GraytailPixelPass"/> 를 쓴다: 메인 카메라 → 텍스처 → 후처리 → 표시 카메라.
    /// </summary>
    internal sealed class FlatArenaLook : IDisposable
    {
        private const float SideHeight = 2f;

        // 시안 v3 탐험 지형과 같은 값(DioramaPreviewController.BuildMeadowV3Override). PROVISIONAL(확정 아님).
        private const float PatchStrength = 0.55f;

        // PROVISIONAL(확정 아님): 블록 윗면 테두리 세기.
        private const float BlockLipStrength = 0.75f;

        private readonly Transform _host;
        private readonly Renderer _floor;
        private readonly MeadowV3Rig _rig;
        private readonly HeroDepthOcclusion _hero;
        private readonly GraytailPixelPass _pixelPass;
        private readonly List<UnityEngine.Object> _owned = new();

        private Material _topMaterial;
        private Material _sideMaterial;
        private GameObject _blocks;
        private float _floorTop;
        private Material _postMaterial;
        private GameObject _ground;
        private ArenaBlocks _blockData;
        private Camera _camera;
        private bool _blocksVisible = true;

        /// <summary>지금 입힌 군계.</summary>
        public BiomeKind Biome { get; private set; } = BiomeKind.Grass;

        public FlatArenaLook(Transform host, Renderer floor)
        {
            _host = host;
            _floor = floor;
            _rig = new MeadowV3Rig(host, host);
            _hero = new HeroDepthOcclusion(host, Resources.Load<Shader>("Graytail/GraytailHeroSprite"));
            _pixelPass = new GraytailPixelPass(host);
        }

        /// <summary>바닥 재질·햇빛·후처리를 켠다.</summary>
        public void Enable(Camera camera)
        {
            _camera = camera;
            ApplyLook(GraytailBiomeLook.For(Biome));

            _postMaterial = Own(new Material(Resources.Load<Shader>("Graytail/GraytailScreenPost")) { name = "Graytail_ScreenPost" });
            _postMaterial.SetFloat("_Vignette", MeadowCandidateSpec.V3Vignette);
            _rig.SetActive(true, camera);
            _rig.PostMaterial = _postMaterial;
            _pixelPass.TargetCamera = camera;
            _pixelPass.PostMaterial = _postMaterial;
            _pixelPass.SetActive(true);
        }

        /// <summary>바닥·블록·하늘·햇빛을 다른 군계의 색으로 바꾼다. 모양과 도트 밀도는 그대로다.</summary>
        public void SetBiome(BiomeKind biome)
        {
            Biome = biome;
            if (_camera == null)
            {
                return;
            }

            if (_ground != null)
            {
                UnityEngine.Object.Destroy(_ground);
            }

            if (_blocks != null)
            {
                UnityEngine.Object.Destroy(_blocks);
                _blocks = null;
            }

            ApplyLook(GraytailBiomeLook.For(biome));
            if (_blockData != null)
            {
                BuildBlocks(_blockData);
                ShowBlocks(_blocksVisible);
            }
        }

        private void ApplyLook(GraytailBiomeLook look)
        {
            BuildFloor(look);
            _camera.backgroundColor = look.Sky;
            foreach (Light light in UnityEngine.Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            {
                if (light.type == LightType.Directional)
                {
                    light.color = look.Sun;
                    light.intensity = look.SunIntensity;
                    break;
                }
            }
        }

        /// <summary>한 프레임: 스프라이트 조명·접지 그림자와 초점선을 갱신한다.</summary>
        /// <param name="cutout">플레이어를 가리는 벽을 망점으로 비울지.</param>
        public void Tick(Camera camera, Vector3 focus, bool cutout)
        {
            // 아레나는 닫힌 공간이라 동굴처럼 벽을 망점으로 비운다.
            // 아레나에는 빌보드 필드가 없어 몸통 위치를 넘겨 줄 곳이 없다.
            _hero.Tick(camera, Vector3.up, cutout, true, null);
            _rig.Tick(camera, Vector3.right, Vector3.forward, focus);
        }

        /// <summary>벽·기둥·턱을 바닥과 같은 초원 재질의 블록으로 만든다. <see cref="Enable"/> 뒤에 부른다.</summary>
        public void BuildBlocks(ArenaBlocks blocks)
        {
            _blockData = blocks;
            _blocks = new GameObject("ArenaBlocks");
            _blocks.transform.SetParent(_host, false);
            _blocks.AddComponent<MeshFilter>().sharedMesh = Own(ArenaBlockMesh.Build(blocks, _floorTop));

            // 윗면과 바닥이 같은 풀이라 위에서 보면 이어져 보인다. 블록 윗면만 낭떠러지 쪽에 어두운 테두리를 둔다.
            Material top = Own(new Material(_topMaterial));
            top.SetFloat("_LipStrength", BlockLipStrength);
            _blocks.AddComponent<MeshRenderer>().sharedMaterials = new[] { top, _sideMaterial };
        }

        /// <summary>블록을 보이거나 숨긴다.</summary>
        public void ShowBlocks(bool on)
        {
            _blocksVisible = on;
            if (_blocks != null)
            {
                _blocks.SetActive(on);
            }
        }

        /// <summary>화면 크기가 바뀌면 텍스처를 다시 만든다. LateUpdate 에서 부른다.</summary>
        public void SyncScreen()
        {
            _pixelPass.LateTick();
        }

        public void Dispose()
        {
            _pixelPass.Dispose();
            _rig.Dispose();
            _hero.Dispose();
            foreach (UnityEngine.Object owned in _owned)
            {
                UnityEngine.Object.Destroy(owned);
            }

            _owned.Clear();
        }

        // 씬에 놓인 상자(크기 조절용)를 같은 자리·크기의 탐험 재질 판으로 바꿔 그린다.
        private void BuildFloor(GraytailBiomeLook look)
        {
            Bounds bounds = _floor.bounds;
            _floor.enabled = false;
            Shader shader = Resources.Load<Shader>("Graytail/VoxelDioramaGraytail");
            Material top = FloorMaterial(shader, GraytailMeadowTextures.Grass(look), look, bounds.max.y);
            top.SetFloat("_PatchStrength", PatchStrength);
            Material side = FloorMaterial(shader, GraytailMeadowTextures.Dirt(look), look, bounds.max.y);
            side.SetTextureScale("_BaseMap", new Vector2(0.5f, 0.5f));
            _topMaterial = top;
            _sideMaterial = side;
            _floorTop = bounds.max.y;

            var floor = new GameObject("ArenaGround");
            _ground = floor;
            floor.transform.SetParent(_host, false);
            floor.AddComponent<MeshFilter>().sharedMesh = FloorMesh(bounds);
            floor.AddComponent<MeshRenderer>().sharedMaterials = new[] { top, side };
        }

        private Material FloorMaterial(Shader shader, Texture2D texture, GraytailBiomeLook look, float baseHeight)
        {
            Material material = Own(new Material(shader));
            material.SetTexture(ShaderIds.BaseMap, Own(texture));
            material.SetColor("_HighlightTint", look.Highlight);
            material.SetColor("_ShadowTint", look.Shade);
            material.SetFloat("_VoxelStep", SlotScale.BlockSize);
            material.SetFloat("_BaseHeight", baseHeight);
            return material;
        }

        private Mesh FloorMesh(Bounds b)
        {
            var vertices = new List<Vector3>();
            var normals = new List<Vector3>();
            var uvs = new List<Vector2>();
            var infos = new List<Vector2>();
            var topTriangles = new List<int>();
            var sideTriangles = new List<int>();
            float y = b.max.y;

            void Quad(Vector3 origin, Vector3 right, Vector3 up, Vector3 normal, Vector2 uvOrigin, Vector2 uvSize, Vector2 info, List<int> triangles)
            {
                int start = vertices.Count;
                vertices.AddRange(new[] { origin, origin + up, origin + right + up, origin + right });
                normals.AddRange(new[] { normal, normal, normal, normal });
                uvs.AddRange(new[]
                {
                    uvOrigin, uvOrigin + new Vector2(0f, uvSize.y), uvOrigin + uvSize, uvOrigin + new Vector2(uvSize.x, 0f),
                });
                infos.AddRange(new[] { info, info, info, info });
                triangles.AddRange(new[] { start, start + 1, start + 2, start, start + 2, start + 3 });
            }

            // 윗면 UV 는 월드 좌표(한 타일 = 월드 1)라 바닥 크기를 바꿔도 도트 크기가 같다. 옆면은 칸(0.5) 단위다.
            Quad(new Vector3(b.min.x, y, b.min.z), Vector3.right * b.size.x, Vector3.forward * b.size.z, Vector3.up,
                new Vector2(b.min.x, b.min.z), new Vector2(b.size.x, b.size.z), new Vector2(100f, 0f), topTriangles);
            float rows = SideHeight / SlotScale.BlockSize;
            var sideInfo = new Vector2(rows - 1f, 0f);
            Vector3 down = Vector3.up * SideHeight;
            float bottom = y - SideHeight;
            float columnsX = b.size.x / SlotScale.BlockSize;
            float columnsZ = b.size.z / SlotScale.BlockSize;
            Quad(new Vector3(b.min.x, bottom, b.min.z), Vector3.right * b.size.x, down, Vector3.back, Vector2.zero, new Vector2(columnsX, rows), sideInfo, sideTriangles);
            Quad(new Vector3(b.max.x, bottom, b.max.z), Vector3.left * b.size.x, down, Vector3.forward, Vector2.zero, new Vector2(columnsX, rows), sideInfo, sideTriangles);
            Quad(new Vector3(b.min.x, bottom, b.max.z), Vector3.back * b.size.z, down, Vector3.left, Vector2.zero, new Vector2(columnsZ, rows), sideInfo, sideTriangles);
            Quad(new Vector3(b.max.x, bottom, b.min.z), Vector3.forward * b.size.z, down, Vector3.right, Vector2.zero, new Vector2(columnsZ, rows), sideInfo, sideTriangles);

            var mesh = Own(new Mesh { name = "ArenaGround", subMeshCount = 2 });
            mesh.SetVertices(vertices);
            mesh.SetNormals(normals);
            mesh.SetUVs(0, uvs);
            mesh.SetUVs(1, infos);

            // 나무 그늘·턱 아래·빈터 비중. 비워 두면 셰이더가 쓰레기 값을 읽어 낙엽 흙으로 칠한다.
            mesh.SetUVs(2, new List<Vector3>(new Vector3[vertices.Count]));
            mesh.SetTriangles(topTriangles, 0);
            mesh.SetTriangles(sideTriangles, 1);
            return mesh;
        }

        private T Own<T>(T created)
            where T : UnityEngine.Object
        {
            _owned.Add(created);
            return created;
        }
    }
}
