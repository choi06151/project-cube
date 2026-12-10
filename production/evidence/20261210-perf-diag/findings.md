# 성능 진단 (2026-12-10) — 확대 화면 굴 속 프레임 드랍

환경: Unity 에디터 Play(`IntegratedCombatScene`), MCP projectPath 일치. 에디터 Mono(IL2CPP 빌드 아님), 에디터 오버헤드 포함. 시드 1285511803, 슬롯 (1,2,1), 슬롯 88칸·Refine 2·폭 792.

## 측정 방법 주의
- 에디터가 포커스를 잃으면 약 10fps 로 쉰다(첫 녹화가 `Application.Idle` 98% 였다 → 폐기). `set_run_in_background` + `set_auto_tick` 으로 틱을 유지한 뒤 다시 쟀다. 측정 뒤 모두 원래대로 되돌림(Play 종료, 자동 틱 끔, 프레임 제한 -1).
- 걷기는 `EditorApplication.update` 콜백이 `SlotExplorer.WalkWorld` 를 15블록/초로 호출(방향 회전)해 재현했다. 실제 키 입력이 아니다.

## 결과
| 상황 | CPU 프레임 | GPU | 비고 |
|---|---|---|---|
| 큐브 화면 | 중앙값 3.0ms | 3.0ms | 병목 아님 (`cube-view-diag.data`) |
| 지상 확대 화면(정지) | dt 1.4ms | 0.6ms | 드로콜 543, 정점 15.8만 |
| 굴 속(정지) | 중앙값 2.1ms, 스파이크 1회 26ms | 0.5ms | 병목 아님 (`cave-diag.data`) |
| **굴 속(걷기 12초)** | 스파이크 최대 135ms | 4ms | **100ms 초과 10회, 50ms 초과 23회**, 스파이크 프레임마다 GC 할당 약 15MB (`cave-walk-diag.data`) |
| 슬롯 진입(`EnterSlot`) | **10.2초**(메인 스레드 블록) | - | 관리 힙 972MB |

## 원인 (측정으로 확인)
스파이크 프레임은 전부 `WorldSelectView.Update()` 자기 시간 약 128ms 이다(= `SlotExplorer.Tick` → 굴 지도 갱신 → `DetailWorld.Stream`).
- `new CaveMap(...)` 자체는 1.4ms(736KB) — 병목 아님.
- 구획 1개 `BuildChunk` = 약 0.86ms.
- 굴 지도가 바뀐 직후 `Stream(budget 48)` = **80ms(11.7MB 할당)**, 이어서 43ms, 그다음 0ms. 지도는 `CaveMapStep`(6블록)마다 새로 만들어지고, 모양이 바뀐 구획을 전부(예산 48/프레임, 지상은 24) **메인 스레드에서 한 프레임에** 다시 만든다.
- `SignatureOf` 는 구획마다 18×18 열을 훑는다(구획 79개 × 324열).
- 별도: IMGUI `OnGUI` 가 프레임당 약 94KB 를 할당(에디터 틱당 2회 호출 포함 값).

## 시각 문제(굴 속 "한 면만 막힌 느낌", 하늘색 구멍) — 코드 읽기 기반 추정, 아직 미검증
`DetailWorld.AddCaveColumn` + `CaveMap.DrawHeight` 는 굴 속을 **높이 지도**로 그린다: 통로 바닥+3(뒷벽)·+1(앞벽) 높이에서 암반을 평평하게 자르고 그 윗면(`CutCap`, 어두운 보라)만 깐다. 열마다 윗면 1장 + 낮은 이웃 쪽 옆면만 그리므로 위로 솟은 양쪽 벽·천장·아랫면이 없다. 캡처(`03-cave.png`)에서 넓은 평면 보라색 + 하늘색 구멍으로 보이는 것과 일치한다. 구멍 원인(`height <= 0` 열 생략, `EdgeCliff` 처리, 구획 경계 중 무엇인지)은 확인하지 못했다.

## 파일
- 캡처: `01-play-start.png`(큐브), `02-after-enter.png`(지상 확대), `03-cave.png`(굴 속, 사용자 스크린샷 재현)
- 프로파일러 원본: 프로젝트 루트 `ProfilerCaptures/*.data`(약 360MB, git 추적 안 됨·무시 설정도 없음)

## 복셀 메시 교체 결과 (2026-12-10, 같은 날 후속)
- 굴 속 높이 지도(`AddCaveColumn`) 삭제 → `ChunkVoxels` 로 실제 복셀을 읽는 단일 경로(`AddColumn`).
- **하늘색 구멍의 원인은 뒷면 컬링**이었다: 같은 장면에서 `_Cull=0`(양면)으로 바꾸면 구멍이 닫힘(`20-current.png` → `21-cull-off.png`). 재료 생성에서 `_Cull = 0` 적용 후 `22-after-fix.png` 확인.
- 구획 1개 빌드: 처음 복셀판 26–28ms → 지금 약 5ms(지상 14ms였던 것은 열마다 ToPosition(≈3µs)을 면이 없는 칸까지 계산한 탓, 면이 생길 때만 계산하도록 변경). 실제 복셀 조회는 열 높이 아래 8칸·위 4칸 창만 읽고 그 아래는 고체로 본다(PROVISIONAL).
- 걷기 15초(지상, 편집기 콜백 구동): 중앙값 1.4ms, 30ms 초과는 약 500ms 짜리 주기 정지(편집기 쪽 추정, 게임 코드와 무관한 것으로 보이나 미확정)와 40–62ms 4회뿐. **굴 속 걷기는 같은 방법으로 재현하지 못했다**(걷는 동안 굴을 벗어나 `cave=False`) → 미검증.
- 검증: `verify-logic` 270/270, `verify.ps1 -Batch` exit 0 (270/270), `check-view-compile` PASS.
- 남은 것: 가장자리 밴드(`AddBandColumn`)쪽 체커 모양 구멍(`20-current.png` 좌하단) 미조사, `EnterSlot` 약 8초 그대로, 굴 속 걷기 재측정.
