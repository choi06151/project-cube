CUBE A3 2회차 검토 요청. 1회차 결과는 "수정 후 재검토"였고, 아래 6건과 직접 관련된 회귀만 확인해 주세요. 자체 검증은 끝났지만 **이것은 외부 독립 검토가 아니며** 통과 선언은 검토 회신으로만 합니다. T1 착수는 이 회신 전까지 보류 중입니다.

읽을 순서:
1. production/evidence/20261217-1601-A3-r2-terrain-review-skill/README.md (요약·검증 표·한계)
2. 같은 폴더 disposition.md (1회차 지적 6건별 확인·원인·수정·재검증)
3. diff/skill-before-after.diff (수정 전 스냅샷 `before/skill-snapshot` 대비) 와 .agents/skills/cube-terrain-review/ 의 실제 파일
4. eval/comparison.md, eval/failures-and-reruns.md, eval/scoring/, eval/results-*/, eval/prompts-delivered/
5. lessons-refs-check.md, diff/duplication-check.md, diff/ref-check-*.txt, unverified-and-decisions.md

검토 범위(이것으로 한정):
- P1-1 diagnosis.md 단면 판정이 정본 §3.3.1(의존 순서·C2a/C2b 표, tickLiveness)과 일치하는가. 일곱 상황이 구분되는가, 판정표·종료 코드를 복사하지 않았는가.
- P1-2 diagnosis.md §3-B가 해시·좌표로 단정하지 않고 §5.7.1 G8·§5.7.2 기준 원인 후보 표와 판정 보류를 쓰는가.
- P2-1 스킬에 규칙·명령·종료 코드 의미·허용 오차·판정 조건·승인 조건·해시 정의가 남아 있지 않은가(질문·관찰 항목·절차·정본 포인터만). 삭제한 내용의 정본 존재.
- P2-2 평가 증거가 요구한 항목(전달 프롬프트 원문, 입력 SHA256, 응답 전문, 항목별 채점, 사용 증거, 판정·이유, 검증 불가 항목)을 갖췄고, 자기 보고와 도구 로그를 구분했는가.
- P2-3 lessons.md 15항(교훈 15의 §3.4.2·§3.3.1·§3.4.3 인용, 교훈 14의 HO-28 위치 정정 포함)이 정본을 올바르게 가리키는가.
- P3-1 templates/review-request.md(요청서)와 templates/review.md(회신)가 분리되고 SKILL.md·design-implement.md·review.md 포인터가 맞는가.
- 직접 관련된 회귀: 평가 중 추가로 한 수정 두 가지(lessons 교훈 14 HO-28 위치, review.md 절차 7 "누락 증거 목록은 단계 정본 완료 조건 표로")가 위 범위를 해치지 않는가.

특히 판단을 구하는 것:
- F1(cR5), F2(case3): 평가 설계 문제인지 스킬 문제인지 (failures-and-reruns.md).
- 평가는 n=1, 합성 입력, sonnet 서브 에이전트, 읽은 파일은 자기 보고, 도구 로그 미검증, 자동 발동 미확인. 과장이 있으면 지적해 주세요.

제외: A1·A2·T1 전 기준선(외부 통과, 참조 정확성 확인용으로만 열람), 게임 코드·수집기·판정기·기준선·sprite-gen(변경 없음, 전후 해시 비교 post/unchanged-check.md), 1회차 증거 폴더 20261217-1542-A3-terrain-review-skill(덮어쓰지 않음, 해시 비교). 코드·스킬·증거 수정 금지, 검토문만 templates/review.md 형식으로 작성. 판정은 통과 / 수정 후 재검토 / 증거 부족 / 디렉터 결정 필요 중 하나이고 다음 단계 진행 가능 여부(T1 착수)를 함께 적어 주세요.
