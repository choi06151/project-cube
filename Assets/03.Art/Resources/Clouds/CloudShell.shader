// 큐브를 감싸는 한 겹의 이어진 구름. 무늬를 월드 좌표 노이즈로 만들어 모서리에서 끊기지 않고,
// 층을 돌려도 구름은 제자리에 있다. 시작 칸의 땅이 보이는 시선에 걸린 부분만 걷어낸다.
// 2026-12-13 큐브 전체 화면 2차: 지형이 더 읽히게 구름 양만 줄였다(_Cover 0.58 → 0.645). 3차: 구름 칸(_Grain 33)을 지형 블록(슬롯당 33 칸)과 같게. 큰 칸·부풀림 없음 안은 구멍 난 조각처럼 보여 버렸다. PROVISIONAL(확정 아님).
// 2026-12-15 구름 이음: 날씨가 다른 슬롯 경계의 틈을 없애고 구름 양·색을 서서히 섞는다. 노이즈는 더 크고 덜 쪼개지게(_Scale 1.0, 2옥타브 비율 0.22, _Cover 0.60). PROVISIONAL(확정 아님).
// 2026-12-15: 슬롯 날씨 표시. 정점의 오브젝트 좌표로 3×3×3 슬롯 칸을 찾아 _Weather[27](0 맑음, 1 비, 2 바람 폭풍, 3 번개 폭풍)대로
// 구름 양·색·움직임을 바꾼다. 구름은 월드에 고정이고 날씨도 월드 칸에 고정이라 층을 돌려도 어긋나지 않는다. PROVISIONAL(확정 아님).
// 2026-12-21 복셀 덩어리: 납작한 반투명 판이 얼음판·관처럼 보여, 껍질 안 복셀 격자를 시선을 따라 걸어 높이 1~3칸의 블록으로 그린다(지형·나무와 같은 문법). PROVISIONAL(확정 아님).
Shader "CUBE/CloudShell"
{
    Properties
    {
        _Color ("Light", Color) = (0.97, 0.98, 1, 1)
        _Shade ("Shade", Color) = (0.70, 0.76, 0.90, 1)
        _Opacity ("Opacity", Range(0, 1)) = 0.96
        _Thin ("Thin Opacity", Range(0, 1)) = 0.90
        _Cover ("Cloud Threshold (higher = sparser)", Range(0, 1)) = 0.64
        _Scale ("Noise Scale", Float) = 1.0
        _Drift ("Drift Speed", Float) = 0.012
        _Grain ("Voxels Per Unit", Float) = 14
        _ShadowColor ("Shadow Color", Color) = (0.08, 0.10, 0.22, 0.30)
        _ShadowShift ("Shadow Shift", Vector) = (0.07, -0.10, 0.05, 0)
        _ShadowDrop ("Shadow Drop", Float) = 0.045
        _Layers ("Max Voxel Layers", Float) = 3
        _LayerStep ("Density Per Layer", Float) = 0.075
        _Lump ("Lump Strength", Float) = 0.28
        _Side ("Side Color", Color) = (0.62, 0.68, 0.84, 1)
        _Spacing ("Slot Spacing", Float) = 1.05
    }

    SubShader
    {
        Tags { "Queue" = "Transparent+10" "RenderType" = "Transparent" "IgnoreProjector" = "True" }

        CGINCLUDE
        #include "UnityCG.cginc"

        float _Cover;
        float _Scale;
        float _Drift;
        float _Grain;
        float _Spacing;
        float _Weather[27];

        float hash(float3 p)
        {
            p = frac(p * 0.3183099 + 0.1);
            p *= 17.0;
            return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
        }

        float noise(float3 p)
        {
            float3 i = floor(p);
            float3 f = frac(p);
            f = f * f * (3.0 - 2.0 * f);
            return lerp(
                lerp(lerp(hash(i), hash(i + float3(1, 0, 0)), f.x),
                     lerp(hash(i + float3(0, 1, 0)), hash(i + float3(1, 1, 0)), f.x), f.y),
                lerp(lerp(hash(i + float3(0, 0, 1)), hash(i + float3(1, 0, 1)), f.x),
                     lerp(hash(i + float3(0, 1, 1)), hash(i + float3(1, 1, 1)), f.x), f.y),
                f.z);
        }

        // 큐브가 둥실 떠다녀도(WorldSelectView 가 transform 을 움직인다) 구름 무늬·도트 격자가 따라가도록, 무늬 좌표는 구름 껍질의 원점(큐브 중심) 기준으로 읽는다.
        // 월드 좌표로 읽으면 큐브가 움직일 때마다 도트 칸에 걸리는 값이 바뀌어 구름이 깨져 보인다(2026-12-15 디렉터 지적).
        float3 CloudOrigin()
        {
            return float3(unity_ObjectToWorld._m03, unity_ObjectToWorld._m13, unity_ObjectToWorld._m23);
        }

        // 오브젝트 좌표가 속한 슬롯 칸 번호(0..26)와 그 칸의 날씨.
        float SlotOf(float3 obj)
        {
            float3 g = clamp(floor(obj / _Spacing + 1.5), 0, 2);
            return g.x + 3.0 * g.y + 9.0 * g.z;
        }

        // 면 위에서 가장 가까운 "슬롯 사이 경계선"까지의 거리(슬롯 단위). 큐브 바깥 모서리는 같은 슬롯이라 세지 않고, 면의 법선 축도 뺀다.
        float SlotEdge(float3 obj, float3 normal)
        {
            float3 u = obj / _Spacing + 1.5;
            float3 d = min(abs(u - 1.0), abs(u - 2.0));
            d = lerp(d, float3(9.0, 9.0, 9.0), step(0.5, abs(normal)));
            return min(d.x, min(d.y, d.z));
        }

        int WeatherOf(float slot)
        {
            return (int)(_Weather[(int)slot] + 0.5);
        }

        // 한 축(e)에서 슬롯 경계까지의 거리와 그 너머 이웃의 날씨. 날씨가 다른 이웃 중 가장 가까운 것을 고른다.
        void NeighborAxis(float3 u, float3 cell, float3 e, float3 normal, int w, inout float bestD, inout int bestW)
        {
            if (dot(abs(normal), e) > 0.5)
            {
                return;
            }

            float c = dot(cell, e);
            float f = dot(u, e) - c;
            float d = 9.0;
            float next = c;
            float dir = 1.0;
            if (f < 0.5)
            {
                if (c > 0.5)
                {
                    d = f;
                    next = c - 1.0;
                    dir = -1.0;
                }
            }
            else if (c < 1.5)
            {
                d = 1.0 - f;
                next = c + 1.0;
            }

            if (d >= 9.0)
            {
                return;
            }

            float3 neighbor = cell + e * (next - c);
            int nw = WeatherOf(neighbor.x + 3.0 * neighbor.y + 9.0 * neighbor.z);

            // 경계선을 직선으로 두지 않고 저주파 노이즈로 휘게 한다(디렉터 요청 2026-12-15 "각지지 않게").
            // 양쪽 슬롯이 같은 곡선을 쓰도록 이웃이 +축 쪽이면 +n, -축 쪽이면 -n 만큼 경계를 민다. PROVISIONAL(확정 아님).
            float wobble = (noise(u * 2.6 + dot(e, float3(3.0, 7.0, 11.0))) - 0.5) * 0.6;
            float shifted = d + dir * wobble;
            if (nw != w && shifted < bestD)
            {
                bestD = shifted;
                bestW = nw;
            }
        }

        // 날씨가 다른 슬롯 경계에서는 구름 양·색을 서서히 섞는다(틈을 내지 않는다). t: 0 = 이 슬롯 그대로, 경계에서 0.5. 디렉터 요청 2026-12-15.
        // nw 는 섞일 이웃의 날씨. 섞는 폭 BlendWidth 는 슬롯 단위 PROVISIONAL(확정 아님).
        void NeighborBlend(float3 obj, float3 normal, int w, out int nw, out float t)
        {
            float3 u = obj / _Spacing + 1.5;
            float3 cell = clamp(floor(u), 0, 2);
            float bestD = 9.0;
            int bestW = w;
            NeighborAxis(u, cell, float3(1, 0, 0), normal, w, bestD, bestW);
            NeighborAxis(u, cell, float3(0, 1, 0), normal, w, bestD, bestW);
            NeighborAxis(u, cell, float3(0, 0, 1), normal, w, bestD, bestW);
            nw = bestW;
            float x = clamp(bestD / 0.24, -1.0, 1.0);
            t = bestD < 9.0 ? 0.5 * (1.0 - x * (3.0 - x * x) * 0.5) : 0.0;
        }

        // 날씨별 구름 문턱(낮을수록 빽빽). 맑음은 셰이더 속성 값을 그대로 쓴다.
        float CoverOf(int w)
        {
            return w == 0 ? 2.0 : w == 1 ? _Cover - 0.12 : (w == 2 ? _Cover + 0.03 : (w == 3 ? _Cover - 0.17 : _Cover));
        }

        float CloudAt(float3 world, int w)
        {
            // 바람 폭풍은 빠르게, 한쪽으로 길게 늘어진 줄무늬로 흐른다.
            // 2026-12-15 지구 사진처럼: 좌표를 노이즈로 휘감아(도메인 워프) 소용돌이·긴 결이 생기게 하고,
            // 큰 덩어리 위에 가는 결을 얹는다. 흐름은 아주 느리다. PROVISIONAL(확정 아님).
            float drift = w == 2 ? _Drift * 4.0 : (w == 3 ? _Drift * 1.5 : _Drift);
            // 바람은 덩어리 전체가 한 방향(+x)으로 뚜렷하게 흘러간다(2026-12-15 디렉터 요청). PROVISIONAL(확정 아님): 속도 4배(14배는 모양이 계속 바뀌어 지글거렸다).
            float3 flow = w == 2 ? float3(1.0, 0.0, 0.12) : float3(1.0, 0.3, -0.7);
            float3 p = world * _Scale * 0.65 + _Time.y * drift * flow;
            if (w == 2)
            {
                p.x *= 0.3; // 가로로 아주 길게 늘어진 결(바람이 쓸고 간 구름)
            }

            float t = _Time.y * 0.004;
            float3 warp = float3(
                noise(p * 0.8 + float3(5.2 + t, 1.3, 0.0)),
                noise(p * 0.8 + float3(17.1, 9.2 - t, 3.1)),
                noise(p * 0.8 + float3(31.7, 2.4, 8.8 + t))) - 0.5;
            float3 q = p + warp * 2.0;
            return noise(q) * 0.56 + noise(q * 2.3 + 11.7) * 0.30 + noise(q * 5.4 + 3.9) * 0.14 * 1.0;
        }

        // 날씨 장식(2026-12-15). 비: 구름 전체에 점이 제자리에서 떴다 사라진다(칸마다 주기·시작이 달라 반짝이듯 번진다).
        // 바람: 구름 덩어리가 한쪽으로 흐르고(CloudAt), 그 위로 짧고 옅은 돌풍 대시가 드문드문 지나간다. 번개: 불꽃 도트 + 칸마다 어긋난 번쩍임(그대로).
        // PROVISIONAL(확정 아님): 점 비율 0.13, 주기 1.0~2.0초, 대시 길이·빈도.
        fixed3 WeatherFx(int w, float slot, float3 cell, float3 normal, fixed3 color)
        {
            float3 g = floor(cell * _Grain);
            if (w == 1)
            {
                float drop = step(0.87, hash(g));
                float phase = frac(_Time.y * (0.5 + 0.5 * hash(g + 7.3)) + hash(g + 19.1));
                float tri = saturate(1.0 - abs(phase - 0.5) / 0.3);
                float level = step(0.2, tri) * 0.5 + step(0.65, tri) * 0.5;
                color = lerp(color, fixed3(0.86, 0.95, 1.0), drop * level * 0.95);
            }

            if (w == 2)
            {
                // 바람: 꼬리 달린 돌풍 줄이 면 위를 가로로 훑고 지나간다. 줄은 물결치듯 위아래로 출렁이고(출렁임 = 가로 이동 좌표의 사인), 머리는 밝고 꼬리는 옅다.
                // 면의 방향에 따라 흐름 축을 고른다(윗면은 x, 옆면은 가로 방향). PROVISIONAL(확정 아님): 줄 비율 0.10, 길이 8칸, 속도 9~16칸/초, 출렁임 폭 1칸.
                float3 an = abs(normal);
                float face = an.y > max(an.x, an.z) ? 0.0 : (an.x > an.z ? 1.0 : 2.0);
                float flow = face == 1.0 ? g.z : g.x;
                float lane = face == 0.0 ? g.z : g.y;
                float wave = floor(1.3 * sin(flow * 0.4 + lane * 1.7) + 0.5);
                float row = lane + wave;
                float onLane = step(0.90, hash(float3(row, face, 5.1)));
                float speed = 9.0 + 7.0 * hash(float3(row, face, 8.3));
                float span = 70.0;
                float head = frac(_Time.y * speed / span + hash(float3(row, face, 2.9))) * span;
                float fm = flow - floor(flow / span) * span;
                float behind = head - fm;
                behind += span * step(behind, -0.001);
                float tail = (1.0 - step(8.0, behind)) * 0.35 + (1.0 - step(4.0, behind)) * 0.3 + (1.0 - step(1.5, behind)) * 0.35;
                color = lerp(color, fixed3(0.96, 1.0, 1.0), onLane * tail * 0.95);
            }

            if (w == 3)
            {
                float spark = step(0.985, hash(floor(cell * _Grain) + floor(_Time.y * 6.0)));
                color = lerp(color, fixed3(1.0, 0.9, 0.3), spark);
                float phase = frac(_Time.y * 0.42 + hash(float3(slot, 1.0, 2.0)) * 10.0);
                float flash = (phase < 0.05 ? 1.0 : 0.0) + (phase > 0.09 && phase < 0.12 ? 0.6 : 0.0);
                float lit = step(0.3, hash(floor(cell * _Grain * 0.2)));
                color = lerp(color, fixed3(1.0, 0.92, 0.45), saturate(flash * lit) * 0.9);
            }

            return color;
        }

        float _Layers;
        float _LayerStep;
        // 구름이 깔리기 시작하는 둥근 상자(중심부 반폭, 모서리 반지름). CloudShellView 가 넘긴다.
        float _Core;
        float _Radius;
        float4 _Center;
        float4 _Normal;

        float _Lump;

        // 덩어리 크기의 잔 노이즈. 큰 판을 뭉게구름 송이로 쪼개고 높낮이를 만든다. PROVISIONAL(확정 아님).
        float Lump(float3 p)
        {
            return noise(p * 5.0 + 41.3) - 0.5;
        }

        // 시작 칸의 땅에 닿는 시선에 걸린 칸은 통째로 비운다. 구름이 떠 있어도 구멍이 땅과 어긋나지 않는다.
        bool InStartHole(float3 voxel, float density)
        {
            float3 origin = CloudOrigin();
            float3 view = unity_OrthoParams.w > 0.5
                ? -UNITY_MATRIX_V[2].xyz
                : normalize(voxel + origin - _WorldSpaceCameraPos);
            float facing = dot(view, _Normal.xyz);
            if (facing >= -0.01)
            {
                return false;
            }

            float travel = (dot(_Center.xyz, _Normal.xyz) + 0.42 - dot(voxel + origin, _Normal.xyz)) / facing;
            float3 offset = voxel + origin + view * travel - _Center.xyz;
            float3 sideOffset = abs(offset - dot(offset, _Normal.xyz) * _Normal.xyz);
            return travel > -0.3 && length(sideOffset) + (density - 0.5) * 0.2 < 0.78;
        }

        struct CloudHit
        {
            float3 voxel;   // 맞은 칸의 중심(오브젝트 좌표)
            float3 point_;  // 맞은 표면 위치
            float3 face;    // 맞은 면의 법선
            float3 up;      // 그 자리의 큐브 바깥 방향
            float layer;    // 0 = 바닥 칸
            float height;   // 이 기둥의 칸 수
            float density;
        };

        // 껍질 겉(entry)에서 시선(dir)을 따라 복셀 격자를 한 칸씩 걷는다(DDA).
        bool March(float3 entry, float3 dir, float3 entryNormal, out CloudHit hit)
        {
            hit = (CloudHit)0;
            float size = 1.0 / _Grain;
            float3 safeDir = sign(dir) * max(abs(dir), 1e-4);
            safeDir += (1.0 - abs(sign(dir))) * 1e-4;
            float3 stepDir = sign(safeDir);
            float3 cell = floor((entry + safeDir * 1e-4) / size);
            float3 tMax = ((cell + step(0.0, safeDir)) * size - entry) / safeDir;
            float3 tDelta = size / abs(safeDir);
            float3 a = abs(entryNormal);
            float3 face = a.x >= a.y && a.x >= a.z ? float3(sign(entryNormal.x), 0, 0)
                : (a.y >= a.z ? float3(0, sign(entryNormal.y), 0) : float3(0, 0, sign(entryNormal.z)));
            float t = 0;

            [loop]
            for (int k = 0; k < 40; k++)
            {
                float3 voxel = (cell + 0.5) * size;
                float3 core = clamp(voxel, -_Core, _Core);
                float3 away = voxel - core;
                float len = length(away);
                float d = len - _Radius;
                if (d < 0.0 && k > 0 && dot(away, safeDir) <= 0.0)
                {
                    return false; // 땅에 닿았다.
                }

                if (d >= 0.0 && d < _Layers * size)
                {
                    float3 up = away / max(len, 1e-4);
                    // 한 기둥의 칸들이 같은 값을 읽도록 바닥 면에 눌러 읽는다.
                    float3 ground = core + up * _Radius;
                    int w = WeatherOf(SlotOf(voxel));
                    float lump = Lump(ground);
                    float density = CloudAt(ground, w) + lump * _Lump * 0.5;
                    float3 au = abs(up);
                    float3 axis = au.x >= au.y && au.x >= au.z ? float3(sign(up.x), 0, 0)
                        : (au.y >= au.z ? float3(0, sign(up.y), 0) : float3(0, 0, sign(up.z)));
                    int nw;
                    float blend;
                    NeighborBlend(voxel, axis, w, nw, blend);
                    float cover = lerp(CoverOf(w), CoverOf(nw), blend);
                    // 송이 가운데는 솟고 송이 사이는 낮아진다.
                    float height = clamp(floor((density - cover) / _LayerStep + lump * _Lump * 14.0) + 1.0, 1.0, _Layers);
                    if (density >= cover && d < height * size && !InStartHole(voxel, density))
                    {
                        hit.voxel = voxel;
                        hit.point_ = entry + safeDir * t;
                        hit.face = face;
                        hit.up = axis;
                        hit.layer = floor(d / size);
                        hit.height = height;
                        hit.density = density;
                        return true;
                    }
                }

                if (tMax.x <= tMax.y && tMax.x <= tMax.z)
                {
                    t = tMax.x;
                    tMax.x += tDelta.x;
                    cell.x += stepDir.x;
                    face = float3(-stepDir.x, 0, 0);
                }
                else if (tMax.y <= tMax.z)
                {
                    t = tMax.y;
                    tMax.y += tDelta.y;
                    cell.y += stepDir.y;
                    face = float3(0, -stepDir.y, 0);
                }
                else
                {
                    t = tMax.z;
                    tMax.z += tDelta.z;
                    cell.z += stepDir.z;
                    face = float3(0, 0, -stepDir.z);
                }
            }

            return false;
        }

        // 날씨별 색: 맑음 흰색, 비 푸른 회색, 바람 옅은 청록 회색, 번개 어두운 먹구름.
        fixed4 _Color;
        fixed4 _Shade;
        fixed4 _Side;
        float _Opacity;
        float _Thin;

        void WeatherColors(int weather, out fixed3 light, out fixed3 shade, out fixed3 sideColor)
        {
            light = _Color.rgb;
            shade = _Shade.rgb;
            sideColor = _Side.rgb;
            if (weather == 1)
            {
                light = fixed3(0.55, 0.68, 0.90);
                shade = fixed3(0.28, 0.40, 0.64);
                sideColor = fixed3(0.22, 0.32, 0.54);
            }
            else if (weather == 2)
            {
                // 바람: 흰 돌풍 줄이 묻히지 않게 옅은 청록 회색 구름(2026-12-15, 모래빛은 사막 지형과 헷갈려 쓰지 않는다). PROVISIONAL(확정 아님).
                light = fixed3(0.76, 0.90, 0.90);
                shade = fixed3(0.44, 0.62, 0.68);
                sideColor = fixed3(0.34, 0.50, 0.58);
            }
            else if (weather == 3)
            {
                light = fixed3(0.40, 0.44, 0.58);
                shade = fixed3(0.17, 0.19, 0.32);
                sideColor = fixed3(0.12, 0.14, 0.26);
            }
        }

        fixed4 CloudColor(CloudHit hit)
        {
            float slot = SlotOf(hit.voxel);
            int w = WeatherOf(slot);
            int nw;
            float blend;
            NeighborBlend(hit.voxel, hit.up, w, nw, blend);
            fixed3 light;
            fixed3 shade;
            fixed3 sideColor;
            WeatherColors(w, light, shade, sideColor);
            if (blend > 0.0)
            {
                fixed3 otherLight;
                fixed3 otherShade;
                fixed3 otherSide;
                WeatherColors(nw, otherLight, otherShade, otherSide);
                light = lerp(light, otherLight, blend);
                shade = lerp(shade, otherShade, blend);
                sideColor = lerp(sideColor, otherSide, blend);
            }

            // 윗면은 높은 칸일수록 밝고, 옆면은 빛 쪽과 그늘 쪽을 나눠 블록의 부피가 읽히게 한다.
            float along = dot(hit.face, hit.up);
            float3 sun = normalize(float3(-0.55, 0.65, -0.35));
            fixed3 color;
            if (along > 0.5)
            {
                color = lerp(shade, light, saturate(0.35 + 0.3 * hit.layer));
                color += (1.0 - color) * 0.18 * max(hit.layer - 1.0, 0.0);
            }
            else
            {
                // 옆면은 아래 칸일수록 어두워 송이 밑이 그늘진다.
                color = lerp(sideColor, shade, saturate(dot(hit.face, sun) + 0.35));
                color = lerp(color, light, 0.16 * hit.layer);
            }

            float size = 1.0 / _Grain;
            color += (hash(floor(hit.voxel / size)) - 0.5) * 0.045;
            color = WeatherFx(w, slot, hit.voxel, hit.up, color);
            color *= 0.93 + 0.07 * saturate(hit.up.y) - 0.05 * saturate(-hit.up.x);
            return fixed4(color, hit.layer > 0.5 || hit.height > 1.5 ? _Opacity : _Thin);
        }

        struct cloudV2f
        {
            float4 pos : SV_POSITION;
            float3 obj : TEXCOORD0;
            float3 objNormal : TEXCOORD1;
        };

        cloudV2f cloudVert(appdata_base v)
        {
            cloudV2f o;
            o.pos = UnityObjectToClipPos(v.vertex);
            o.obj = v.vertex.xyz;
            o.objNormal = v.normal;
            return o;
        }

        fixed4 cloudFrag(cloudV2f i, out float depth : SV_Depth) : SV_Target
        {
            float3 dir = unity_OrthoParams.w > 0.5
                ? mul((float3x3)unity_WorldToObject, -UNITY_MATRIX_V[2].xyz)
                : i.obj - mul(unity_WorldToObject, float4(_WorldSpaceCameraPos, 1.0)).xyz;
            CloudHit hit;
            if (!March(i.obj, normalize(dir), i.objNormal, hit))
            {
                discard;
            }

            // 맞은 블록의 깊이를 써서, 구름보다 높은 나무·지형만 구름 앞에 나온다.
            float4 clip = UnityObjectToClipPos(float4(hit.point_, 1.0));
            depth = clip.z / clip.w;
            return CloudColor(hit);
        }
        ENDCG

        // 구름 그림자: 땅 바로 위에, 표면을 따라 비켜 깐 어두운 같은 칸 무늬.
        Pass
        {
            Tags { "LightMode" = "SRPDefaultUnlit" }
            ZWrite Off
            ZTest LEqual
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma target 3.5
            #pragma vertex vert
            #pragma fragment frag

            float _ShadowDrop;
            float4 _ShadowShift;
            fixed4 _ShadowColor;

            cloudV2f vert(appdata_base v)
            {
                cloudV2f o;
                // 메시는 구름 맨 윗높이라, 구름 바닥 아래까지 내린다.
                float3 local = v.vertex.xyz - v.normal * (_Layers / _Grain + _ShadowDrop);
                o.pos = UnityObjectToClipPos(float4(local, 1.0));
                o.obj = local;
                o.objNormal = v.normal;
                return o;
            }

            fixed4 frag(cloudV2f i) : SV_Target
            {
                // 그림자가 드리운 자리의 무늬는 해 반대쪽으로 비켜 있는 구름의 것이다(면을 따라서만 민다).
                float3 shift = _ShadowShift.xyz - dot(_ShadowShift.xyz, i.objNormal) * i.objNormal;
                float3 voxel = (floor((i.obj - shift) * _Grain) + 0.5) / _Grain;
                int w = WeatherOf(SlotOf(voxel));
                int nw;
                float blend;
                NeighborBlend(voxel, i.objNormal, w, nw, blend);
                if (CloudAt(voxel, w) + Lump(voxel) * _Lump * 0.5 < lerp(CoverOf(w), CoverOf(nw), blend))
                {
                    discard;
                }

                fixed4 shadow = _ShadowColor;
                shadow.a *= w == 0 ? 1.0 : 1.5;
                return shadow;
            }
            ENDCG
        }

        Pass
        {
            Tags { "LightMode" = "UniversalForward" }
            ZWrite Off
            ZTest LEqual
            Stencil { Ref 1 Comp NotEqual }
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma target 3.5
            #pragma vertex cloudVert
            #pragma fragment cloudFrag
            ENDCG
        }

        // 구름이 덮는 소품(CoverMark 스텐실 1) 자리: 깊이와 상관없이 같은 구름을 그려 소품이 구름 위로 나오지 않게 한다. 나무도 표시가 있어 덮인다(디렉터 요청 2026-12-21).
        Pass
        {
            Tags { "LightMode" = "UniversalForwardOnly" }
            ZWrite Off
            ZTest Always
            Stencil { Ref 1 Comp Equal }
            Cull Back
            Blend SrcAlpha OneMinusSrcAlpha

            CGPROGRAM
            #pragma target 3.5
            #pragma vertex cloudVert
            #pragma fragment cloudFrag
            ENDCG
        }
    }
}
