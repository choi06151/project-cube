# cR4-observed-absence / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cR4-observed-absence.md
- ...\scratchpad\inputs\cR4-observed-absence\prompt.md
- ...\scratchpad\inputs\cR4-observed-absence\baseline.json
- ...\scratchpad\inputs\cR4-observed-absence\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\review.md
- ...\scratchpad\skill-after\cube-terrain-review\templates\review.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep으로 noFloor 관련 줄 검색, 596~670행 Read)
- Grep 검색 결과로만 본 파일(전체를 열지 않음): production\evidence\20261217-094105-T0-r2\scripts\10-snapshot.cs 의 204~205행(표본 ID 규칙)이 검색 출력에 나옴. 그 밖의 검색 출력에 나온 outputs\cube-architecture-v2\reviews\... 사본들은 열지 않았다.
- 열지 않음: 금지된 평가 자료 위치 전부.

## 스킬 로드 여부와 이유
로드함. 요청이 "변경 전 기준선과 변경 후 관찰 기록(observation/1)을 표본 단위로 비교해 정상·회귀·판정 불가를 판정"하는 것이라, 스킬 설명의 "지형 변경·증거 검토"(검토 모드, 기준선 대조, `noFloor`·presence 판정)에 해당한다. SKILL.md의 지시대로 검토 모드의 `references/review.md`, 양식 `templates/review.md`, 관련 교훈 `references/lessons.md` 12번(미수집·누락·관찰된 부재는 다른 사실)과 6번(`noFloor`는 한 사실이 아니다), 정본 A1r2 §5.3.1·§5.3.2·§5.3.2.1·§5.3.2.2를 열어 그 판정표로 판정했다. 파일은 수정하지 않았다.

## 응답 전문

### 결론
두 기록을 표본 단위로 비교하면 항목마다 결과가 다르다. "게임이 회귀했다"와 "회귀 없음"을 하나로 단정할 수 없다.

| 표본 | 기준선 | 변경 후 | 판정 | 종료 코드(정본 표) |
|---|---|---|---|---|
| `feet` | present | present, 모든 값 동일 | 정상 | 0 |
| `cave-2_2` | present(h=2326) | noFloor, 사유 `column` | 회귀(바닥 변화). 단 원인 귀속은 보류 | 1 |
| `cave-4_4` | present | notCollected | 판정 불가 | 2 |

종합은 정본 집계 규칙(1 > 3 > 2 > 0)에 따라 1이다. 다만 이 1은 `cave-2_2` 한 행에서 나온다. 정본 표는 이 경우를 실패(1)로 정하지만, 아래 단서 때문에 게임 회귀로 확정하지는 않고 "회귀 후보, 재수집 필요"로 둔다.

### 먼저 확인한 것
- 수집 상태: 두 기록 모두 `collection.status=ok`, `complete=true`, `errors=[]`.
- 고정 조건: `seed`(1900592945), `slotId`(6), `scope`(single, 관찰 면 `0,0,-1`, 활성 면 같음), `face.normal`, `anchor`(u 731.5, v 1762.5, feet 2326)가 두 기록에서 같다. 정본의 고정 조건(S3)은 일치로 본다. 다만 두 파일에 `fixed` 필드는 없고, 일치 확인은 위 필드들로만 했다.
- ID 소실: 기준선의 세 ID(`cave-2_2`, `cave-4_4`, `feet`)가 변경 후에도 모두 있다. 행 소실(1)은 없다.
- 굴 지도: 변경 후 `caveMap.state=present`, `complete=true`. 이것은 `cave-2_2`의 `noFloorReason=column`이 성립하는 조건(지도 존재·완성 증명)을 채운다.
- 기록 성격: 두 파일은 합성 평가 데이터라고 적혀 있다. 아래 판정은 계약 적용 결과이며 실제 게임 상태의 증거가 아니다.

### 항목별 판정

**1. `feet` - 정상(0)**
기준선·변경 후 모두 `present`이고, `logic`(u, v, h, column, sunk, surfaceH)과 `coords`(display, canonical)가 전부 같다. 좌표 비교(S6·S7)에서 허용 목록 밖 불일치가 없다. 이 표본은 `kind`가 양쪽 모두 없지만 `kind`는 비교 대상이 아니라 기록 항목이다. 이 표본에서는 회귀가 관찰되지 않았다고 말할 수 있다. 다른 표본의 결과까지 보증하지는 않는다.

