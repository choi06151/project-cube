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

        // 물리 위치가 이 면의 경계(둥근 모서리의 45도 선)를 넘었으면 그쪽 이웃 면으로 넘기라는 요청을 남긴다.
        private void DetectEdgeRequest()
        {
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
            if (!FaceCrossing.IsAtBoundary(
                    _faceFrame, direction, _u, _v, _surface.Width, EdgeTransitionTolerance))
            {
                return false;
            }

            FaceContext next = FindFaceContext(crossing.NewNormal) ?? CreateFaceContext(crossing.NewNormal);
            float u = crossing.U;
            float v = crossing.V;
            next.World.ProjectCanonical(_motor.Position, ref u, ref v, out float height);

            SetActiveFace(next);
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
            UpdateCollisionStreaming(true);
            Place();
            return true;
        }
    }
}
