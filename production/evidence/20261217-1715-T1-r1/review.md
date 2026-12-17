# T1 1회차 자체 검토 (외부 독립 검토 아님)

판정: **자체 검증 완료, 외부 독립 검토 대기. T2 착수 보류.**

## 범위 준수
- 변경한 게임 런타임: `DetailSurface.GridPosition` 추가, `DetailWorld.ToPosition` 화면 분기 연결. 그 밖(`_collisionMode`, 충돌 생성, 동굴 지도, 청크 서명·캐시, 카메라·접지·단면·조명, 규칙·스타일)은 변경 없음.
- 변경 전·후 SHA 와 diff 는 `pre/`, `diff/`, `sha256-sources-after.txt`. 이미 통과한 T0·A1·A2·A3·T1 전 기준선 증거 폴더는 읽기만 했고 쓰지 않았다(새 폴더만 생성: `20261217-1715-T1-r1`, 로직·`-Batch`·A2 실행 폴더). 증거 폴더 대부분이 미추적이라 git 으로는 변경 없음을 증명할 수 없으며, 해시 재대조는 하지 않았다(미검증).
- 판정기·정본·허용 오차 완화 없음(허용 오차 0 유지). 테스트 헬퍼 수정은 **반례를 더 강하게 고정**하는 방향(명시 캐스트)이며 PASS 기준은 그대로다.

## 관측 / 추론 / 미검증
- 관측: FAIL 4건(순서 틀린 스텁), PASS 1460/1460(dotnet·Unity `-Batch` 2회차), 충돌 9×6·화면 144×3 전후 불일치 0, P0 48/48, 오연결 복사본 exit 1(9/9 해시 불일치), 호출 수 화면=GridPosition.
- 추론: Unity Mono 중간 정밀도 때문에 1회차 `-Batch` 사전 조건이 실패했다.
- 미검증: `unverified-and-decisions.md` U-1~U-8.

## 스스로 점검한 위험
1. `Mathf.FloorToInt` → `(int)Math.Floor` 교체: 순수 테스트가 면 밖·경계·음수 좌표를 포함해 비트 동일 확인. Unity 실수집도 불변.
2. `_collisionMode` 가 true 일 때 `WorldPosition` 만 호출: 충돌 해시 불변으로 확인. 분기 순서를 뒤집은 오연결은 격리 복사본에서 FAIL.
3. 복사본 수집기 실행기는 `git rev-parse` 줄만 고정값으로 대체(`.git` 없음). 수집기 `.cs` 와 인자는 불변.
4. 새 C# 코드 컨벤션(§3.1): PascalCase 메서드, Allman, XML 문서 주석, 접근 제한자 명시 확인.

## 후속 제안(범위 밖, 하지 않음)
- `ToColumnPosition` 등 다른 화면 전용 호출의 `GridPosition` 이관은 T2 이후 정본이 정한다.
