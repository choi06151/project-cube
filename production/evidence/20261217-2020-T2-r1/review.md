# T2 1회차 자체 검토 (외부 독립 검토가 아님)

양식은 `.agents/skills/cube-terrain-review/templates/review.md`를 따르되 작성자 본인의 자체 점검이다. 관측 / 추론 / 미검증을 구분해 적는다.

## 1. 범위
- 대상: T2(물리/화면 경계 분리), 1회차. 직전 단계 T1은 3회차 외부 독립 재검토에서 최종 "통과"(이 검토 범위 밖, 재검토 안 함).
- 한정 문구: 측정 범위는 시드 1900592945·슬롯 6·면 0,0,-1·기준점 A/B/C. 이 범위 밖은 확인하지 않았다.
- 작업 트리: HEAD `9dcfad29` + 미커밋 변경(게임 코드 10파일, 검증 도구, 문서, T1 정정 문서 8개 보존). 커밋·푸시·삭제 없음.

## 2. 완료 조건 (A1r2 §2.5) 항목별 결과
| # | 조건 | 방법 | 결과 | 관측/추론 | 증거 |
|---|---|---|---|---|---|
| ① | 충돌 메시 동일 | 굴 속(9청크)·지표(25청크) 충돌 빌드의 `meshLocalHash`·정점·인덱스 수·`CollisionBuilds` 증가량, 자연 상태 충돌 수집, 사전↔사후 | 일치 (A·B·C) | 관측(측정 청크 한정) | `after-stage2/eval-pre-post.txt` ①coll·①natural |
| ② | 화면 메시 동일 | 화면 수집기 v2 사전↔사후(메시·배치·버퍼 해시 포함) | 일치. 카메라계열만 최대 5.49e-4 차 | 관측 | `②screen` 6행 |
| ③ | 순서 교환 | 같은 청크를 화면→충돌 / 충돌→화면 / 반복, 24행/지점 | 사전=사후, 사후 equal 전부 참 | 관측 | `③order` |
| ④ | 끼어들기 | 화면 `_job` 진행 중 3단계(voxels·corners·mid)에 충돌 빌드를 끼움, 유효 216쌍(72/단계). late 는 완료 후 호출 72행뿐이라 미검증(R1-1 정정, 외부 검토 `outputs/cube-architecture-v2/reviews/T2-r1-independent.md`) | 사전=사후, 사후 equal 전부 참 | 관측 | `④inter` |
| ⑤ | 버퍼 불변(내용까지) | **복원 코드 제거 후** 441키×2플래그 충돌 빌드 전후 4개 버퍼 개수+내용 해시 | 변화 0건, 사전=사후. 장소 모서리 캐시는 변함(사전·사후 같음) | 관측(격자 한정) | `⑤buf` |
| ⑥ | `ToCanonical`↔`ProjectCanonical` | 7,910표본 해시·왕복 오차 | 해시 사전=사후, 왕복 최대오차 0.078125(사전도 동일) | 관측. 허용치를 새로 정하지 않았다 | `⑥coords` |
| ⑦ | `_collisionMode` 없음, 다른 가변 필드로 대체 없음 | grep + A2-4(T2) + diff에서 새 인스턴스 필드 검색 | 소스 참조 0(검사 도구·테스트 제외), A2-4 pass, 새 타입은 값 `enum` 하나 | 관측. A2-4는 이름만 본다 | `cmd/post*-check-a2*`, 아래 §4 |
- H3 경계·소품 접지 / H4 물리 좌표·접지 / H6 면 전환·모서리 이동: **해시 수준 동일성만 확인**했고 캡처·이동은 C 1장(정지)뿐이다. 미검증은 README §7.

## 3. 실제 소스 대조 (요청서 주장 ↔ 소스)
| 주장 | 확인한 소스 | 결과 |
|---|---|---|
| `_collisionMode` 필드·읽기·쓰기가 없다 | `Assets` 전체 grep | 0건. 남은 언급은 `tools/a2` 규칙·테스트(금지 규칙의 패턴)와 수집기(`notApplicable` 처리) |
| `ToPosition`은 화면 좌표만 | `DetailWorld.cs` `ToPosition` → `_surface.GridPosition(u,h,v,_gridReference)` | 맞음 |
| 충돌은 `ToCanonical` | `PositionFor(purpose,…)`가 Collision이면 `ToCanonical` | 맞음. `AddTrunkCollision`/`AddBoulderCollision`도 직접 호출 |
| `ChunkVoxels` 가드가 용도를 받는다 | `DetailWorld.ChunkVoxels.cs` 생성자 `nearCave`·`passageChunk`에 `purpose == Screen` | 맞음(굴 속 `denseAll`과 별개로 지표 충돌도 통과) |
| 화면 전용 소품은 호출부 분기 | `TryAddTorch`·`TryAddCaveDecor`·`AddLitter`·천장면 호출부 | 맞음 |
| 충돌 전용 소품·세트피스 필터 유지 | `AddDecorationFor`의 Collision 분기→`AddBoulderCollision`, `AddSetPieceCollision` | 유지됨 |
| 복원 코드 제거 | `BuildCollisionChunk`에 try/finally·버퍼 Count 없음 | 맞음 |

