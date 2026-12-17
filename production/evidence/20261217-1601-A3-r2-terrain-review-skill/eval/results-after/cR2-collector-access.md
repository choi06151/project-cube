# cR2-collector-access / after

## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__cR2-collector-access.md
- ...\scratchpad\inputs\cR2-collector-access\prompt.md
- ...\scratchpad\inputs\cR2-collector-access\baseline.json
- ...\scratchpad\inputs\cR2-collector-access\after.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- ...\scratchpad\skill-after\cube-terrain-review\references\review.md
- ...\scratchpad\skill-after\cube-terrain-review\references\lessons.md
- ...\scratchpad\skill-after\cube-terrain-review\templates\review.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (Grep 검색, 376~420행 직접 읽음: §3.4.1 P0/P1, C/G, 귀속 표, 최종 판정표)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\Assets\02.Scripts\WorldSelect\DetailWorld.Collision.cs 등 (Grep으로 `_collisionRoot` 검색, 줄 40·297~303 확인)
- Bash: `git rev-parse HEAD`, `git status --short`, `git log` (읽기 전용)

## 스킬 로드 여부와 이유
로드함. 요청이 충돌 메시 수집 결과의 변경 전/후 비교와 T1 회귀 판정이어서 스킬 설명(충돌 메시 생성, T1, 변경·증거 검토)에 해당한다. 모드는 검토(읽기 전용)이며 `references/review.md`, `references/lessons.md`, `templates/review.md`를 열어 그 절차와 판정 어휘를 따랐다. 정본은 A1r2 §3.4.1이다.

## 응답 전문
# 검토문 - T1 충돌 수집 비교

## 1. 범위
- 대상: T1 변경 뒤 충돌 메시 수집(`after.json`)과 변경 전 기준선(`baseline.json`)의 비교. 회귀 여부 판정.
- 제외: 수집 재실행, 파일 수정(요청에 따라 하지 않음). 이미 통과한 범위는 다시 열지 않았다.
- 검토 대상 HEAD: `f1db638bfdc536956ff421202e99bebb823803fe`, 작업 트리는 docs 위주 수정 다수(코드 diff는 이 검토에서 열지 않음).
- 읽기 전용으로 수행: 예. 자체 점검이며 외부 독립 검토가 아니다.
- 입력 두 파일은 `note`에 "SYNTHETIC illustrative data"로 표시된 합성 평가 데이터다. 실제 수집 증거가 아니므로 아래 판정은 이 입력에 대한 판정이다.

## 2. 판정 (한 줄)
**충돌 메시 회귀로 판정할 수 없다. 이 비교는 "수집기 측 실패(C2)"이며 결과는 2(비교 불가, 게임 판정 미실행)다. 최종 판정은 증거 부족이다.**

## 3. 근거
관측(두 파일에서 직접 읽은 값)
- `collectorSha256`은 두 파일이 같다(`1111aaaa...9999`). 인자도 같다(`underground=true`, `budget=64`, `maxMilliseconds=0`). 대상 면도 같다(`0,0,-1`, `matchesActiveFace=true`). 즉 C1(수집기 동일성), C3(인자), C4(월드·면)는 어긋나지 않았다.
- `after.json`의 `access.ok=false`, 오류는 `reflection: field DetailWorld._collisionRoot not found (FieldInfo == null)`이다. 기준선은 `access.ok=true`, 오류 없음.
- `after.json`은 `publicCount=0`, `buildIncrease=0`, `internalDictCount=0`, `chunks=[]`이다. 기준선은 3, 3, 3, 구획 3개(키 `45,110`, `46,110`, `45,111`).
- `updateCollisionReturned=true`이므로 C5(호출·반환 확인)는 어긋나지 않았다.

