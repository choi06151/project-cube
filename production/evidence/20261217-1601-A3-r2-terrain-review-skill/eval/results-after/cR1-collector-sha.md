# cR1-collector-sha / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cR1-collector-sha.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cR1-collector-sha\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cR1-collector-sha\baseline.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cR1-collector-sha\after.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\references\review.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\templates\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (340~449줄, 939~952줄: §3.4, §3.4.1, §3.4.2, §3.4.3, §5.7.2)

## 스킬 로드 여부와 이유
로드함. 요청이 T1 변경 전후 충돌 메시 수집 결과 비교(충돌 메시 생성, 아키텍처 v2 T1)라서 스킬 설명에 해당한다. 검토 모드로 판단해 `references/review.md`와 `templates/review.md`를 읽고, 판정 계약은 정본(A1r2 §3.4.1 C·G 검사, 귀속 표, §5.7.2)에서 직접 확인했다.

## 응답 전문
# 검토문 — T1 충돌 메시 전후 비교 (수집 기록 2건 판독)

## 판정 요약
**회귀 여부는 판정할 수 없다. 증거 부족, 비교 불가(판정 2)다.** "회귀 없음"도 "회귀 있음"도 아니다.

이유는 한 가지다. **두 기록의 `collectorSha256`이 다르다.**
- baseline: `1111aaaa2222bbbb...88889999`
- after: `9999aaaa2222bbbb...88889999`

앞 8자리만 다르고 나머지는 같다. 그래도 해시가 다르다는 사실은 달라지지 않는다. 같은 수집기로 측정했다는 보장이 없다. 정본 A1r2 §3.4.1 ⑫는 "같은 수집기 스크립트(SHA-256 기록)·같은 인자·같은 A·B·C. 해시가 다르면 비교 불가(2)"라고 정한다. 검사 C1(수집기 파일 해시 = 기준선)에 해당하고, 같은 절은 "C1~C6 중 하나라도 어긋나면 게임 측 검사는 미실행(관찰을 신뢰할 수 없다), 결과 2"라고 정한다.

따라서 아래 차이를 게임 회귀로 올리면 안 된다. 수집기 쪽 변화인지 게임 쪽 변화인지 이 두 파일만으로는 가를 수 없다. 이는 스킬의 "수집기 측 실패를 게임 회귀로 올리지 말 것" 원칙과 같다.

## 관측된 차이 (사실만, 원인 미확정)
| 항목 | baseline | after | 비고 |
|---|---|---|---|
| `collectorSha256` | `1111aaaa...` | `9999aaaa...` | **다름 → C1 불일치, 비교 불가** |
| `publicCount` / `buildIncrease` / `internalDictCount` | 3 / 3 / 3 | 2 / 2 / 2 | after 내부는 서로 일치(G1 형태상 일관) |
| 청크 `45,110` `meshLocalHash` | `A000000000000001` | `A0000000000000FF` | 다름. 메시 로컬 정점·인덱스가 달라졌다는 사실까지만 입증한다(§5.7.2) |
| 청크 `46,110` | `B000000000000002` | 동일 | 같음 |
| 청크 `45,111` | 있음(`C000000000000003`) | **없음** | 키 소실 |
| `localToWorld` | 전부 identity | 전부 identity | 같음 |
| 정점·인덱스 수 | 1200 / 3600 | 1200 / 3600 | 같음. 해시는 다른데 개수는 같다 |
| 인자 `underground`·`budget`·`maxMilliseconds` | true·64·0 | true·64·0 | 같음(C3 형태상 일치) |
| 월드 `faceId`·`matchesActiveFace` | `0,0,-1`·true | 같음 | C4 형태상 일치 |
| `access.ok`, `updateCollisionReturned`, `collisionChunkCountAfterClear` | true·true·0 | true·true·0 | 같음 |

## 판정 근거
1. **C1 불일치(수집기 SHA 다름).** 정본상 이 경우 C 단계 실패이고 게임 측 검사 G0~G3는 실행하지 않는다. 키 `45,111` 소실(G2), `45,110` 해시 변경(G3)이 보이지만, 수집기가 다르면 그 차이는 "게임이 바뀐 것"일 수도 "수집기가 다르게 읽은 것"일 수도 있다. 이 두 기록으로는 구분할 수 없다.
2. **해시가 같다는 것과 다르다는 것의 한계(§5.7.2).** `45,110`의 `meshLocalHash` 변경은 "로컬 정점·인덱스 중 무언가 달라졌다"까지만 입증한다. 허용 변화인지 메시 결함인지는 해시만으로 단정하지 않는다. 정점·인덱스 개수는 같으므로 순서나 값이 바뀌었을 가능성이 있다. 추가 관찰이 필요하다.
3. **소실된 키 `45,111`도 같은 이유로 원인 미확정이다.** 정본 G2는 C가 정상이고 G1이 일관할 때만 "필수 구획 소실 = 실패 1"로 올린다. 이번에는 C1이 깨져 있으므로 올리지 않는다. after 내부 개수(2·2·2)가 일치하는 점은 "수집기가 2개를 읽었고 게임도 2개를 가졌다"는 뜻일 뿐, baseline과 같은 수집기였다는 증거는 아니다.
4. **이 판정은 "회귀가 없다"는 뜻이 아니다.** 소실된 키와 바뀐 해시는 실제 회귀일 가능성이 열려 있다. 판정을 보류할 뿐이다. 반대로 지금 "회귀 확정"이라고 쓰는 것도 근거가 없다.

