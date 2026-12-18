# CUBICOS
## Pixel Art Style Guide v1.0

### 1. Art Direction

**핵심 콘셉트:** 2D Pixel Art × 3D Voxel Diorama

다양한 군계로 이루어진 3D 복셀 세계와 그 안에서 활동하는 2D 픽셀 엔티티를 결합한다.

#### 핵심 디자인 키워드

- Pixel Art
- Voxel Diorama
- Stylized Fantasy
- Cosmic Mystery
- Soft Pastel Environment
- Strong Silhouette
- High Readability
- Controlled Detail

환경은 부드럽고 다채롭게 표현하며, 엔티티는 상대적으로 명확한 실루엣과 대비를 통해 환경으로부터 구분한다.

특정 군계에 종속되는 아트 스타일을 지양하고, 초원, 사막, 설원, 화산 등 서로 다른 환경에서도 동일한 시각적 정체성을 유지한다.

---

# 2. Pixel Density

## 2.1 공통 픽셀 밀도

모든 인게임 엔티티는 동일한 월드 공간 기준 픽셀 밀도를 사용한다.

| 항목 | 기준 |
|---|---|
| Pixels Per Unit | 32 PPU |
| 1 Pixel | 0.03125 Unity Unit |
| 16 Pixels | 0.5 Unity Unit |
| 32 Pixels | 1 Unity Unit |
| 64 Pixels | 2 Unity Units |
| Transform Scale | 기본 (1, 1, 1) |
| Pixel Shape | 정사각형 |

엔티티의 크기가 커지더라도 픽셀 자체의 크기를 확대하지 않는다.

대형 엔티티는 더 많은 픽셀을 사용하여 제작한다.

## 2.2 크기 표현 예시

| 실제 스프라이트 높이 | 월드 높이 |
|---:|---:|
| 16px | 0.5m |
| 24px | 0.75m |
| 32px | 1m |
| 40px | 1.25m |
| 48px | 1.5m |
| 64px | 2m |
| 96px | 3m |
| 128px | 4m |
| 192px | 6m |
| 256px | 8m |

※ 1 Unity Unit을 1m로 가정한 제작 기준이다.

※ 위 수치는 스프라이트 평면의 높이이며, 실제 화면상 높이는 카메라 및 Billboard 설정에 따라 달라질 수 있다.

---

# 3. Entity Resolution

## 3.1 엔티티별 권장 해상도

캔버스 크기는 투명 여백을 포함하며, 실제 엔티티의 크기와 구분한다.

| Entity | 권장 캔버스 | 실제 높이 |
|---|---|---|
| 초소형 생물 | 16×16px | 8~14px |
| 소형 몬스터 | 32×32px | 16~28px |
| 일반 몬스터 | 56×56px | 32~46px |
| Player | 56×56px | 40~46px |
| 일반 NPC | 56×56px | 36~46px |
| 대형 몬스터 | 96×96px | 64~80px |
| Elite Monster | 128×128px | 80~112px |
| Boss | 192×192px | 112~176px |
| Giant Boss | 256×256px 이상 | 176px 이상 |
| 일반 아이템 | 24×24px | 12~20px |
| 대형 아이템 | 32×32px | 20~28px |
| 삼면 코어 | 24×24px | 16~20px |
| 소형 무기 | 32×32px | 무기 형태에 따라 결정 |
| 일반 무기 | 48×48px | 무기 형태에 따라 결정 |
| 대형 무기 | 80×80px | 무기 형태에 따라 결정 |
| Projectile | 8~32px | 공격 종류에 따라 결정 |

해상도는 권장 규격이며, 엔티티의 실루엣이나 애니메이션에 따라 확장할 수 있다.

단, 모든 인게임 스프라이트의 PPU는 동일하게 유지한다.

---

# 4. Pixel Rendering Rules

## 4.1 기본 렌더링 규칙