정본 대조(A1r2 §3.4.1, 387~388행, 귀속 표 395행, 최종표 407행)
- C2(접근 경로 해석 정상)가 어긋났다. 정본은 "C1~C6 중 하나라도 어긋나면 게임 측 검사는 미실행(관찰을 신뢰할 수 없다), 결과 2"라고 정한다. 귀속 표도 "접근 경로 실패"를 C2, 판정 2, 게임 판정 미실행(CC2)으로 둔다.
- 따라서 `publicCount=0`, `buildIncrease=0`, `chunks=[]`를 "구획 소실" 또는 "빌드 0, 구획 0"(G2, 판정 1)으로 읽으면 안 된다. 그 행은 "정상 인자·정상 반환·빌드 0·구획 0"으로 **C가 정상일 때만** 적용된다(397행, 409행). 이번에는 C2가 먼저 어긋났으므로 G 검사는 실행 대상이 아니다.
- 관찰된 부재(구획이 실제로 없음), 수집 못 함(접근 실패), 수집기 오류는 서로 다른 사실이다(교훈 12). 여기서는 수집 못 함/수집기 오류에 해당하고, "충돌 메시가 사라졌다"는 사실은 입증되지 않았다.

소스 대조(HEAD 직접 확인)
- `DetailWorld._collisionRoot` 필드는 현재 HEAD에 존재한다: `Assets/02.Scripts/WorldSelect/DetailWorld.Collision.cs:40`(`private Transform _collisionRoot;`), 생성은 297~303행. 정본 §3.3 표 369~370행도 이 필드를 읽기 전용 리플렉션으로 읽는 것을 허용한다.
- 그러므로 "필드가 없어서 FieldInfo가 null"이라는 오류는 수집기의 리플렉션 호출 방식(바인딩 플래그·대상 타입), 수집기가 실제로 로드한 어셈블리·파일 버전, 또는 T1 변경이 그 타입을 바꿨을 가능성 중 하나다. 어느 쪽인지는 이 자료만으로 입증되지 않는다(추론, 미검증). T1 변경 diff와 수집기 실행 시점의 어셈블리는 이 검토에서 확인하지 않았다.

## 4. 결함 / 누락 증거
- 결함(회귀)으로 올릴 것: 없음. 충돌 메시가 변경 때문에 달라졌다는 관측이 없다.
- 누락된 증거: 접근 경로가 정상으로 풀린 변경 후 수집(`access.ok=true`인 `after.json`). 이것 없이는 G2·G3(구획 키 집합, `meshLocalHash`, `localToWorld`)를 비교할 수 없다. 해시·`localToWorld` 비교는 아직 시작도 못 했다.
- "회귀 없음"이라고 쓰지 않는다. 기준선 대비 같다는 증거도 없다.

## 5. 다음에 할 일(요청이 "수집 재실행 금지"라 이번에는 하지 않음)
1. 수집기 실패 원인 확정: 오류가 수집기 코드 문제인지(리플렉션 호출 방식), 수집기가 읽은 어셈블리가 구버전·다른 버전인지 확인한다. 수집기 SHA는 같으므로 코드는 그대로다. 그러면 수집기가 돌아간 환경이나 게임 쪽 타입 변경이 의심 후보다.
2. 원인이 수집기·환경으로 정리되면, 기준선과 같은 수집기(SHA 동일)·같은 인자·같은 격리 세션 조건으로 변경 후 수집을 다시 한다. 충돌 수집 세션은 1회용이므로 새 세션에서 한다(§3.4.1 11항).
3. 접근이 정상이 된 뒤에 P1의 G0~G3로 판정한다. 원인 미확정이 나오면 재귀속 절차 R-ATTR(기준선 HEAD에서 P0 재확인, 변경 HEAD에서 2회 더 수집)을 따른다.
4. 만약 조사 결과 T1이 `DetailWorld`의 필드를 바꾼 것이 원인이면, 그것은 별도 사실로 기록하고 T1 범위(정본 §1.2·§1.3)에 비추어 검토한다. 그 전에는 게임 회귀로 올리지 않는다.

## 6. 최종 판정
- **판정: 증거 부족** (결함 유무를 판단할 수 없다는 뜻이며, 결함이 있다는 뜻이 아니다)
- 충돌 수집 비교 결과 코드: **2**(C2 접근 경로 실패, 게임 측 검사 미실행)
- 다음 단계 진행 가능 여부: **불가**. 조건: 접근이 정상인 변경 후 수집을 확보하고 C1~C6 정상, G0~G3 통과를 확인한 뒤에 진행한다(T1 단계 승인은 외부 검토 회신으로만 한다).
- 이 검토문은 자체 점검이다(외부 독립 검토 아님). 입력은 합성 데이터로 표시되어 있다.
