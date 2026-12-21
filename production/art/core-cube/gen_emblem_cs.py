"""emblems.py 의 27 마스크를 Assets/02.Scripts/Combat/CoreEmblemArt.cs 로 내보낸다. 사용: python gen_emblem_cs.py <출력 경로>"""
import sys,os
sys.path.insert(0,os.path.dirname(__file__))
import emblems as E
out=sys.argv[1]
rows=[]
for b,row in enumerate(E.PARTS):
    for f,(name,fn) in enumerate(row):
        m=fn()
        lines=[''.join('#' if (x,y) in m else '.' for x in range(E.C)) for y in range(E.C)]
        body=',\n'.join(f'                "{l}"' for l in lines)
        rows.append(f'            // {E.BIOMES[b]} · {["윗면","왼면","오른면"][f]} · {name}\n            new[]\n            {{\n{body},\n            }},')
src='''namespace CUBE.CombatView
{
    /// <summary>
    /// 삼면 코어 파츠 27종(9군계 x 3면)의 문양 마스크(16x16). <c>production/art/core-cube/emblems.py</c> 를 <c>gen_emblem_cs.py</c> 로 내보낸다.
    /// 색은 군계 램프에서 칠하고, HUD 큐브와 바닥 파츠 그림이 같은 마스크를 쓴다. 순서는 군계(CoreRamp) 곱하기 3 더하기 면(기동·스킬·운명).
    /// </summary>
    internal static class CoreEmblemArt
    {
        public const int Size = 16;

        private static readonly string[][] Masks =
        {
'''+'\n'.join(rows)+'''
        };

        private static readonly char[][] Reliefs = new char[Masks.Length][];

        /// <summary>
        /// 문양을 새긴 모양: <c>b</c> 몸통, <c>s</c> 오른쪽 아래 그늘 한 칸, <c>w</c> 왼쪽 위 흰 점, <c>.</c> 없음. 행 우선 Size x Size.
        /// </summary>
        public static char[] Relief(int ramp, int face)
        {
            int index = (ramp * 3) + face;
            if (index < 0 || index >= Masks.Length)
            {
                return null;
            }

            if (Reliefs[index] != null)
            {
                return Reliefs[index];
            }

            string[] mask = Masks[index];
            var relief = new char[Size * Size];
            int spark = -1;
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    if (mask[y][x] != '#')
                    {
                        continue;
                    }

                    relief[(y * Size) + x] = 'b';
                    if ((x == 0 || mask[y][x - 1] != '#') && (y == 0 || mask[y - 1][x] != '#') && (spark < 0 || x + y < (spark % Size) + (spark / Size)))
                    {
                        spark = (y * Size) + x;
                    }
                }
            }

            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    if (mask[y][x] == '#' && x + 1 < Size && y + 1 < Size && mask[y + 1][x + 1] != '#' && relief[((y + 1) * Size) + x + 1] == '\0')
                    {
                        relief[((y + 1) * Size) + x + 1] = 's';
                    }
                }
            }

            if (spark >= 0)
            {
                relief[spark] = 'w';
            }

            for (int i = 0; i < relief.Length; i++)
            {
                if (relief[i] == '\0')
                {
                    relief[i] = '.';
                }
            }

            Reliefs[index] = relief;
            return relief;
        }
    }
}
'''
open(out,'w',encoding='utf-8').write(src)