| 항목 | 규칙 |
|---|---|
| Anti-Aliasing | 금지 |
| Gradient | 금지 |
| Dithering | 기본적으로 금지 |
| Subpixel Detail | 금지 |
| Texture Filtering | Point |
| Pixel Cluster | 적극적으로 사용 |
| Outline | 선택적 1px |
| Background | Transparent |
| Shading | 명확한 색상 단계 사용 |

고해상도 일러스트를 단순히 픽셀화한 형태를 지양한다.

처음부터 제한된 해상도를 기준으로 디자인하며, 적은 픽셀로 형태와 재질을 표현한다.

## 4.2 Pixel Cluster

동일하거나 유사한 색상의 픽셀을 덩어리로 구성하여 형태를 표현한다.

권장 사항:

- 넓은 색상 면적을 활용한다.
- 불필요한 단일 픽셀을 제거한다.
- 작은 장식보다 전체적인 실루엣을 우선한다.
- 명암의 경계를 명확하게 구분한다.
- 재질 표현에 필요한 디테일만 남긴다.

금지 사항:

- 무작위로 흩어진 노이즈 픽셀
- 지나치게 세밀한 장식
- 사진을 축소한 것과 같은 표현
- 부드럽게 이어지는 명암
- 불필요하게 복잡한 색상 변화

단, 눈동자, 작은 발광점, 불꽃, 입자 등 의도적인 단일 픽셀은 허용한다.

---

# 5. Color Palette

## 5.1 엔티티별 색상 제한

| Entity | 권장 색상 수 |
|---|---:|
| 초소형 엔티티 | 4~8 |
| 소형 몬스터 | 6~10 |
| 일반 몬스터 | 8~14 |
| Player Body | 12~16 |
| NPC | 10~16 |
| Elite Monster | 12~20 |
| Boss | 16~24 |
| Weapon | 6~12 |
| Item | 4~10 |
| Tri-Face Core | 8~14 |
| Pixel VFX | 3~8 |

투명색은 색상 수에 포함하지 않는다.

색상 제한은 기본 제작 목표이며, 가독성과 디자인을 위해 필요한 경우 확장할 수 있다.

## 5.2 Shading

기본적으로 3단계 명암을 사용한다.

- Highlight: 빛을 받는 영역
- Base Color: 기본 색상
- Shadow: 그림자 영역

필요한 경우 Deep Shadow 또는 Specular Highlight를 추가할 수 있다.

부드러운 그라디언트 대신 명확하게 구분된 색상 덩어리를 사용한다.

## 5.3 Outline

모든 엔티티에 검은색 외곽선을 강제하지 않는다.

- 기본 두께는 1px로 제한한다.
- 외곽선은 주변 색상보다 어두운 계열을 사용한다.
- 밝은 영역에서는 외곽선을 부분적으로 생략할 수 있다.
- 내부 외곽선은 형태 구분에 필요한 경우에만 사용한다.
- 완전한 검은색은 필요한 부분에 제한적으로 사용한다.

Selective Outline 방식을 기본으로 한다.

---

# 6. Perspective & Lighting

## 6.1 Perspective

기본 시점은 Quarter View 기반의 3/4 View로 설정한다.

- 정면과 측면의 일부가 동시에 보이도록 표현한다.
- 머리 윗면이 약간 드러나는 형태를 사용한다.
- 지나치게 높은 Top-Down 시점은 지양한다.
- 과도한 원근 왜곡을 사용하지 않는다.
- 엔티티의 발이 지면에 자연스럽게 닿도록 제작한다.

모든 엔티티는 동일한 카메라 기준으로 제작한다.

## 6.2 Lighting

기본 스프라이트 명암은 화면 기준 좌측 상단의 광원을 가정한다.

환경별 조명 변화는 Unity의 조명, 머티리얼, 셰이더 등을 통해 추가적으로 표현한다.

특정 군계의 환경광을 캐릭터 스프라이트에 직접 고정하여 그리지 않는다.

## 6.3 Shadow

엔티티의 접지감을 표현하기 위한 바닥 그림자는 별도로 관리한다.

