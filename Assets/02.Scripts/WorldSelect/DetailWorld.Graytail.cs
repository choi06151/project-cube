using System;
using System.Collections.Generic;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원 시안 v3(Graytail 분위기) 비교 후보: 구역 안의 초원 열에만 구름 그림자·국소 광원 셰이더, 두툼한 절벽 단(읽는 높이 필터),
    /// 2D 도트 빌보드 수관·수풀·들꽃, 접지 그림자, 랜턴을 쓴다. 구역 밖·다른 군계·시안을 끈 뒤에는 아무것도 바뀌지 않는다.
    /// PROVISIONAL(확정 아님): 모든 크기·색·밀도·위치는 시험값이다.
    /// </summary>
    public sealed partial class DetailWorld
    {
        // 굴 입구 둘레는 단으로 묶지 않는다(입구 경사와 어긋난다). 블록 단위 반경 제곱.
        private const int TerraceMouthKeepOutSquared = 18 * 18;
        private const int LavaLevelStep = 8;

        // 절벽 가장자리 판정에서 이만큼 낮은 이웃이 있으면 큰 소품을 놓지 않는다(공중에 뜨는 것을 막는다). 블록.
        private const int CliffKeepOut = 2;

        private readonly Dictionary<Vector2Int, List<GameObject>> _billboards = new();
        private readonly List<BillboardSpec> _billboardBuffer = new();
        private Transform _billboardRoot;
        private MeadowBillboardField _billboardField;
        private BillboardFocus _billboardFocus;

        /// <summary>이 지면의 빌보드가 읽는 플레이어·날씨 상태(탐험 화면 하나가 공유).</summary>
        public BillboardFocus BillboardFocus
        {
            get => _billboardFocus;
            set
            {
                _billboardFocus = value;
                if (_billboardField != null)
                {
                    _billboardField.Focus = value;
                }
            }
        }

        // 나무는 청크 메시에서 떼어 한 그루씩 따로 만든다(플레이어를 가리면 통째로 반투명하게 하려고).
        private readonly Dictionary<Vector2Int, List<GameObject>> _fadeTreeObjects = new();
        private readonly List<GameObject> _fadeTreeBuffer = new();
        private readonly List<TreeFadeGroup> _fadeTreeGroupBuffer = new();
        private readonly MeshBuilder _treeBuilder = new(ExtendedPaletteCount);
        private readonly List<int> _treeColors = new();

        private readonly struct BillboardSpec
        {
            public BillboardSpec(Sprite sprite, Vector3 position, float scale, bool flat, Quaternion flatRotation, bool fades, Color tint, TreeFadeGroup tree = null)
            {
                Tree = tree;
                Sprite = sprite;
                Position = position;
                Scale = scale;
                Flat = flat;
                FlatRotation = flatRotation;
                Fades = fades;
                Tint = tint;
            }

            public Sprite Sprite { get; }

            public Vector3 Position { get; }

            public float Scale { get; }

            public bool Flat { get; }

            public Quaternion FlatRotation { get; }

            public bool Fades { get; }

            public Color Tint { get; }

            /// <summary>이 빌보드가 속한 나무(잎 층). 없으면 null.</summary>
            public TreeFadeGroup Tree { get; }
        }

        /// <summary>시안 v3 구역 안의 초원 열인가(재질·소품·빌보드·단 규칙을 쓰는 열).</summary>
        private bool UseGraytail(int u, int v, Int3 source)
        {
            return _lookProfile != null && _lookProfile.Graytail && UseMeadow(u, v, source);
        }

        /// <summary>
        /// 읽는 높이 필터: ① 두툼한 단(시안 초원 구역) ② 평지의 1블록 둔덕·움푹(<see cref="GroundRelief"/>, 탐험 화면 전체).
        /// 단을 먼저 적용한 높이를 기준으로 높낮이를 얹는다. 시안 재질이 꺼져 있으면 원본 그대로다.
        /// </summary>
        private Func<int, int, int, int> BuildHeightFilter(DetailLookProfile comparison)
        {
            if (comparison == null)
            {
                return null;
            }

            bool terraceOnFace = comparison.Terrace != null
                && (!comparison.FaceNormal.HasValue || comparison.FaceNormal.Value.Equals(_surface.FaceNormal));
            GroundRelief relief = comparison.Graytail ? new GroundRelief(ReliefSeed()) : null;
            if (!terraceOnFace && relief == null)
            {
                return null;
            }

            int Terraced(int u, int v, int raw)
            {
                if (!terraceOnFace || raw <= 0 || !comparison.Contains(u, v) || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
                {
                    return raw;
                }

                if (!IsLookBiome(_surface.SourceColumn(u, v)) || _surface.IsWaterAt(u, v) || _surface.IsShoreAt(u, v)
                    || _surface.MouthDistanceSquared(u, v) <= TerraceMouthKeepOutSquared)
                {
                    return raw;
                }

                return comparison.Terrace.Apply(u, v, raw);
            }

            if (relief == null)
            {
                return Terraced;
            }

            int BaseAt(int u, int v)
            {
                int cu = Mathf.Clamp(u, 0, _surface.Width - 1);
                int cv = Mathf.Clamp(v, 0, _surface.Width - 1);
                return Terraced(cu, cv, _surface.UnfilteredHeightAt(cu, cv));
            }

            // 중간 스케일 오르내림(디렉터 승인 2026-12-14): 단·물·모서리 같은 멈춤 칸에서 멀수록 몇 블록까지 완만히 오르내린다.
            // 1블록 둔덕·움푹은 이 높이 위에서 판판한 곳에만 얹는다(이웃 3×3 이 같은 높이일 때).
            Func<int, int, int> swellAt = BuildSwellOffsets(BaseAt);
            // 화면 규모 지형물(돌출 암반·바위 능선·분지·도랑, 2026-12-14 디렉터 요청): 오르내림 위에 절벽 면을 더한다.
            GroundFeatures features = BuildGroundFeatures(BaseAt);
            int Raised(int u, int v, int ground)
            {
                int offset = swellAt(u, v);
                int feature = features.OffsetAt(u, v);
                int height = ground + offset + feature;
                return feature == 0 ? height : Mathf.Clamp(height, 2, _surface.MaxHeight - 3);
            }

            int SwelledAt(int u, int v)
            {
                int cu = Mathf.Clamp(u, 0, _surface.Width - 1);
                int cv = Mathf.Clamp(v, 0, _surface.Width - 1);
                int ground = BaseAt(cu, cv);
                return ground <= 0 ? ground : Raised(cu, cv, ground);
            }

            return (u, v, raw) =>
            {
                int terraced = Terraced(u, v, raw);
                if (terraced > LavaLevelStep && _surface.ZoneAt(u, v) == SurfaceZone.LavaGroove)
                {
                    // 용암은 비탈을 따라 계단이 되지 않고 넓은 평평한 못으로 앉는다(아래로 내림: 둘레 땅보다 낮게 유지).
                    // PROVISIONAL(확정 아님): 못 높이 간격 8블록(4m).
                    return (terraced / LavaLevelStep) * LavaLevelStep;
                }

                int swelled = terraced <= 0 ? terraced : Raised(u, v, terraced);
                return relief.Apply(u, v, swelled, SwelledAt, IsReliefExcluded);
            };
        }

        // 면마다 다른 둔덕 무늬가 나오도록 지형 시드에 면 법선을 섞는다.
        private int ReliefSeed()
        {
            Int3 n = _surface.FaceNormal;
            return unchecked(_surface.Terrain.Seed ^ (((n.X + 2) * 73856093) + ((n.Y + 2) * 19349663) + ((n.Z + 2) * 83492791)));
        }

        // 높낮이를 넣지 않는 열: 모서리 둥근 띠, 물·물가, 굴 입구 둘레, 매끈해야 하는 바닥(빙판·물틈·용암 골·수레길·버섯 선반).
        private bool IsReliefExcluded(int u, int v)
        {
            if (u < 1 || v < 1 || u >= _surface.Width - 1 || v >= _surface.Width - 1 || _surface.IsInEdgeBand(u + 0.5f, v + 0.5f))
            {
                return true;
            }

            if (_surface.IsWaterAt(u, v) || _surface.IsShoreAt(u, v) || _surface.MouthDistanceSquared(u, v) <= TerraceMouthKeepOutSquared)
            {
                return true;
            }

            switch (_surface.ZoneAt(u, v))
            {
                case SurfaceZone.SmoothIce:
                case SurfaceZone.Crevasse:
                case SurfaceZone.LavaGroove:
                case SurfaceZone.Shore:
                case SurfaceZone.ShallowWater:
                case SurfaceZone.DeepWater:
                case SurfaceZone.CartPath:
                case SurfaceZone.CapShelf:
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// 확대 공간의 회전(큐브 좌표 → 화면 좌표)을 알린다. 셰이더는 월드(화면) 좌표로 그리므로 면 축도 같이 돌려 넣는다.
        /// </summary>
        public void SetViewRotation(Quaternion view)
        {
            _viewRotation = view;
            ApplyFaceVectors();
            if (_collisionRoot != null)
            {
                _collisionRoot.localRotation = Quaternion.Inverse(view);
                Physics.SyncTransforms();
            }
        }

        // 이 면의 위·오른쪽·앞쪽(화면 좌표). 셰이더가 윗면 판정·블록 격자·구름 평면을 면 기준으로 그린다.
        private void ApplyFaceVectors()
        {
            var faceUp = (Vector4)(_viewRotation * FaceVector(_faceFrame.Up));
            var faceRight = (Vector4)(_viewRotation * FaceVector(_faceFrame.Right));
            var faceForward = (Vector4)(_viewRotation * FaceVector(_faceFrame.Forward));
            SetFaceVectors(_materials, faceUp, faceRight, faceForward);
            foreach (Material[] set in _biomeSets)
            {
                SetFaceVectors(set, faceUp, faceRight, faceForward);
            }

            for (int i = 0; _grainLow != null && i < _grainLow.Length; i++)
            {
                _grainLow[i]?.SetVector("_GtFaceUp", faceUp);
                _grainLow[i]?.SetVector("_GtFaceR", faceRight);
                _grainLow[i]?.SetVector("_GtFaceF", faceForward);
            }

            if (_roofGhostCustom != null)
            {
                _roofGhostCustom.SetVector("_GtFaceUp", faceUp);
                _roofGhostCustom.SetVector("_GtFaceR", faceRight);
                _roofGhostCustom.SetVector("_GtFaceF", faceForward);
            }
        }

        private static void SetFaceVectors(Material[] set, Vector4 faceUp, Vector4 faceRight, Vector4 faceForward)
        {
            for (int i = CompGrass; set != null && i < TotalPaletteCount && i < set.Length; i++)
            {
                set[i]?.SetVector("_GtFaceUp", faceUp);
                set[i]?.SetVector("_GtFaceR", faceRight);
                set[i]?.SetVector("_GtFaceF", faceForward);
            }
        }

        private void ConfigureGraytailMaterials(DetailLookProfile comparison)
        {
            ApplyFaceVectors();

            for (int i = 0; i < 3; i++)
            {
                foreach (int index in new[] { CompGrass + i, CompTreeShadow + i, CompPale + i })
                {
                    Material top = _materials[index];
                    top.SetFloat("_VoxelStep", BlockSize);
                    top.SetFloat("_PatchStrength", index == CompPale + i ? 0f : comparison.PatchStrength);
                    top.SetFloat("_LipStrength", comparison.LipStrength);
                    top.SetFloat("_SideBottomAO", comparison.ContactAO);
                }

                foreach (int index in new[] { CompDirt + i, CompGrassSide + i })
                {
                    Material side = _materials[index];
                    side.SetFloat("_SideOverhangAO", comparison.OverhangAO);
                    side.SetFloat("_SideBottomAO", comparison.ContactAO);
                }
            }

            _materials[CompStone].SetFloat("_SideOverhangAO", comparison.OverhangAO);
            _materials[CompStone].SetFloat("_SideBottomAO", comparison.ContactAO);
        }

        // 윗면 정보: x = 100 + 높은 이웃(벽) 마스크, y = 낮은 이웃(낭떠러지) 마스크. 비트: 1 = +x, 2 = -x, 4 = +z, 8 = -z (월드 축).
        private Vector2 TopFaceInfo(ChunkVoxels voxels, int u, int v, int height, MeshBasis basis)
        {
            int higher = 0;
            int lower = 0;
            foreach (Vector3Int side in Sides)
            {
                int nextU = u + side.x;
                int nextV = v + side.z;
                if ((uint)nextU >= _surface.Width || (uint)nextV >= _surface.Width)
                {
                    continue;
                }

                int difference = voxels.TopAt(nextU, nextV) - height;
                if (difference >= 2)
                {
                    higher |= WorldBit(basis.Transform(side));
                }
                else if (difference <= -2)
                {
                    lower |= WorldBit(basis.Transform(side));
                }
            }

            return new Vector2(100f + higher, lower);
        }

        // 월드 방향을 이 면의 접선 두 축(오른쪽·앞쪽) 비트로 바꾼다. 셰이더의 _GtFaceR/_GtFaceF 와 같은 축이라 어느 큐브 면에서도 맞는다.
        private int WorldBit(Vector3 direction)
        {
            float r = Vector3.Dot(direction, FaceVector(_faceFrame.Right));
            float f = Vector3.Dot(direction, FaceVector(_faceFrame.Forward));
            return Mathf.Abs(r) >= Mathf.Abs(f)
                ? (r > 0f ? 1 : 2)
                : (f > 0f ? 4 : 8);
        }

        private static Vector3 FaceVector(Int3 axis)
        {
            return new Vector3(axis.X, axis.Y, axis.Z);
        }

        // 근처(반경 블록) 안에 height 보다 CliffKeepOut 이상 낮거나 높은 열이 있는가.
        private bool NearCliff(int u, int v, int height, int radius)
        {
            for (int du = -radius; du <= radius; du += radius)
            {
                for (int dv = -radius; dv <= radius; dv += radius)
                {
                    if (du == 0 && dv == 0)
                    {
                        continue;
                    }

                    if (Mathf.Abs(_surface.HeightAt(u + du, v + dv) - height) >= CliffKeepOut)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        // ── 빌보드 ──

        private void AddBillboard(Sprite sprite, int u, int v, int ground, float du, float up, float dv, float scale = 1f, bool fades = false, float shade = 1f, TreeFadeGroup tree = null)
        {
            _billboardBuffer.Add(new BillboardSpec(
                sprite,
                ToPosition(u + du, ground + up, v + dv),
                scale,
                false,
                Quaternion.identity,
                fades,
                new Color(shade, shade, shade, 1f),
                tree));
        }

        // 바닥에 눕힌 부드러운 접지 그림자. diameter 는 월드 단위.
        private void AddContactShadow(int u, int v, int ground, float du, float dv, float diameter, float alpha)
        {
            MeshBasis basis = BasisAt(u + du, v + dv);
            Quaternion rotation = Quaternion.LookRotation(-basis.Up, basis.Transform(Vector3.forward));
            _billboardBuffer.Add(new BillboardSpec(
                MeadowBillboardSprites.ShadowBlob,
                ToPosition(u + du, ground + 0.12f, v + dv),
                diameter,
                true,
                rotation,
                false,
                new Color(1f, 1f, 1f, alpha)));
        }

        private void SyncBillboards(Vector2Int key)
        {
            DestroyBillboards(key);
            if (_fadeTreeBuffer.Count > 0)
            {
                _fadeTreeObjects[key] = new List<GameObject>(_fadeTreeBuffer);
            }

            bool noBillboards = _billboardBuffer.Count == 0 || _lookProfile == null || _lookProfile.BillboardMaterial == null;
            if (noBillboards && _fadeTreeGroupBuffer.Count == 0)
            {
                return;
            }

            if (_billboardRoot == null)
            {
                _billboardRoot = new GameObject("Billboards").transform;
                _billboardRoot.SetParent(_root, false);
                _billboardField = _billboardRoot.gameObject.AddComponent<MeadowBillboardField>();
                _billboardField.Focus = _billboardFocus;
            }

            foreach (TreeFadeGroup tree in _fadeTreeGroupBuffer)
            {
                _billboardField.RegisterTree(tree);
            }

            if (noBillboards)
            {
                return;
            }

            var objects = new List<GameObject>(_billboardBuffer.Count);
            foreach (BillboardSpec spec in _billboardBuffer)
            {
                var go = new GameObject("Bb");
                go.transform.SetParent(_billboardRoot, false);
                // 확대 공간이 돌아가도 따라가게 지형과 같은 내부(큐브) 좌표로 둔다.
                go.transform.localPosition = spec.Position;
                go.transform.localScale = Vector3.one * spec.Scale;
                var renderer = go.AddComponent<SpriteRenderer>();
                renderer.sprite = spec.Sprite;
                renderer.sharedMaterial = spec.Flat ? _lookProfile.ShadowDecalMaterial : _lookProfile.BillboardMaterial;
                renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                renderer.receiveShadows = false;
                if (spec.Flat)
                {
                    go.transform.localRotation = spec.FlatRotation;
                    renderer.color = spec.Tint;
                    renderer.sortingOrder = -2;
                }
                else
                {
                    _billboardField.Register(renderer, true, spec.Fades, spec.Tint);
                    spec.Tree?.AddLeaf(renderer, spec.Tint);
                }

                objects.Add(go);
            }

            _billboards[key] = objects;
        }

        private void DestroyBillboards(Vector2Int key)
        {
            if (_fadeTreeObjects.TryGetValue(key, out List<GameObject> trees))
            {
                foreach (GameObject tree in trees)
                {
                    if (tree != null)
                    {
                        DestroyFadeTree(tree);
                    }
                }

                _fadeTreeObjects.Remove(key);
            }

            if (!_billboards.TryGetValue(key, out List<GameObject> objects))
            {
                return;
            }

            foreach (GameObject go in objects)
            {
                if (go != null)
                {
                    UnityEngine.Object.Destroy(go);
                }
            }

            _billboards.Remove(key);
        }

        // 메시는 오브젝트를 지워도 남으므로 함께 지운다.
        private static void DestroyFadeTree(GameObject tree)
        {
            UnityEngine.Object.Destroy(tree.GetComponent<MeshFilter>().sharedMesh);
            UnityEngine.Object.Destroy(tree);
        }

        private void ClearAllBillboards()
        {
            foreach (List<GameObject> trees in _fadeTreeObjects.Values)
            {
                foreach (GameObject tree in trees)
                {
                    if (tree != null)
                    {
                        DestroyFadeTree(tree);
                    }
                }
            }

            _fadeTreeObjects.Clear();
            foreach (List<GameObject> objects in _billboards.Values)
            {
                foreach (GameObject go in objects)
                {
                    if (go != null)
                    {
                        UnityEngine.Object.Destroy(go);
                    }
                }
            }

            _billboards.Clear();
        }

        // 나무 한 그루 전용 빌더를 비우고 청크 빌더의 UV·색 설정을 물려준다.
        private MeshBuilder BeginFadeTree(MeshBuilder chunkBuilder)
        {
            _treeBuilder.Clear();
            _treeBuilder.UvScale = chunkBuilder.UvScale;
            _treeBuilder.BlockUvFirst = chunkBuilder.BlockUvFirst;
            _treeBuilder.BlockUvLast = chunkBuilder.BlockUvLast;
            _treeBuilder.UseSecondUv = chunkBuilder.UseSecondUv;
            _treeBuilder.ColorOffset = chunkBuilder.ColorOffset;
            return _treeBuilder;
        }

        // 복셀 나무: 모양이 종류마다 달라 가림 판정 구를 실제 면에서 얻는다.
        private void FinishBlockFadeTree(MeshBuilder treeBuilder)
        {
            var group = new TreeFadeGroup();
            BuildFadeMesh(treeBuilder, group);
            treeBuilder.AddSpheresTo(group, 2f * TreeScale * BlockSize);
        }

        // 나무 전용 메시를 만들고 줄기 가림 판정 구 3개를 정한다(수관은 잎 빌보드가 등록될 때 잎마다 구를 더한다). 구 크기는 블록 단위 시험값. PROVISIONAL(확정 아님).
        private void FinishFadeTree(MeshBuilder treeBuilder, TreeFadeGroup group, int u, int v, int ground, float trunkTop)
        {
            BuildFadeMesh(treeBuilder, group);
            group.Anchor = ToPosition(u + 2f, ground, v + 2f);
            group.AddSphere(ToPosition(u + 2f, ground + 2f, v + 2f), 2.8f * BlockSize);
            group.AddSphere(ToPosition(u + 2f, ground + 5f, v + 2f), 2.8f * BlockSize);
            group.AddSphere(ToPosition(u + 2f, ground + trunkTop + 1.5f, v + 2f), 3.2f * BlockSize);
        }

        private void BuildFadeMesh(MeshBuilder treeBuilder, TreeFadeGroup group)
        {
            var go = new GameObject("FadeTree");
            go.transform.SetParent(_root, false);
            var mesh = new Mesh { name = "FadeTree", indexFormat = UnityEngine.Rendering.IndexFormat.UInt32 };
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            treeBuilder.Build(mesh, _treeColors);
            var materials = new Material[_treeColors.Count];
            for (int i = 0; i < _treeColors.Count; i++)
            {
                materials[i] = ResolveMaterial(_treeColors[i]);
            }

            renderer.sharedMaterials = materials;
            group.SetMesh(renderer);
            _fadeTreeBuffer.Add(go);
            _fadeTreeGroupBuffer.Add(group);
        }

        // ── 소품 ──

        // 나무: 3D 줄기(충돌 4x4 칸, 높이 6칸 그대로) + 어두운 수관 심 + 잎 층 빌보드 + 밑동 풀·접지 그림자.
        private void AddGraytailTree(MeshBuilder builder, int u, int v, int ground, TreeKind kind)
        {
            int hash = Hash(new Int3(u, v, 7), 5);
            float spread = 0.9f + ((hash % 3) * 0.12f);
            int extra = (hash >> 5) % 2;
            float mirror = ((hash >> 9) & 1) == 0 ? 1f : -1f;
            const float Cx = 2f;
            const float Cz = 2f;

            // 줄기·수관 심은 청크 메시가 아니라 이 나무 전용 메시에 담는다.
            MeshBuilder chunkBuilder = builder;
            builder = BeginFadeTree(chunkBuilder);
            var fadeGroup = new TreeFadeGroup();

            bool shaped = UseShapedLandmarks;
            if (shaped)
            {
                AddMeadowTreeBase(builder, u, v, ground, hash, mirror);
            }
            else
            {
                MeadowBox(builder, u, v, ground, Cx, 0.5f, Cz, new Vector3(4f, 1f, 2.6f), CompBark + 2);
                MeadowBox(builder, u, v, ground, Cx, 0.5f, Cz, new Vector3(2.6f, 1f, 4f), CompBark + 2);
            }

            MeadowBox(builder, u, v, ground, Cx, 3.5f, Cz, new Vector3(3.6f, 5f, 2.6f), CompBark);
            MeadowBox(builder, u, v, ground, Cx, 3.5f, Cz, new Vector3(2.6f, 5f, 3.6f), CompBark + 1);
            AddTrunkFoot(builder, u, v, ground);
            bool forest = shaped && UseForestLook(u, v);
            ForestShape forestShape = forest ? ForestShapeOf(kind, hash) : ForestShape.Oak;
            float trunkTop = forest ? ForestTrunkTop(forestShape, extra) : 6f + extra;
            MeadowBox(builder, u, v, ground, Cx, 6f + ((trunkTop - 6f) * 0.5f) + 1.5f, Cz, new Vector3(2.4f, 3f + (trunkTop - 6f), 2.4f), CompBark);

            // 수관 심: 잎 빌보드 사이로 하늘이 비치지 않게 어두운 덩어리를 깐다.
            float crownBase = trunkTop + 3f;
            int dark = kind == TreeKind.Blossom ? LeafBlossom + 2 : kind == TreeKind.Autumn ? LeafAutumn + 2 : CompLeaf + 2;
            if (shaped)
            {
                if (forest)
                {
                    AddForestCrown(builder, u, v, ground, forestShape, crownBase, spread, mirror, dark, hash, fadeGroup);
                }
                else
                {
                    AddMeadowCrown(builder, u, v, ground, crownBase, spread, mirror, dark, hash, fadeGroup);
                }

                FinishFadeTree(builder, fadeGroup, u, v, ground, trunkTop);
                builder = chunkBuilder;
                AddContactShadow(u, v, ground, Cx, Cz, 7.2f, 0.6f);
                // 밑동 풀은 뿌리 사이 빈 각도에만 두 포기.
                Sprite[] rootTufts = MeadowBillboardSprites.Tufts;
                for (int i = 0; i < 2; i++)
                {
                    float angle = ((i * 144f) + 36f + ((hash >> 3) % 40) - 20f) * Mathf.Deg2Rad;
                    AddBillboard(rootTufts[(hash + i) % rootTufts.Length], u, v, ground, Cx + (Mathf.Cos(angle) * 3.4f), 0f, Cz + (Mathf.Sin(angle) * 3.4f * mirror), 0.8f);
                }

                return;
            }

            MeadowBox(builder, u, v, ground, Cx, crownBase + 1.5f, Cz, new Vector3(6f * spread, 3f, 6f * spread), dark);
            MeadowBox(builder, u, v, ground, Cx + (0.4f * mirror), crownBase + 4f, Cz, new Vector3(3.6f * spread, 2.4f, 3.6f * spread), dark);

            // 잎 층 빌보드: 가장자리 고리(아래·어둡게) → 안쪽 고리 → 꼭대기(위·밝게). 블록 단위 위치.
            Sprite[] leaves = MeadowBillboardSprites.LeafClusters;
            int count = 6;
            for (int i = 0; i < count; i++)
            {
                float angle = (i / (float)count * Mathf.PI * 2f) + (hash % 7 * 0.2f);
                float radius = 4.4f * spread;
                AddBillboard(leaves[(hash + i) % leaves.Length], u, v, ground, Cx + (Mathf.Cos(angle) * radius), crownBase + 1.2f + ((i % 2) * 0.9f), Cz + (Mathf.Sin(angle) * radius), 1.05f, false, 0.80f, fadeGroup);
            }

            for (int i = 0; i < 4; i++)
            {
                float angle = (i / 4f * Mathf.PI * 2f) + 0.7f + (hash % 5 * 0.3f);
                float radius = 2.4f * spread;
                AddBillboard(leaves[(hash + i + 1) % leaves.Length], u, v, ground, Cx + (Mathf.Cos(angle) * radius), crownBase + 3.6f + ((i % 2) * 0.6f), Cz + (Mathf.Sin(angle) * radius), 0.95f, false, 0.94f, fadeGroup);
            }

            AddBillboard(leaves[hash % leaves.Length], u, v, ground, Cx + (0.4f * mirror), crownBase + 6.2f, Cz, 0.9f, false, 1.04f, fadeGroup);

            FinishFadeTree(builder, fadeGroup, u, v, ground, trunkTop);
            builder = chunkBuilder;

            // 밑동 둘레 풀과 접지 그림자.
            AddContactShadow(u, v, ground, Cx, Cz, 5.4f, 0.65f);
            Sprite[] tufts = MeadowBillboardSprites.Tufts;
            bool places = UsePlaces(u, v, _surface.SourceColumn(u, v));
            int baseTufts = places ? 2 : 5;
            for (int i = 0; i < baseTufts; i++)
            {
                float angle = (i / 5f * Mathf.PI * 2f) + (hash % 9 * 0.17f);
                AddBillboard(tufts[(hash + i) % tufts.Length], u, v, ground, Cx + (Mathf.Cos(angle) * 2.7f), 0f, Cz + (Mathf.Sin(angle) * 2.7f), 0.9f);
            }

            if (!places && (hash >> 4) % 3 == 0)
            {
                Sprite[] flowers = MeadowBillboardSprites.Flowers;
                AddBillboard(flowers[(hash >> 6) % flowers.Length], u, v, ground, Cx + (3.2f * mirror), 0f, Cz - 2.4f, 0.9f);
            }
        }

        private void AddGraytailDecoration(MeshBuilder builder, int u, int v, int height, Decoration kind, int hash)
        {
            if (InMeadowClear(u, v) || (UsePlaces(u, v, _surface.SourceColumn(u, v)) && !KeepsDecoration(u, v, kind)))
            {
                return;
            }

            bool nearCliff = NearCliff(u, v, height, 3);
            switch (kind)
            {
                case Decoration.Flower:
                    Sprite[] flowers = MeadowBillboardSprites.Flowers;
                    AddContactShadow(u, v, height, 1f, 1f, 1.5f, 0.38f);
                    AddBillboard(flowers[(hash >> 7) % flowers.Length], u, v, height, 1f, 0f, 1f, 0.95f);
                    break;
                case Decoration.TallGrass:
                    Sprite[] tufts = MeadowBillboardSprites.Tufts;
                    AddContactShadow(u, v, height, 0.8f, 1.2f, 1.8f, 0.4f);
                    AddBillboard(tufts[(hash >> 5) % tufts.Length], u, v, height, 0.8f, 0f, 1.2f, 1f);
                    break;
                case Decoration.SmallStone:
                    if ((hash >> 9) % 3 == 0 && !nearCliff)
                    {
                        AddMeadowRockSmall(builder, u, v, height, hash);
                        AddSnowRockCap(builder, u, v, height, hash, 2);
                        AddContactShadow(u, v, height, 1f, 1f, 2.4f, 0.55f);
                    }

                    break;
                case Decoration.Boulder:
                    if (nearCliff)
                    {
                        break;
                    }

                    if (((hash >> 3) & 1) == 0)
                    {
                        AddMeadowRockTall(builder, u, v, height, hash);
                        AddSnowRockCap(builder, u, v, height, hash, 0);
                        AddContactShadow(u, v, height, 1.5f, 1.5f, 4.2f, 0.7f);
                    }
                    else
                    {
                        AddMeadowRockFlat(builder, u, v, height, hash);
                        AddSnowRockCap(builder, u, v, height, hash, 1);
                        AddContactShadow(u, v, height, 2f, 1.4f, 4.8f, 0.65f);
                    }

                    Sprite[] baseTufts = MeadowBillboardSprites.Tufts;
                    AddBillboard(baseTufts[hash % baseTufts.Length], u, v, height, 0.2f, 0f, 2.6f, 0.9f);
                    AddBillboard(baseTufts[(hash >> 3) % baseTufts.Length], u, v, height, 3.2f, 0f, 0.4f, 0.85f);
                    break;
                case Decoration.Bush:
                    if (UseForestLook(u, v))
                    {
                        break; // 디렉터 지시(2026-12-20): 숲의 덤불 덩어리 제거
                    }

                    Sprite[] bushes = MeadowBillboardSprites.Bushes;
                    AddBillboard(bushes[(hash >> 4) % bushes.Length], u, v, height, 1f, 0f, 1f, 1f);
                    AddContactShadow(u, v, height, 1f, 1f, 2.2f, 0.45f);
                    break;
                case Decoration.Log:
                    if (nearCliff)
                    {
                        break;
                    }

                    Vector3 size = (hash & 1) == 0 ? new Vector3(3.6f, 1.2f, 1.4f) : new Vector3(1.4f, 1.2f, 3.6f);
                    MeadowBox(builder, u, v, height, 1f, 0.6f, 1f, size, CompBark);
                    AddContactShadow(u, v, height, 1f, 1f, 3.4f, 0.55f);
                    break;
                case Decoration.Mushroom:
                    AddContactShadow(u, v, height, 1f, 1f, 2f, 0.45f);
                    MeadowBox(builder, u, v, height, 1f, 0.6f, 1f, new Vector3(0.6f, 1.2f, 0.6f), MushroomStem);
                    MeadowBox(builder, u, v, height, 1f, 1.5f, 1f, new Vector3(1.8f, 0.8f, 1.8f), MushroomCap);
                    break;
            }
        }

        // 절벽 윗모서리 수풀·들꽃 다발과 나무 밑동 둘레 풀. 랜턴은 지정한 열에만 세운다.
        private void AddGraytailClusters(MeshBuilder builder, int u, int v)
        {
            Vector2Int[] lanterns = _lookProfile.Lanterns;
            if (lanterns != null)
            {
                for (int i = 0; i < lanterns.Length; i++)
                {
                    if (lanterns[i].x == u && lanterns[i].y == v && _lookProfile.ContainsOnFace(_surface.FaceNormal, u, v))
                    {
                        AddLantern(builder, u, v, _surface.HeightAt(u, v));
                    }
                }
            }

            Int3 source = _surface.SourceColumn(u, v);
            if (UsePlaces(u, v, source))
            {
                AddPlaceCover(builder, u, v, source);
                return;
            }

            AddForestFloorCell(builder, u, v, source);
            AddSnowFloorCell(builder, u, v, source);
            AddDesertFloorCell(builder, u, v, source);
            AddVolcanoFloorCell(builder, u, v, source);
            AddCrystalFloorCell(builder, u, v, source);
            AddMushroomFloorCell(builder, u, v, source);

            if (u % ClusterSpacing != 0 || v % ClusterSpacing != 0)
            {
                return;
            }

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
            Sprite[] tufts = MeadowBillboardSprites.Tufts;
            Sprite[] flowers = MeadowBillboardSprites.Flowers;
            Sprite[] bushes = MeadowBillboardSprites.Bushes;
            if (NearTreeBase(u, v) && hash % 100 < TreeBaseClusterPercent)
            {
                AddBillboard(tufts[hash % tufts.Length], u, v, height, 1f, 0f, 1.2f, 1f);
                AddBillboard(tufts[(hash >> 3) % tufts.Length], u, v, height, 2.6f, 0f, 2.4f, 0.9f);
                if ((hash >> 8) % 3 == 0)
                {
                    AddBillboard(flowers[(hash >> 12) % flowers.Length], u, v, height, 2f, 0f, 0.6f, 0.95f);
                }

                return;
            }

            if (IsTopEdge(u, v, height) && hash % 100 < EdgeClusterPercent + 12)
            {
                // 절벽 윗모서리 수풀: 3D 각진 선을 부드럽게 감싼다.
                if (!UseForestLook(u, v))
                {
                    AddBillboard(bushes[(hash >> 2) % bushes.Length], u, v, height, 1.2f, 0f, 1.2f, 1f);
                }

                AddBillboard(tufts[hash % tufts.Length], u, v, height, 3f, 0f, 1.4f, 0.95f);
                if ((hash >> 9) % 3 == 0)
                {
                    AddBillboard(flowers[(hash >> 11) % flowers.Length], u, v, height, 2.4f, 0f, 2.8f, 0.9f);
                }
            }
        }

        // 길가 랜턴: 나무 기둥 + 팔 + 매달린 발광 상자. 빛은 DioramaPreviewController 가 같은 자리에 점광원으로 건다.
        private void AddLantern(MeshBuilder builder, int u, int v, int ground)
        {
            MeadowBox(builder, u, v, ground, 0.5f, 3.5f, 0.5f, new Vector3(0.8f, 7f, 0.8f), TorchWood);
            MeadowBox(builder, u, v, ground, 1.5f, 6.6f, 0.5f, new Vector3(2.8f, 0.5f, 0.5f), TorchWood);
            MeadowBox(builder, u, v, ground, 2.6f, 5.6f, 0.5f, new Vector3(1.4f, 1.7f, 1.4f), TorchFlame);
            MeadowBox(builder, u, v, ground, 2.6f, 6.55f, 0.5f, new Vector3(1.7f, 0.3f, 1.7f), TorchWood);
            AddContactShadow(u, v, ground, 0.5f, 0.5f, 2.2f, 0.6f);
        }
    }
}