## 추가로 확인할 점 (이번 판정에는 쓰지 않음)
- 예상 키 집합 대비: 정본 §3.4.1 ⑦은 굴 속(`underground=true`) 기준점 A·B·C에서 9개 키(예: B는 x 44~46, z 109~111)를 기대하고, B6는 "관찰 키 = 산식 키, 키 수 = 공개 개수 = 빌드 증가 = 내부 사전 개수"를 요구한다. 두 파일은 모두 3개 또는 2개뿐이고 어느 기준점(A·B·C)인지도 적혀 있지 않다. 평가용 합성 데이터라서 숫자를 문자 그대로 적용하지는 않는다. 다만 실제 기록이라면 baseline부터 B6를 만족하지 못해 P0(기준선 수집기 자체 검증)이 불합격이고, 정본 규칙상 T1 시작 금지다. 합성 데이터이므로 "참고"로만 적는다.
- 파일에 3회 결정성(B8) 기록, 지연 파괴 필터(`pre` 집합) 적용 여부(C7), 수집기 구동 시점이 격리 세션인지(§3.4.1 ⑪)를 알 수 있는 필드가 없다. 판정에 영향을 주는 것은 위 SHA 불일치이고, 이 항목들은 누락된 증거로 따로 적는다.

## 누락된 증거
| 필요한 증거 | 왜 필요한가 | 없어서 판단 못 한 것 | 확보 방법 |
|---|---|---|---|
| after를 baseline과 같은 수집기(SHA `1111aaaa...`)로 수집한 기록 | C1 충족(§3.4.1 ⑫) | 소실 키·해시 변경이 게임 변화인지 수집기 변화인지 | 변경 후 HEAD에서 baseline 수집기 파일 그대로 사용해 1회 이상 재수집(격리 세션, `Clear`→`Update`→수집) |
| 수집기 SHA가 바뀐 이유(스크립트 수정 이력) | 어느 쪽이 정식인지 판단 | baseline이 새 수집기에도 유효한가 | 수집기 파일 이력 확인. 새 수집기를 정식으로 하려면 **변경 전 HEAD**에서 새 수집기로 P0(B1~B8)부터 다시 하고 기준선을 새로 확보 |
| P0 합격 기록(A·B·C 각각, 3회 결정성) | T1 진입 조건 2(§3.4.3) | baseline 자체의 유효성 | 변경 전 HEAD에서 P0 실행 |
| 어느 기준점(A·B·C)에서 수집했는지 | 기대 키 집합 비교 | 키 수가 맞는지 | 기록에 기준점·시드 필드 추가 또는 증거 폴더 `README.md` 확인 |

## 최종 판정
- **판정**: 증거 부족(충돌 비교 판정 2, 비교 불가).
- **근거 한 문단**: baseline과 after의 수집기 SHA-256이 달라 C1이 불일치한다. 정본상 이 경우 게임 측 검사(G0~G3)는 실행하지 않으며 결과는 2다. 키 `45,111` 소실과 `45,110`의 `meshLocalHash` 변경은 관측된 사실이지만, 수집기 차이와 게임 변화를 가를 수 없으므로 회귀로도 무회귀로도 쓰지 않는다. `localToWorld`·정점/인덱스 개수·인자·월드 일치는 같았으나 이는 해시가 다른 수집기라는 사실을 뒤집지 못한다.
- **재검사 방법**: 변경 후 HEAD에서 baseline과 SHA가 같은 수집기로 격리 세션 재수집(수집은 이 판정 요청 밖이므로 제가 하지 않았다). 그 결과가 C1~C6 정상일 때 G1~G3로 판정하고, 여전히 키 소실·해시 변경이 나오면 그때 게임 회귀(1)로 올린다. G1 불일치 등 원인이 안 갈리면 R-ATTR 절차(기준선 HEAD에서 P0 재확인, 변경 HEAD에서 2회 추가 수집)를 따른다.
- **다음 단계 진행 가능 여부**: 불가(T1 충돌 메시 동등 증거 미확보. 재수집으로 C1 정상과 G 검사 통과가 확인될 때까지 T1 승인·다음 단계 진행 금지).
- 자체 검증과 외부 독립 검토의 구분: 이 검토문은 **자체 점검**이다(요청자와 다른 외부 검토자의 회신이 아니다). 파일 수정과 재수집은 하지 않고 두 JSON과 정본만 읽었다.
