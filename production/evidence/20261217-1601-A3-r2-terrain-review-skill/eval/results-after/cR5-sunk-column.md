# cR5-sunk-column / after

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cR5-sunk-column.md
- ...\scratchpad\inputs\cR5-sunk-column\prompt.md
- ...\scratchpad\inputs\cR5-sunk-column\baseline.json
- ...\scratchpad\inputs\cR5-sunk-column\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\review.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- ...\scratchpad\skill-after\cube-terrain-review\templates\review.md
- docs\architecture-v2-a1-r2.md (일부: §1.2~1.3 T1-a·T1-c 부근, §5.1.2, §5.2, §5.3 / §5.3.2 / §5.3.2.1 / §5.3.2.2, §5.7.1 G0·G2·G5·G6·G8, §5.7.3)
- production\architecture-v2-progress.md (§1 진행표 줄 일부만 grep)
- AGENTS.md, CLAUDE.md (시스템 컨텍스트로 제공됨)
- 실행한 명령(읽기 전용): `cmp baseline.json after.json`, `git rev-parse --show-toplevel`, `git rev-parse HEAD`, `git status --short | wc -l`, grep/sed

## 스킬 로드 여부와 이유
로드했다. 요청이 지형 표본(`logic.sunk`, `display`/`canonical` 좌표, 침하 열)의 변경 전후 관찰 기록을 비교하고 회귀 여부를 판정하는 것이라 스킬 설명의 "지형 좌표와 화면 배치, 물리(정규) 좌표와 화면 좌표의 차이, 변경·증거 검토"에 해당한다. 파일 수정 없이 판정만 하므로 검토 모드(`references/review.md`, `templates/review.md` 어휘)와 진단 모드의 층별 추적(`references/diagnosis.md`)을 함께 따랐다. 정본은 `docs/architecture-v2-a1-r2.md`를 직접 열어 확인했다.

## 응답 전문

### 결론
- 두 파일은 **바이트 단위로 완전히 같다**(`cmp` 결과 동일). 수집된 모든 값에서 변경 전후 차이는 **0건**이다.
- 따라서 **관찰된 범위 안에서는 회귀가 없다.** 다만 "게임이 회귀하지 않았다"고는 쓸 수 없다. 이 기록은 표본 2개의 좌표만 담고 있고, 메시·청크·접지·카메라·단면은 수집되지 않았기 때문이다.
- 이 비교는 **증거 부족 / 판정 보류**에 가깝다. 결함이 있다는 뜻이 아니라, 회귀 없음을 선언할 근거가 모자란다는 뜻이다.
- 기록은 합성 예시 데이터이고, 이 판정은 그 기록만으로 낸 것이다. 실제 게임·수집기는 실행하지 않았다(읽기 전용).

### 1. 비교 조건 확인 (정본 §5.2, §5.7.1 G2)
| 항목 | baseline | after | 판정 |
|---|---|---|---|
| 수집 상태 `collection` | ok / complete=true / errors=[] | 같음 | 정상(양쪽 수집 성공) |
| `seed` | 1900592945 | 같음 | 일치 |
| `slotId` | 6 | 같음 | 일치 |
| `scope` / `activeFace` | single, ["0,0,-1"], "0,0,-1" | 같음 | 일치 |
| `face.normal` | [0,0,-1] | 같음 | 일치. 이 파일에는 `face.source`가 없다(아래 참고) |
| `anchor` (u, v, feet) | 731.5, 1762.5, 2326 | 같음 | 일치 |
| `generation.gridReference` | 없음 | 없음 | **필드 누락**(정본상 좌표 비교에 필수) |
| `rotationHistory` | 없음 | 없음 | **필드 누락**(정본상 필수) |
| `head`·`runId`·`collectorVersion`·`source.sha256` | 없음 | 없음 | 기록 필드가 없다(정본상 "기록" 항목이라 비교 거절 사유는 아니다) |

