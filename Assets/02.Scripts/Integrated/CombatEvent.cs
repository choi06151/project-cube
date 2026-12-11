namespace CUBE.Integrated
{
    /// <summary>전투 이벤트 한 줄. 결과가 확정된 뒤에만 만든다.</summary>
    public readonly struct CombatEvent
    {
        public CombatEvent(float time, CombatEventKind kind, string text)
        {
            Time = time;
            Kind = kind;
            Text = text;
        }

        /// <summary>일어난 시각(장면 시작 뒤 초).</summary>
        public float Time { get; }

        public CombatEventKind Kind { get; }

        public string Text { get; }
    }
}
