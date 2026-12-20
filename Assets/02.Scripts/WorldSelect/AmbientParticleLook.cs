using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 탐험 화면에 떠다니는 입자 한 종류의 모양·흐름(빗줄기, 군계별 먼지·포자·꽃가루·반짝이·눈송이·불티).
    /// 값은 면 좌표계(위 = 서 있는 큐브 면의 바깥쪽) 기준이고 월드 단위다. 도트 한 칸 = 1/16.
    /// PROVISIONAL(확정 아님): 모든 값은 시험값이다.
    /// </summary>
    public sealed class AmbientParticleLook
    {
        private const float Dot = 1f / 16f;
        private static readonly AmbientParticleLook[] BiomeTable = BuildBiomeTable();

        /// <summary>빗줄기: 짧고 흰 사선.</summary>
        public static AmbientParticleLook Rain { get; } = new()
        {
            ColorA = new Color(0.90f, 0.94f, 1.00f, 0.40f),
            ColorB = new Color(0.78f, 0.86f, 0.96f, 0.30f),
            HalfWidth = 15f,
            Height = 11f,
            Velocity = new Vector3(2.6f, -17f, 1.2f),
            Length = 0.55f,
            Width = Dot * 1.2f,
            Density = 1f,
        };

        /// <summary>동굴 내부 부유 먼지·포자(Octopath II 지하 공기감): 눈·꽃가루 대신 굴 안에서만 느리게 반짝이며 떠다닌다. PROVISIONAL(확정 아님).</summary>
        public static AmbientParticleLook CaveDust { get; } = new()
        {
            ColorA = new Color(0.96f, 0.88f, 0.72f, 0.42f),
            ColorB = new Color(0.68f, 0.78f, 0.94f, 0.34f),
            HalfWidth = 12f,
            Height = 3.2f,
            Lift = 0.25f,
            Velocity = new Vector3(0.08f, 0.04f, 0.06f),
            Width = Dot * 1.2f,
            Wobble = 0.28f,
            WobbleSpeed = 0.65f,
            Twinkle = 0.75f,
            Density = 0.32f,
            Additive = true,
        };

        /// <summary>숲의 낙엽: 수관 높이에서 흔들리며 천천히 떨어지는 주황·갈색 도트(반딧불과 별개 입자). PROVISIONAL(확정 아님).</summary>
        public static AmbientParticleLook ForestLeaves { get; } = new()
        {
            ColorA = new Color(0.92f, 0.52f, 0.18f, 0.95f),
            ColorB = new Color(0.62f, 0.38f, 0.16f, 0.90f),
            HalfWidth = 12f,
            Height = 9f,
            Lift = 0f,
            Velocity = new Vector3(0.7f, -0.8f, 0.35f),
            Width = Dot * 2.5f,
            Wobble = 0.9f,
            WobbleSpeed = 1.4f,
            Twinkle = 0f,
            Density = 0.3f,
        };

        /// <summary>설원의 나무 눈가루: 수관 높이에서 덩어리째 떨어지는 흰 도트(눈보라 입자와 별개). PROVISIONAL(확정 아님).</summary>
        public static AmbientParticleLook SnowPuffs { get; } = new()
        {
            ColorA = new Color(0.98f, 0.99f, 1.00f, 0.95f),
            ColorB = new Color(0.84f, 0.90f, 0.98f, 0.90f),
            HalfWidth = 12f,
            Height = 9f,
            Lift = 0f,
            Velocity = new Vector3(0.4f, -1.2f, 0.25f),
            Width = Dot * 2.2f,
            Wobble = 0.5f,
            WobbleSpeed = 1.1f,
            Twinkle = 0f,
            Density = 0.3f,
        };

        /// <summary>사막의 바람 모래: 맑은 날에도 낮게 옆으로 흐르는 가는 모래 줄. PROVISIONAL(확정 아님).</summary>
        public static AmbientParticleLook SandDrift { get; } = new()
        {
            ColorA = new Color(0.96f, 0.82f, 0.56f, 0.45f),
            ColorB = new Color(0.88f, 0.70f, 0.46f, 0.35f),
            HalfWidth = 13f,
            Height = 2.8f,
            Lift = 0.2f,
            Velocity = new Vector3(5.5f, -0.15f, 1.2f),
            Length = 0.7f,
            Width = Dot * 0.9f,
            Wobble = 0.25f,
            WobbleSpeed = 1.6f,
            Twinkle = 0f,
            Density = 0.5f,
        };

        /// <summary>바람 폭풍: 바람 방향(면 좌표계, 길이 1)으로 낮게 흐르는 가는 반투명 줄.</summary>
        public static AmbientParticleLook WindFor(Vector3 direction)
        {
            Vector3 along = direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.right;
            return new AmbientParticleLook
            {
                ColorA = new Color(0.96f, 0.98f, 1.00f, 0.32f),
                ColorB = new Color(0.86f, 0.91f, 0.98f, 0.22f),
                HalfWidth = 15f,
                Height = 4.5f,
                Lift = 0.3f,
                Velocity = (along * 15f) + new Vector3(0f, -0.4f, 0f),
                Length = 1.1f,
                Width = Dot * 0.9f,
                Wobble = 0.15f,
                WobbleSpeed = 2f,
                Density = 0.85f,
            };
        }

        /// <summary>주 색(입자 절반).</summary>
        public Color ColorA { get; private set; }

        /// <summary>둘째 색(나머지 절반).</summary>
        public Color ColorB { get; private set; }

        /// <summary>플레이어 둘레 상자의 가로 반폭(월드).</summary>
        public float HalfWidth { get; private set; } = 14f;

        /// <summary>상자 높이(월드).</summary>
        public float Height { get; private set; } = 3f;

        /// <summary>바닥에서 띄우는 높이(월드).</summary>
        public float Lift { get; private set; }

        /// <summary>흐름 속도(면 좌표계, 월드/초).</summary>
        public Vector3 Velocity { get; private set; }

        /// <summary>0 이면 점, 크면 속도 방향 줄의 길이(월드).</summary>
        public float Length { get; private set; }

        /// <summary>점 크기 또는 줄 굵기(월드).</summary>
        public float Width { get; private set; } = Dot * 2f;

        /// <summary>좌우 흔들림 폭(월드).</summary>
        public float Wobble { get; private set; }

        /// <summary>흔들림 빠르기.</summary>
        public float WobbleSpeed { get; private set; }

        /// <summary>깜빡임(0 = 없음, 1 = 강함).</summary>
        public float Twinkle { get; private set; }

        /// <summary>보이는 입자 비율(0~1).</summary>
        public float Density { get; private set; } = 1f;

        /// <summary>더하기 섞기(빛나는 입자). false 면 보통 반투명.</summary>
        public bool Additive { get; private set; }

        /// <summary>군계의 떠다니는 입자. 범위 밖 값은 초원으로 본다.</summary>
        public static AmbientParticleLook ForBiome(BiomeKind biome)
        {
            int index = (int)biome;
            return index >= 0 && index < BiomeTable.Length && BiomeTable[index] != null ? BiomeTable[index] : BiomeTable[(int)BiomeKind.Grass];
        }

        private static AmbientParticleLook[] BuildBiomeTable()
        {
            var table = new AmbientParticleLook[9];

            // 초원: 느리게 떠다니는 꽃가루(크림·연노랑).
            table[(int)BiomeKind.Grass] = new AmbientParticleLook
            {
                ColorA = new Color(1.00f, 0.96f, 0.74f, 0.75f),
                ColorB = new Color(0.92f, 0.98f, 0.80f, 0.60f),
                Height = 2.6f,
                Lift = 0.3f,
                Velocity = new Vector3(0.35f, 0.08f, 0.22f),
                Wobble = 0.35f,
                WobbleSpeed = 0.9f,
                Twinkle = 0.3f,
                Density = 0.45f,
            };
            // 숲: 반딧불 같은 연둣빛 점. 수관(발 위 약 4~10, 최대 12)에 가리지 않게 대부분 잎 위로 띄운다.
            table[(int)BiomeKind.Forest] = new AmbientParticleLook
            {
                ColorA = new Color(0.86f, 1.00f, 0.55f, 0.85f),
                ColorB = new Color(1.00f, 0.92f, 0.60f, 0.75f),
                Height = 7f,
                Lift = 5f,
                Velocity = new Vector3(0.10f, 0.05f, 0.08f),
                Wobble = 0.5f,
                WobbleSpeed = 0.7f,
                Twinkle = 0.8f,
                Density = 0.7f,
                Additive = true,
            };
            // 설원: 천천히 내리는 눈송이.
            table[(int)BiomeKind.Snow] = new AmbientParticleLook
            {
                ColorA = new Color(1.00f, 1.00f, 1.00f, 0.85f),
                ColorB = new Color(0.86f, 0.92f, 1.00f, 0.75f),
                Height = 7f,
                Velocity = new Vector3(0.5f, -1.1f, 0.3f),
                Wobble = 0.3f,
                WobbleSpeed = 1.3f,
                Density = 0.9f,
            };
            // 빙원: 반짝이는 얼음 가루.
            table[(int)BiomeKind.Ice] = new AmbientParticleLook
            {
                ColorA = new Color(0.86f, 0.98f, 1.00f, 0.90f),
                ColorB = new Color(0.70f, 0.90f, 1.00f, 0.80f),
                Height = 3f,
                Lift = 0.2f,
                Velocity = new Vector3(0.6f, -0.15f, 0.25f),
                Wobble = 0.2f,
                WobbleSpeed = 1.1f,
                Twinkle = 0.9f,
                Density = 0.55f,
                Additive = true,
            };
            // 화산: 위로 오르는 불티와 날리는 재.
            table[(int)BiomeKind.Volcano] = new AmbientParticleLook
            {
                ColorA = new Color(1.00f, 0.55f, 0.18f, 0.95f),
                ColorB = new Color(0.40f, 0.36f, 0.36f, 0.70f),
                Height = 7f,
                Velocity = new Vector3(0.5f, 1.1f, 0.25f),
                Wobble = 0.35f,
                WobbleSpeed = 1.6f,
                Twinkle = 0.8f,
                Density = 0.95f,
            };
            // 호수: 물가 위 하얀 날벌레(작게 깜빡인다).
            table[(int)BiomeKind.Lake] = new AmbientParticleLook
            {
                ColorA = new Color(0.94f, 0.98f, 1.00f, 0.70f),
                ColorB = new Color(0.80f, 0.94f, 0.90f, 0.60f),
                Height = 1.8f,
                Lift = 0.4f,
                Velocity = new Vector3(0.2f, 0.02f, -0.15f),
                Wobble = 0.45f,
                WobbleSpeed = 2.2f,
                Twinkle = 0.5f,
                Density = 0.35f,
                Width = Dot,
            };
            // 사막: 바람에 낮게 쓸려 가는 모래 먼지.
            table[(int)BiomeKind.Desert] = new AmbientParticleLook
            {
                ColorA = new Color(0.98f, 0.86f, 0.62f, 0.65f),
                ColorB = new Color(0.90f, 0.74f, 0.52f, 0.55f),
                Height = 1.4f,
                Lift = 0.1f,
                Velocity = new Vector3(2.4f, 0.05f, 0.9f),
                Length = Dot * 3f,
                Width = Dot,
                Wobble = 0.12f,
                WobbleSpeed = 2.5f,
                Density = 0.7f,
            };
            // 수정: 은은히 빛나는 청록·보라 반짝이.
            table[(int)BiomeKind.Crystal] = new AmbientParticleLook
            {
                ColorA = new Color(0.55f, 0.95f, 1.00f, 0.90f),
                ColorB = new Color(0.82f, 0.66f, 1.00f, 0.85f),
                Height = 5f,
                Lift = 0.3f,
                Velocity = new Vector3(0.05f, 0.25f, 0.05f),
                Wobble = 0.25f,
                WobbleSpeed = 0.8f,
                Twinkle = 1f,
                Density = 0.85f,
                Additive = true,
            };
            // 버섯숲: 천천히 피어오르는 분홍·크림 포자.
            table[(int)BiomeKind.Mushroom] = new AmbientParticleLook
            {
                ColorA = new Color(1.00f, 0.78f, 0.88f, 0.80f),
                ColorB = new Color(1.00f, 0.94f, 0.82f, 0.70f),
                Height = 5f,
                Lift = 0.2f,
                Velocity = new Vector3(0.12f, 0.35f, 0.08f),
                Wobble = 0.4f,
                WobbleSpeed = 0.6f,
                Twinkle = 0.8f,
                Density = 0.95f,
                Additive = true,
            };
            return table;
        }
    }
}
