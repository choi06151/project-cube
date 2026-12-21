using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>지면 질의: 앞길 막힘·경사·열 좌표·구역·서 있을 자리.</summary>
    public sealed partial class SlotExplorer
    {
        /// <summary>
        /// 지면 방향(u, v) 으로 <paramref name="distance"/> 나아간 열이 도보로 들어갈 수 없는 구역(빙판 물틈)인가. 깊은 물은 들어가면 뜨므로 막지 않는다.
        /// 이미 그런 구역 안에 있으면 빠져나오는 걸음은 막지 않는다.
        /// </summary>
        public bool IsGroundBlockedAhead(Vector2 groundDirection, float distance)
        {
            if (groundDirection.sqrMagnitude < 0.0001f)
            {
                return false;
            }

            Vector2 ahead = groundDirection.normalized * distance;
            SurfaceZone next = _surface.ZoneAt(Mathf.FloorToInt(_u + ahead.x), Mathf.FloorToInt(_v + ahead.y));
            if (!GroundEffects.Evaluate(next, WeatherKind.Clear).Blocked)
            {
                return false;
            }

            return !GroundEffects.Evaluate(StandingZone, WeatherKind.Clear).Blocked;
        }

        /// <summary>
        /// 지면 방향으로 한 블록 앞 열과 지금 열의 높이 차(블록). 양수 = 오르막, 음수 = 내리막.
        /// </summary>
        public float SlopeAhead(Vector2 groundDirection)
        {
            if (groundDirection.sqrMagnitude < 0.0001f)
            {
                return 0f;
            }

            Vector2 ahead = groundDirection.normalized * 2f;
            int here = _surface.HeightAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v));
            int there = _surface.HeightAt(Mathf.FloorToInt(_u + ahead.x), Mathf.FloorToInt(_v + ahead.y));
            return there - here;
        }

        /// <summary>
        /// 캐릭터 근처 월드 위치가 놓인 면 열 (u, v). 캐릭터를 기준으로 지면 접선 축에 투영하는 근사라 가까운 거리에서만 맞는다.
        /// </summary>
        public bool TryColumnNear(Vector3 worldPosition, out int u, out int v)
        {
            Vector3 up = CubeNormal;
            Vector3 delta = Vector3.ProjectOnPlane((Quaternion.Inverse(_view) * worldPosition) - LocalFocus, up);
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            float fineU = _u + (Vector3.Dot(delta, right) / DetailWorld.BlockSize);
            float fineV = _v + (Vector3.Dot(delta, forward) / DetailWorld.BlockSize);
            u = Mathf.FloorToInt(fineU);
            v = Mathf.FloorToInt(fineV);
            return (uint)u < _surface.Width && (uint)v < _surface.Width;
        }

        /// <summary>월드 위치를 지금 걷는 면의 세밀한 열 좌표(소수)로 바꾼다. 윗면이 아닌 면에서도 면 법선 기준이다.</summary>
        public void ToFaceCoords(Vector3 worldPosition, out float fineU, out float fineV)
        {
            Vector3 up = CubeNormal;
            Vector3 delta = Vector3.ProjectOnPlane((Quaternion.Inverse(_view) * worldPosition) - LocalFocus, up);
            Vector3 right = Vector3.ProjectOnPlane(ToVector(_faceFrame.Right), up).normalized;
            Vector3 forward = Vector3.ProjectOnPlane(ToVector(_faceFrame.Forward), up).normalized;
            fineU = _u + (Vector3.Dot(delta, right) / DetailWorld.BlockSize);
            fineV = _v + (Vector3.Dot(delta, forward) / DetailWorld.BlockSize);
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 바깥쪽 단위 법선(월드). 면 밖 좌표는 가장자리로 묶는다.</summary>
        public Vector3 GroundNormalAt(int fineU, int fineV)
        {
            SurfaceVector3 normal = _surface.SurfaceNormalAt(Mathf.Clamp(fineU, 0, _surface.Width - 1) + 0.5f, Mathf.Clamp(fineV, 0, _surface.Width - 1) + 0.5f);
            return _view * new Vector3(normal.X, normal.Y, normal.Z).normalized;
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 지표 구역. 면 밖이면 <see cref="SurfaceZone.Plain"/>.</summary>
        public SurfaceZone ZoneAtColumn(int fineU, int fineV)
        {
            return (uint)fineU < _surface.Width && (uint)fineV < _surface.Width ? _surface.ZoneAt(fineU, fineV) : SurfaceZone.Plain;
        }

        /// <summary>캐릭터 근처 월드 위치의 지표 구역. 면 밖이면 <see cref="SurfaceZone.Plain"/>.</summary>
        public SurfaceZone ZoneNear(Vector3 worldPosition)
        {
            return TryColumnNear(worldPosition, out int u, out int v) ? _surface.ZoneAt(u, v) : SurfaceZone.Plain;
        }

        /// <summary>캐릭터 근처 월드 위치가 키 큰 풀 패치 안인가.</summary>
        public bool IsTallGrassNear(Vector3 worldPosition)
        {
            return TryColumnNear(worldPosition, out int u, out int v) && _surface.IsTallGrassAt(u, v);
        }

        /// <summary>
        /// 원본 지형 칸(슬롯과 함께 움직이는 기준)이 지금 보는 면 위 어디인지 구한다. 세밀한 열 (u, v)와 발 높이, 그리고 그 칸이 면의 맨 위 지면인지(onTop)를 돌려준다.
        /// </summary>
        public bool TryLocate(Int3 sourceCell, out int fineU, out int feet, out int fineV, out bool onTop)
        {
            const int Refine = DetailWorld.Refine;
            fineU = 0;
            fineV = 0;
            feet = 0;
            onTop = false;
            if (!_terrain.Contains(sourceCell))
            {
                return false;
            }

            Int3 world =SlotCellMapper.SourceCellToWorldCell(_placement, sourceCell, _terrain.SlotSize);
            Int3 face = _faceFrame.ToFaceCell(world);
            fineU = (face.X * Refine) + (Refine / 2);
            fineV = (face.Z * Refine) + (Refine / 2);
            feet = face.Y * Refine;
            onTop = false;
            if ((uint)fineU >= _surface.Width || (uint)fineV >= _surface.Width || face.Y < 0)
            {
                return false;
            }

            int top = _surface.HeightAt(fineU, fineV);
            onTop = Mathf.Abs(feet - top) <= Refine;
            if (onTop)
            {
                feet = top;
            }

            return true;
        }

        /// <summary>플레이어가 선 세밀한 열(면 좌표). 지형 높이를 읽지 않는다.</summary>
        public Vector2 PlayerColumn => new(_u, _v);

        /// <summary>지금 서 있는 면의 상세 지면(복셀 월드가 영역을 정할 때 읽는다).</summary>
        public DetailSurface ActiveSurface => _surface;

        /// <summary>발 높이(세밀한 블록).</summary>
        public int FeetBlock => _feet;

        /// <summary>
        /// 서 있는 열에서 기존 열 배치의 지표면과 실제 고체(칸) 지표면의 차(면 루트 로컬). 복셀 월드를 기존 화면 좌표에 맞추는 시험용 값이다.
        /// </summary>
        public Vector3 VoxelWorldAlignment()
        {
            int u = Mathf.FloorToInt(_u);
            int v = Mathf.FloorToInt(_v);
            int h = _surface.HeightAt(u, v);
            Vector3 old = _world.ToPosition(u + 0.5f, h, v + 0.5f);
            Int3 normal = _surface.FaceNormal;
            float origin = (_surface.CoarseWidthInCells - 1) * 0.5f;
            for (int ch = (h / DetailWorld.Refine) + 4; ch >= (h / DetailWorld.Refine) - 8; ch--)
            {
                Int3 cell = _surface.FaceCellToWorldCell(new Int3(u / DetailWorld.Refine, ch, v / DetailWorld.Refine));
                if (_surface.IsSolidWorldCell(cell))
                {
                    var top = new Vector3(cell.X - origin + (normal.X * 0.5f), cell.Y - origin + (normal.Y * 0.5f), cell.Z - origin + (normal.Z * 0.5f));
                    return old - top;
                }
            }

            return Vector3.zero;
        }

        /// <summary>
        /// 복셀 월드 영역 칸을 담당하는 면마다 월드(이웃 면 포함)를 미리 만든다. 평소에는 모서리로 다가갈 때만 이웃 면 월드가 생겨,
        /// 이웃 면이 담당하는 칸이 비는 것을 막는다. 복셀 월드 전용이다.
        /// </summary>
        public void EnsureVoxelWorldFaces(VoxelRegion region)
        {
            int world = _surface.CoarseWidthInCells;
            for (int x = region.Min.X; x <= region.Max.X; x += 6)
            {
                for (int y = region.Min.Y; y <= region.Max.Y; y += 6)
                {
                    for (int z = region.Min.Z; z <= region.Max.Z; z += 6)
                    {
                        Int3 owner = VoxelRegion.OwnerNormal(new Int3(x, y, z), world);
                        if (FindFaceContext(owner) == null)
                        {
                            FaceContext context = CreateFaceContext(owner);
                            context.World.Visible = _visible && IsCurrentOrAdjacent(context);
                        }
                    }
                }
            }
        }

        /// <summary>
        /// <see cref="TryLocate"/> 의 높이를 읽지 않는 앞부분: 원본 칸이 놓인 면 위 세밀한 열만 구한다.
        /// 높이를 읽으면 지면 필터가 그 열 둘레 타일을 통째로 계산해(타일마다 50~250ms) 먼 칸까지 한꺼번에 하면 몇 초 멈춘다.
        /// </summary>
        public bool TryLocateColumn(Int3 sourceCell, out int fineU, out int fineV)
        {
            const int Refine = DetailWorld.Refine;
            fineU = 0;
            fineV = 0;
            if (!_terrain.Contains(sourceCell))
            {
                return false;
            }

            Int3 world = SlotCellMapper.SourceCellToWorldCell(_placement, sourceCell, _terrain.SlotSize);
            Int3 face = _faceFrame.ToFaceCell(world);
            fineU = (face.X * Refine) + (Refine / 2);
            fineV = (face.Z * Refine) + (Refine / 2);
            return (uint)fineU < _surface.Width && (uint)fineV < _surface.Width && face.Y >= 0;
        }

        /// <summary>
        /// <see cref="TryLocateColumn(Int3, out int, out int)"/> 에 원본 칸의 면 위 발 높이(원본 칸 기준, 지면 높이를 읽지 않은 값)도 같이 돌려준다.
        /// </summary>
        public bool TryLocateColumn(Int3 sourceCell, out int fineU, out int fineV, out int feet)
        {
            feet = 0;
            if (!TryLocateColumn(sourceCell, out fineU, out fineV))
            {
                return false;
            }

            Int3 world = SlotCellMapper.SourceCellToWorldCell(_placement, sourceCell, _terrain.SlotSize);
            feet = _faceFrame.ToFaceCell(world).Y * DetailWorld.Refine;
            return true;
        }

        /// <summary>지금 면에서 통로로 이어진 열 (u, v) 의 바닥 높이(굴 밖이면 null).</summary>
        public int? CaveFloorAt(int fineU, int fineV)
        {
            return _world.Cave?.FloorAt(fineU, fineV);
        }

        /// <summary>면 위 세밀한 열의 대략 위치(지면 높이를 읽지 않는다. 수평 위치만 믿는다). 멀리 있는 자리가 가까운지 볼 때 쓴다.</summary>
        public Vector3 ColumnPoint(int fineU, int fineV)
        {
            return _view * _world.ToColumnPosition(fineU + 0.5f, 0f, fineV + 0.5f);
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 발 높이를 상세 월드 좌표로 바꾼다.</summary>
        public Vector3 GroundPoint(int fineU, int feet, int fineV)
        {
            return _view * _world.ToPosition(fineU + 0.5f, feet, fineV + 0.5f);
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 지금 읽는 지면 높이(블록).</summary>
        public int SurfaceHeightAt(int fineU, int fineV)
        {
            return _surface.HeightAt(fineU, fineV);
        }

        /// <summary>화면 좌표 <paramref name="position"/> 의 x·z 는 두고, 높이만 그 자리 지상 표면에 맞춘다. 표면이 없으면 그대로 돌려준다.</summary>
        public Vector3 SnapToGround(Vector3 position)
        {
            float fineU = _u;
            float fineV = _v;
            _world.ProjectCanonical(Quaternion.Inverse(_view) * position, ref fineU, ref fineV, out _);
            return TrySurfaceGroundPoint(Mathf.FloorToInt(fineU), Mathf.FloorToInt(fineV), out Vector3 ground) ? new Vector3(position.x, ground.y, position.z) : position;
        }

        /// <summary>면 위 세밀한 열 (u, v) 의 실제 지상 표면 월드 좌표를 반환한다(적·제단 지상 배치용).</summary>
        public bool TrySurfaceGroundPoint(int fineU, int fineV, out Vector3 ground)
        {
            int u = Mathf.Clamp(fineU, 0, _surface.Width - 1);
            int v = Mathf.Clamp(fineV, 0, _surface.Width - 1);
            int top = _surface.HeightAt(u, v);
            if (top <= 0)
            {
                ground = Focus;
                return false;
            }

            ground = _view * _world.ToPosition(u + 0.5f, top, v + 0.5f);
            return true;
        }

        /// <summary>
        /// 열 (fineU, fineV) 이 호수 바닥을 판 곳이면 그 바닥 점과 수면 점(상세 공간 월드 좌표)과 판 칸 수를 돌려준다. 수중 연출(물고기 그림자·기포)이 쓴다.
        /// </summary>
        public bool TryLakeBedPoint(int fineU, int fineV, out Vector3 bed, out Vector3 water, out int carve)
        {
            bed = Focus;
            water = Focus;
            carve = 0;
            int u = Mathf.Clamp(fineU, 0, _surface.Width - 1);
            int v = Mathf.Clamp(fineV, 0, _surface.Width - 1);
            carve = _surface.LakeCarveAt(u / DetailWorld.Refine, v / DetailWorld.Refine);
            int top = _surface.HeightAt(u, v);
            if (carve <= 0 || top <= 0)
            {
                return false;
            }

            water = _view * _world.ToPosition(u + 0.5f, top, v + 0.5f);
            bed = _view * _world.ToPosition(u + 0.5f, top - (carve * DetailWorld.Refine), v + 0.5f);
            return true;
        }

        /// <summary>현재 배치에서 슬롯 격자 위치(0~2)에 놓인 슬롯 번호.</summary>
        public int SlotIdAtGrid(Int3 gridPosition)
        {
            return _placement.SlotIdAt(gridPosition);
        }

        /// <summary>현재 배치에서 슬롯 격자 위치의 큐브가 worldNormal 쪽으로 내놓은 슬롯(노출 면) 번호 0~53.</summary>
        public int FaceSlotIdAtGrid(Int3 gridPosition, Int3 worldNormal)
        {
            return _placement.FaceSlotIdAt(gridPosition, FaceSlots.FaceOfNormal(worldNormal));
        }

        /// <summary>지금 딛고 있는 큰 면의 칸(su, sv)에 놓인 슬롯(노출 면) 번호 0~53.</summary>
        public int FaceSlotIdAtFace(int su, int sv)
        {
            int size = _terrain.SlotSize;
            Int3 cell = _faceFrame.ToWorldCell(new Int3((su * size) + (size / 2), _terrain.WorldSize - 1, (sv * size) + (size / 2)));
            return _placement.FaceSlotIdAt(new Int3(cell.X / size, cell.Y / size, cell.Z / size), StandingFace);
        }

        /// <summary>미니맵 칸(su, sv = 면 좌표의 슬롯 칸)에 놓인 슬롯 번호.</summary>
        public int SlotIdAtFace(int su, int sv)
        {
            int size = _terrain.SlotSize;
            Int3 cell = _faceFrame.ToWorldCell(new Int3((su * size) + (size / 2), _terrain.WorldSize - 1, (sv * size) + (size / 2)));
            return _placement.SlotIdAt(new Int3(cell.X / size, cell.Y / size, cell.Z / size));
        }

        /// <summary>전투용 평탄 지면을 찾고 그 중심의 상세 월드 좌표를 반환한다.</summary>
        public bool TryFindFlatSpot(int size, int maxDistance, out Vector3 position)
        {
            position = Focus;
            if (!FlatSpotFinder.TryFind(
                    _surface.HeightAt,
                    _surface.Width,
                    Mathf.FloorToInt(_u),
                    Mathf.FloorToInt(_v),
                    size * DetailWorld.Refine,
                    maxDistance * DetailWorld.Refine,
                    out int centerU,
                    out int centerV))
            {
                return false;
            }

            // 깊은 물(둥둥 뜸)·빙판 물틈 한가운데는 전투 시작 지점으로 쓰지 않는다.
            GroundEffect spot = GroundEffects.Evaluate(_surface.ZoneAt(centerU, centerV), WeatherKind.Clear);
            if (spot.Blocked || spot.Floating)
            {
                return false;
            }

            int height = _surface.HeightAt(centerU, centerV);
            position = _view * _world.ToPosition(centerU + 0.5f, height, centerV + 0.5f);
            return true;
        }

        /// <summary>
        /// 지금 동굴 안에서 플레이어 근처 벽 횃불의 화면 월드 좌표를 가까운 순서로 최대 <paramref name="maxCount"/> 개까지 담는다(할당 없음).
        /// </summary>
        public void CollectNearbyTorches(float maxRange, int maxCount, System.Collections.Generic.List<Vector3> into)
        {
            _world.CollectNearbyTorches(GroundLocalFocus, maxRange, maxCount, _view, into);
        }
    }
}