- Sprite Body와 Ground Shadow를 분리한다.
- 그림자의 위치는 엔티티의 지면 위치를 기준으로 한다.
- 점프 및 부유 시 그림자 크기와 투명도를 조절한다.
- 캐릭터 스프라이트에 바닥 그림자를 포함하지 않는다.

---

# 7. Character Design

## 7.1 기본 비율

| 항목 | 기준 |
|---|---|
| Player Canvas | 56×56px |
| Player Height | 40~46px |
| 기본 등신 | 약 2~2.5등신 |
| Head | 실루엣과 정체성 강조 |
| Body | 단순하고 명확한 형태 |
| Face | 최소한의 픽셀 사용 |
| Accessories | 독립적인 스프라이트로 분리 |

일반적인 인간의 신체 비율을 그대로 사용하지 않는다.

작은 화면에서도 엔티티의 정체성, 행동, 상태를 쉽게 구분할 수 있도록 과장된 실루엣을 활용한다.

## 7.2 Player Identity

플레이어는 상위 차원에 존재하는 초월적 존재가 큐브 세계에 진입하기 위해 구현한 현현체이다.

디자인 특징:

- 인간과 유사하지만 완전히 인간적이지 않은 형태
- 잿빛과 어두운 회색 중심의 색상
- 살아 움직이는 그림자와 같은 비대칭 외투
- 자연적으로 존재하지 않는 한쪽 팔
- 외투에 가려진 나머지 팔
- 최소한의 얼굴 표현
- 물리적인 접촉 없이 사물을 조종하는 능력
- 캐릭터 주변에 부유하는 무기와 삼면 코어

플레이어는 일반적인 검사, 마법사, 암살자와 같은 직업군의 외형으로 제한되지 않는다.

---

# 8. Modular Entity System

## 8.1 Player Sprite Layers

플레이어의 구성 요소를 하나의 스프라이트에 통합하지 않는다.

| Layer | 구성 요소 |
|---|---|
| Body | 캐릭터 본체 |
| Weapon | 부유 무기 |
| Tri-Face Core | 부유하는 삼면 코어 |
| Transformation Parts | 군계 및 능력에 따른 변화 파츠 |
| Ground Shadow | 바닥 그림자 |
| VFX | 공격 및 상태 효과 |

각 레이어는 독립적인 Sprite Renderer 또는 별도의 렌더링 시스템으로 관리한다.

## 8.2 Weapon

플레이어는 무기를 직접 손에 쥐지 않는다.

- 무기는 플레이어 주변에 부유한다.
- 공격 시 무기가 독립적으로 이동한다.
- 캐릭터의 움직임과 무기의 움직임을 분리한다.
- 무기의 교체가 본체 애니메이션에 영향을 최소화하도록 설계한다.
- 무기와 캐릭터 사이의 공간을 명확하게 표현한다.
- 무기의 종류에 따라 부유 위치와 공격 궤적을 변경한다.

## 8.3 Tri-Face Core

삼면 코어는 플레이어의 핵심 장비이자 시각적 정체성이다.

- 캐릭터의 어깨 주변에 부유한다.
- 기본 프레임은 어두운 무채색 계열을 사용한다.
- 세 면은 각 군계의 색상과 특징을 반영한다.
- 군계 파츠의 교체에 따라 각 면의 외형이 변화한다.
- 공명 상태에 따라 발광 및 움직임이 변화한다.
- 캐릭터 본체보다 과도하게 밝거나 복잡하지 않도록 한다.

---

# 9. Biome Color Identity

모든 군계는 고유한 색상 정체성을 가진다.

아래 팔레트는 군계별 색상 방향을 설정하기 위한 예시이다.

| Biome | Primary Color | Secondary Color | Accent Color |
|---|---|---|---|
| Grassland | Green | Olive | Yellow |
| Forest | Deep Green | Brown | Mint |
| Desert | Sand | Ochre | Orange |
| Snowfield | Ice Blue | White | Lavender |
| Lake | Blue | Cyan | Teal |
| Mushroom | Purple | Magenta | Pink |
| Volcano | Charcoal | Red | Orange |
| Swamp | Olive | Dark Green | Lime |
| Crystal | Violet | Blue | Cyan |

