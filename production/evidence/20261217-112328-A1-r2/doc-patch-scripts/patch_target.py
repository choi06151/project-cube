import re
p='docs/architecture-v2-a1-target.md'
s=open(p,encoding='utf-8').read()
def rep(old,new,count=1):
    global s
    assert old in s, old[:60]
    s=s.replace(old,new,count)
rep('# 지형·탐험 화면 의존 설계 A1 r1 — 2부','# 지형·탐험 화면 의존 설계 A1 r2 — 2부')
rep('> **상태: 설계 후보. 구현된 것이 없다.** 이 문서의 모든 "목표"는 A1 r1 외부 검토 통과 전까지 제안이다.','> **상태: 설계 후보. 구현된 것이 없다.** 이 문서의 모든 "목표"는 A1 외부 검토 통과 전까지 제안이다. **A1 r1 외부 검토(수정 후 재검토)의 지적은 [3부 r2 보완](architecture-v2-a1-r2.md)이 정정·우선한다.** 같은 주제가 이 문서와 3부에 다르게 적혀 있으면 3부가 정본이다(T1/T2 경계 §1~2, 수집기 §3, 동굴 소유권 §4, A2 계약 §5, 결정 §6).')
rep('> 짝 문서: [1부 현재 구조·상태·좌표](architecture-v2-a1.md).','> 짝 문서: [1부 현재 구조·상태·좌표](architecture-v2-a1.md), [3부 r2 보완](architecture-v2-a1-r2.md).')
rep('동작 변경이 필요해 보이는 항목은 §12의 "별도 판단 항목"으로만 적는다.','동작 변경이 필요해 보이는 항목은 §10과 [3부 §6](architecture-v2-a1-r2.md)의 "디렉터 결정 항목"으로만 적는다.')
rep('충돌 빌드 공간 의미 분리(T2), 서명 입력 정의 분리(T4)','공유 모드 `_collisionMode` 제거·용도를 호출 경로에서 명시(T2), 서명 입력 정의 분리(T4)')
rep('CO["CaveObservation<br/>(T3 후보: 진입·이탈·지도 갱신 판정)"]','CO["CaveTracker (면당 1개)<br/>(T3 후보: 진입·이탈·지도 갱신 판정과 그 상태)"]')
rep('  SE -->|"프레임 관찰값 입력"| CO\n','  SE -->|"프레임 값(here, feet, grounded, dt)"| CO\n')
rep('- 새로 생기는 타입은 **`CaveObservation` 하나(후보)** 와 **메서드 하나(`DetailSurface.GridPosition`)** 뿐이다. 나머지는 이름 부여와 책임 이동이다(§8).','- 새로 생기는 타입은 **`CaveTracker` 하나(후보, r1의 `CaveObservation`을 역할 명확화로 개명, 3부 §4.3)**, 값 하나(`BuildPurpose`, T2)와 **메서드 하나(`DetailSurface.GridPosition`)** 뿐이다. 나머지는 이름 부여와 책임 이동이다(§8).')
rep('OBS["Observation: IsUnderRoof, InPit, Grounded, Feet<br/>(UpdateCave 시작에 한 번 계산)"]','OBS["프레임 값: here, feet, grounded, dt<br/>(UpdateCave 시작에 한 번 계산)"]')
rep('CO["CaveObservation (소유: 굴 지도 기준점, 빌드 중 지도, 이탈 타이머)"]','CO["CaveTracker, 면당 1개 (소유: 굴 지도 기준점, 빌드 중 지도, 이탈 타이머)"]')
rep('SE -->|"충돌 준비 수준 = IsUnderRoof (가림과 별개 이름)"| DWc','SE -->|"충돌 준비 수준(가림과 별개 이름, 정의는 D1 결정 전 현행 유지)"| DWc')
rep('동굴 상태(`Cave`·`Cutaway`)는 `CaveObservation`의 판정 결과를 `DetailWorld`가 한 곳에서 받아 쓴다.','동굴 상태(`Cave`·`Cutaway`)는 소유 면의 `CaveTracker` 판정 결과를 **그 면의** `DetailWorld`가 한 곳에서 받아 쓴다(3부 §4.2: 빌드 소유 면=적용 대상 면).')
rep('T1["T1 화면 배치 산식을 Runtime 메서드로<br/>(ToPosition 37곳 호출은 그대로)"]','T1["T1 화면 배치 산식을 Runtime 메서드로<br/>(ToPosition 호출 37곳과 _collisionMode 분기는 그대로)"]')
rep('T2["T2 _collisionMode 읽기 12곳에 의미 부여·쓰기 격리<br/>역변환 쌍 유지"]','T2["T2 _collisionMode 필드 제거(용도를 호출 경로에서 명시)<br/>정/역변환 쌍 유지"]')
# N1
a=s.index('### N1'); b=s.index('### N2')
s=s[:a]+'''### N1 — 화면 배치 산식을 `DetailSurface` 메서드로 (T1) ※ 3부 §1이 정본
- 현재: `ToPosition`(DetailWorld.cs 536~548)이 `!_collisionMode`일 때 `h += HeightAt(floor u, floor v) − _gridReference` 후 `WorldPosition`을 호출하고 `BlockSize`를 곱한다. **`_collisionMode`가 true이면 같은 함수가 `WorldPosition`을 그대로 쓰는 물리 좌표를 돌려준다**(충돌 생성이 같은 `AddColumn` 경로를 쓴다). 산식이 Unity 파일에 있어 dotnet 테스트가 불가능하고 `_collisionMode`에 가린다.
- 후보: `DetailSurface`에 `SurfaceVector3 GridPosition(float u, float h, float v, int reference)`(이름은 후보). 정의는 현행 산식 그대로 **`WorldPosition(u, h + HeightAt(⌊u⌋, ⌊v⌋) − reference, v)`**(재사용, 새 산식 없음).
- **T1에서 `ToPosition`은 `_collisionMode` 분기를 유지**하고 화면 분기 한 줄만 `GridPosition`으로 바꾼다(의사코드 3부 §1.2). 물리 경로·충돌 생성·`ToCanonical`·`ProjectCanonical`은 변경하지 않는다. 이 분기의 제거는 T2다.
- 계산 테스트(TDD, 계획 원본 H2): 현행 산식 사본 대비 동일값(비트 동일), 침하≠0 열·6면×모서리×꼭짓점·면 밖 좌표 표본, 화면 ≠ 물리인 기존 사례 유지. FAIL 증거 폴더를 지우지 않는다. 회귀 방어(충돌 정점 해시·잘못 연결 실패 사례·독립 복원)는 3부 §1.3.
- **하지 않는 것**: `TerrainPlacement` 같은 별도 클래스(소비자 1, 상태 없음 → §8 보류), `gridReference` 값을 조정해 오차를 감추는 것, `ToPosition` 본문을 무조건 `GridPosition`으로 바꾸는 것(물리 좌표가 화면 좌표로 바뀜).

'''+s[b:]
# N2
a=s.index('### N2'); b=s.index('### N3')
s=s[:a]+'''### N2 — `_collisionMode` 공유 가변 모드 제거 (T2) ※ 3부 §2가 정본
- 현재 쓰기 2곳(`BuildCollisionChunk` 261·331, `finally`가 이전 값이 아닌 `false` 복원), 읽기 12곳(전수 표 3부 §2.1).
- **최종 목표는 필드 제거**다. 용도(`BuildPurpose`: 화면/충돌)를 공통 경로의 인자로 명시 전달하고, 물리 전용 메서드는 `ToCanonical`을 직접 호출한다. 이름·프로퍼티 변경이나 범위 객체로 감싼 필드 유지는 완료가 아니다.
- r1의 "후보 A(범위 객체)를 먼저"는 **철회**한다. 범위 객체는 예외 시 복원만 개선하고 숨은 입력을 남기므로, 필요하면 단계 중 임시 수단으로만 허용하고 T2 종료 전 제거한다. 후보 비교 5종과 채택 근거는 3부 §2.2.
- 유지할 계약: `ToCanonical`↔`ProjectCanonical` 정/역변환 쌍, `UpdateCollision`·`HasUsableCollision`의 공개 시그니처, 충돌 청크의 정규 좌표 생성.
- 선행: 충돌 용도가 통과하는 메서드를 소스에서 수동 열거(3부 §2.4). 성능(델리게이트·할당)은 측정하지 않았으므로 결론에 쓰지 않는다.

'''+s[b:]
# N3
rep('입력은 `(here, feet, grounded, deltaTime, surface 질의)`와 현재 상태 6필드이며 **Unity API는 `_motor.Grounded` 하나뿐**이다.','입력은 `(here, feet, grounded, deltaTime, surface 질의)`와 현재 상태 6필드다. Unity 의존은 `_motor.Grounded`, `Mathf.FloorToInt/Abs`, `ProfilerMarker`, `DetailWorld`(Unity 객체) 쓰기, 활성 `_surface`를 읽는 콜백 `InCaveSpace`이며 하나가 아니다(3부 §7 #4). 순수화하려면 `Mathf`→`Math`, 면 표면·보행기를 생성 시 받고 월드 쓰기·프로파일러는 호출 쪽에 둔다.')
rep('- 후보: Runtime에 `CaveObservation`(이름은 후보) — 위 규칙을 값 입력/값 출력(`CaveDecision`: 지도 시작 요청, 단면 새 값/해제, 이탈)으로 옮긴다.','- 후보: Runtime에 면당 1개의 `CaveTracker`(r1의 `CaveObservation`에서 개명, 역할 분해 3부 §4.3) — 위 규칙을 값 입력/값 출력(`CaveDecision`: 지도 시작 요청, 단면 새 값/해제, 이탈)으로 옮기고 여러 프레임 상태(`Origin`·`NearProbe`·`OpenSkySeconds`·진행 중 지도)를 면별로 소유한다.')
rep('`_covered`를 `NeedsFullCollision`','`_covered`를 `NeedsFullCollision`') if False else None
rep('`SetActiveFace`에서 이전 면의 동굴 상태를 정리해야 하는지는 T3에서 면 왕복 캡처로 확인한 뒤 결정한다(C3, [추정]).','면 전환 시 동굴 빌드 소유권은 **3부 §4가 정본**: 빌드·`Origin`·`NearProbe`·`OpenSkySeconds`·단면은 면 컨텍스트가 소유하고, 결과는 소유 면의 월드에만 적용한다(C3 구조적 위험 4건, 재현은 미시도).')
# 7 table
rep('| T1 | 화면 배치 순수 계산 분리(N1) | `Game/Runtime/World/DetailSurface.cs`(메서드 추가), `DetailWorld.cs`(`ToPosition` 본문)','| T1 | 화면 배치 순수 계산 분리(N1) | `Game/Runtime/World/DetailSurface.cs`(메서드 추가), `DetailWorld.cs`(`ToPosition`의 **화면 분기 한 줄만**, `_collisionMode` 분기 유지)')
rep('| T2 | 물리 경계 분리(N2, 후보 A→B) | `DetailWorld.Collision.cs`, `DetailWorld.cs`(읽기 12곳 중 `cs` 6), `SetPieces`·`CaveDecor`·`Clumps`·`Litter`·`PropShadow` |','| T2 | 공유 모드 제거(N2, 용도 인자+진입점 분리) | `DetailWorld.Collision.cs`, `DetailWorld.cs`(읽기 12곳 중 `cs` 6), `SetPieces`·`CaveDecor`·`Clumps`·`Litter`·`PropShadow`, `ChunkVoxels` |')
rep('신규 `CaveObservation`(Runtime) + 테스트','신규 `CaveTracker`(Runtime) + 테스트')
# 8 table
rep('| 충돌 빌드 범위 객체(N2-A) | `DetailWorld` 내부 | 충돌 규칙과 화면 소품 규칙의 분기 | `finally`의 `false` 복원, 읽기 12곳의 의미 불명 | `ToCanonical` | 모드 인자 전달(N2-B), 충돌 메시 전용 생성기 | H3·H4·생성 순서 교환 비교 | T2 | **추가 조사 필요**(A/B 비용 미측정) |','| 충돌 빌드 범위 객체(r1 N2-A) | — | — | 숨은 입력·공유 필드를 **제거하지 못함** | — | 용도 값 전달(채택, 3부 §2.3) | — | T2 | **철회**(임시 수단으로만) |\n| `BuildPurpose` 값(enum 1개) | `DetailWorld` 공통 생성 경로 6~8개 메서드 | 화면/충돌 용도 구분 | `_collisionMode` 공유 가변 필드(읽기 12·쓰기 2) | `ToCanonical` | 불변 컨텍스트(값 1개뿐이라 보류), 델리게이트(비용 미측정, 제외) | 충돌·화면 정점 해시, 호출 순서 교환, 끼어들기 | T2 | **분리 권장**(필드 제거가 목표) |')
rep('| `CaveObservation`(Runtime 순수 클래스) |','| `CaveTracker`(Runtime 순수 클래스, 면당 1개; r1 이름 `CaveObservation`) |')
rep('분류 요약: **분리 권장 5**(GridPosition, CaveObservation, `_covered` 3분리, 동굴 상태 한 곳, CameraFollowSettings) · **기존 계약으로 해결 1** · **추가 조사 필요 2**(N2 A/B, ChunkStreamer)','분류 요약: **분리 권장 6**(GridPosition, `BuildPurpose`, CaveTracker, `_covered` 3분리, 동굴 상태 면별 소유, CameraFollowSettings) · **철회 1**(범위 객체) · **기존 계약으로 해결 1** · **추가 조사 필요 1**(ChunkStreamer)')
open(p,'w',encoding='utf-8').write(s)