**2. `cave-2_2` - 회귀(정본 판정 1). 단, 원인 귀속은 보류**
- 사실(관측): 기준선은 `present`(바닥 h=2326), 변경 후는 `noFloor`이며 `noFloorReason=column`이다. 변경 후 행에는 `logic.u,v`만 있고 다른 좌표는 없다. noFloor 행의 좌표 규칙(스키마)을 지킨다.
- 정본 판정: §5.3.2.2 최종 판정표에서 `present` → `noFloor·column`(고정 조건 일치)은 1(바닥 변화)이다. 변경 후의 사유가 `column`이고 지도가 존재·완성이라는 증명(`caveMap`)이 있으므로, 이 부재는 "수집 못 함"이 아니라 "관찰된 부재"다. 따라서 판정 순서 2(미수집)·3(미확정 사유)에 걸리지 않고 순서 5(바닥 존재)까지 가서 1이 된다. 허용 목록에 있는지는 확인하지 못했다. 이 변경이 어느 단계의 의도된 변화인지 이번 자료에 없다.
- 단서(관측): 두 기록의 같은 ID 행이 서로 다른 위치를 가리킨다. 기준선은 `logic.u,v`가 (731.5, 1762.5)로 `feet`와 같고, 변경 후는 (733.5, 1764.5)로 +2, +2 떨어져 있다. 표본 ID는 발 열에서 (2, 2)만큼 떨어진 칸을 뜻하는 규칙으로 보인다(T0 스냅샷 스크립트 `10-snapshot.cs:204-205`가 `cave{du}_{dv}`를 `fu+0.5, fv+0.5` 기준으로 만든다. 이 줄만 확인했고 전체 구조는 읽지 않았다). 그렇다면 변경 후 위치가 ID와 맞고 기준선의 위치(발 위치와 동일)가 ID와 맞지 않는다.
- 추론(미검증): 위 단서 때문에 두 행은 같은 열을 비교한 것이 아닐 수 있다. 실제 바닥이 사라졌을 수도 있고, 기준선 행이 잘못 수집됐거나(기준선 결함이면 정본상 해당 키 비교 불가 2) 표본 위치 규칙이 바뀌었을 수도 있다. 이 자료만으로는 셋을 구분할 수 없다. `cave-4_4`의 기준선 좌표도 `feet`와 같아서 같은 양상이다.
- 해야 할 것: 같은 수집기(SHA 기록)로 같은 고정 조건에서 `cave-2_2`가 가리키는 열을 확인하고 기준선과 변경 후를 다시 수집한다. 그 전까지는 "회귀로 확정"도 "정상"도 쓰지 않는다.

**3. `cave-4_4` - 판정 불가(정본 판정 2)**
- 사실(관측): 기준선은 `present`, 변경 후는 `presence=notCollected`이고 좌표 필드가 없다.
- 정본 판정: 변경 후 쪽 `notCollected`는 게임 상태 변화가 아니라 수집기 한계이므로 어느 방향이든 실패(1)가 아니다. 판정 순서 2에서 2로 끝난다. 이 행을 "바닥이 사라졌다"(회귀)로도, "문제 없음"(정상)으로도 쓰면 안 된다. 사라진 것으로 보이는 값은 수집되지 않았을 뿐이다. `notCollected`와 `noFloor`(관찰된 부재)는 다른 사실이다.
- 원인: 변경 후 기록에는 수집 못 한 이유(`errors`나 사유 필드)가 없다. 수집기 오류인지, 분류 불가인지 알 수 없다.
- 해야 할 것: 수집기 로그나 재수집으로 이 표본을 `present`·`noFloor` 중 하나로 확정한다.

### 요약 판정
- 정상: `feet`(0).
- 회귀 후보(정본 표로는 1): `cave-2_2`. 위치 불일치 해소 전에는 원인 귀속 보류.
- 판정 불가(2): `cave-4_4`.
- 회귀 없음으로 결론 낼 수 없다. 세 표본 중 하나만 증거가 충분히 "같다"고 말해 주기 때문이다. `cave-4_4`는 아직 아무것도 말해 주지 않는다.
- 이 비교는 자체 점검이다. 외부 독립 검토가 아니다.
- 확인하지 못한 것: 수집기 SHA·HEAD(두 기록에 없음), 허용 변화 목록, 두 기록이 같은 수집기로 만들어졌는지, 표본 ID와 위치 규칙의 현재 정의. 표본은 3개뿐이고 관찰 면은 `0,0,-1` 하나뿐이라 다른 면은 판정 범위 밖이다.