군계별 몬스터, 아이템, 삼면 코어 파츠는 해당 군계의 색상 정체성을 공유한다.

단, 모든 엔티티를 동일한 색상으로 통일하지 않는다.

형태, 명도, 보조색을 활용하여 개별 엔티티를 구분한다.

---

# 10. Entity Readability

모든 엔티티는 실제 인게임 카메라 거리에서 식별 가능해야 한다.

## 10.1 Silhouette Priority

디자인 우선순위는 다음과 같다.

1. 전체 실루엣
2. 주요 신체 구조
3. 엔티티의 역할
4. 색상 정체성
5. 재질 및 명암
6. 세부 장식

색상을 제거하더라도 플레이어, 몬스터, 보스의 형태를 구분할 수 있어야 한다.

## 10.2 Environment Contrast

환경과 엔티티가 서로 섞이지 않도록 명도 및 채도 차이를 유지한다.

- 밝은 환경에서는 엔티티의 어두운 영역을 강조한다.
- 어두운 환경에서는 엔티티의 밝은 영역을 확보한다.
- 중요한 공격과 위험 요소는 환경보다 높은 가독성을 확보한다.
- 발광 효과는 중요한 상태와 행동을 전달하는 데 우선 사용한다.

## 10.3 Combat Readability

공격적인 엔티티는 행동과 공격 방향을 명확하게 전달해야 한다.

- 공격 전 준비 동작
- 공격 방향
- 공격 범위
- 피격 가능 영역
- 공격 후 회복 동작
- 특수 상태

시각적 화려함보다 전투 정보 전달을 우선한다.

---

# 11. Animation Rules

## 11.1 기본 프레임 규격

| Animation | 권장 프레임 수 | 권장 FPS |
|---|---:|---:|
| Idle | 4~6 | 6~8 |
| Walk | 6~8 | 8~12 |
| Run | 6~10 | 10~15 |
| Jump | 4~8 | 상태 기반 |
| Dash | 3~6 | 12~18 |
| Attack | 6~12 | 공격 타이밍 기반 |
| Hit | 2~4 | 10~15 |
| Death | 6~12 | 8~12 |
| Skill | 6~16 | 스킬 타이밍 기반 |
| Boss Attack | 8~24 | 공격 타이밍 기반 |

프레임 수와 FPS는 제작 권장값이며 실제 게임플레이 타이밍을 우선한다.

## 11.2 Animation Principles

- Anticipation
- Squash and Stretch
- Follow Through
- Overlapping Action
- Secondary Motion
- Smear Frame
- Impact Frame

제한된 프레임에서도 동작의 의도와 타격감이 명확하게 전달되어야 한다.

## 11.3 Pivot

모든 지상 엔티티의 기본 Pivot은 발이 지면과 만나는 지점으로 설정한다.

- Ground Entity: Bottom Center 기준
- Flying Entity: Center 또는 별도의 이동 기준점
- Weapon: 회전 중심에 맞는 Custom Pivot
- Projectile: Center 기준
- Tri-Face Core: Center 기준

동일한 애니메이션의 모든 프레임은 일관된 Pivot을 유지한다.

---

# 12. VFX Style

## 12.1 Pixel VFX

다음 효과는 픽셀 아트 스타일을 기본으로 한다.

- 공격 궤적
- 피격 효과
- 불꽃
- 얼음 파편
- 먼지
- 폭발
- 에너지 입자
- 군계 공명 효과
- 캐릭터의 현현 및 소멸 효과

픽셀 VFX 역시 기본적으로 엔티티와 동일한 픽셀 밀도를 유지한다.

## 12.2 Hybrid VFX

다음 효과는 Unity의 실시간 셰이더 및 Particle System을 활용할 수 있다.

