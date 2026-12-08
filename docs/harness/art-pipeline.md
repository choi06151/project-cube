# 아트 파이프라인과 아트 QA

대표 아트 방향은 **"파스텔 복셀 디오라마"(HD-2D)로 확정**됐다(2026-12-08 게임 디렉터, 내용은 `docs/PRD-prototype.md` §1).
세부 수치(캐릭터 픽셀 밀도·구체 팔레트 값·곡면 표현 방법)는 미정이다. 승인 기준의 원본은 `AGENTS.md` §6이다.
아래 규칙 중 "승인 전" 문장은 세부 수치와 **방향 변경**에 적용한다.
- **대표 스타일의 최초 채택과 변경은 게임 디렉터 결정**이다. 승인 전에는 에이전트가 후보를 만들고 비교 자료만 제출한다.
  후보를 게임 에셋처럼 취급하지 않는다(`Assets/`에 넣지 않는다).
- 대표 스타일이 **승인된 뒤**, 그 스타일·승인된 예산 안의 소품·변형은 에이전트가 채택하고 `production/state.md`에 기록한다.
- 되돌릴 수 있는 후보 해상도·노이즈 선택은 에이전트가 정한다. 범위·비용 확대(예산 초과 유료 생성)는 게임 디렉터 결정이다.

## 흐름
`브리프 → 후보 생성 → 게임 크기에서 비교 → 채택 → 임포트 → 같은 Unity 카메라로 재검토`

| 단계 | 도구 | 산출물 위치 |
|---|---|---|
| 브리프 | 사람/에이전트 | `production/art/briefs/<이름>.md` (필요할 때 생성) |
| 캐릭터·소품 시안, 픽셀 프리뷰 | ImageGen + `pixelcore` 스킬 | `production/art/candidates/<이름>/` |
| 캐릭터 원본·프레임 | Aseprite → Aseprite Importer(`com.unity.2d.aseprite`) | `Assets/` 하위 승인된 폴더 |
| 픽셀 VFX | `pixelfx` 스킬 → `PixelPipelineInbox/Fx/<이름>/` | `Assets/PixelPipeline/Generated/Fx/<이름>/` |
| 재사용 3D 소품 후보 | Meshy MCP (아래) | `production/meshy/` 기록 + (대표 스타일·예산이 승인된 범위 안이면) `Assets/` |
| 시드 지형 | **Unity 알고리즘(런타임 코드)** — AI 도구 대상이 아님 | — |

## 기준 장면에서의 아트 QA
같은 카메라·같은 해상도·같은 조명에서 후보 대비로 본다. 캡처는 `production/evidence/<날짜-art-이름>/`에 남기고 **열어서** 판단한다.
1. **픽셀 밀도**: 후보 간·기존 에셋과 texel 크기가 같다(혼합 밀도 없음). 게임 해상도에서 1:1로 확인.
2. **실루엣**: 단색 채움으로 줄였을 때 형태가 읽힌다. 지형·소품·캐릭터가 서로 구분된다.
3. **팔레트**: 허용 색 수·색조 이동이 기준 안. 초원 군계 배경 위에서 대비가 유지된다.
4. **재질 디테일**: 블록 재질(흙·풀·돌)이 게임 거리에서 구분되고 노이즈로 뭉개지지 않는다.
5. **지면 접점·가림**: 소품이 지면에 붙어 보인다(떠 보이지 않음). 큐브 모서리·능선에서 가림 순서가 올바르다.
6. **재검토**: 임포트 뒤 Unity 같은 카메라로 다시 캡처해 시안과 비교한다(임포트 설정·PPU·필터 모드 점검).
채택/보류/폐기는 후보별 한 줄 이유와 함께 `production/state.md`에 기록한다.
**대표 스타일을 정하는 채택은 게임 디렉터가 결정**하고, 승인된 스타일·예산 안의 소품 변형 채택은 에이전트가 한다(위 규칙).

## Meshy MCP 연결과 중복 과금 방지
출처: https://docs.meshy.ai/en/api/remote-mcp (2026-12-08 조회)
- 서버: `https://mcp.meshy.ai/mcp` (Streamable HTTP). 인증: OAuth 또는 `Authorization: Bearer <API 키>` — 키는 문서·로그에 쓰지 않는다.
- Claude Code 등록(사용자 승인 후, 사용자가 직접 인증): `claude mcp add -s user --transport http meshy https://mcp.meshy.ai/mcp` 후 `/mcp`에서 Authenticate.
- 문서상 **무료 조회**: `get_balance`, `get_task`, `list_tasks`, `list_animations`.
  **크레딧 소비**: `text_to_3d_preview/refine`, `image_to_3d`, `multi_image_to_3d`, `texture_model`, `remesh_model`, `rig_model`, `animate_model`, `text_to_motion`, `text_to_image`, `image_to_image`.
  `create_upload`, `download_model`의 과금 여부는 문서에 명시 없음(다운로드 횟수 차감은 명시). 도구별 크레딧 양은 Pricing 페이지 참조(미조회).
- 작업 시작 도구는 `request_id`(UUID)를 받는다. 같은 `request_id`를 30일 안에 재호출하면 새 작업·과금 없이 첫 작업을 돌려준다고 문서에 있다. 결과 링크는 만료되므로 받은 즉시 저장한다.

### 중복 제출 방지 절차 (원장: `production/meshy/ledger.jsonl`)
1. **제출 전**: `tools\meshy-ledger.ps1 -Action Plan -Name <이름> -Tool <도구> -InputText <프롬프트 또는 입력 파일 경로>`.
   - 같은 `(Tool, Input 해시)`가 이미 `submitted/succeeded`이면 **새로 제출하지 말고** 기존 `task_id`로 `get_task`(무료)를 호출한다.
   - 새 항목이면 `request_id`(GUID)가 원장에 `planned`로 기록된다. 이 값을 그대로 도구 호출의 `request_id`로 쓴다.
2. **승인 범위 확인**: 크레딧 비용이 있는 호출은 게임 디렉터가 승인한 범위(`production/state.md`의 "승인된 비용")에서만 한다. 승인된 예산이 없거나 초과하면 사용자 결정이다(현재 승인된 예산: 없음).
3. **제출 직후**: `-Action Submit -RequestId <guid> -TaskId <반환된 id>`.
4. **재시도/타임아웃**: 새 `request_id`를 만들지 않고 **같은 `request_id`로** 재호출하거나 `get_task`로 조회한다.
5. **완료**: `-Action Complete -RequestId <guid> -Result <저장한 파일 경로>`. 작업 ID·입력·결과 파일이 한 줄로 대응된다.
6. 모델 파일이 없으면 만들지 않는다. 원장에 "결과 없음"으로 남기고 보고한다.

### 현재 연결 상태
Meshy MCP는 **이 세션에서 연결되지 않았다**(도구 검색 결과 없음, `.mcp.json` 없음, 사용자 MCP 설정에 항목 없음).
- 미검증 항목: 연결 상태, 제공 도구 실제 목록, `get_balance`로 본 잔액, `get_task`/`list_tasks` 무료 호출.
- 재검증: 사용자가 위 등록 명령으로 연결·인증한 뒤, 새 세션에서 `get_balance`와 `list_tasks`만 호출한다(비과금). 생성 도구는 호출하지 않는다.
