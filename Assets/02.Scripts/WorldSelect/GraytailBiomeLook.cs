using CUBE.World;
using UnityEngine;

namespace CUBE.WorldSelect
{
    /// <summary>
    /// 초원 시안 v3(Graytail 분위기)를 군계마다 같은 규칙으로 입히는 색 묶음: 지면·절벽·나무 재질 색, 도트 빌보드 색, 빛·하늘 보정.
    /// 같은 모양·같은 도트 밀도에 색만 군계별로 바꾼다(채도를 눌러 가라앉힌 어시 톤). 초원 값은 v3 원본 그대로다.
    /// PROVISIONAL(확정 아님): 모든 색은 시험값이다.
    /// </summary>
    public sealed class GraytailBiomeLook
    {
        private static readonly GraytailBiomeLook[] Table = BuildTable();

        /// <summary>윗면(풀 처마) 세 톤: 기본, 밝은 얼룩, 어두운 얼룩.</summary>
        public Color[] Top { get; private set; }

        /// <summary>윗면 처마 아래 어두운 경계선 색.</summary>
        public Color TopRim { get; private set; }

        /// <summary>흙 옆면 세 톤.</summary>
        public Color[] Dirt { get; private set; }

        /// <summary>흙 속 자갈(또는 불씨) 색.</summary>
        public Color Pebble { get; private set; }

        /// <summary>바위·절벽 돌 세 톤.</summary>
        public Color[] Stone { get; private set; }

        /// <summary>돌·껍질에 끼는 이끼(또는 결정) 색.</summary>
        public Color Fleck { get; private set; }

        /// <summary>나무껍질 세 톤.</summary>
        public Color[] Bark { get; private set; }

        /// <summary>수관 심(3D 덩어리) 잎 세 톤.</summary>
        public Color[] Leaf { get; private set; }

        /// <summary>빌보드 잎·풀의 어두운 톤.</summary>
        public Color BbDark { get; private set; }

        /// <summary>빌보드 잎·풀의 중간 톤.</summary>
        public Color BbMid { get; private set; }

        /// <summary>빌보드 잎·풀의 밝은 톤.</summary>
        public Color BbLight { get; private set; }

        /// <summary>빌보드 외곽선(톤온톤).</summary>
        public Color BbOutline { get; private set; }

        /// <summary>들꽃(결정) 색 4종.</summary>
        public Color[] Petals { get; private set; }

        /// <summary>햇빛 색.</summary>
        public Color Sun { get; private set; }

        /// <summary>햇빛 세기.</summary>
        public float SunIntensity { get; private set; }

        /// <summary>햇빛이 닿는 면 보정.</summary>
        public Color Highlight { get; private set; }

        /// <summary>그늘 면 보정(명도 약 0.5).</summary>
        public Color Shade { get; private set; }

        /// <summary>하늘(배경) 색.</summary>
        public Color Sky { get; private set; }

        /// <summary>군계의 v3 색 묶음. 범위 밖 값은 초원으로 본다.</summary>
        public static GraytailBiomeLook For(BiomeKind biome)
        {
            int index = (int)biome;
            return index >= 0 && index < Table.Length ? Table[index] : Table[0];
        }

