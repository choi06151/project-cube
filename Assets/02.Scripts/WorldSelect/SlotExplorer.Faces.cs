using System;
using CUBE.Player;
using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>면 넘기: 이웃 면 미리 그리기, 모서리 도달 감지, 면 전환.</summary>
    public sealed partial class SlotExplorer
    {
        private sealed class FaceContext : IDisposable
        {
            public FaceContext(FaceFrame frame, DetailSurface surface, DetailWorld world, FaceWalker walker)
            {
                Frame = frame;
                Surface = surface;
                World = world;
                Walker = walker;
            }

            public FaceFrame Frame { get; }
            public DetailSurface Surface { get; }
            public DetailWorld World { get; }
            public FaceWalker Walker { get; }

            public void Dispose()
            {
                World.Dispose();
            }
        }

        // 넓은 모서리 띠에서는 이웃 메시만 준비한다. 면 좌표는 중심이 실제 경계에 닿은 뒤에만 바꾼다.
        private void PreloadEdges(Vector2 move)
        {
            float width = _surface.Width;
            if (move.x < 0f && _u <= EdgePreloadBand)
            {
                PreloadFace(Negate(_faceFrame.Right));
            }
            else if (move.x > 0f && _u >= width - EdgePreloadBand)
            {
                PreloadFace(_faceFrame.Right);
            }

            if (move.y < 0f && _v <= EdgePreloadBand)
            {
                PreloadFace(Negate(_faceFrame.Forward));
            }
            else if (move.y > 0f && _v >= width - EdgePreloadBand)
            {
                PreloadFace(_faceFrame.Forward);
            }
        }

        private void PreloadFace(Int3 direction)
        {
            FaceCrossing crossing = PlanCrossing(direction);
            FaceContext context = FindFaceContext(crossing.NewNormal) ?? CreateFaceContext(crossing.NewNormal);
            context.World.Visible = _visible;
            // 한 프레임에 몰아 만들면 이웃 면에 처음 다가갈 때 구획 수십 개(개당 약 5ms)가 한꺼번에 만들어져 화면이 멈춘다.
            // 준비 띠(EdgePreloadBand)가 넓어 걷는 동안 여러 프레임에 나눠도 넘기 전에 끝난다.
            context.World.Stream(crossing.U, crossing.V, StreamRadius(ViewHalfHeight), PreloadChunkBudget, PreloadMilliseconds);
        }

        private static readonly Unity.Profiling.ProfilerMarker StreamMarker = new("SlotExplorer.StreamNearbyFaces");

        private void StreamNearbyFaces()
        {
            using var marker = StreamMarker.Auto();
            float radius = StreamRadius(ViewHalfHeight);
            _world.Visible = _visible;
            bool catchUp = _lookCatchUpFrames > 0;
            if (catchUp)
            {
                _lookCatchUpFrames--;
            }

            UpdateVoxelFocus(radius);
            _streamRemaining = _world.Stream(_u, _v, radius, _world.Cutaway != null ? 48 : 24, catchUp ? LookCatchUpMilliseconds : StreamMilliseconds);
            foreach (FaceContext context in _faceContexts)
            {
                if (context.World == _world)
                {
                    continue;
                }

                bool isAdjacent = IsCurrentOrAdjacent(context);
                context.World.Visible = _visible && isAdjacent;
                if (!isAdjacent)
                {
                    continue;
                }

                FaceCrossing crossing = FaceCrossing.Plan(
                    _faceFrame, context.Frame.Up, _u, _v, _surface.Width, 0f);
                // 모서리에 가까우면 이웃 면을 더 빨리 그린다(넘기 전에 다 그려져 있게).
                float toEdge = Mathf.Min(Mathf.Min(_u, _surface.Width - _u), Mathf.Min(_v, _surface.Width - _v));
                bool nearEdge = toEdge < EdgePreloadBand * 2f;
                context.World.Stream(crossing.U, crossing.V, radius, nearEdge ? 40 : 12, nearEdge ? StreamMilliseconds : StreamMilliseconds / 2f);
            }
        }

        /// <summary>검증 도구용 한 줄 상태: 면 좌표·충돌 준비·복셀 대기열.</summary>
        public string DiagnosticState()
        {
            Vector3 pos = _motor.Position;
            string ray = _motor.TryGroundBelow(40f, out float below, out _) ? $"{below:F2}" : "none";
            return $"owner={_world.OwnerAt(pos)} ray={ray} u={_u:F1} v={_v:F1} feet={_feet} rawU={_rawU:F1} rawV={_rawV:F1} usable={_world.HasUsableCollision(_u, _v, _cave.NeedsFullCollision)} voxelReady={_world.VoxelCollisionReady} {_world.VoxelQueueState()} edge={_edgeRequest} grounded={_motor.Grounded}";
        }

        /// <summary>물리(큐브) 위치. 검증 도구가 면 전환 때 위치가 튀는지 볼 때 쓴다.</summary>
        public Vector3 PhysicsPosition => _motor.Position;

        /// <summary>
        /// 지금 면의 (u, v) 열 위쪽에 캐릭터를 놓고 떨어뜨린다(검증 도구용 순간이동). 충돌이 준비된 뒤 떨어지도록 물리를 새로 놓는다.
        /// </summary>
        /// <param name="liftBlocks">열 높이 위로 띄울 블록 수.</param>
        public void PlaceAtColumn(float u, float v, int liftBlocks)
        {
            _u = Mathf.Clamp(u, 0.5f, _surface.Width - 0.5f);
            _v = Mathf.Clamp(v, 0.5f, _surface.Width - 0.5f);
            _feet = _surface.HeightAt(Mathf.FloorToInt(_u), Mathf.FloorToInt(_v)) + liftBlocks;
            TeleportMotor();
            SyncFromMotor();
            Place();
        }

        // 전체 월드 복셀 스트리밍: 플레이어의 큐브 칸 좌표를 초점으로 알리고, 창이 걸치는 면 월드를 미리 만들어 둔다.
        private void UpdateVoxelFocus(float streamRadiusBlocks)
        {
            if (!VoxelWorldSettings.Streaming || !_world.LinearChart)
            {
                return;
            }

            float offset = (_surface.CoarseWidthInCells - 1) * 0.5f;
            Vector3 p = _motor.Position;
            float radius = (streamRadiusBlocks / DetailWorld.Refine) + 4f;
            VoxelWorldSettings.SetFocus(new Vector3(p.x + offset, p.y + offset, p.z + offset), radius);
            var min = new Int3(Mathf.FloorToInt(p.x + offset - radius), Mathf.FloorToInt(p.y + offset - radius), Mathf.FloorToInt(p.z + offset - radius));
            var max = new Int3(Mathf.CeilToInt(p.x + offset + radius), Mathf.CeilToInt(p.y + offset + radius), Mathf.CeilToInt(p.z + offset + radius));
            int world = _surface.CoarseWidthInCells;
            foreach (Int3 normal in AxisNormals)
            {
                if (FindFaceContext(normal) == null && VoxelStreamWindow.OwnerIntersectsBox(normal, Clamp(min, world), Clamp(max, world), world))
                {
                    // 면 월드 하나를 만드는 데 큰 비용이 든다: 한 프레임에 하나만 만들어 끊김을 나눈다.
                    long t0 = System.Diagnostics.Stopwatch.GetTimestamp();
                    FaceContext context = CreateFaceContext(normal);
                    context.World.Visible = _visible && IsCurrentOrAdjacent(context);
                    VoxelWorldNotes.Add($"[VoxelWorld] face world {normal} created in {(System.Diagnostics.Stopwatch.GetTimestamp() - t0) * 1000.0 / System.Diagnostics.Stopwatch.Frequency:F0} ms");
                    break;
                }
            }
        }

        // 몸이 이웃 면 담당 구역(둥근 모서리 45도 선 너머)에 있으면 그 지형의 충돌은 이웃 면 월드가 가진다. 이웃 월드가 아직 없거나
        // 충돌이 덜 만들어졌으면 떨어지지 않게 기다린다(순간이동·빠른 모서리 진입 때 허공 낙하 방지, 2026-12-18 원인 조사).
        private bool BodyOwnerCollisionReady()
        {
            if (!VoxelWorldSettings.Enabled || !_world.LinearChart)
            {
                return true;
            }

            Int3 owner = _world.OwnerAt(_motor.Position);
            if (owner.Equals(_faceFrame.Up))
            {
                return true;
            }

            FaceContext context = FindFaceContext(owner);
            return context != null && context.World.VoxelCollisionReady;
        }

        private static readonly Int3[] AxisNormals =
        {
            new Int3(1, 0, 0), new Int3(-1, 0, 0), new Int3(0, 1, 0), new Int3(0, -1, 0), new Int3(0, 0, 1), new Int3(0, 0, -1),
        };

        private static Int3 Clamp(Int3 v, int world)
        {
            return new Int3(Mathf.Clamp(v.X, 0, world - 1), Mathf.Clamp(v.Y, 0, world - 1), Mathf.Clamp(v.Z, 0, world - 1));
        }

        // 물리 위치가 이 면의 경계(둥근 모서리의 45도 선)를 넘었으면 그쪽 이웃 면으로 넘기라는 요청을 남긴다.
        private void DetectEdgeRequest()
        {
            if (_world.LinearChart)
            {
                DetectEdgeRequestByBody();
                return;
            }

            float width = _surface.Width;
            float overU = Mathf.Max(_rawU - width, -_rawU);
            float overV = Mathf.Max(_rawV - width, -_rawV);
            if (Mathf.Max(overU, overV) < EdgeRequestOvershoot)
            {
                return;
            }

            if (overU >= overV)
            {
                _edgeRequest = _rawU >= width * 0.5f ? _faceFrame.Right : Negate(_faceFrame.Right);
            }
            else
            {
                _edgeRequest = _rawV >= width * 0.5f ? _faceFrame.Forward : Negate(_faceFrame.Forward);
            }
        }

        // 선형 좌표계: 몸 중심에서 가장 먼 축이 담당 면이다(둥근 모서리 호의 45도). 경계에서 떨리지 않게 1칸 여유를 둔다.
        private void DetectEdgeRequestByBody()
        {
            Vector3 position = _motor.Position;
            Int3 owner = _world.OwnerAt(position);
            Int3 up = _faceFrame.Up;
            if (owner.Equals(up) || Dot(owner, up) != 0)
            {
                return;
            }

            float current = Mathf.Abs((position.x * up.X) + (position.y * up.Y) + (position.z * up.Z));
            float other = Mathf.Abs((position.x * owner.X) + (position.y * owner.Y) + (position.z * owner.Z));
            if (_ownerGate.ShouldSwitch(owner, current, other, position.x, position.y, position.z))
            {
                _edgeRequest = owner;
            }
        }

        /// <summary>
        /// 복셀 월드 설정이 바뀐 뒤 좌표계를 맞춘다: 모든 면 월드에 적용하고, 서 있는 자리를 새 좌표계에서 다시 놓는다(충돌이 준비되기 전까지 물리는 멈춘다).
        /// </summary>
        public void OnVoxelWorldChanged()
        {
            if (_world == null || _surface == null)
            {
                return;
            }

            foreach (FaceContext context in _faceContexts)
            {
                context.World.ApplyVoxelWorldSettings();
                if (context.World != _world)
                {
                    context.World.ClearCollision();
                }
            }

            _world.ClearCollision();
            // 복셀 칸 계단은 한 칸(블록 둘) 높이라 기본 턱 높이로는 오르막에서 막힌다. PROVISIONAL(확정 아님).
            _motor.StepUpHeight = _world.LinearChart ? 1.05f : AirbornePhysics.StepUpHeight;
            TeleportMotor();
            // 새 충돌의 윗면이 옛 열 높이보다 한 칸까지 높을 수 있다. 위에서 떨어져 내려앉게 한다.
            _motor.Teleport(_motor.Position + (CubeNormal * DetailWorld.Refine * DetailWorld.BlockSize * 1.5f), CubeNormal);
            SyncFromMotor();
            Place();
        }

        private static Int3 Negate(Int3 value)
        {
            return new Int3(-value.X, -value.Y, -value.Z);
        }

        private FaceContext CreateFaceContext(Int3 normal)
        {
            FaceFrame frame = FaceFrame.ForNormal(normal, _terrain.WorldSize);
            var surface = new DetailSurface(_terrain, _placement, normal, DetailWorld.Refine);
            var world = new DetailWorld(_space, surface, new DetailScatter(_terrain.Seed), _biomes) { BillboardFocus = BillboardFocus };
            world.SetViewRotation(_view);
            if (_lookProfile != null)
            {
                world.SetLookProfile(_lookProfile);
            }
            var walker = new FaceWalker(
                FaceFrame.ForNormal(new Int3(0, 1, 0), surface.Width),
                world.IsSolid,
                surface.MaxHeight,
                DetailWorld.Refine,
                (u, v) => MushroomShelf.ExtraClimb(surface.ZoneAt(u, v)) * DetailWorld.Refine);
            world.ApplyVoxelWorldSettings();
            var context = new FaceContext(frame, surface, world, walker);
            _faceContexts.Add(context);
            context.World.Visible = _visible && IsCurrentOrAdjacent(context);
            return context;
        }

        private void SetActiveFace(FaceContext context)
        {
            if (_world != null && _world != context.World)
            {
                // 전역 조명의 소유자는 활성 월드 하나다. 새 월드가 저장·적용하기 전에 이전 월드가 먼저 원래 값으로 풀어야 한다.
                _world.ReleaseUndergroundLighting();
                ResetCaveBuildForFaceChange();
            }

            _surface = context.Surface;
            _world = context.World;
            _walker = context.Walker;
            _faceFrame = context.Frame;
            UpdateViewRotation();
            ApplyFaceVisibility();
        }

        // 서 있는 면이 화면 위(+Y), 면의 v 축이 화면 앞(+Z)이 되도록 확대 공간을 돌린다. 지형은 그대로이고 보는 좌표만 바뀐다.
        private void UpdateViewRotation()
        {
            Quaternion view = Quaternion.Inverse(Quaternion.LookRotation(ToVector(_faceFrame.Forward), ToVector(_faceFrame.Up)));
            if (view == _view && ViewVersion > 0)
            {
                return;
            }

            _view = view;
            _space.localRotation = view;
            ViewVersion++;
            foreach (FaceContext other in _faceContexts)
            {
                other.World.SetViewRotation(view);
            }
        }

        private FaceContext FindFaceContext(Int3 normal)
        {
            foreach (FaceContext context in _faceContexts)
            {
                if (context.Frame.Up == normal)
                {
                    return context;
                }
            }

            return null;
        }

        private bool IsCurrentOrAdjacent(FaceContext context)
        {
            return _faceFrame == null || Dot(context.Frame.Up, _faceFrame.Up) >= 0;
        }

        private void ApplyFaceVisibility()
        {
            foreach (FaceContext context in _faceContexts)
            {
                context.World.Visible = _visible && IsCurrentOrAdjacent(context);
            }
        }

        private static int Dot(Int3 left, Int3 right)
        {
            return (left.X * right.X) + (left.Y * right.Y) + (left.Z * right.Z);
        }

        /// <summary>모서리를 넘기려는 밀기가 있었다면 그 월드 방향을 꺼낸다(한 번 꺼내면 비운다).</summary>
        public bool TryTakeEdgeRequest(out Int3 direction)
        {
            direction = _edgeRequest ?? default;
            bool pending = _edgeRequest.HasValue;
            _edgeRequest = null;
            return pending;
        }

        /// <summary>지금 자리에서 그 방향 모서리를 넘을 때의 새 면·자리·카메라 회전량.</summary>
        public FaceCrossing PlanCrossing(Int3 direction)
        {
            return FaceCrossing.Plan(_faceFrame, direction, _u, _v, _surface.Width, 0f);
        }

        /// <summary>
        /// 같은 탐험자 안에서 활성 면만 바꾼다. 캡슐의 3D 위치는 그대로 두고 이웃 면의 좌표로 다시 읽는다
        /// (둥근 모서리 양쪽 충돌 구획이 같은 곡면을 공유하므로 위치가 튀지 않는다).
        /// </summary>
        public bool TryChangeFace(Int3 direction, out FaceCrossing crossing)
        {
            crossing = PlanCrossing(direction);
            // 선형 좌표계에서는 담당 면이 3D 위치로 정해지므로(DetectEdgeRequestByBody) 면 좌표 경계 검사를 하지 않는다.
            if (!_world.LinearChart
                && !FaceCrossing.IsAtBoundary(_faceFrame, direction, _u, _v, _surface.Width, EdgeTransitionTolerance))
            {
                return false;
            }

            long tc0 = System.Diagnostics.Stopwatch.GetTimestamp();
            FaceContext next = FindFaceContext(crossing.NewNormal) ?? CreateFaceContext(crossing.NewNormal);
            long tc1 = System.Diagnostics.Stopwatch.GetTimestamp();
            next.World.ApplyVoxelWorldSettings();
            float u = crossing.U;
            float v = crossing.V;
            next.World.ProjectCanonical(_motor.Position, ref u, ref v, out float height);

            long tc2 = System.Diagnostics.Stopwatch.GetTimestamp();
            Int3 leftFace = _faceFrame.Up;
            Vector3 switchAt = _motor.Position;
            SetActiveFace(next);
            _ownerGate.NoteSwitch(leftFace, switchAt.x, switchAt.y, switchAt.z);
            long tc3 = System.Diagnostics.Stopwatch.GetTimestamp();
            _rawU = u;
            _rawV = v;
            _u = Mathf.Clamp(u, 0f, _surface.Width);
            _v = Mathf.Clamp(v, 0f, _surface.Width);
            _feet = Mathf.RoundToInt(height);
            _shownFeet = height + _stepLag;
            _motor.Up = CubeNormal;
            ApplyFaceVisibility();
            // 충돌 준비 상태(굴 속 여부)는 면이 바뀌면 새 면의 좌표로 다시 정한다. 이전 면의 값으로 첫 충돌 구획을 만들지 않는다.
            // 공중 유지 규칙은 이후 UpdateCave 의 Refresh 가 그대로 지킨다(순간이동과 같은 불연속 갱신).
            _cave.Reset(InCaveSpace(Mathf.FloorToInt(_u), _feet, Mathf.FloorToInt(_v)));
            long tc4 = System.Diagnostics.Stopwatch.GetTimestamp();
            UpdateCollisionStreaming(true);
            long tc5 = System.Diagnostics.Stopwatch.GetTimestamp();
            Place();
            double ms = 1000.0 / System.Diagnostics.Stopwatch.Frequency;
            if ((tc5 - tc0) * ms > 100.0)
            {
                VoxelWorldNotes.Add($"[FaceChange] {crossing.NewNormal} create={(tc1 - tc0) * ms:F0} project={(tc2 - tc1) * ms:F0} setActive={(tc3 - tc2) * ms:F0} collisionStream={(tc5 - tc4) * ms:F0} total={(System.Diagnostics.Stopwatch.GetTimestamp() - tc0) * ms:F0} ms");
            }

            return true;
        }
    }
}
