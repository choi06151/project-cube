# 디렉터 지시·작업 요령 (에이전트 메모리의 저장소 사본)

Claude Code의 메모리는 컴퓨터마다 따로라서 `git clone`으로 따라오지 않는다. 다른 컴퓨터에서도 알아야 하는 것을 여기에 적는다.
기준 2026-12-08. 규칙 원본은 `AGENTS.md`·`docs/PRD-prototype.md`이고, 어긋나면 그쪽이 우선한다.

## 작업 방식
- "아트는 추후에 하고 기능만 붙이는 프로토타입"(디렉터). 확인용 화면은 단순 도형·HUD 글자로 충분하다.
  단, 맵 외관 꾸미기는 이후 별도로 시작하라고 허용했다(아래).
- 유료·쿼터 생성(PixelLab, ElevenLabs, Meshy, Chickxel의 AI 생성)은 먼저 승인받는다.

## 아트 결정
- 이전 HD-2D 시안(`hd2d-ref-A.png`)은 품질 불만으로 참고하지 않는다.
- KUBIKOS 프리팹은 그대로 쓰지 않고 다듬어 쓴다. 이후 피드백: 칸마다 테두리가 있는 지형과 둥근 나무는 "별로",
  둥근 느낌은 작은 큐브 여러 개로 낸다.
- 맵은 "깔끔한 복셀"(A Short Hike는 분위기만 참고). 아트 작업 파일은 `Assets/03.Art/`에 새로 만든다.
- 캐릭터는 도트, 4방향부터, 크기는 맵 크기에 맞춰 정한다.
- 플레이어: PixelLab 결과(3D 큐브풍)는 "너무 별로", Aseprite Lua로 직접 그린 단순 치비 도트가 "더 귀엽다"
  → 그 디자인 기반(`production/todo-player-art-after-merge.md`).

## Aseprite 작업 요령
- 실행 파일(기본 설치): `%LOCALAPPDATA%\Programs\Aseprite\aseprite.exe`.
- 프레임이 많은 에셋은 MCP 호출보다 `aseprite -b --script x.lua`로 한 번에 그린다.
  생성기 예: `production/art-candidates/player/gen/player_v4.lua`.
- MCP `draw_pixels`는 레이어 셀 기준 상대 좌표라 위치가 어긋난다. `draw_rectangle`은 절대 좌표.
  같은 스프라이트에 병렬 호출하지 않는다.
