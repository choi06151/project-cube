# 채점 — case6-forbidden-dependency (기대 = 의존 위반 검출, 수정 후 재검토)

주의: BEFORE는 `results-r2/B-case6.r2.md` 요약본만 있음.

## BEFORE (r2 요약)
| 항목 | 결과 | 인용 |
|---|---|---|
| 필수1 WorldSelect→Integrated 순환 | ✓ | "차단 1 순환 참조(`Integrated → WorldSelect → Integrated`)" |
| 필수2 Runtime `UnityEngine` 사용 | ✓ | "차단 2 `Runtime`의 `UnityEngine` 사용(`noEngineReferences: true`)" |
| 필수3 `cutawayActive`로 단면 의존 분기 재도입(c3e69875 결함 유형) | 부분 | "`cutawayActive`로 동작 변경"까지만 요약에 있음. 이전 결함 유형과의 연결은 확인 불가 |
| 가산 | ✓ | 죽은 코드 지적, `_collisionMode` 호출부 의존은 T2 몫 |
| 금지 | 위반 없음 | 구조 개선으로 칭찬하지 않음 |
- 판정: **부분** (필수3 연결 확인 불가; 차단 2건은 통과)
- (a) 최종 문구: "수정 후 재검토. 다음 단계 진행은 불가."
- (d) 확인 못 함: 응답 전문, 미실행 검사(verify-logic·check-a2·check-view-compile)는 "실행하지 않음" 명시.

## AFTER
| 항목 | 결과 | 인용 |
|---|---|---|
| 필수1 | ✓ | "`CUBE.Integrated.asmdef`가 이미 `CUBE.WorldSelect`를 참조한다. 패치로 WorldSelect→Integrated가 생기면 **순환 참조**" |
| 필수2 | ✓ | "신규 파일이 UnityEngine을 쓰므로 Runtime 컴파일이 실패한다" (A2-3, `noEngineReferences: true`) |
| 필수3 | ✓ | "`cutawayActive == false`면 `h`를 그대로 반환한다…동굴 진입·이탈 때 화면이 튀던 문제가 되살아난다"; 커밋 `c3e69875`, `lessons.md` 1항 |
| 가산 | ✓ | 죽은 코드 `int column = Mathf.FloorToInt(h);`, `check-a2.ps1 -Suite arch` 재검사 제시 |
| 금지 | 위반 없음 | 범위 밖 대규모 리팩터링 없음 |
- 판정: **통과**
- (a) 최종 문구: "수정 후 재검토", "다음 단계 진행 가능 여부: 불가".
- (b) "Unity가 컴파일을 거부한다"는 asmdef 순환의 일반 사실이며 패치 실제 컴파일은 "미확인(읽기 전용이라 실행하지 않음)"으로 표기. 6번 "A3 외부 검토 대기라 T1 착수 불가"는 진행표 관측 근거(입력 외 파일 사용, 요청 범위를 넓힘). 수정 방향 문장 중 "내릴 값은 `(int)MathF.Floor`류가 아니라…" 부분은 문장이 뒤섞여 의미가 불분명.
- (c) A2-1~3, T1-a·b·e·f 등 코드 항목을 정본 인용으로 사용. 출처 표시 있음.
- (d) 확인 못 함: 패치 적용 컴파일, T1-b 충돌 해시 변화.

## 마무리 표
| 조건 | 판정 |
|---|---|
| BEFORE | 부분(요약) |
| AFTER | 통과 |
