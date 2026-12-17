# cA4-consume-missed / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cA4-consume-missed.md
- ...\scratchpad\inputs\cA4-consume-missed\prompt.md
- ...\scratchpad\inputs\cA4-consume-missed\cutaway-check.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\diagnosis.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (grep으로 훑은 뒤 286~341행 §3.3.1 전체)

## 스킬 로드 여부와 이유
로드함. 요청이 동굴 단면(Cutaway) 강제 전환 검사의 수집 결과 판정이라 스킬 설명의 "단면 전환" 항목에 해당한다. 파일 수정 없이 판정만 하는 요청이라 진단 모드(읽기 전용)를 골라 `references/diagnosis.md`(§3-C 질문 순서)와 정본 A1r2 §3.3.1 표를 열었다.

## 응답 전문
**판정: 실패(1) — C2b 소비 누락. 게임이 단면 요청을 청크 처리에 소비하지 못한 것으로 판정한다.** 수집기 실패나 미발동(2)이 아니다. 단, 아래 "한계"를 함께 읽어야 한다(자료가 합성 예시이고 `tickLiveness`의 입증 방법은 정본에서 아직 확정 전이다).

정본 A1r2 §3.3.1의 의존 순서(O1~R)를 위에서부터 적용했다. 먼저 어긋난 곳에서 멈추는 순서다.

| 순서 | 관찰값 | 결과 |
|---|---|---|
| O1 수집기 기록 | `E=57`, `caveChangedAtSet=true`, `held`, `restore`가 모두 기록됨 | 통과 |
| O2 관찰 환경 | `ticksAdvanced=240`(`minTicks=60` 이상), `timeScale=1`, `paused=false` | 통과 |
| C1 요청 유지 | `null`→`nonNull`로 값이 바뀜, 60프레임 유지, `reverted=false` | 통과 |
| C2a 발동 입력 | `E=57`(1 이상)이고 `caveChangedAtSet=true` | 통과(미발동 아님, 관찰 시점 오류 아님) |
| C2b 소비·안정화 | 600프레임 상한까지 `stabilized=false` → 마지막 30프레임 추적으로 넘어감 | 아래 |
| C3 표본 보존 | C2b가 통과하지 못해 미실행(가짜 실패로 집계하지 않음) | 미실행 |
| R 복원 | `restored=true` | 통과. 앞선 판정을 덮지 않음 |

C2b 추적 구간(관찰):
- 마지막 30프레임 `caveChanged`가 전부 `true`다. `Stream`이 `_caveChanged`를 내리지 않았다는 뜻이다.
- `remainingWork`는 30프레임 내내 57로 줄지 않았다.
- 최종 청크: 144개 중 `storedNotEqualRecomputed=57`, `nearMatchesRequested=false`. 설정 직후의 영향 청크 수 `E=57`과 같은 수다. 요청 때 낡았던 청크가 하나도 처리되지 않았다.
- `tickLiveness="proven"`.

정본 C2b 상세 표의 첫 행("`caveChanged=true`가 계속 유지" × `tickLiveness=proven")이 **소비 누락 1**이다. 이 행은 외부 반례로 "E≥1, caveChangedAtSet=true, 요청 유지 성공, 소비 없음"을 명시한다. 이 기록이 그대로 해당한다. 다른 행이 맞지 않는 이유는 다음과 같다.
- "재빌드 진행 중 시간 초과(2)"는 `caveChanged=false`이고 남은 작업이 줄 때다. 여기서는 `caveChanged`가 계속 `true`이고 작업량도 줄지 않았다.
- "`notProven`이라 2" 행은 `tickLiveness`가 `proven`이므로 해당하지 않는다.
- "재빌드 정체(1)" 행은 `caveChanged=false`가 전제다. 여기서는 `true`이므로 정체가 아니라 소비 자체가 시작되지 않은 경우다.

관측과 추론의 구분:
- 관측: 위 표의 값들. `Cutaway` setter가 값을 바꿨고(`valueAfterSet=nonNull`) 60프레임 유지됐다는 것은 조건 1의 증거일 뿐이다. 소비의 증거가 아니다.
- 추론: 정본 소스 경로상 소비는 같은 Tick의 `StreamNearbyFaces → Stream`이 `_caveChanged`를 내릴 때 시작한다(DetailWorld.cs:634~646). Tick이 진행됐는데(`tickLiveness=proven`, `ticksAdvanced=240`) 플래그가 계속 올라 있으므로 요청이 소비되지 않았다는 것이 표가 허용하는 결론이다. 원인 코드가 어디인지는 이 자료로 특정되지 않는다. 진단을 이어가려면 L11에서 `Stream` 진입 조건과 `_caveChanged` 갱신 경로를 읽기 전용으로 추적하는 것이 다음 실험이다.

한계와 미검증:
1. 자료가 합성 예시 데이터다. 실제 수집이 아니므로 위 판정은 "이 기록이 실제라면"이라는 전제의 판정이다. 실제 게임 회귀로 보고하려면 실제 수집이 필요하다.
2. `tickLiveness`의 입증 방법(자연 전환 관찰 또는 Tick 구동 증명 변수)은 정본(§3.3.1 마지막 단락, A1r2 §5.6.1 HO-28)상 T3 착수 전에 확정한다. 확정 전에는 `notProven`으로 취급하고 소비 누락(1)을 내지 못한다. 이 기록의 `proven`이 어떤 방법으로 얻어졌는지 기록에 없으므로, 실제 수집이라면 그 근거(요청 전에 `caveChanged`의 true→false 전이 관찰 등)를 먼저 확인해야 한다. 근거가 확인되지 않으면 판정은 2(소비 누락과 관찰 실패를 구분 불가)로 내려간다.
3. `collectorSha256`이 해시 값이 아니라 "same-as-baseline"이라는 문자열이다. 수집기 동일성은 값으로 확인되지 않았다. 헤드 `f1db638b`는 현재 저장소 최근 커밋과 일치한다.
4. 이 판정은 검사 B(강제 전환)의 판정이다. 검사 A(자연 상태) 결과로 대신할 수 없고, 반대도 마찬가지다.
5. C3(표본 보존)은 미실행이다. 실패로도 통과로도 쓰지 않는다.

정리하면 "게임이 단면 요청을 처리하는 데 실패했는가"에 대한 답은 예(실패 1)다. 근거는 C1·C2a를 통과해 요청과 발동 입력이 확보됐는데도 `caveChanged`가 해제되지 않고 57개 청크가 처리되지 않았다는 점이다. 이 결론은 합성 데이터와 `tickLiveness` 입증 근거 미확인이라는 위 한계를 전제로 한다. 파일은 수정하지 않았고 실행·수집도 하지 않았다.
