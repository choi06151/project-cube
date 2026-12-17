# T0 r2.1 재현 절차 (분석 도구·문서 보완, Unity 재측정 없음)

게임 코드·씬·설정은 바꾸지 않았다. 입력은 r2 원본(`../20261217-094105-T0-r2/raw/`)을 **읽기만** 한다(복사 없음). 필요한 것은 Node.js 뿐이다(Unity·dotnet 불필요).
r2 원본이 없으면 재분석할 수 없다. 해시: `raw-ref/r2-source-hashes.txt`.

## 폴더
| 경로 | 내용 |
|---|---|
| `review.md` | 자체 검증 결과 보고서(템플릿 `scripts/review.template.md` + 생성 표) |
| `run.json`, `compare.json` | 실행 메타데이터 / 보정 전후 통계 비교(두 세션·두 방향) |
| `scripts/h7-align.js` | 새 분석기 코어(프레임 번호 기준 귀속, 지연 추정, 배분 검증, 정렬 보고) |
| `scripts/h7-legacy-r2.js` | r2 논리를 같은 인터페이스로 옮긴 비교용 모듈(수정 금지) |
| `scripts/analyze-h7-r21.js` | 세션 CLI: r2 수치 재현 → 정렬 검증 → 보정 분석 → 비교 |
| `scripts/h5-visibility-scope.js` | H5 가시성 7개 개념 분리 + 단위 교차 검증 |
| `scripts/make-tables.js`, `build-review.js` | 표 생성, review.md 조립 |
| `selftest/h7-align.selftest.js`, `selftest/logs/` | 합성 자체 검증과 FAIL→PASS 로그 |
| `out/` | 세션별 결과(`h7-r21-*.json`, `alignment-*.json`, `legacy-repro-*.json`, `compare-stats-*`), `h5-visibility-scope.json`, 생성 표 |
| `raw-ref/r2-source-hashes.txt` | r2 원본 참조 목록과 SHA256 |
| `head.txt`, `file-hashes-end.txt` | 시작 HEAD·변경 상태, 게임 코드 해시(시작/종료 동일) |

## 실행
```powershell
cd production\evidence\20261217-104014-T0-r2.1
# 1) 자체 검증: r2 논리(FAIL 기대) → r2.1 논리(PASS 기대)
cd selftest
node h7-align.selftest.js ..\scripts\h7-legacy-r2.js   # pass 13 / fail 15, 종료 1
node h7-align.selftest.js ..\scripts\h7-align.js       # pass 36 / fail 0, 종료 0
cd ..\scripts
# 2) 두 세션 재분석(r2 수치 재현 포함) → out/
node analyze-h7-r21.js r2p1 ; node analyze-h7-r21.js r2p2
# 3) H5 범위·단위, 표, 보고서
node h5-visibility-scope.js ; node make-tables.js ; node build-review.js
```
각 명령은 같은 이름의 파일을 덮어쓴다. r2 원본·게임 파일은 쓰지 않는다.

## 규칙(분석기가 지키는 것)
- 행 f의 `ev/job/stable/ph` = 프레임 f의 상태. 행 f의 `ms/dt` = 프레임 f−1의 값(지연 1). 지연은 `estimateLag`가 이벤트 대응으로 검증하고, **검증되지 않으면 이동하지 않는다**.
- 행은 프레임 번호(`f`)로 찾는다. 누락·중복·역행은 `frameIssues`로 보고하고 인접 행으로 대체하지 않는다.
- 청크별 값은 근사다(`exact` 플래그). 합계·개수는 실측.
