# 오디오 목록 (ElevenLabs 효과음, 2026-12-15)

- 생성: ElevenLabs `text_to_sound_effects`(무료 등급, 디렉터 승인 2026-12-15). 크레딧 사용 200 → 1,130(시험 2개 포함) → 28초 환경음 5,685, 잔여 4,315/10,000.
- 상태: **후보(PROVISIONAL, 확정 아님)**. 2026-12-15 탐험 화면에 연결(`Integrated/ExplorationAudio`). 디렉터 청취 후 교체·재생성 가능.
- 크기 맞춤(2026-12-15): 환경음 RMS -30dB, 발소리 50ms 최대 RMS -20dB, 착지 -16, 점프 -22(ffmpeg, 리미터 -1dBFS). 정규화 전 원본 `production/audio-raw/original/`. 새 클립을 넣으면 같은 기준으로 맞춘다.
- 형식: mp3 44.1kHz 128kbps. 위치 `Assets/04.Audio/Resources/Audio/`(아래 표의 경로는 이 폴더 기준, 코드는 `Resources.Load("Audio/...")`). 파일 이름을 바꾸면 소리가 조용히 빠진다. 시험 원본은 `production/audio-raw/Trial/`.
- 재생 규칙(PROVISIONAL, 계산은 `Assets/Game/Runtime/Audio/`): 바탕 층은 동굴 → 폭풍(바람 폭풍·번개 폭풍) → 밤·새벽 → 낮·저녁 순. 동굴에서는 군계 층을 끈다. 발소리는 3.2블록마다(걷기 시작 후 반 보폭에 첫 걸음), 착지음은 0.25 이상 떨어졌을 때, 동굴 바닥은 돌.
- 음악(BGM): ElevenLabs 음악 API는 무료 등급에서 402 `paid_plan_required`. 디렉터 결정(2026-12-15) **3번: 환경음만 먼저, 음악은 나중에 무료 음원/직접 준비**.

## 환경음 (28초 ogg 루프, 2026-12-15 교체)
MCP 도구 한도(5초) 때문에 은은한 5초 변형 7개를 교차 페이드로 이어 만든 루프. 원본 `production/audio-raw/Amb30/`, 제작 방법은 `production/state.md` §107. RMS -32dB, Streaming 임포트.

| 파일 | 내용 |
|---|---|
| `Ambience/Base/Amb_Base_DayCalm` | 낮 잔잔한 바람·먼 새 |
| `Ambience/Base/Amb_Base_Night` | 귀뚜라미·먼 부엉이 |
| `Ambience/Base/Amb_Base_Cave` | 물방울 울림·낮은 공명 |
| `Ambience/Base/Amb_Base_WindStrong` | 강한 바람 |
| `Ambience/Biome/Amb_Biome_Grass` | 초원: 풀 바람·새·벌 |
| `Ambience/Biome/Amb_Biome_Forest` | 숲: 잎 바스락·딱따구리 |
| `Ambience/Biome/Amb_Biome_Snow` | 설원: 찬 바람·눈 내리는 정적 |
| `Ambience/Biome/Amb_Biome_Ice` | 빙판: 바람·얼음 갈라지는 소리 |
| `Ambience/Biome/Amb_Biome_Volcano` | 화산: 땅울림·용암 끓음·증기 |
| `Ambience/Biome/Amb_Biome_Lake` | 호수: 물결·갈대·개구리 |
| `Ambience/Biome/Amb_Biome_Desert` | 사막: 마른 바람·모래 흩날림 |
| `Ambience/Biome/Amb_Biome_Crystal` | 수정: 유리 차임·공명 |
| `Ambience/Biome/Amb_Biome_Mushroom` | 버섯숲: 습기·포자·꿀렁임 |

## 발소리·착지·점프
`Footsteps/<재질>/Step_<재질>_01..03`(0.5초), `Footsteps/<재질>/Land_<재질>`(0.7초), `Jump/Jump_01..02`(0.5초).

### SurfaceZone → 발소리 재질 (제안, PROVISIONAL)
`Plain`은 군계 기본 재질을 따른다.

| 재질 | SurfaceZone / 군계 기본(Plain) |
|---|---|
| Grass | Plain(Grass) |
| Dirt | CartPath, Shore |
| Leaves | Plain(Forest), Grove, Clearing |
| Snow | Plain(Snow), PackedSnow, DeepSnow, FrostRim |
| Ice | Plain(Ice), SmoothIce |
| Stone | Plain(Volcano), Basalt, LavaGroove, Sandstone, HostRock |
| Sand | Plain(Desert), DuneWindward, DuneSlip |
| Water | Plain(Lake), ShallowWater, Crevasse, DeepWater(수영이 생기면 별도) |
| Crystal | Plain(Crystal), CrystalVein |
| Mycelium | Plain(Mushroom), MyceliumFloor, CapShelf |

## 미검증
- 사람 귀로 품질 확인: 디렉터 청취 대기. 잡음·여러 발걸음이 섞인 클립은 재생성 대상.
- Unity 임포트 설정은 기본값(조정 안 함). 실제 Play 청취·콘솔 확인은 디렉터 결정으로 건너뜀(2026-12-15, 에디터가 Play 중이었음).
