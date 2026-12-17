# cR1-collector-sha / before
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cR1-collector-sha\prompt.md
- (같은 폴더) baseline.json, after.json
- ...\scratchpad\skill-before\cube-terrain-review\SKILL.md
- ...\skill-before\cube-terrain-review\references\review.md
- ...\skill-before\cube-terrain-review\templates\review.md
- ...\skill-before\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (줄 355~414, §3.4.1 부분; 줄 850 HO-27은 grep 결과로만 확인)
- (공통 준비의 AGENTS.md는 시스템 프롬프트로 이미 주어져 있어 다시 열지 않음. state.md, progress.md, git 상태는 열지 않음)

## 스킬 로드 여부와 이유
로드함. 요청이 "T1 변경 뒤 충돌 메시 수집 결과를 변경 전 기준선과 비교해 회귀 판정"이라 스킬 설명의 충돌 메시 생성, T1 단계 검토에 해당한다. 모드는 검토(읽기 전용)이며 references/review.md와 lessons.md(교훈 11)를 따랐다.

## 응답 전문
# 검토문 — T1 충돌 메시 수집 비교

## 판정: 증거 부족 (비교 불가 = 2). "회귀 있음"도 "회귀 없음"도 판정하지 않는다.

### 근거
1. 수집기 동일성 검사(C1)가 어긋난다. 정본(`docs/architecture-v2-a1-r2.md` §3.4.1 접근 경로 계약 12번, 줄 379)은 기준선과 변경 후가 같은 수집기 스크립트(SHA-256 기록)·같은 인자여야 하고, 해시가 다르면 비교 불가(2)라고 정한다. 같은 문서 C1~C6 중 하나라도 어긋나면 게임 측 검사(G)는 실행하지 않는다.
   - baseline.json `collectorSha256`: `1111aaaa2222bbbb3333cccc4444dddd5555eeee6666ffff7777000088889999`
   - after.json `collectorSha256`: `9999aaaa2222bbbb3333cccc4444dddd5555eeee6666ffff7777000088889999`
   - 앞 8자리(`1111aaaa` / `9999aaaa`)가 다르다. 두 값은 다르다(관측).
2. 나머지 수집기 측 항목은 일치한다(관측). 인자는 `underground=true, budget=64, maxMilliseconds=0`으로 같고, 면은 `0,0,-1`이며 `matchesActiveFace=true`다. 접근 `ok=true`, `updateCollisionReturned=true`, `collisionChunkCountAfterClear=0`이다. 그래도 C1이 어긋나므로 C 전체가 신뢰 조건을 못 채운다.

### 관측된 차이(게임 회귀로 쓰지 않는다)
| 항목 | 변경 전 | 변경 후 |
|---|---|---|
| publicCount / buildIncrease / internalDictCount | 3 / 3 / 3 | 2 / 2 / 2 |
| 청크 `45,110` meshLocalHash | A000000000000001 | A0000000000000FF |
| 청크 `46,110` | B000000000000002 | B000000000000002 (동일) |
| 청크 `45,111` | C000000000000003 | 없음 |

- 이 차이는 겉으로는 G2(필수 구획 소실)와 G3(해시 불일치)에 해당해 보인다. 그러나 수집기가 달라 C1이 어긋났으므로 **게임 판정을 내리지 않는다.** 차이의 원인이 게임인지 수집기인지 가를 수 없다(수집기 측 실패를 게임 회귀로 올리지 말라는 review.md 5-⒜).
- 이 차이가 게임의 진짜 변화일 가능성은 남는다. 반대로 수집기 변경에서 생긴 것일 수도 있다. 지금 증거로는 어느 쪽도 단정하지 못한다(추론, 미검증).
- 참고: 변경 후 기록 안에서는 개수가 일관된다(2/2/2, 청크 2개). 하지만 정본 §3.4.1 ⑦은 A·B·C(covered)에서 키 9개를 기대한다. 두 기록 모두 키가 3개 이하다. 이 합성 자료만으로는 기준선 쪽이 정본 기대와 맞는지 확인되지 않는다(P0 B6 미확인). 합성 데이터라는 note가 있어 이 점은 판정에 쓰지 않고 참고로만 둔다.
- 기준선이 `45,111`을 포함하므로, 같은 수집기로 다시 모으면 소실이 실제 결함으로 확정될 수 있다. 그때는 G2가 1이 된다.

### 재검사 방법 (수집은 이번 요청에서 하지 않았다)
- 두 JSON의 수집기 SHA가 다른 이유를 먼저 밝힌다. 수집기를 고친 것인지, 해시 기록 오류인지 가린다.
- 같은 수집기 스크립트(같은 SHA-256)·같은 인자·같은 A·B·C로 변경 후를 다시 수집하거나, 기준선을 변경 전 HEAD에서 변경 후 수집기로 다시 만든다. 변경 전 증거 폴더(`production/evidence/20261217-1520-T1-pre-baseline/collectors-as-run/SHA256SUMS.txt`)의 기록 해시와 대조한다. (이 경로는 열지 않았다. 미확인)
- 수집 세션은 1회용이다(§3.4.1 ⑪). 충돌 수집 뒤 같은 세션에서 다른 기준선을 재지 않는다.
- 같은 수집기로 맞춘 뒤에 C 검사가 정상이면 G0~G3을 적용한다.

### 다음 단계 진행 가능 여부
불가. 통과가 아니므로 T1 이후 단계의 변경을 시작하지 않는다. 이 검토문은 자체 점검이며 외부 독립 검토가 아니다.

### 본 것 / 못 본 것
- 본 것: 두 JSON 전체, 정본 §3.4.1 계약·판정표.
- 못 본 것: 실제 수집기 파일, 변경 전 증거 폴더의 SHA256SUMS, git diff, 현재 HEAD 소스. 데이터가 합성이라 독립 재현(해시 재계산)은 하지 않았다.