        private static GraytailBiomeLook[] BuildTable()
        {
            var table = new GraytailBiomeLook[9];

            // 초원: v3 원본 값(변경 없음).
            table[(int)BiomeKind.Grass] = new GraytailBiomeLook
            {
                Top = new[] { C(0.42f, 0.50f, 0.30f), C(0.46f, 0.54f, 0.33f), C(0.37f, 0.45f, 0.27f) },
                TopRim = C(0.20f, 0.25f, 0.15f),
                Dirt = new[] { C(0.46f, 0.34f, 0.26f), C(0.52f, 0.39f, 0.29f), C(0.38f, 0.28f, 0.22f) },
                Pebble = C(0.50f, 0.46f, 0.42f),
                Stone = new[] { C(0.50f, 0.49f, 0.50f), C(0.57f, 0.55f, 0.54f), C(0.42f, 0.42f, 0.45f) },
                Fleck = C(0.36f, 0.44f, 0.28f),
                Bark = new[] { C(0.35f, 0.28f, 0.23f), C(0.42f, 0.34f, 0.28f), C(0.28f, 0.22f, 0.19f) },
                Leaf = new[] { C(0.26f, 0.37f, 0.23f), C(0.31f, 0.43f, 0.26f), C(0.20f, 0.30f, 0.20f) },
                BbDark = C(0.21f, 0.30f, 0.20f),
                BbMid = C(0.30f, 0.41f, 0.25f),
                BbLight = C(0.42f, 0.52f, 0.29f),
                BbOutline = C(0.11f, 0.17f, 0.13f),
                Petals = new[] { C(0.78f, 0.55f, 0.60f), C(0.88f, 0.84f, 0.66f), C(0.62f, 0.58f, 0.78f), C(0.86f, 0.70f, 0.40f) },
                Sun = C(1.00f, 0.93f, 0.80f),
                SunIntensity = 1.05f,
                Highlight = C(1.08f, 0.99f, 0.82f),
                Shade = C(0.44f, 0.50f, 0.58f),
                Sky = C(0.55f, 0.63f, 0.67f),
            };

            // 숲: 더 짙고 습한 이끼 녹색.
            table[(int)BiomeKind.Forest] = new GraytailBiomeLook
            {
                Top = new[] { C(0.38f, 0.52f, 0.31f), C(0.43f, 0.57f, 0.34f), C(0.32f, 0.45f, 0.27f) },
                TopRim = C(0.13f, 0.20f, 0.12f),
                Dirt = new[] { C(0.34f, 0.27f, 0.21f), C(0.40f, 0.31f, 0.24f), C(0.27f, 0.21f, 0.17f) },
                Pebble = C(0.42f, 0.42f, 0.38f),
                Stone = new[] { C(0.42f, 0.45f, 0.42f), C(0.48f, 0.50f, 0.46f), C(0.35f, 0.38f, 0.37f) },
                Fleck = C(0.28f, 0.40f, 0.24f),
                Bark = new[] { C(0.30f, 0.23f, 0.18f), C(0.36f, 0.28f, 0.22f), C(0.23f, 0.18f, 0.15f) },
                Leaf = new[] { C(0.30f, 0.46f, 0.28f), C(0.36f, 0.53f, 0.31f), C(0.24f, 0.38f, 0.23f) },
                BbDark = C(0.16f, 0.27f, 0.17f),
                BbMid = C(0.23f, 0.37f, 0.22f),
                BbLight = C(0.33f, 0.47f, 0.26f),
                BbOutline = C(0.07f, 0.13f, 0.10f),
                Petals = new[] { C(0.84f, 0.82f, 0.70f), C(0.66f, 0.60f, 0.80f), C(0.80f, 0.55f, 0.50f), C(0.72f, 0.78f, 0.56f) },
                Sun = C(0.95f, 0.95f, 0.80f),
                SunIntensity = 1.15f,
                Highlight = C(1.02f, 1.00f, 0.84f),
                Shade = C(0.54f, 0.62f, 0.62f),
                Sky = C(0.44f, 0.54f, 0.52f),
            };

            // 설원: 흰 푸른빛 눈과 차가운 돌, 짙은 침엽 녹청.
            table[(int)BiomeKind.Snow] = new GraytailBiomeLook
            {
                Top = new[] { C(0.80f, 0.85f, 0.90f), C(0.86f, 0.90f, 0.94f), C(0.72f, 0.78f, 0.86f) },
                TopRim = C(0.46f, 0.54f, 0.66f),
                Dirt = new[] { C(0.46f, 0.42f, 0.44f), C(0.52f, 0.47f, 0.48f), C(0.38f, 0.35f, 0.38f) },
                Pebble = C(0.66f, 0.70f, 0.76f),
                Stone = new[] { C(0.52f, 0.56f, 0.62f), C(0.60f, 0.64f, 0.70f), C(0.44f, 0.48f, 0.56f) },
                Fleck = C(0.76f, 0.82f, 0.88f),
                Bark = new[] { C(0.33f, 0.29f, 0.28f), C(0.40f, 0.35f, 0.33f), C(0.26f, 0.23f, 0.23f) },
                Leaf = new[] { C(0.19f, 0.32f, 0.30f), C(0.24f, 0.38f, 0.34f), C(0.14f, 0.25f, 0.25f) },
                BbDark = C(0.17f, 0.29f, 0.28f),
                BbMid = C(0.25f, 0.38f, 0.35f),
                BbLight = C(0.72f, 0.80f, 0.86f),
                BbOutline = C(0.09f, 0.16f, 0.18f),
                Petals = new[] { C(0.78f, 0.86f, 0.94f), C(0.90f, 0.92f, 0.96f), C(0.64f, 0.74f, 0.90f), C(0.80f, 0.70f, 0.84f) },
                Sun = C(0.92f, 0.96f, 1.04f),
                SunIntensity = 1.08f,
                Highlight = C(0.98f, 1.02f, 1.08f),
                Shade = C(0.46f, 0.54f, 0.68f),
                Sky = C(0.64f, 0.72f, 0.80f),
            };

            // 빙원: 맑은 청록 얼음, 결정 같은 잎.
            table[(int)BiomeKind.Ice] = new GraytailBiomeLook
            {
                Top = new[] { C(0.60f, 0.78f, 0.86f), C(0.67f, 0.84f, 0.90f), C(0.52f, 0.70f, 0.80f) },
                TopRim = C(0.28f, 0.46f, 0.60f),
                Dirt = new[] { C(0.46f, 0.64f, 0.76f), C(0.52f, 0.70f, 0.80f), C(0.38f, 0.55f, 0.68f) },
                Pebble = C(0.80f, 0.90f, 0.95f),
                Stone = new[] { C(0.44f, 0.60f, 0.72f), C(0.52f, 0.68f, 0.78f), C(0.36f, 0.50f, 0.64f) },
                Fleck = C(0.78f, 0.92f, 0.96f),
                Bark = new[] { C(0.36f, 0.42f, 0.50f), C(0.43f, 0.50f, 0.58f), C(0.28f, 0.34f, 0.42f) },
                Leaf = new[] { C(0.40f, 0.62f, 0.72f), C(0.48f, 0.70f, 0.78f), C(0.32f, 0.52f, 0.64f) },
                BbDark = C(0.34f, 0.54f, 0.66f),
                BbMid = C(0.46f, 0.68f, 0.78f),
                BbLight = C(0.70f, 0.88f, 0.94f),
                BbOutline = C(0.16f, 0.30f, 0.42f),
                Petals = new[] { C(0.78f, 0.92f, 0.96f), C(0.60f, 0.80f, 0.92f), C(0.86f, 0.90f, 0.98f), C(0.70f, 0.74f, 0.92f) },
                Sun = C(0.90f, 0.97f, 1.06f),
                SunIntensity = 1.05f,
                Highlight = C(0.96f, 1.03f, 1.10f),
                Shade = C(0.40f, 0.52f, 0.68f),
                Sky = C(0.58f, 0.72f, 0.82f),
            };

            // 화산: 검은 화산재와 현무암, 불씨 같은 자갈, 그을린 나무.
            table[(int)BiomeKind.Volcano] = new GraytailBiomeLook
            {
                Top = new[] { C(0.38f, 0.35f, 0.36f), C(0.45f, 0.41f, 0.42f), C(0.30f, 0.28f, 0.29f) },
                TopRim = C(0.14f, 0.11f, 0.12f),
                Dirt = new[] { C(0.42f, 0.31f, 0.27f), C(0.50f, 0.37f, 0.31f), C(0.33f, 0.25f, 0.22f) },
                Pebble = C(0.80f, 0.34f, 0.14f),
                Stone = new[] { C(0.24f, 0.23f, 0.26f), C(0.30f, 0.28f, 0.31f), C(0.18f, 0.17f, 0.20f) },
                Fleck = C(0.72f, 0.30f, 0.12f),
                Bark = new[] { C(0.17f, 0.14f, 0.13f), C(0.23f, 0.18f, 0.16f), C(0.12f, 0.10f, 0.10f) },
                Leaf = new[] { C(0.34f, 0.15f, 0.11f), C(0.42f, 0.19f, 0.12f), C(0.26f, 0.12f, 0.10f) },
                BbDark = C(0.26f, 0.13f, 0.10f),
                BbMid = C(0.38f, 0.18f, 0.12f),
                BbLight = C(0.62f, 0.30f, 0.14f),
                BbOutline = C(0.10f, 0.06f, 0.06f),
                Petals = new[] { C(0.90f, 0.42f, 0.14f), C(0.95f, 0.64f, 0.20f), C(0.78f, 0.22f, 0.14f), C(0.96f, 0.80f, 0.40f) },
                Sun = C(1.00f, 0.74f, 0.56f),
                SunIntensity = 1.35f,
                // 2026-12-20 화산 조명: 하늘·안개를 붉은 재구름빛으로, 그늘은 붉은 기를 더해 용암빛이 번진 듯하게. PROVISIONAL(확정 아님).
                Highlight = C(1.20f, 0.88f, 0.68f),
                Shade = C(0.72f, 0.54f, 0.58f),
                Sky = C(0.58f, 0.30f, 0.24f),
            };

            // 호수 둘레: 젖은 청록 이끼와 점토.
            table[(int)BiomeKind.Lake] = new GraytailBiomeLook
            {
                Top = new[] { C(0.34f, 0.48f, 0.40f), C(0.38f, 0.52f, 0.43f), C(0.29f, 0.42f, 0.36f) },
                TopRim = C(0.14f, 0.24f, 0.22f),
                Dirt = new[] { C(0.40f, 0.36f, 0.30f), C(0.46f, 0.41f, 0.34f), C(0.32f, 0.29f, 0.25f) },
                Pebble = C(0.58f, 0.60f, 0.58f),
                Stone = new[] { C(0.44f, 0.50f, 0.52f), C(0.51f, 0.57f, 0.58f), C(0.36f, 0.42f, 0.46f) },
                Fleck = C(0.30f, 0.46f, 0.40f),
                Bark = new[] { C(0.32f, 0.27f, 0.22f), C(0.39f, 0.33f, 0.27f), C(0.25f, 0.21f, 0.18f) },
                Leaf = new[] { C(0.22f, 0.38f, 0.32f), C(0.27f, 0.44f, 0.36f), C(0.17f, 0.31f, 0.28f) },
                BbDark = C(0.18f, 0.32f, 0.28f),
                BbMid = C(0.26f, 0.42f, 0.35f),
                BbLight = C(0.38f, 0.54f, 0.42f),
                BbOutline = C(0.09f, 0.18f, 0.17f),
                Petals = new[] { C(0.86f, 0.88f, 0.90f), C(0.62f, 0.76f, 0.88f), C(0.78f, 0.62f, 0.80f), C(0.90f, 0.84f, 0.60f) },
                Sun = C(0.95f, 0.97f, 0.96f),
                SunIntensity = 1.02f,
                Highlight = C(1.02f, 1.02f, 0.96f),
                Shade = C(0.42f, 0.54f, 0.62f),
                Sky = C(0.54f, 0.67f, 0.72f),
            };

            // 사막: 마른 모래, 사암 절벽, 마른 올리브 잎.
            table[(int)BiomeKind.Desert] = new GraytailBiomeLook
            {
                Top = new[] { C(0.72f, 0.60f, 0.40f), C(0.78f, 0.66f, 0.44f), C(0.64f, 0.52f, 0.34f) },
                TopRim = C(0.46f, 0.36f, 0.22f),
                Dirt = new[] { C(0.64f, 0.47f, 0.30f), C(0.71f, 0.53f, 0.34f), C(0.54f, 0.39f, 0.25f) },
                Pebble = C(0.80f, 0.70f, 0.54f),
                Stone = new[] { C(0.68f, 0.53f, 0.38f), C(0.75f, 0.60f, 0.43f), C(0.58f, 0.44f, 0.32f) },
                Fleck = C(0.52f, 0.52f, 0.30f),
                Bark = new[] { C(0.44f, 0.33f, 0.22f), C(0.52f, 0.40f, 0.27f), C(0.35f, 0.26f, 0.18f) },
                Leaf = new[] { C(0.42f, 0.46f, 0.24f), C(0.49f, 0.52f, 0.27f), C(0.34f, 0.38f, 0.20f) },
                BbDark = C(0.38f, 0.40f, 0.20f),
                BbMid = C(0.52f, 0.52f, 0.28f),
                BbLight = C(0.70f, 0.62f, 0.36f),
                BbOutline = C(0.22f, 0.20f, 0.12f),
                Petals = new[] { C(0.86f, 0.46f, 0.34f), C(0.92f, 0.76f, 0.40f), C(0.80f, 0.34f, 0.44f), C(0.94f, 0.88f, 0.62f) },
                Sun = C(1.05f, 0.92f, 0.70f),
                SunIntensity = 1.28f, // PROVISIONAL(확정 아님): 밝은 사막(디렉터 2026-12-20)
                Highlight = C(1.12f, 0.98f, 0.76f),
                Shade = C(0.68f, 0.62f, 0.68f),
                Sky = C(0.92f, 0.85f, 0.70f),
            };

            // 수정: 보랏빛 회청 지면, 청록 결정 알갱이, 서늘한 빛.
            table[(int)BiomeKind.Crystal] = new GraytailBiomeLook
            {
                Top = new[] { C(0.46f, 0.45f, 0.54f), C(0.52f, 0.51f, 0.60f), C(0.39f, 0.38f, 0.47f) },
                TopRim = C(0.16f, 0.14f, 0.28f),
                Dirt = new[] { C(0.42f, 0.38f, 0.48f), C(0.49f, 0.44f, 0.55f), C(0.34f, 0.31f, 0.40f) },
                Pebble = C(0.42f, 0.80f, 0.84f),
                Stone = new[] { C(0.44f, 0.42f, 0.62f), C(0.51f, 0.49f, 0.70f), C(0.36f, 0.34f, 0.54f) },
                Fleck = C(0.38f, 0.74f, 0.80f),
                Bark = new[] { C(0.30f, 0.27f, 0.40f), C(0.36f, 0.33f, 0.47f), C(0.23f, 0.21f, 0.33f) },
                Leaf = new[] { C(0.34f, 0.50f, 0.70f), C(0.41f, 0.58f, 0.78f), C(0.27f, 0.41f, 0.60f) },
                BbDark = C(0.28f, 0.42f, 0.62f),
                BbMid = C(0.38f, 0.56f, 0.76f),
                BbLight = C(0.56f, 0.82f, 0.88f),
                BbOutline = C(0.12f, 0.16f, 0.32f),
                Petals = new[] { C(0.50f, 0.86f, 0.90f), C(0.74f, 0.60f, 0.92f), C(0.90f, 0.62f, 0.84f), C(0.62f, 0.76f, 0.96f) },
                Sun = C(1.00f, 0.96f, 1.02f),
                // 2026-12-20 수정 조명: 칙칙한 회보라를 걷어 내고 하늘·그늘을 맑은 남보라로, 햇빛은 살짝 밝게. PROVISIONAL(확정 아님).
                SunIntensity = 1.12f,
                Highlight = C(1.10f, 1.04f, 1.20f),
                Shade = C(0.64f, 0.62f, 0.86f),
                Sky = C(0.48f, 0.42f, 0.70f),
            };

            // 버섯숲: 자줏빛 이끼 지면, 분홍·크림 갓.
            table[(int)BiomeKind.Mushroom] = new GraytailBiomeLook
            {
                Top = new[] { C(0.52f, 0.44f, 0.50f), C(0.58f, 0.49f, 0.55f), C(0.44f, 0.37f, 0.42f) },
                TopRim = C(0.22f, 0.14f, 0.26f),
                Dirt = new[] { C(0.46f, 0.35f, 0.36f), C(0.53f, 0.40f, 0.41f), C(0.38f, 0.29f, 0.30f) },
                Pebble = C(0.70f, 0.58f, 0.62f),
                Stone = new[] { C(0.50f, 0.42f, 0.50f), C(0.57f, 0.48f, 0.56f), C(0.42f, 0.34f, 0.43f) },
                Fleck = C(0.60f, 0.40f, 0.54f),
                Bark = new[] { C(0.58f, 0.52f, 0.48f), C(0.65f, 0.59f, 0.54f), C(0.47f, 0.42f, 0.40f) },
                Leaf = new[] { C(0.52f, 0.28f, 0.44f), C(0.60f, 0.33f, 0.50f), C(0.42f, 0.22f, 0.36f) },
                BbDark = C(0.44f, 0.24f, 0.38f),
                BbMid = C(0.58f, 0.32f, 0.48f),
                BbLight = C(0.76f, 0.50f, 0.62f),
                BbOutline = C(0.22f, 0.11f, 0.20f),
                Petals = new[] { C(0.92f, 0.70f, 0.78f), C(0.94f, 0.86f, 0.72f), C(0.80f, 0.56f, 0.86f), C(0.96f, 0.62f, 0.62f) },
                Sun = C(1.00f, 0.88f, 0.94f),
                // 2026-12-20 버섯숲 조명: 하늘·그늘을 몽환적인 분홍 라일락빛으로, 햇빛은 따뜻하게. PROVISIONAL(확정 아님).
                SunIntensity = 1.10f,
                Highlight = C(1.14f, 0.98f, 1.02f),
                Shade = C(0.70f, 0.60f, 0.80f),
                Sky = C(0.66f, 0.48f, 0.66f),
            };

            return table;
        }

        private static Color C(float r, float g, float b)
        {
            return new Color(r, g, b, 1f);
        }
    }
}
