# 동굴 가독성 변경 리뷰

게임 코드 수정 없음. 현재 코드 diff와 배치 결과 XML을 확인했다.

반영됨: CaveMap 통로 주변 실제 복셀 읽기, 천장 아랫면, 망점 범위 축소. 카메라 및 조명 조정은 미반영.

재현한 결함: SignatureOf는 통로 존재 여부만 서명에 반영한다. signature-repro.cs는 실제 게임 월드와 별개인 격리 객체에서 실행했다. 같은 구획에 통로를 추가하면 ColumnNearPassage=false→true, _caveChanged=true이지만 SignatureOf=4→4이다. Stream의 기존 서명 비교가 변화를 놓치므로 해당 칸 메시가 갱신되지 않을 수 있다. 통로 마스크 변경에 따라 구획 버전/서명을 갱신할 필요가 있다.

남은 제한: ChunkVoxels.Low는 여전히 지표 기준 DrawDepth를 사용한다. CaveMap의 통로 바닥 높이에 맞춘 깊이 확장은 없다. 깊은 굴 바닥 정확성은 별도 플레이 검증 필요.

이전 진단 정정: SlotExplorer.LocalFocus와 Place도 DetailWorld.ToPosition 보정을 사용한다. 화면과 충돌 좌표 방식의 차이만으로 캐릭터와 바닥 불일치 버그를 확정할 수 없다.

화면 확인 한계: current.png는 지상 호숫가이고 후속 조회에서 Overview였다. 이번 리뷰에서는 변경 후 동굴 내부 연속 이동 화면을 확인하지 못했으므로 시각 개선 완료로 판정하지 않는다.

기존 검증: production/evidence/20261216-144135-cave-readability/results.xml: total=1430 passed=1430 failed=0 skipped=0 inconclusive=0. 이번에는 전체 테스트를 재실행하지 않았다. 현재 Unity 콘솔 오류 0.
