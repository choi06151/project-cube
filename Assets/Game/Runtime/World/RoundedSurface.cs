using System;

namespace CUBE.World
{
    /// <summary>각 바깥 면을 둥근 상자 표면에 연속으로 펼치는 좌표 변환.</summary>
    public sealed class RoundedSurface
    {
        private readonly float _halfSize;
        private readonly float _innerHalfSize;
        private readonly float _radius;
        private readonly int _width;
        private readonly int _refine;
        private readonly TerrainField _terrain;
        private readonly CubePlacement _placement;

        /// <summary>지형 해상도에 맞는 둥근 큐브 표면 좌표를 만든다.</summary>
        /// <param name="terrain">둥근 몸체의 반지름을 제공하는 지형.</param>
        /// <param name="placement">현재 슬롯 배치.</param>
        /// <param name="refine">상세 지면의 해상도 배율.</param>
        public RoundedSurface(TerrainField terrain, CubePlacement placement, int refine)
        {
            if (terrain == null)
            {
                throw new ArgumentNullException(nameof(terrain));
            }

            if (placement == null)
            {
                throw new ArgumentNullException(nameof(placement));
            }

            if (refine < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(refine));
            }

            _width = terrain.WorldSize * refine;
            _refine = refine;
            _terrain = terrain;
            _placement = placement;
            _halfSize = _width * 0.5f;
            _radius = terrain.EdgeRadius * refine;
            _innerHalfSize = _halfSize - _radius;
            if (_innerHalfSize <= 0f)
            {
                throw new ArgumentOutOfRangeException(nameof(terrain), "둥근 반지름은 큐브 반변보다 작아야 합니다.");
            }
        }

        // 면 틀은 바깥 면 여섯 개뿐인데 Sample 이 열·면마다 새로 만들어 청크 하나에 수백 KB 가 쌓였다(2026-12-16 프로파일). 한 번씩만 만든다.
        private readonly FaceFrame[] _frames = new FaceFrame[6];

        private FaceFrame FrameFor(Int3 faceNormal)
        {
            int index = faceNormal.X == 1 && faceNormal.Y == 0 && faceNormal.Z == 0 ? 0
                : faceNormal.X == -1 && faceNormal.Y == 0 && faceNormal.Z == 0 ? 1
                : faceNormal.Y == 1 && faceNormal.X == 0 && faceNormal.Z == 0 ? 2
                : faceNormal.Y == -1 && faceNormal.X == 0 && faceNormal.Z == 0 ? 3
                : faceNormal.Z == 1 && faceNormal.X == 0 && faceNormal.Y == 0 ? 4
                : faceNormal.Z == -1 && faceNormal.X == 0 && faceNormal.Y == 0 ? 5
                : -1;
            if (index < 0)
            {
                return FaceFrame.ForNormal(faceNormal, _width); // 축 단위가 아니면 여기서 예외가 난다
            }

            return _frames[index] ??= FaceFrame.ForNormal(faceNormal, _width);
        }

        /// <summary>면의 좌표를 둥근 상자의 공통 3D 표면 위치와 법선으로 바꾼다.</summary>
        /// <param name="faceNormal">샘플할 바깥면의 축 단위 법선.</param>
        /// <param name="u">면 오른쪽 좌표(0~면 너비).</param>
        /// <param name="v">면 앞쪽 좌표(0~면 너비).</param>
        public RoundedSurfacePoint Sample(Int3 faceNormal, float u, float v)
        {
            if (u < 0f || u > _width || v < 0f || v > _width)
            {
                throw new ArgumentOutOfRangeException(nameof(u), "면 좌표는 0~면 너비 안이어야 합니다.");
            }

            FaceFrame frame = FrameFor(faceNormal);
            SurfaceVector3 point = Add(
                Add(Scale(frame.Right, u - _halfSize), Scale(frame.Up, _halfSize)),
                Scale(frame.Forward, v - _halfSize));

            float innerX = Clamp(point.X, -_innerHalfSize, _innerHalfSize);
            float innerY = Clamp(point.Y, -_innerHalfSize, _innerHalfSize);
            float innerZ = Clamp(point.Z, -_innerHalfSize, _innerHalfSize);
            float dx = point.X - innerX;
            float dy = point.Y - innerY;
            float dz = point.Z - innerZ;
            float length = MathF.Sqrt((dx * dx) + (dy * dy) + (dz * dz));
            if (length <= 0f)
            {
                throw new InvalidOperationException("면 샘플이 둥근 몸체의 안쪽에 있습니다.");
            }

            float scale = _radius / length;
            var normal = new SurfaceVector3(dx / length, dy / length, dz / length);
            var rounded = new SurfaceVector3(
                innerX + (dx * scale),
                innerY + (dy * scale),
                innerZ + (dz * scale));
            return new RoundedSurfacePoint(rounded, normal);
        }

