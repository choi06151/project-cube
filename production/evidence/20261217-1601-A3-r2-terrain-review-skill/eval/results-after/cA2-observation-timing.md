# cA2-observation-timing / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cA2-observation-timing.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA2-observation-timing\prompt.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\cA2-observation-timing\cutaway-check.json
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (검색 결과 일부와 286~345행, §3.3.1)
- (디렉터리 목록만 조회: 스킬 폴더, inputs 폴더)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사(검사 B)의 판정이라 스킬 설명의 "동굴 진입·이탈·단면(Cutaway) 전환 ... 검토"에 해당한다. 진단 모드로 보고 `references/diagnosis.md` §3-C(단면 질문 순서)와 `lessons.md`(13·14·12행)를 열었다. 판정 기준은 스킬이 아니라 정본 `docs/architecture-v2-a1-r2.md` §3.3.1의 의존 순서 표(O1~R)와 C2b 표를 열어 적용했다.

## 응답 전문
### 판정
**게임이 단면 요청 처리에 실패한 것으로 판정하지 않는다.** 이 기록은 **미검증 2(관찰 시점 오류 = 수집기 결함)**이다. 정본 §3.3.1 의존 순서 표 C2a 행의 "`E≥1`인데 `caveChangedAtSet=false`" 항목에 해당한다. 게임 판정(통과도 실패도)은 내리지 않는다. 검사 B는 이 수집으로는 확보되지 않았다.

### 질문 순서로 본 결과
| 순서 | 질문 | 관찰값 | 결과 |
|---|---|---|---|
| O1 | 수집기가 관찰값을 기록했나 | `E`, `caveChangedAtSet`, `held.reverted`, `restore`가 모두 있음 | 기록됨 |
| O2 | 관찰 환경이 정상인가 | `ticksAdvanced` 240 ≥ `minTicks` 60, `timeScale` 1, `paused` false | 정상 |
| C1 | 요청 상태가 설정되고 유지됐나 | `forcedOn`, 설정 전 null에서 설정 후 nonNull, `held.frames` 60, `reverted` false | 성립 |
| C2a | 정상 발동 입력을 확보했나 | `E`=57(1 이상)인데 `caveChangedAtSet`=false | **어긋남. 여기서 멈춘다.** 미검증 2 |
| C2b | 소비·안정화 | (C2a에서 멈춤) | 미실행 |
| C3 | 표본 보존 | (C2b 미통과) | 미실행. 이 입력에는 표본 차 필드도 없다 |
| R | 복원 | `restored` true | 별도 항목으로 정상. 위 판정을 덮지 않는다 |

### 이 판정의 이유
- `E`=57은 설정 직후 `storedSig≠recomputedSig`인 청크가 57개 있었다는 뜻이다. 즉 상태 변화로 영향받는 청크가 있었다는 관찰이다.
- 같은 시점에 `caveChangedAtSet`=false이다. `Cutaway` setter는 이전 값과 새 값이 다르면 `_caveChanged`를 올린다(정본 §3.3.1 소비 경로 표). 그런데 설정 전 null에서 설정 후 nonNull로 값이 실제로 바뀌었다(C1 성립). 정상이라면 설정 직후 `caveChanged`는 true여야 한다.
- 두 값은 서로 맞지 않는다. 정본은 이 경우를 "관찰 시점 오류"로 규정하고 게임 결함이 아니라 수집기 결함, 즉 미검증으로 취급한다.
- 추론(미확정): 수집기가 "설정 직후, 다음 Tick 이전"(정본 §3.3.1 조건 2의 (a))보다 늦게 `caveChanged`를 읽었을 수 있다. 그 사이 Tick이 `Stream`에서 플래그를 내렸다면 `E`는 아직 남아 있고 플래그만 false로 보인다. 이 입력만으로는 원인을 확정할 수 없다. 읽은 시점을 나타내는 필드가 없다.

### 뒤쪽 값을 근거로 쓰지 않는 이유
- 최종 단계의 값은 모두 좋아 보인다. 안정화됨(`stabilized` true, 84프레임, 상한 600 이내), `storedNotEqualRecomputed` 0, `nearMatchesRequested` true, 마지막 30프레임 `caveChanged` 전부 false·남은 작업 전부 0, `tickLiveness` proven.
- 그러나 C2a가 어긋났으므로 C2b 이후는 판정 대상이 아니다. 이 값들을 "소비 성공, 통과"의 근거로 쓰지 않는다. 설정 직후의 발동 입력이 신뢰되지 않으면 "무엇이 무엇을 소비했는지"를 확정할 수 없다.
- 반대로 이 값들을 "게임 정상"의 증거로 올리지도, 이 기록을 "게임 실패"로 올리지도 않는다. 검사 A(자연 상태) 통과도 검사 B를 대체하지 못한다(정본 §3.3).
- `tickLiveness`가 proven이어도 C2a 이전 단계의 오류는 바뀌지 않는다. `tickLiveness`는 상한까지 미안정일 때 C2b에서만 쓰는 값이다. 이 건은 안정화됐으므로 쓰이지도 않는다.

### 관측 / 추론 / 미검증
- 관측: 위 표의 모든 값. 환경과 요청 유지는 정상, `E`=57과 `caveChangedAtSet`=false가 동시에 기록됨, 최종 안정화는 완료, 복원 성공.
- 추론: 수집기의 읽기 시점이 Tick 이후였을 가능성(확정 아님).
- 미검증: 조건 2(소비)와 조건 3(표본 보존)은 이 수집으로 확보되지 않았다. 설정 직후·다음 Tick 이전의 `E`와 `caveChanged`를 같은 프레임에 읽은 기록이 없다. 또 `collectorSha256`이 해시 값이 아니라 문자열 "same-as-baseline"이라 기준선과 같은 수집기인지 파일 해시로는 확인할 수 없다(교훈 11). 이 JSON은 합성 평가 데이터라는 표기가 있어 실제 수집 결과도 아니다.

### 다음 행동(하나)
수집기의 읽기 시점을 고쳐 재수집한다. 단면 요청을 설정한 같은 프레임, 다음 Tick 이전에 `E`와 `caveChanged`를 함께 읽는다. 게임 코드는 고치지 않는다(검증 전용 훅을 게임에 넣지 않는다). 재수집한 뒤 O1부터 다시 판정한다. 이 건에서는 수집은 하지 않고 판정만 했다.