- Bloom
- Distortion
- Screen Shake
- Dissolve
- Dynamic Lighting
- Environmental Fog
- Screen Space Effect
- World Space Trail

모든 효과를 픽셀 스프라이트로 제한하지 않는다.

픽셀 아트의 시각적 정체성을 유지하면서 3D 환경과 현대적인 게임필을 결합한다.

---

# 13. 3D Voxel Environment Integration

## 13.1 World Scale

| 항목 | 기준 |
|---|---:|
| 기본 월드 블록 | 1×1×1 Unity Unit |
| 엔티티 PPU | 32 |
| 기본 블록 한 변의 픽셀 환산 | 32px |
| 소형 복셀 디테일 | 1/8 Unit |
| 최소 권장 복셀 디테일 | 1/16 Unit |

기본 블록과 엔티티의 크기 관계를 일정하게 유지한다.

3D 환경의 기하학적 복셀 크기와 텍스처 해상도는 별도로 관리한다.

## 13.2 Environment Style

- 단순한 기하학적 형태
- 명확한 복셀 실루엣
- 부드러운 파스텔 계열 색상
- 군계별 고유한 색상 팔레트
- 제한된 표면 디테일
- 입체적인 조명과 그림자
- 디오라마와 같은 공간 구성

환경의 세부 묘사가 엔티티보다 과도하게 복잡해지지 않도록 한다.

---

# 14. Unity Import Settings

## 14.1 Sprite Import

| Property | Value |
|---|---|
| Texture Type | Sprite (2D and UI) |
| Sprite Mode | Single / Multiple |
| Pixels Per Unit | 32 |
| Mesh Type | Full Rect |
| Filter Mode | Point (No Filter) |
| Compression | None |
| Generate Mip Maps | Off |
| Wrap Mode | Clamp |
| Alpha Is Transparency | On |
| Non-Power of Two | None (설정 가능한 경우) |
| Transform Scale | (1, 1, 1) |

Max Size는 원본 이미지가 축소되지 않도록 설정한다.

## 14.2 Rendering

- Orthographic Camera를 기본으로 검토한다.
- 엔티티의 Billboard 방향을 통일한다.
- Sprite Atlas의 압축 및 필터링 설정을 원본과 일치시킨다.
- Sprite Atlas의 Padding을 확보하여 Texture Bleeding을 방지한다.
- Pivot 및 Sorting 기준을 통일한다.
- 3D 환경과 2D 엔티티 간의 Depth 관계를 유지한다.

## 14.3 Pixel Stability

3D 공간에서 2D 스프라이트를 렌더링하므로 카메라 이동, 회전, 줌에 따른 픽셀 떨림을 검증한다.

필요한 경우 다음 기술을 적용한다.

- Pixel Snapping
- Render Texture 기반 렌더링
- Integer Upscaling
- Billboard Shader
- Pixel-Perfect Rendering

Unity의 2D Pixel Perfect Camera 설정만으로 모든 3D 환경의 픽셀 안정성이 보장되는 것은 아니므로 별도의 렌더링 테스트를 진행한다.

---

# 15. Asset Naming Convention

## 15.1 기본 규칙

`[Category]_[Biome]_[Name]_[Action]_[Direction]_[Variant]`

해당하지 않는 항목은 생략할 수 있다.

## 15.2 Examples

| Asset | File Name |
|---|---|
| 플레이어 대기 | CHR_Player_Idle |
| 플레이어 달리기 | CHR_Player_Run |
| 초원 슬라임 | MON_Grassland_Slime_Idle |
| 설원 늑대 | MON_Snowfield_Wolf_Run |
| 사막 보스 | BOSS_Desert_Guardian_Attack01 |
| 대검 | WPN_Greatsword_01 |
| 설원 코어 파츠 | CORE_Snowfield_Mobility |
| 회복 아이템 | ITM_HealPotion_01 |
| 화염 이펙트 | VFX_Fire_Impact_01 |

## 15.3 File Format