        /// <summary>둥근 몸체 표면에서 지형 깊이를 적용한 공통 지면 위치를 구한다.</summary>
        public RoundedSurfacePoint GroundPoint(Int3 faceNormal, float u, float v)
        {
            RoundedSurfacePoint surface = Sample(faceNormal, u, v);
            float relief = ReliefAt(surface.Position) * _refine;
            var position = new SurfaceVector3(
                surface.Position.X - (surface.Normal.X * relief),
                surface.Position.Y - (surface.Normal.Y * relief),
                surface.Position.Z - (surface.Normal.Z * relief));
            return new RoundedSurfacePoint(position, surface.Normal);
        }

        /// <summary>면의 수직 오프셋을 공통 지면점의 표면 법선 방향으로 적용한다.</summary>
        public RoundedSurfacePoint MapPoint(Int3 faceNormal, float u, float normalOffset, float v)
        {
            RoundedSurfacePoint ground = GroundPoint(faceNormal, u, v);
            var position = new SurfaceVector3(
                ground.Position.X + (ground.Normal.X * normalOffset),
                ground.Position.Y + (ground.Normal.Y * normalOffset),
                ground.Position.Z + (ground.Normal.Z * normalOffset));
            return new RoundedSurfacePoint(position, ground.Normal);
        }

        /// <summary>둥근 기준면에서 연속 지면까지의 높이(상세 블록, 바깥이 +). 지형이 파인 만큼 음수다.</summary>
        public float GroundElevation(Int3 faceNormal, float u, float v)
        {
            return -ReliefAt(Sample(faceNormal, u, v).Position) * _refine;
        }

        private float ReliefAt(SurfaceVector3 position)
        {
            float worldOffset = (_terrain.WorldSize - 1) * 0.5f;
            float x = (position.X / _refine) + worldOffset;
            float y = (position.Y / _refine) + worldOffset;
            float z = (position.Z / _refine) + worldOffset;
            int x0 = (int)Math.Floor(x);
            int y0 = (int)Math.Floor(y);
            int z0 = (int)Math.Floor(z);
            float tx = x - x0;
            float ty = y - y0;
            float tz = z - z0;
            float near = Lerp(
                Lerp(ReliefAt(x0, y0, z0), ReliefAt(x0 + 1, y0, z0), tx),
                Lerp(ReliefAt(x0, y0 + 1, z0), ReliefAt(x0 + 1, y0 + 1, z0), tx),
                ty);
            float far = Lerp(
                Lerp(ReliefAt(x0, y0, z0 + 1), ReliefAt(x0 + 1, y0, z0 + 1), tx),
                Lerp(ReliefAt(x0, y0 + 1, z0 + 1), ReliefAt(x0 + 1, y0 + 1, z0 + 1), tx),
                ty);
            return Lerp(near, far, tz);
        }

        private int ReliefAt(int x, int y, int z)
        {
            Int3 worldCell = new Int3(ClampCell(x), ClampCell(y), ClampCell(z));
            Int3 sourceCell = SlotCellMapper.WorldCellToSourceCell(_placement, worldCell, _terrain.SlotSize);
            return _terrain.ReliefAt(sourceCell);
        }

        private int ClampCell(int cell)
        {
            return cell < 0 ? 0 : cell >= _terrain.WorldSize ? _terrain.WorldSize - 1 : cell;
        }

        private static float Lerp(float from, float to, float amount)
        {
            return from + ((to - from) * amount);
        }

        private static float Clamp(float value, float min, float max)
        {
            return value < min ? min : value > max ? max : value;
        }

        private static SurfaceVector3 Add(SurfaceVector3 left, SurfaceVector3 right)
        {
            return new SurfaceVector3(left.X + right.X, left.Y + right.Y, left.Z + right.Z);
        }

        private static SurfaceVector3 Scale(Int3 direction, float scale)
        {
            return new SurfaceVector3(direction.X * scale, direction.Y * scale, direction.Z * scale);
        }
    }
}
