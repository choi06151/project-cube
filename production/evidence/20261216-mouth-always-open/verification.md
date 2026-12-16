# 동굴 입구 상시 표시 — 재현 및 확인

- 작업 대상: 현재 Unity가 실행 중인 `지형구현` 작업 폴더. 기준 커밋 `293ec408`.
- 시드 1900592945, 면 -Z, 작은 큐브 슬롯 6, 세밀 면 좌표 u=732.634644 v=1762.51733 feet=2326.
- 이전 화면: `before.png`. 실제 열린 칸 (724,2327,1762)의 입구 거리 제곱은 197. 기존 반경 제곱 196을 넘어, 굴 모드가 꺼져 있을 때 ChunkVoxels가 이 칸을 고체로 간주했다.
- 수정: MouthVoxelRadius=48 (PROVISIONAL, 월드 칸). 입구 주변 통로의 실제 복셀을 지상에서도 읽는다. 생성 데이터·충돌·투시 셰이더는 변경하지 않는다.
- `after-225.png`, `after-135.png`, `after-315.png`를 실제로 열어 확인했다. 같은 시드·같은 플레이어 좌표이며, 서로 다른 카메라 방위에서 입구와 통로를 확인했다. 원본 캡처와 정확히 같은 카메라 방위는 저장하지 못했으므로 픽셀 단위 A/B 비교는 아니다.
- `check-mesh.cs` 실행 결과: InCave=false, (724,2327,1762) renderedSolid=false. 플레이어 접근이나 굴 투시 활성화 없이 통로가 빈칸으로 그려진다.
- `check-view-compile.ps1` 종료 0 PASS errors=0. 콘솔 groundTruth 오류 작업 전후 0. 과거 누적 error 이벤트 991개는 이번 오류 수가 아니다.
- Unity 재컴파일 뒤 Play Mode를 재시작하고 같은 시드·위치를 복원했다. Play Mode는 확인 위치에서 실행 중이다.
- 미검증: 모든 군계·시드, 확장한 반경의 청크 생성 비용. 재검증은 입구 접근/후퇴 반복과 Profiler 청크 생성 시간 비교. 깊은 굴 전체를 상시 생성하는 변경은 아니다.
`verify.ps1 -Batch -Label mouth-always-open`: PASS, exit=0, total=1430 passed=1430 failed=0 skipped=0 inconclusive=0 unityExit=0. XML: production/evidence/20261216-142619-mouth-always-open/results.xml.