- 원본 편집 파일: Aseprite (.aseprite) 또는 작업 툴 원본
- 인게임 스프라이트: PNG
- 애니메이션: Sprite Sheet
- 배경: Transparent
- Concept Art와 Production Asset은 별도 폴더로 관리

---

# 16. AI Asset Generation Rules

AI를 활용하여 에셋을 제작할 경우 모든 프롬프트에 공통 스타일 조건을 포함한다.

## Common Style Prompt

Game-ready low-resolution 2D pixel art sprite for CUBICOS, a stylized fantasy action roguelike combining 2D pixel entities with 3D voxel diorama environments.

Consistent pixel density based on 32 pixels per Unity unit, crisp square pixels, clean pixel clusters, strong readable silhouette, limited color palette, three-step shading, selective one-pixel outlines, quarter-view perspective, slightly elevated three-quarter camera angle, stylized proportions, minimal surface detail, transparent background.

Designed for gameplay readability at a small on-screen scale.

## Common Negative Prompt

High-resolution illustration, painterly rendering, smooth gradients, anti-aliasing, excessive dithering, realistic anatomy, excessive surface detail, noisy textures, inconsistent pixel sizes, subpixel details, vector art, smooth outlines, blurry pixels, photorealism, background scenery, baked ground shadow, UI, text, watermark.

## Generation Workflow

1. 엔티티의 콘셉트 및 역할 정의
2. 실제 픽셀 높이와 캔버스 규격 결정
3. 군계 팔레트 및 실루엣 설정
4. AI를 활용한 콘셉트 생성
5. 실제 픽셀 해상도로 재구성
6. Pixel Cluster 및 색상 정리
7. Pivot 및 애니메이션 제작
8. Unity Import
9. 실제 인게임 카메라에서 검증
10. 최종 에셋 등록

AI가 생성한 이미지는 최종 Production Asset으로 간주하지 않는다.

실제 해상도, 픽셀 밀도, 팔레트, 투명 배경 및 애니메이션 일관성을 반드시 검증한다.

---

# 17. Asset Quality Checklist

에셋 등록 전 다음 항목을 검증한다.

- [ ] 32 PPU 기준을 준수하는가?
- [ ] 실제 엔티티 크기가 적절한가?
- [ ] 픽셀 크기가 일관적인가?
- [ ] 불필요한 Anti-Aliasing이 없는가?
- [ ] 색상 수가 적절한가?
- [ ] Pixel Cluster가 명확한가?
- [ ] 실루엣만으로 엔티티를 구분할 수 있는가?
- [ ] Quarter View 시점이 일관적인가?
- [ ] 다른 군계에서도 가독성이 유지되는가?
- [ ] 실제 인게임 카메라에서 식별 가능한가?
- [ ] Pivot이 올바르게 설정되었는가?
- [ ] 배경이 투명한가?
- [ ] 애니메이션 프레임 간 크기가 일관적인가?
- [ ] 무기 및 장비 레이어가 적절히 분리되었는가?
- [ ] 파일 명명 규칙을 준수하는가?
- [ ] 카메라 이동 시 픽셀 떨림이 허용 가능한 수준인가?

---

# 18. Core Art Principles

CUBICOS의 모든 아트 에셋은 다음 다섯 가지 원칙을 우선한다.

**01. Consistency**

모든 엔티티는 동일한 픽셀 밀도와 시각적 표현 규칙을 공유한다.

**02. Readability**

작은 화면에서도 엔티티의 정체성과 행동을 쉽게 파악할 수 있어야 한다.

**03. Modularity**

캐릭터, 무기, 장비, 이펙트를 분리하여 확장 가능한 구조를 유지한다.

**04. Identity**

각 엔티티와 군계는 고유한 실루엣과 색상 정체성을 가진다.

**05. Harmony**

2D 픽셀 엔티티와 3D 복셀 환경이 서로 다른 표현 방식을 사용하면서도 하나의 세계처럼 느껴져야 한다.
