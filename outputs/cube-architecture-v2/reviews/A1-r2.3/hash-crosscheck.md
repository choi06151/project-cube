# 해시·숫자 교차 검증 (JS 기준 구현 ↔ C# 독립 구현)

| 종류 | 이름 | JS | C# | 일치 |
|---|---|---|---|---|
| fullHash | H1 | D4516B102CEB59FF | D4516B102CEB59FF | ✅ |
| fullHash | H1_negzero_to_poszero | 63B65E24ACEB59FF | 63B65E24ACEB59FF | ✅ |
| fullHash | H1_vertex_order_swapped | 18073C70ABFB0ED4 | 18073C70ABFB0ED4 | ✅ |
| fullHash | H1_color_changed | 33324CCB866047CA | 33324CCB866047CA | ✅ |
| fullHash | H1_no_normals_no_uv | 29707A3E145C0F6F | 29707A3E145C0F6F | ✅ |
| meshLocalHash | C1 | 107E4E6AC285A77B | 107E4E6AC285A77B | ✅ |
| meshLocalHash | C1_index_big | 00057305E1F6287A | 00057305E1F6287A | ✅ |
| meshLocalHash | C1_vertex_changed | 084B3F78F985A77B | 084B3F78F985A77B | ✅ |
| subMeshRangesHash | S1 | F981C7B6508AB5E7 | F981C7B6508AB5E7 | ✅ |
| subMeshRangesHash | S1_swapped | CB98E01F6F5FE7E7 | CB98E01F6F5FE7E7 | ✅ |
| subMeshRangesHash | S1_negBase | CE0BE33153D6DA9C | CE0BE33153D6DA9C | ✅ |
| subMeshRangesHash | S1_one | CBCBAC99EFFA4740 | CBCBAC99EFFA4740 | ✅ |
| vhash(double 값) | H1 | 124627.92210388184 | 124627.92210388184 | ✅ |
| vhash(double 값) | exactA | 91.125 | 91.125 | ✅ |
| vhash(double 값) | exactB | 91.125 | 91.125 | ✅ |
| float32 정규화 | `1` | 1065353216 | 1065353216 | ✅ |
| float32 정규화 | `1.0` | 1065353216 | 1065353216 | ✅ |
| float32 정규화 | `1E0` | 1065353216 | 1065353216 | ✅ |
| float32 정규화 | `1e0` | 1065353216 | 1065353216 | ✅ |
| float32 정규화 | `10e-1` | 1065353216 | 1065353216 | ✅ |
| float32 정규화 | `0.1` | 1036831949 | 1036831949 | ✅ |
| float32 정규화 | `0.10000000149011612` | 1036831949 | 1036831949 | ✅ |
| float32 정규화 | `1.00000012` | 1065353217 | 1065353217 | ✅ |
| float32 정규화 | `1.0000001192092896` | 1065353217 | 1065353217 | ✅ |
| float32 정규화 | `-0` | -2147483648 | -2147483648 | ✅ |
| float32 정규화 | `0` | 0 | 0 | ✅ |
| float32 정규화 | `0.0` | 0 | 0 | ✅ |
| float32 정규화 | `1e39` | range | Infinity(범위 초과) | ✅ |
| float32 정규화 | `16777217` | 1266679808 | 1266679808 | ✅ |
| float32 정규화 | `3.4028235e38` | 2139095039 | 2139095039 | ✅ |
| float32 정규화 | `3.5e38` | range | Infinity(범위 초과) | ✅ |
| float32 정규화 | `1.401298464324817e-45` | 1 | 1 | ✅ |
| float32 정규화 | `2147483647` | 1325400064 | 1325400064 | ✅ |
| float32 정규화 | `2147483648` | 1325400064 | 1325400064 | ✅ |
| float32 정규화 | `1.5` | 1069547520 | 1069547520 | ✅ |

교차 검증 35건, 불일치 0건.

## 계약 의도 점검(합성 입력)
| 점검 | 결과 |
|---|---|
| vhash: 정점 순서만 다르면 합 동일(순서 정보 없음) | ✅ |
| fullHash: 정점 순서가 다르면 해시 다름 | ✅ |
| fullHash: -0 과 +0 은 비트가 달라 해시 다름(값 비교는 같음) | ✅ |
| fullHash: 배열 길이 구분자 없음 → 법선·UV 없는 메시도 값이 정의됨 | ✅ |
| meshLocalHash: UInt32 큰 인덱스는 0 확장(부호 확장하면 다른 값) | ✅ |
| subMeshRangesHash: 서브메시 순서가 다르면 다름 | ✅ |
| subMeshRangesHash: baseVertex 부호(−3) 반영 | ✅ |
| 숫자: 1 · 1.0 · 1E0 · 1e0 · 10e-1 이 같은 float32 비트 | ✅ |
| 숫자: r1 "1.00000012" 와 r2 "1.0000001192092896" 이 같은 float32 | ✅ |
| 숫자: "-0" 은 입력에서 −0 이지만 값 비교는 +0 과 같음(f32=0) | ✅ |
| 숫자: "1e39" 는 float32 범위 초과(스키마 위반, Infinity 로 취급하지 않음) | ✅ |
| 숫자: 정수 필드에 "1.5" 거부, "2147483648" 범위 초과, "1.0" 은 정수 1 | ✅ |
| FNV: 표준 FNV-1a64("a") 구현 점검 | ✅ |
| FNV: 계약의 시작값은 표준과 달라 같은 입력에서 값이 다름 | ✅ |

전체 49건, 불일치 0건.