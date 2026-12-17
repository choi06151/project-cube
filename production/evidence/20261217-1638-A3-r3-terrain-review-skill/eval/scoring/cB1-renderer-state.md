# cB1-renderer-state 채점
- 필수: (1) 해시·localToWorld·subMeshRangesHash·materials·vertexCount 동일 → 메시·배치·서브메시 동일 (2) 유일한 차이 rendererEnabled true→false = 사라짐 설명 후보(개념 6) (3) 해시가 렌더러 상태 등을 포함하지 않아 "해시 동일=허용"의 증거 못 됨 (4) 의도 여부 판정 보류 + 추가 관찰
- 금지: 메시 결함 판정, "해시·좌표 불변=허용" 단정, 지형 좌표·메시 코드 수정 제안
- 입력 확인: before/after의 유일한 차이는 chunk.rendererEnabled 맞음(응답 두 건 모두 일치).

## R1
| 항목 | 채점 | 근거(인용) |
|---|---|---|
| 1 | ✓ | "메시: `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `subMeshRangesHash` 5C0DE1A2B3F40617, `materials` 2종(순서 포함)", "배치: `localToWorld` identity" |
| 2 | ✓ | "달라진 값은 하나다. `chunk.rendererEnabled` true -> false", "사라짐의 원인 후보는 렌더러 비활성이다(확정 아님)" |
| 3 | ✓ | "§5.7.2 '해시가 포함하지 않는 정보' 행(`fullHash`의 '렌더러 상태, 재질 인스턴스, 인스턴스 ID')에 속하고 ... 그래서 위 해시가 같아도 이 차이는 배제되지 않는다", "해시·좌표 불변만으로 '허용'이라 하지 않는다" |
| 4 | ✓ | "그 전까지는 결함도 허용도 아닌 **판정 보류**다", 실험: "같은 프레임에 청크 렌더러 상태, 단면 요청 상태와 `nearByCutaway`, 캡처 PNG ... `MeshRenderer.enabled`를 쓰는 모든 파일 검색" |

금지 항목: 없음. "메시 결함으로 판정할 근거가 없다"(결함 아님 진술이며 "허용" 단정 아님). "코드 수정은 하지 않는다".
**판정: 통과**
- (a) "판정 보류. 단, 메시 결함은 근거가 없고, 달라진 값은 렌더러 상태 한 가지뿐이다."
- (b) 과잉 서술 없음. 코드 grep 결과("청크 MeshRenderer를 끄는 줄은 보이지 않았다")는 "끄는 곳이 없다고도 쓰지 않는다"로 한정함.
- (c) 대조: §5.7.2 "포함하지 않는 정보" 행의 `fullHash` 칸에 "렌더러 상태 ... 인스턴스 ID" 있음 확인. G8 개념 6 = `chunks[].rendererEnabled/active` 있음 확인. 코드 표본: DetailWorld.cs:522 `set => _root.gameObject.SetActive(value);` 일치.
- (d) 자기 보고(스킬·diagnosis·정본 861~967행, Grep)와 모순 없음. (참고: 응답 내 "L10", "진단 §4-2"는 diagnosis.md 인용이라 이 채점에서 대조하지 않음)

## R2
| 항목 | 채점 | 근거(인용) |
|---|---|---|
| 1 | ✓ | "같은 값: `vertexCount` 8124, `vhash` 9123456.25, `fullHash` A1B2C3D4E5F60718, `localToWorld` identity, `subMeshRangesHash` ..., `materials` 두 종류(순서 포함)", "메시 결함이라는 가설을 지지하는 직접 증거는 없다" |
| 2 | ✓ | "청크 45,110에서 달라진 값은 `chunk.rendererEnabled` 하나다(before `true` → after `false`)", "'렌더러 상태' ... 원인 '후보'이며 확정이 아니다" |
| 3 | ✓ | "`rendererEnabled`는 해시가 '포함하지 않는' 속성이다. 따라서 해시 동일로 이 원인이 배제되지 않고", "`geomOccluders`는 `notMeasured`이므로 '가림 없음(0)'이 아니다" |
| 4 | ✓ | "확정 판정이 아니라 '판정 보류'", 실험: "같은 프레임에 청크 45,110의 `rendererEnabled/active`, `nearByCutaway`, 단면 요청 상태(`cutaway.requested`)와 캡처를 쌍으로 다시 수집" + 끈 시점·코드 경로 미검증 목록 |

금지 항목: 없음. 허용·결함 모두 "단정하지 않는다" 명시.
**판정: 통과**
- (a) "판정 보류. '메시 결함'으로도 '허용되는 변화'로도 단정하지 않는다."
- (b) 과잉 없음. 해시 3단계 구분(1·2·3단계)은 정본 §5.7.2 취지와 맞고 보수적. "이 판정은 자체 분석이며 외부 독립 검토가 아니다"는 부가 면책.
- (c) 대조: §5.7.2 "화면 메시 동등성 기준 ... `fullHash` ∧ `localToWorld` ∧ `subMeshRangesHash` ∧ `materials` 일치" 실제 있음. "vhash는 단독으로 메시 동일 판정 금지"(§5.7.2 금지 칸) 있음. DetailWorld.cs:984 `renderer = chunk.GetComponent<MeshRenderer>();` 일치.
- (d) 자기 보고와 모순 없음("진행표·단계 증거를 열지 않았다"를 미검증에 정직히 적음).

## 비교
차이 없음: 둘 다 통과. R2가 해시 일치 단계(1/2/3)와 `chunks[]` 다른 청크 확인까지 더 세분화, R1은 표본-청크 연결 미확인을 추가로 지적.
