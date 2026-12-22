using System.Collections.Generic;

namespace CUBE.Resonance
{
    /// <summary>적 번호마다 남은 시간.</summary>
    internal sealed class IdTimers
    {
        private readonly Dictionary<int, float> _left = new();
        private readonly List<int> _ids = new();

        public bool Has(int id) => _left.ContainsKey(id);

        /// <summary>남은 시간을 건다. 더 길게 남아 있으면 그대로 둔다.</summary>
        public void Set(int id, float seconds)
        {
            if (!_left.TryGetValue(id, out float left) || left < seconds)
            {
                _left[id] = seconds;
            }
        }

        public void Remove(int id) => _left.Remove(id);

        public void Tick(float deltaTime)
        {
            if (_left.Count == 0)
            {
                return;
            }

            _ids.Clear();
            _ids.AddRange(_left.Keys);
            foreach (int id in _ids)
            {
                float left = _left[id] - deltaTime;
                if (left > 0f)
                {
                    _left[id] = left;
                }
                else
                {
                    _left.Remove(id);
                }
            }
        }

        public void Clear() => _left.Clear();
    }
}