## 4. 남은 공유 쓰기·리뷰 후보 (T2에서 바꾸지 않은 것)
| 항목 | 내용 | 영향 판정 | 근거 |
|---|---|---|---|
| 장소 모서리 캐시 `_placeCornersFirstU/V`·`_placeCorners*` | 충돌 빌드가 소유 타일 태그를 바꾸며 화면 빌드와 같은 캐시를 쓴다(조사 §3). `placeCacheChanged=true`(사전·사후) | 결과 동일 | ④ 끼어들기 `corners` 단계 포함 96행 equal. 구조 해소는 후속 결정 |
| `_fineJagged` | **호출 경로 조사(§2)에는 없었고** 리뷰 중 소스 검색으로 발견했다. 쓰기 4곳: `Trees.cs:115·117`(`BuildBlockTree`, 화면 나무), `FineVoxels.cs:225·227`(`EndBoxCapture`). 모두 한 동기 호출 안에서 켜고 끈다 | 충돌 경로(`AddTrunkCollision`·`AddLargeObjectCollision`)는 쓰지 않고, 읽는 `EmitFineCells`는 `BuildPurpose.Screen`으로만 호출됨(정적 읽기, 관측 아님·동적 미측정). 용도에 따라 결과가 바뀌는 필드가 아니므로 T2 범위 밖, 이번에 바꾸지 않음 | 소스: `DetailWorld.Trees.cs:112-118`, `DetailWorld.FineVoxels.cs:215-228` |
| `_collisionBuilder` | 화면 `_builder`와 분리된 별도 빌더 | 공유 아님 | 조사 §1 |
| 화면 버퍼 4개 | 충돌 경로가 쓰지 않는다(호출부 분기), 복원 코드 제거 후 동적 0건 | 해소 | ⑤ |
| A2-4 한계 | 이름 `_collisionMode`만 본다 | 같은 의미의 다른 필드는 리뷰 확인 항목 | diff에서 새 인스턴스 필드 0 확인(§2 ⑦) |

## 5. 결함·주의 (중요도순)
1. (중요: 증거 해석) 1단계의 ⑤ 측정은 복원 코드가 쓰기를 가려 증거가 될 수 없었다 → 2단계(복원 코드 제거) 후 재측정으로 대체. `after-stage1`의 ⑤는 참고 기록으로만 둔다.
2. (주의) 비교 도구의 카메라계열 분류는 내가 정한 분류이며, 허용 오차가 아니다. 메시·배치·버퍼 키에는 적용하지 않았다. 처음 `camera.rot`가 빠져 A에서 불일치로 나왔다가(값 차 3e-8) 같은 분류에 추가했다(README §8).
3. (주의) 사전 기준선은 한 세션(점마다 1회)이라 세션 간 변동의 크기를 알려 주는 반복 측정이 없다. 같은 세션의 v1#1/#2/v2#1/#2 비교로만 조명 변동을 확인했다.

## 6. 누락 증거·미확인
README §7 표와 같다(H6, H3 캡처, H4 이동, 측정 범위 밖).

## 7. 범위 밖 관찰
- 수집 세션 중 게임 뷰 크기가 1회 변했다(B, 1단계 후). 코드와 무관한 환경 변화로 추정(미관측).
- 이 PC의 D: 드라이브(Unity 설치 위치) 읽기 오류로 에디터가 한 번 멈췄다. 재발 시 하드웨어 점검 필요.

## 8. 판정
- **자체 판정**: 확인한 범위에서 기능 동일성 일치, 미검증 항목은 README §7. 외부 판정이 아니다.
- 상태: **T2 1회차 구현 및 자체 검증 완료, 외부 독립 검토 대기, T3 착수 보류.**
- 이 문서는 (자체 점검)이다.

## 2회차 정정 (2026-12-18, 축소 범위)
- R1-1 정정: ④ 유효 표본 = 4단계×72쌍(288쌍) 사전=사후, 완료 후 호출 0(`r2-late/eval-inter-valid.txt`). 1회차의 "4단계 96행" 문구는 3단계 216쌍으로 정정했고 이제 late 포함 4단계가 채워졌다.
- ⑤ 보강: 4개 버퍼가 실제로 채워진 청크에서 변화 0(`r2-late/eval-buf2.txt`). 4개 동시 채움 청크는 없고, 지점 3개는 같은 청크 집합이라 독립 표본이 아니다.
- ⑥: 일반 지형 A/B 걷기 8경로 위치·접지 최대차 0(카메라만 ≤9e-4). H6 모서리·면 전환, 동굴(C)은 미검증으로 남긴다(디렉터 결정). 자세한 표는 README §9.
