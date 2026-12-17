CUBE A3 3회차 검토 요청. 2회차 결과는 "수정 후 재검토"였고, 아래 R2-1~R2-6과 직접 관련된 회귀만 확인해 주세요. 자체 검증은 끝났지만 **이것은 외부 독립 검토가 아니며** 통과 선언은 검토 회신으로만 합니다. T1 착수는 이 회신 전까지 보류 중입니다.

읽을 순서:
1. production/evidence/20261217-1638-A3-r3-terrain-review-skill/README.md (요약·한계)
2. 같은 폴더 disposition.md (R2-1~R2-6별 확인·원인·수정·재검증)
3. diff/skill-before-after.diff (수정 전 스냅샷 `before/skill-snapshot` 대비)와 .agents/skills/cube-terrain-review/ 의 실제 파일
4. diff/semantic-duplication-review.md (문장·표 행 단위 분류와 정본 대응표), diff/lessons-refs-check-r3.md, diff/ref-check-*.txt
5. eval/comparison.md, eval/failures-and-reruns.md, eval/scoring/, eval/results/, eval/prompts-delivered/, eval/expected/ (전달 프롬프트·입력 SHA256·응답 전문·항목별 채점·실패 이력)
6. unverified-and-decisions.md, post/unchanged-check.md

검토 범위(이것으로 한정):
- R2-1 diagnosis.md 단면 5단계가 "남은 작업 줄지 않음"을 곧 결함으로 쓰지 않고 정체 경우도 `tickLiveness` 입증 여부를 확인하며, 관찰 사실과 판정을 분리해 정본 §3.3.1 표(복제 없이)를 적용하는가. 7개 상황이 유지되는가.
- R2-2 diagnosis.md가 대상 검사·비교 항목을 먼저 적고 그 검사의 조건을 §5.2에서 읽게 하는가(H2 카메라 불필요, H5 필요). 입력 기록 목록이 공통 조건처럼 읽히지 않는가.
- R2-3 해시 일치를 값 일치 / 정본 기준 충족 / 속성 직접 입증으로 나눴고 정의를 §5.7.2에 두었는가. 원인 후보 표와 보류 절차가 유지되는가.
- R2-4 SKILL.md·references·templates에 정본 의미 복제가 남았는가(분류표와 대응표의 타당성). evals/가 실행 지침과 분리됐는가.
- R2-5 평가 증거가 요구 항목을 갖췄는가. 이전 22건 프롬프트는 **복구 불가**이며 이번 프롬프트는 새로 만든 것이라는 표기가 정확한가.
- R2-6 HO-28 참조가 A1r2 §5.6.1 HO-28 행을 가리키는가(스킬 내 전체).
- 직접 관련된 회귀: 교훈 15 참조(P2-3), 요청서·회신 양식 분리(P3-1), review.md 절차 7, 교훈 14·16·17.

특히 판단을 구하는 것:
- F1(cR5)·F2(case3)를 평가 설계 문제로 보고 구 결과·구 기대를 보존한 채 `*.v2.md`로 재평가한 처리가 적절한가(소급 통과 변경 없음).
- 평가는 n=1, 합성 입력, sonnet 서브에이전트, 자기 보고, 도구 로그 미검증, 자동 발동 미확인. 이전 최종 오진이 이번에도 재현되지 않아 **오진 감소는 입증하지 않는다.** S 조건 4사례는 양쪽 부분. 과장이 있으면 지적해 주세요.
- after/cB2 오염 1건(검색 미리보기 노출, 자기 보고상 미사용).

제외: A1·A2·T1 전 기준선(참조 정확성 확인용으로만 열람), 게임 코드·수집기·판정기·기준선·sprite-gen(변경 없음, post/unchanged-check.md), 1·2회차 증거 폴더(수정하지 않음). 코드·스킬·증거 수정 금지, 검토문만 templates/review.md 형식. 판정은 통과 / 수정 후 재검토 / 증거 부족 / 디렉터 결정 필요 중 하나이며 다음 단계 진행 가능 여부를 함께 적어 주세요.
