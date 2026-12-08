# 병합 후 할 일 — 플레이어 에셋 (2026-12-08 기록)

보류 이유: Codex 사용량 소진. 아래는 나중에 이어서 할 순서다. 전부 **후보** 단계이며 채택 전이다.

## 지금까지 된 것
- 레퍼런스: `production/art-candidates/player/reference.png`
- **현재 후보(v2)**: `production/art-candidates/player/player_pl_fixed.aseprite` (8방향 정지 자세, 태그=방향 이름),
  개별 PNG `pl_fixed/`, 미리보기 `pl_fixed_overview.png`. 원본(교정 전) `pl/`.
  PixelLab 생성 후 Aseprite로 눈 교정(`gen/fix_eyes.lua`). 사선·옆면 눈 주변 음영이 거칠다.
- v1(코드로 직접 그린 것, `player_v1.aseprite`)은 디렉터 평가 "레퍼런스와 너무 다름". 대시 분해/수렴 프레임 구조만 참고.
- Chickxel MCP: 앱 실행 + "외부 AI 연결 허용" 상태에서 `--mcp` 응답 확인(2026-12-08).
  **Claude Code에는 아직 등록하지 않았다.** Chickxel로 만든 그림은 아직 없다.

## 할 일
1. [ ] 병합 전: `production/art-candidates/`는 Git 미추적이다. 병합에 포함하려면 커밋 대상에 넣는다.
2. [ ] Chickxel 켜기 → 환경 설정 > AI 상태 > "외부 AI 연결 허용".
3. [ ] 프로젝트 루트에서 MCP 등록 후 새 세션 시작:
       `claude mcp add --scope local chickxel -- "C:\Users\choi0\AppData\Local\Programs\Chickxel\Chickxel.exe" --mcp`
4. [ ] `open_file`로 `player_pl_fixed.aseprite` 열기(.aseprite 열기 지원 여부 미확인 — 안 되면 `pl_fixed/` PNG 사용). 눈 주변 음영 다듬기.
5. [ ] 애니메이션 (우선 4방향 S/E/N/W):
   - 대기
   - WASD 이동(걷기)
   - 좌클릭 공격: 무기 없으면 맨손 휘두르기. 아이템을 먹으면 아이템별로 다르게 휘두름(기획, 맨손 먼저)
   - 우클릭 빠른 이동: 분해 → 확산 → 입자 군집 이동 → 수렴 → 재구성 (실루엣이 완전히 사라진 군집이 시그니처)
   - VFX는 추후 별도
6. [ ] 디렉터 외형·모션 확인 후 채택 여부 결정.
7. [ ] Unity 임포트(Point 필터, 압축 없음, PPU는 맵 px/m에 맞춤), WASD·좌클릭·우클릭 연결, 게임 뷰 캡처로 확인.

## 주의
- `generate_pixel_art`(Chickxel AI 생성)는 Codex 사용량을 쓴다. 직접 그리기 도구는 Codex가 필요 없다.
- PixelLab은 체험 쿼터(2026-12-08 약 28회 남음)이며 **디렉터 승인 없이 쓰지 않는다.**
- PixelLab 서버의 캐릭터에는 눈 교정이 반영돼 있지 않다.
- 캐릭터 크기(64x64 캔버스)는 임시값(PROVISIONAL), 맵 px/m 확정 후 재조정.

## 갱신 (2026-12-08, 이 절이 위 내용보다 우선)
- 디렉터: PixelLab 결과는 별로, **직접 그린 v1 디자인이 더 귀엽다** → v1 기반으로 진행. PixelLab 후보(v2)는 보류, 위 할 일 4번은 대상 아님.
- **현재 후보 v3**: `production/art-candidates/player/player_v3.aseprite` — 대기(4)+걷기(8), S/E/N/W, 레이어 shadow/cubes/body.
  `sheet_v3.png/json`, 미리보기 `walk_v3.gif`, 생성기 `gen/player_walk.lua`.
- 남은 것: 걷기 확인 → 좌클릭 공격 → 우클릭 분해/수렴 대시(v1 구조 참고) → Unity 임포트·입력 연결.

## 갱신 2 (2026-12-08, 가장 최신)
- **현재 후보 v4**: `art-candidates/player/player_v4.aseprite` (140프레임, S/E/N/W × idle4·walk8·attack6·dashStart5·cloud6·dashEnd6,
  레이어 shadow/cubes/body/smear). `sheet_v4.png/json`, 미리보기 `walk_v3.gif`·`attack_v4.gif`·`dash_v4.gif`, 생성기 `gen/player_v4.lua`.
- `hand_anchors_v4.json`: 대기·걷기·공격의 휘두르는 손 중심 좌표(아이템 부착용, behindBody 표시).
- 우클릭 대시 재생 순서: dashStart → cloud 반복(이동 중) → dashEnd. 이동 자체는 코드에서 한다.
- 남은 것: 디렉터 확인 → Unity 임포트·WASD/좌클릭/우클릭 연결·게임 뷰 확인 → 아이템별 휘두르기.

## 갱신 3
- Unity 임포트·조작 연결 완료(PlayerTestScene). 남은 것: 직접 플레이 확인 → 지형 연결 → 아이템별 휘두르기.