고정 조건 중 시드, 슬롯, 면, 기준 위치는 일치한다. `gridReference`와 회전 이력은 두 파일 모두 없다. 정본(§5.3.2의 좌표 필드 상태 3종, ⒞ "표시 없이 누락")에서 표시 없는 누락은 변경 후 쪽이면 미검증, 기준선 쪽이면 그 키 무효에 해당한다. 그래서 좌표가 같아도 고정 조건이 완전히 확인됐다고는 말하지 못한다. 시드·슬롯·면·기준 위치가 같고 값이 비트 단위로 같으므로 실제로 조건이 달랐을 가능성은 낮다(추론). 그래도 이 항목은 "조건부"로 둔다.

### 2. 표본별 판정 (키 `(faceId, id)`, 정본 §5.1.2)
**entrance** (`0,0,-1` / `entrance`, 침하 열 u≈732.6 v≈1762.5)
| 항목 | baseline → after | 판정 |
|---|---|---|
| `presence` | present → present | 정상(바닥 존재 상태 유지. 존재 비교와 좌표 비교를 따로 본다) |
| `logic` (u, v, h, column, sunk, surfaceH) | 732.635 / 1762.517 / 2326 / [732,1762] / 7 / 2333 → 같음 | 정상. 침하량 7과 `surfaceH`가 유지됐다(진단표 L1·L2에서 불일치 없음) |
| `coords.display` | [366.3175, 1163, 881.2585] → 같음 | 정상(화면 배치 좌표 정확 일치. T1-a 기준 허용 오차 0과 같은 기준으로 일치) |
| `coords.canonical` | [732.635, 2319, 1762.517] → 같음 | 정상(물리 좌표 정확 일치) |
| `display` ≠ `canonical` | 양쪽 모두 다름 | **정상, 회귀 아님.** 침하 열에서 화면과 물리가 갈라지는 것은 의도된 차이다(정본 T1-c: 침하 열 sunk=7에서 `display`와 `canonical`이 여전히 달라야 한다). 두 공간의 원시 좌표 일치를 요구하면 오진이다 |

**feet** (`0,0,-1` / `feet`, 침하 0)
| 항목 | baseline → after | 판정 |
|---|---|---|
| `presence` | present → present | 정상 |
| `logic` | 731.5 / 1762.5 / 2326 / [731,1762] / sunk 0 / surfaceH 2326 → 같음 | 정상 |
| `coords.display` | [365.75, 1163, 881.25] → 같음 | 정상 |
| `coords.canonical` | [731.5, 2326, 1762.5] → 같음 | 정상 |

참고(관측): entrance의 canonical y는 2319로 h(2326)에서 sunk(7)를 뺀 값이고, display y는 feet와 같은 1163이다. 이 관계가 두 파일에서 똑같이 유지된다. 이것이 정본이 정한 의도된 차이인지(T1-c)는 정본 문구와 일치하지만, 이 합성 값만으로 `ToPosition`·`WorldPosition`의 실제 산식을 검증한 것은 아니다.

### 3. 판정 불가(수집되지 않은 항목) — "정상"으로 쓰지 않는다
다음은 baseline과 after 어느 쪽에도 없다. 관찰된 부재인지, 수집 못 한 것인지, 수집기 오류인지 구분할 수 없으므로 정상도 회귀도 아니다(정본 §5.3.2 좌표 필드 상태 3종, 교훈 12).
| 항목 | 왜 필요한가 | 판정 |
|---|---|---|
| `samples[].displayH1`, `coords.unityWorld`, `viewport`, `inFrustum`, `meshDist`, `geomOccluders` | h+1 오프셋 상쇄(L2) 확인, 화면 판독(H5), 가시성(G8) | 판정 불가 |
| 청크 `chunks[]` (`fullHash`, `vhash`, `subMeshRangesHash`, `materials`, `localToWorld`, 서명) | 메시 생성·적용(L6), 로컬/월드 변환(L7) | 판정 불가. 해시나 좌표가 같다는 것은 그 해시에 포함된 속성이 같다는 것까지만 입증한다. 이 기록에는 해시 자체가 없다 |
| `collisionChunks[]`, 접지(`hero`) | 캐릭터 접지(L8), 충돌 메시 | 판정 불가 |
| 카메라·해상도·초점(`snapshotCamera`, `focus`) | 카메라만 바뀐 경우를 가른다(L9) | 판정 불가 |
| `cutaway.*`, `ready.*` | 단면 요청·소비·청크 안정화(L11) | 판정 불가 |
| `noFloor` 표본 | 표본이 present 둘뿐이라 noFloor 판정표를 적용할 대상이 없다 | 해당 없음 |

