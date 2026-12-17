# T0 r2 재현 절차

게임 코드·씬·설정은 바꾸지 않는다. 계측은 `script eval`(리플렉션 읽기)과 URP 렌더 훅뿐이며 끝나면 제거한다.

## 준비물
- Unity 6000.3.22f1 에디터에서 이 프로젝트가 열려 있을 것(`unity list_instances`의 `projectPath`가 프로젝트 루트와 같을 것).
- `unity` CLI(`script eval`, `capture game_view`, `editor.playmode`, `console` 명령), PowerShell 5.1, Node.js(분석 단계).
- 조건: seed 1900592945, 슬롯 6, 진입 방향 (0,0,-1), 카메라 반높이 6.4.

## 순서(스크립트가 고정함)
1. `editor.playmode stop` → `start`(복원 `EnterSlot`은 개요 상태에서만 동작하므로 **매번 Play를 새로 시작**).
2. `scripts/00-restore.cs`: `NewGame(1900592945)`, `ApplyNewSeed(false)`, `EnterSlot(6,(0,0,-1))`.
3. InSlot + 접지 대기 → 텔레포트(`_u,_v,_feet,_shownFeet`, `OverrideViewHalfHeight(6.4)`, `TeleportMotor(true)`, `Place`) = `scripts/20-set.cs setup`.
4. 상태 기반 준비 대기(`scripts/15-ready.cs`): 청크 대기열 비움·`_job` 없음·접지·카메라 정지가 연속 N프레임. 고정 시간 대기에 의존하지 않는다.
5. 시각 측정: `time freeze` → 전 스냅샷(`10-snapshot.cs`) → 캡처(1280×720, `--source camera`)와 반복 캡처 → 후 스냅샷 → 링 덤프 → `time thaw`. 단면 OFF/ON은 `20-set.cs off|on`.
6. 성능 측정: `40-h7-run.cs`(onBeforeRender 상태기계). 측정 중에는 Unity를 폴링하지 않는다(`script eval` 컴파일이 메인 스레드를 막아 측정을 오염).
7. 정리: `99-cleanup.cs`(훅 제거), `editor.playmode stop`.

## 한 번에 실행
```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\run-r2.ps1 -Part Visual -OutTag r2b
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\run-r2.ps1 -Part Perf   -OutTag r2p1
node scripts\analyze-visual.js r2b ; node scripts\analyze-h7.js r2p1
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\images.ps1 -Mode Overlay -Image captures\r2b-B0-natural-on.png -Snapshot raw\r2b-B0-natural-on-before.json -OutPrefix r2b-B0-natural-on
powershell -NoProfile -ExecutionPolicy Bypass -File scripts\images.ps1 -Mode Diff -A captures\r2b-B0-natural-on.png -B captures\r2b-B1-off.png -OutPrefix r2b-on-vs-off
```
기존 파일을 덮어쓰지 않도록 `-OutTag`는 매번 새 이름을 쓴다. 자연 카메라 관찰은 `scripts/32-observe.cs`, `50-camtrace.cs`.

## 주의
- 이 환경 값은 Editor + 디버그 빌드 기준이다. Player 값은 별도 측정이 필요하다.
- `.ps1`은 UTF-8 BOM이다.