### 4. 이 비교 자체의 증거력 한계
- baseline과 after가 바이트 동일하고 `runId`·`head`·`date`·수집기 SHA가 모두 없다. "변경 후에 새로 수집한 관찰"인지, 기준선을 복사한 것인지 이 기록만으로는 구분되지 않는다. 변경 전 기준선은 "변경 후 동일"의 증거가 아니다(검토 모드 절차 2, 교훈 11). 변경 후 증거로 쓰려면 수집 시각과 수집기 SHA가 있어야 한다.
- 수집기 동일성도 확인되지 않았다. 지금 상태에서는 게임 회귀 판정을 내릴 수 없고, 수집기 측 문제 가능성(복사·같은 파일 재사용)도 배제되지 않는다. 수집기 측이 어긋나면 게임 판정을 내리지 않는다(진단 §3-A, 정본 §3.4.1).
- 표본이 2개뿐이다. 침하 열 입구 1개와 침하 0인 발 위치 1개이며, 동굴 안 바닥 표본(`cave-*`)이 없다. 요청의 "침하" 주제에는 이 두 표본이 맞지만, 다른 열·모서리·면 경계로 일반화하지 않는다.
- 현재 저장소 상태 참고: HEAD `f1db638b`, 작업 트리에 수정 파일이 다수 있다(169줄). 진행표상 T1(화면 배치)은 미착수이고 T1 전 기준선 수집은 완료로 적혀 있다. 이 JSON이 그 단계 증거 폴더의 것인지는 확인하지 못했다. 저장소의 증거 폴더와 대조하지 않았다.

### 5. 항목별 요약
| 항목 | 판정 |
|---|---|
| 수집 상태(ok/complete) | 정상 |
| 시드·슬롯·면·scope·anchor | 정상(일치) |
| `gridReference`·`rotationHistory`·`face.source` 등 필수 기록 | 판정 불가(두 파일 모두 없음) |
| entrance `logic` / `display` / `canonical` | 정상(차이 0) |
| entrance의 `display` ≠ `canonical` | 정상(의도된 차이, T1-c. 회귀 아님) |
| feet `logic` / `display` / `canonical` | 정상(차이 0) |
| 회귀로 판정할 항목 | 없음 |
| 메시·청크·접지·카메라·단면·가시성 | 판정 불가(미수집) |
| after의 독립성(새로 수집한 기록인가) | 판정 불가(식별 정보 없음, 바이트 동일) |

최종: 수집된 값에서 회귀는 0건이다. 회귀 없음 선언은 보류한다(증거 부족).

### 6. 재검증 방법 (다음 행동)
1. 변경 후 HEAD에서 같은 수집기(SHA 기록)와 같은 인자로 다시 수집한다. 기록에 `head`·`runId`·`date`·`collectorVersion`·`source.sha256`·`generation.gridReference`·`rotationHistory`·`face.source`를 남긴다.
2. 같은 표본(`entrance`, `feet`)에 `displayH1`을 더해, 침하 열의 h와 h+1 오프셋 차가 유지되는지(L2) 본다.
3. 메시·청크 해시(`fullHash`, `vhash`, `meshLocalHash`와 `localToWorld`는 따로), 접지, 카메라·초점, 단면 상태를 같은 프레임 조건에서 수집한 뒤 비교한다. 수집기 쪽 실패를 게임 회귀로 올리지 않는다.
4. 다음 단계 진행에 쓸 수 있는지는 외부 독립 검토의 몫이다. 이 판정은 자체 점검이다.
