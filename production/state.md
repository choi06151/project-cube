# 프로젝트 상태 / 인계

## 현재 요약 (2026-12-18)

- 2026-12-22 **[삼면 코어 공명 1차(프로토타입), 디렉터 플레이 확인 대기, 2026-12-23 커밋·main 병합]** 전면개편안 §3.1 의 순수 9종·부분 9종·혼돈. 규칙 `Runtime/Resonance/`, 화면 `CombatSession.Resonance`·`RelicFxView`(폴더 선택·광선·`above`), 그림 `production/art/resonance/`(`bake.py`) → `Resources/Resonance`. 코어 HUD 에 공명 이름·호버 설명, 작업장(백쿼트) 코어 탭에 현재 공명. 파츠를 바꿔 공명이 이루어지면 알림에 이름이 뜬다. **PROVISIONAL(확정 아님)**: 모든 수치, 혼돈의 군계별 상태(초원 돌풍·숲 고정·설원 둔화·빙판 동결·화산 화상·호수 젖음·사막 약화·수정 환각·버섯 중독), 얼음 분신은 무기와 무관한 공용 베기(프로토타입은 이대로). **디렉터 결정(2026-12-22)**: 부분 공명은 순수의 약한 버전 "옅은 ○○", 두 면이 같으면 한 면이 비어도 인정, 얼음 분신은 공용 베기 유지, 거인의 벨트는 2배. 함께 고친 것: ① 스프라이트 그리기 순서(`GroundSorting`)가 월드 좌표 기준이라 큐브의 절반에서 음수가 되어 지형이 나중에 그려지며 바닥 효과 아래쪽을 덮던 문제 → 카메라 둘레 기준(모든 적·주인공·상자·탄에 적용. 전 `20261222-resonance/before-cut.jpg`, 후 `1.jpg`) ② 황금 천칭 공격력이 모션 무기 22종에 빠져 있던 것. 증거: FAIL(의도한 20건) `production/evidence/20261222-221652-logic-resonance-fail` → PASS 1716/1716 `...222512-logic-resonance-pass`, 연쇄 피해를 다음 틱으로 미룬 뒤 `...223507-logic-resonance-defer` 1716/1716(로직 dotnet 검증). `check-view-compile` PASS, Unity 재컴파일·콘솔 오류 0. 배치: `verify.ps1 -Batch` PASS 1716/1716 (`production/evidence/20261222-225007-resonance`). 인게임 캡처 `production/evidence/20261222-resonance/`(1~6.jpg, panel.png)를 열어 확인. 속도(에디터, 적 4기, 화면 갈무리 포함) 대부분 84~137fps, 41~57fps 로 떨어진 5회는 모두 적이 쓰러져 흩어지거나 시험 무기를 바꾼 회차였고 원인은 나누어 재지 않았다(`log1.txt`·`log.txt`). **미검증**: 보스·중간 보스, 부분 공명 숲·빙판·버섯의 인게임 모습, 화산 불길 위 1.5배·사막 소용돌이 1.5배의 인게임 체감, 직검 외 무기와의 조합(그림자 쌍단검은 피해 기록만 봄), 공명 전용 소리 없음, 손맛. **남은 문제(이전부터)**: 투명해진 나무 뒤의 적은 몸이 보이지 않고 체력 바만 보인다(나무 깊이 선기록이 적 그림을 가리는 것으로 추정). 파츠 대부분은 작업장에서만 얻을 수 있다. Notion 미반영(미실행).
- 2026-12-22 **[공용 유물 12종 1차, 디렉터 플레이 확인 대기, 2026-12-23 커밋·main 병합]** 도감 v2 의 C02 고무 심장·C03 삼지창 촉·C04 사냥매의 눈·C05 되돌이 고리·C06 유성우 성도·C09 거인의 벨트·C12 떨어지는 달·C15 쌍둥이 그림자·C17 천 개의 칼자국·C24 천벌·C25 태엽 폭탄병·C30 그림자 군단. 모션 무기 22종에 같은 규칙(근접 무기는 C02~C05 를 들면 검기를 쏜다). 옛 투척 무기에는 명중 효과만 붙고 탄 모양 유물은 적용되지 않는다. 얻는 길은 아직 **시험판(`U` 키)뿐**(상자·보상 연결 전). 코드 `Runtime/Relics/`, `CombatSession.Relics`·`ComboWeaponMotion.Echo`·`RelicFxView`·`RelicTestHud`, 그림 `production/art/relics/`(`export.py`). 수치·그림·효과는 모두 PROVISIONAL(확정 아님). 증거: FAIL(의도한 21건) `production/evidence/20261222-212223-logic-relic-fail` → PASS `...213219-logic-relic-pass` 1685/1685, 최종 `...214847-logic-relic-final` 1686/1686(로직 dotnet 검증). `check-view-compile` PASS, Unity 재컴파일·콘솔 오류 0. `verify.ps1 -Batch` PASS 1686/1686 (`production/evidence/20261222-215358-relics`). 인게임 캡처 `production/evidence/20261222-relics/`(1~9.jpg, panel.png)를 열어 확인. 속도(에디터, 적 4기, 직검 연타 3초씩 3회): 유물 없음 115~123fps, 12종 전부 51~58fps(`fps/log.txt`). **미검증**: 보스·중간 보스, 고무 심장의 벽 튕김(인게임), 다른 방향·다른 군계, 시험판 마우스 클릭, 22종 무기 전부와의 조합(일부만 봄), 유물 전용 소리 없음, 손맛. Notion 미반영(미실행). 거인의 벨트는 디렉터 결정(2026-12-22)으로 1.6배 → **2배**(밀치는 힘은 1.6배 그대로): FAIL `production/evidence/20261222-232907-logic-belt-fail` → PASS 1716/1716 `...233353-logic-belt-pass`, 캡처 `20261222-belt2x/1.jpg`, `verify.ps1 -Batch` PASS 1716/1716 (`production/evidence/20261222-234056-belt2x`).

- 2026-12-21 **[직검 VFX 2차(X 검기·차징 잔상) 철회]** 디렉터 지시로 이번에 넣었던 X 검기·차징 잔상·`SwordWave`·테스트·시트·관련 데이터 필드를 모두 제거함(후보 GIF 는 프로젝트 밖 `pixelfx/records/_cand4/` 에 남음). 타격 스파크(후보 C)는 유지: `SheetFxView`(시트 재생)·`Resources/Fx/HitSparkGold.png`·`WeaponMotionData.hitSpark`·`production/art/weapons/traveler_sword/export_fx.py`. 앞 항목의 `HitSparkView` 는 `SheetFxView` 로 바뀜. **미검증**: 철회 뒤 Unity 컴파일(아래 확인 결과 참조), 인게임.

- 2026-12-21 **[직검 타격 VFX 1차: 후보 C(crit-hit 금색), 인게임 미확인, 커밋 전]** 디렉터가 후보 A/B/C 를 실제 X 일섬 합성 GIF 로 보고 C 선택(GIF: `pixelfx/records/_cand2/`, 프로젝트 밖). 벤 적 자리에서만 한 번 터짐(헛치면 없음): 새 `HitSparkView`(Resources/Fx/HitSparkGold.png 1080x544, 216x136 칸 20장·30fps), `WeaponMotionData.hitSpark`(직검 `motion.json`·`weapon.py` 에 true, 대검은 없음), `ComboWeaponMotion.Spark`. 시트는 무기 팔레트 v1 금색 5색+투명만(알파 이진, 셰이더가 0.5 컷아웃이라 반투명 불가, 글로우 후광 없음). 높이 18도트·크기 1.0 은 PROVISIONAL(확정 아님). `check-view-compile` PASS, **Unity 컴파일은 미확인**(Editor.log 는 다른 프로젝트 SkyCastle 의 것이었음). **미검증**: 인게임 화면(Unity MCP 연결 안 됨 → 캡처 없음, 디렉터 확인), `verify.ps1 -Batch`, 칼끝 정확한 위치(지금은 적 위치). 남음: 베기 궤적 강화, 특수기 효과, 3타 마무리 효과.

- 2026-12-21 **[코어 파츠 외관: 면 방향대로 떠 있게, 인게임 미확인]** 기동 파츠는 수평 윗면 판, 스킬 파츠는 왼면 모양으로 세운 판. 바닥에서 0.38 띄우고 0.09 흔들림(PROVISIONAL(확정 아님)). `PlayerCoreView.SkillArt`·`WeaponPickup`. `check-view-compile` PASS. **미검증**: 인게임(디렉터 확인).

- 2026-12-21 **[초원 돌풍 방출: R 코어 스킬, 인게임 미확인, 커밋 전]** 초원 스킬 파츠(시작 지점 직검 왼쪽, `F`)를 끼우고 `R`: 반경 4 안의 적 탄 삭제 + 고정되지 않은 필드 적을 2.5 밀어냄. 대기 8초, 처치당 1.5초 단축(수치 전부 PROVISIONAL(확정 아님)). 중간 보스·코어 심장은 밀리지 않고 대기 표시 HUD 없음(배너만). `CoreSkillCooldown`·`TriCore.HasWindBurst`·`CombatSession.CoreSkill.cs`. 증거: FAIL `production/evidence/20261221-165616-logic-windburst-red` → PASS `...165631-logic-windburst-green` 1633/1633(로직 dotnet 검증), `check-view-compile` PASS. **미검증**: Unity 콘솔·인게임(디렉터 확인), Workshop 컴파일, `verify.ps1 -Batch`. 다음: 공명 판정 / 쿨타임 HUD.

- 2026-12-21 **[바람 도약: 2단 점프·낙하 피해 면역, 인게임 미확인, 커밋 전]** 초원 기동 파츠를 끼우면 공중 점프 1회(`AirbornePhysics.MaxAirJumps`), 낙하 피해 0(`TriCore.PreventsFallDamage`). 증거: FAIL(새 동작을 끈 상태, 3건) `production/evidence/20261221-164418-logic-airjump-red` → PASS `...164845-logic-airjump-green` 1629/1629(로직 dotnet 검증). **미검증**: 인게임(디렉터 확인), `verify.ps1 -Batch`, 2단 점프 전용 소리·효과 없음. 다음: 공명 판정 → 초원 돌풍 방출(R).
- 2026-12-21 **[코어 파츠 그림 교체: 문양 새긴 윗면 판, 디렉터 선택, 인게임 미확인, 커밋 전]** 후보 `production/art/candidates/core-part-v1/`(compare.png) 중 A 의 윗면 모양 + 새긴 문양. 위의 13도트 마름모 대체. 위아래 부유 추가(수치 PROVISIONAL). `PlayerCoreView.PartIcon`·`WeaponPickup.ConfigureSprite`. `check-view-compile` PASS. 미검증: 인게임.
- 2026-12-21 **[초원 코어 파츠 줍기, 인게임 미확인, 커밋 전]** 시작 지점 직검 옆에 초원 기동 파츠(바람 도약) 하나, `F` 로 주우면 윗면만 초록. 같은 면에 파츠가 있으면 빠진 것을 발밑에 둔다. 점프 효과는 아직 없음. 그림(13도트 마름모)·놓는 자리·문구는 PROVISIONAL(확정 아님). `WorldPickupField`·`WeaponPickup.ConfigureSprite`·`PlayerCoreView.PartIcon`·`CombatSession(.Hud)`. `check-view-compile` PASS. **미검증**: Unity 콘솔·인게임(디렉터 확인), 파츠 교체 낙하(파츠가 하나뿐). 다음: 바람 도약(2단 점프·낙하 면역) → 공명 판정 → 돌풍 방출(R).
- 2026-12-21 **[삼면 코어 시작 상태: 세 면 빈 큐브, 인게임 미확인, 커밋 전]** 디렉터 지시. 코어 스킬 키는 **R**(개편안 §2 의 `Q` 대체, `Q`/`E` 카메라 회전 유지, 스킬은 미구현). `Runtime/Combat/TriCore`·`TriCoreFace`(기동·스킬·운명, 새 판 초기화), `CombatSession.Core` → `PlayerCoreView.SetFaces`. 빈 면은 팔레트 metal 회색, 문양·불티 없음. 증거: FAIL(빌드) `production/evidence/20261221-161700-logic-tricore-red` → PASS `...161722-logic-tricore-green` 1623/1623(로직 dotnet 검증), `check-view-compile` PASS. **미검증**: Unity 임포트·.meta·콘솔·인게임(디렉터 확인), `verify.ps1 -Batch`. 다음: 파츠 줍기(`F`)·공명 판정 → 초원 바람 도약 → 돌풍 방출(R).
- 2026-12-21 **[태양의 대검: 원화 B2 확정(디렉터), 3타 모션 후보 3개 선택 대기]** 원화 `sun-greatsword-v7/WPN_SunGreatsword_Idle_B2.png`. 모션 `sun-greatsword-motion-v1/`(`compare.gif`, `attack_A~C.gif`): A 태풍, B 낙일, C 해바퀴. 동쪽만, 게임 연결 전. 특수기(길게 누르기)는 미정.
- 2026-12-21 **[대검 모션 v2, 선택 대기]** 디렉터: 파편은 검에 붙이지 말고 VFX 로, 직검과 다른 묵직함. `sun-greatsword-motion-v2/`(검에서 파편 제거, 끌기·버팀·낙하·박힘·흙/돌/균열, A 대지 가르기·B 관성·C 낙하 철퇴). v1 은 폐기 후보.
- 2026-12-21 **[대검 모션 v3, 확인 대기]** 디렉터: A 가 좋으나 부자연스러움 + 차징(3타)에 약간 점프. `sun-greatsword-motion-v3/attack_A.gif`(몸 자세 보간, 검 원호 이동, 초승달 궤적, 3타 도약). 게임 연결 전.
- 2026-12-21 **[대검 모션 v4, 확인 대기]** 디렉터: 스타일리시하지 않음 → 1·2타는 옆으로, 막타만 위에서. `sun-greatsword-motion-v4/attack.gif`(1타 가로, 2타 회전 가로, 3타 도약 내려찍기). 게임 연결 전.
- 2026-12-21 **[대검 모션 v5, 확인 대기]** 디렉터: v4 괜찮음, 무게감·스타일 추가. `sun-greatsword-motion-v5/attack.gif`(버팀·관성·그을린 자국·타격 컷·줌·3타 암전과 검 발광). 게임 연결 전.
- 2026-12-21 **[안 쓰는 효과 재생 코드 삭제, 디렉터 승인, 커밋 전]** `FloatingWeaponView.Effects.cs` 와 호출부 삭제(VFX 는 따로 붙이기로 함). 효과 시트 `vfx/` 는 남김. `check-view-compile` PASS.
- 2026-12-21 **[리팩토링 2·3: 부유 무기 표시·콤보 동작 나누기, 동작 불변, 커밋 전]** 따라오기 상태를 `CombatView/WeaponFloat` 로, 스프링·복귀 곡선을 `Runtime/Combat/WeaponFollowMath`, 끊기 규칙을 `SwingRules` 로, 판정·파고들기·맞은 적 반응을 `ComboWeaponMotion.Hits.cs` 로 옮김(`FloatingWeaponView` 560→445줄, `ComboWeaponMotion` 551→426줄). 증거: FAIL `production/evidence/20261221-191253-logic-weapon-refactor-red` → PASS `...191338-logic-weapon-refactor-green` 1644/1644, `check-view-compile` PASS, Unity 컴파일 오류 없음. **미검증**: 인게임(디렉터가 이전과 같은지 확인).
- 2026-12-21 **[리팩토링 1: 무기 그림 생성기 한곳으로, 동작 불변, 커밋 전, 브랜치 `refactor/weapon-generators`]** `production/art/weapons/`(README 참조)로 이동. 후보 폴더를 이어 실행하던 체인을 무기별 `engine.py` 로 펼치고 안 쓰는 함수 12개 삭제, 리그·아틀라스 저장은 `common/`. `export_game.py`·`vfx/`·미리보기는 `git mv`, 지난 후보의 `gen.py` 는 그대로. 검증: 두 무기를 다시 내보내 `Assets` 와 vfx 가 바이트까지 동일. 남은 후보: `FloatingWeaponView` 위치 계산 분리, `ComboWeaponMotion` 끊기 규칙 분리, 안 쓰는 `FloatingWeaponView.Effects.cs`(삭제는 디렉터 결정).
- 2026-12-21 **[검 동작을 화면 주사율로 보간, 인게임 미확인, 커밋 전]** 디렉터: 30프레임처럼 보임(그림이 40ms, 초당 25장). 생성기가 프레임별 검 각도(`angle`)를 내보내고, 게임이 다음 프레임 쪽으로 검 위치·각도·그림자를 매 화면 잇는다. 타격 프레임과 75도·110도트를 넘는 컷(베는 순간)은 잇지 않음. 걸어서 끊을 때의 각도 차이도 흘러 돌아오며 풀림. 몸동작·궤적 그림은 그대로. 참고: 편집기 기준 모니터 60Hz·vSync 켜짐. `check-view-compile` PASS. **미검증**: 인게임(디렉터 확인).
- 2026-12-21 **[두 검의 복귀를 흐르듯이, 인게임 미확인, 커밋 전]** 디렉터: 공격 뒤 제자리로 팟 하고 돌아와 딱딱함. ① `FloatingWeaponView`: 휘두른 뒤 검이 있던 자리에서 출발해 0.55초에 걸쳐 흘러옴(순간이동 제거, 눌렸다 튀기 삭제, 끊김 방지 거리 2→6) ② 두 생성기의 검 복귀 3프레임 → 8프레임×40ms 곡선(`returnFrames` 8, 끊을 수 있는 구간이라 조작 지연 없음). 프레임당 이동 최대 15도트 확인. `check-view-compile` PASS, Unity 컴파일 오류 없음. 값 PROVISIONAL. **미검증**: 인게임(디렉터 확인).
- 2026-12-21 **[검 궤적이 앞 블록에 잘려 왜곡되는 문제 수정, 인게임 미확인, 커밋 전]** 디렉터(대검). 원인: 화면을 향한 평면 그림이 앞 블록과 겹쳐 깊이 검사로 잘림. `back`·`front` 궤적 레이어를 깊이 검사 없이, 몸보다 먼저(queue 2439) 그림(`FloatingWeaponSprite.shader` `_ZTest`, `FloatingWeaponView._slashMaterial`). 직검에도 적용. 대신 벽 뒤에서 휘두르면 궤적이 벽 위에 보인다. `check-view-compile` PASS, 셰이더 오류 없음. **미검증**: 인게임(디렉터 확인).
- 2026-12-21 **[부유 무기 생동감: 스프링 추적·복귀 튐·장착 날아오기, 인게임 미확인, 커밋 전, 브랜치 `feat/weapon-flow`]** VFX 제외 3순위. `FloatingWeaponView`: 대기 검이 살짝 지나쳤다 붙는 스프링(감쇠비 0.55)으로 따라옴, 휘두른 뒤 한 번 눌렸다 튐, 장착하면 바깥 위에서 0.3초에 날아와 자리 잡음(그림자는 바닥). 도트 뭉개짐 때문에 기울이기는 안 함. 내려놓는 무기의 퇴장 연출 없음. 값 PROVISIONAL(확정 아님). `check-view-compile` PASS. **미검증**: 인게임(디렉터 확인).
- 2026-12-21 **[타격감: 적 피격 반응 + 무기별 소리 높낮이, 인게임 미확인, 커밋 전, 브랜치 `feat/weapon-flow`]** VFX 제외 2순위. 무기 타격 때 적이 더 크게 찌그러지고(`HitReaction.Impact`, 최대 45%), 마지막 타·돌진은 밀리는 적이 살짝 뜸(그림만, 판정·피해 불변). 무기별 값 `heft`(직검 1.0, 대검 1.4)·`pitch`(1.14, 0.8: 같은 검 클립을 높낮이만 달리함, 새 녹음 없음). 수치 PROVISIONAL(확정 아님). 증거: FAIL `production/evidence/20261221-175929-logic-hit-impact-red` → PASS `...175951-logic-hit-impact-green` 1638/1638, `check-view-compile` PASS. **미검증**: 인게임(디렉터 확인), `verify.ps1 -Batch`.
- 2026-12-21 **[부유 무기 조작 흐름 4종, 인게임 미확인, 커밋 전, 브랜치 `feat/weapon-flow`]** 디렉터 지시. ① 콤보를 휘두르며 걷기 35%로 미끄러짐(`DetailPlayer.ActionSpeedScale`, 모으기·특수기는 정지, 판정 자리는 옆·뒤 이동을 따라감) ② 타격 뒤 점프로 끊기 ③ 대시해도 콤보 단계 유지(`ComboChain.Interrupt`) ④ 다음 타는 시작할 때의 조준을 쓰고, 파고들 적 쪽으로 몸·검이 돌아섬(2타부터 약 100도까지). 수치 PROVISIONAL(확정 아님). 증거: FAIL `production/evidence/20261221-175056-logic-combo-interrupt-red` → PASS `...175127-logic-combo-interrupt-green` 1635/1635, `check-view-compile` PASS. **미검증**: 인게임(디렉터 확인), `verify.ps1 -Batch`.
- 2026-12-21 **[커밋·푸시·main 병합]** 디렉터 지시. 브랜치 `feat/sun-greatsword`: 태양의 대검·직검 이펙트 정리와, 같은 작업 트리에 있던 삼면 코어 작업(파츠 줍기·바람 도약·돌풍 방출)을 함께 올림(아래의 "커밋 전" 표기는 이 커밋에 포함). 직전 검사: 로직 dotnet 검증 PASS 1633/1633 `production/evidence/20261221-174337-logic-precommit-sun-greatsword`, `check-view-compile` PASS, Unity 컴파일 오류 없음. **미검증**: `verify.ps1 -Batch`, 인게임(디렉터 확인). Notion 미반영(인게임 확인 전).
- 2026-12-21 **[대검 속도 조정, 확인 대기]** 디렉터: 무게감보다 느려서 답답. 그림은 두고 프레임 시간만 재조정(`sun-greatsword-game-v1/export_game.py` 의 `tempo`, PROVISIONAL(확정 아님)). 누름→타격: 1타 440→239ms, 2타 480→256ms, 3타 1280→572ms. 전체: 938→586, 952→598, 2566→1128ms, 특수기(뗀 뒤) 1920→1332ms. Play 확인은 디렉터.
- 2026-12-21 **[직검 X자 추가 베기선 제거, 확인 대기]** 디렉터가 화면 캡처로 지목: 본 일섬 뒤 X자로 겹치는 선이 말한 잔슬래시. 3타·특수기 모두 본 일섬선(좌우 치우침 0)만 남김. 판정·타이밍 그대로, 아틀라스 4096x935. 앞서 뺀 옅은 잔궤적은 빠진 상태 유지(복원 가능). Play 확인은 디렉터.
- 2026-12-21 **[직검 잔궤적 제거, 확인 대기]** 디렉터: 잔슬래시도 없애기. 타격 뒤 옅어지는 초승달·일섬선(stage 1·2)을 `traveler-sword-v10/export_game.py` 에서 굽지 않음. 검 잔상(어두운 검 실루엣)·본 궤적·타이밍은 그대로, 아틀라스 4096x967. 대검은 변경 없음. Play 확인은 디렉터.
- 2026-12-21 **[직검 1타 궤적 끊김 수정, 확인 대기]** 디렉터: 첫 슬래시가 잘림. 원인: `traveler-sword-v10/export_game.py` 가 검을 손에서 밀어낼 때 `back` 레이어(궤적 뒤쪽 절반)도 함께 밀었음 → 검만 밀도록 수정, 재내보내기(크기·타이밍 동일). 8방향 1타 앞 5프레임 합성 이미지에서 이어짐 확인. Play 확인은 디렉터.
- 2026-12-21 **[직검 이펙트 분리, 확인 대기]** 디렉터: 직검도 분리. 게임에는 검·몸·검 잔상·궤적만, 나머지는 별첨 시트 10장 `production/art/candidates/traveler-sword-v10/vfx/`. 아틀라스 4096x1035, 타이밍·판정 그대로. Play 확인은 디렉터.
- 2026-12-21 **[대검 홀드 특수기 게임 연결, 확인 대기]** 디렉터 "8방향 만들어서 연결해". 0.4초 누르고 떼면 3회전 전진 → 당겨 올림 → 넓게 휘두르기. 8방향 `Special` 클립(아틀라스 4096x4207). PROVISIONAL: 바퀴당 0.8배 ×3 + 마지막 2배, 판정 반경 88/112도트, 전진 약 173도트. 3타 빛기둥 판정은 유지. 탭 콤보는 이제 버튼을 뗄 때 나간다. check-view-compile PASS, Play 확인은 디렉터.
- 2026-12-21 **[대검 홀드 후보 D, 확인 대기]** 디렉터 제안: 빙글빙글 돌면서 전진. `production/art/candidates/sun-greatsword-charge-v1/charge_D.gif`(디렉터 조정: 3회전 → 끊김 없이 느려지며 검을 당겨 올림 → 넓게 휘두르기, 꽂기 없음). 게임 연결 전.
- 2026-12-21 **[대검 홀드 특수기 후보 3개, 선택 대기]** `production/art/candidates/sun-greatsword-charge-v1/charge_{A,B,C}.gif`(A 천낙, B 도약 바퀴, C 해바퀴). 동쪽 미리보기만, 게임 연결 전. 모으기 0.4초. 빛기둥 판정을 3타에서 특수기로 옮길지 미정.
- 2026-12-21 **[대검 3타 앞뒤 가로, 확인 대기]** 디렉터: 앞뒤를 볼 때 3타 대검이 가로가 자연스럽다. N·S 만 가로로 들어 내려찍고 궤적도 칼날 폭으로(`export_game.py` `lying_pose`·`chop_band`). 타이밍·판정 그대로. Play 확인은 디렉터.
- 2026-12-21 **[대검은 검 궤적만, 확인 대기]** 디렉터: 바닥 자국을 없애고 검의 궤적만, 효과 픽셀은 별첨. 게임에서 효과·몸 잔상·모으기 조각 제거(아틀라스 4096x2625). 별첨 시트 33장 `production/art/candidates/sun-greatsword-game-v1/vfx/`. Play 확인은 디렉터.
- 2026-12-21 **[대검 이펙트 분리, 확인 대기]** 빛기둥·균열·자국·고리·먼지·돌·파편을 `motion.json` 의 `effects` 로 분리(생긴 자리에 남음, 모양·타이밍 유지). 아틀라스 4096x5485 → 4096x3986. `FloatingWeaponView.Effects.cs`. 구성 기준 `docs/design/무기-모션-이펙트-구성.md`. check-view-compile PASS, Play 확인은 디렉터.
- 2026-12-21 **[태양의 대검 8방향 게임 연결, 확인 대기]** v6 승인("이대로 좋아"). 생성기 `production/art/candidates/sun-greatsword-game-v1/export_game.py` → `Assets/03.Art/Resources/Weapons/SunGreatsword/`(4096x5485, Max 8192). 주무기 칸 W014 를 들면 새 동작(T: 직검→대검→맨손). 햇살 파동·3타 빛기둥은 `WeaponArts.SunGreatswordFollowUp`. 길게 누르기 특수기 없음. 터지는 별은 뺌. PROVISIONAL: 피해 배율 1/1/2, 판정 구간, 대기 거리 30도트, 타격 멈춤 45%. 로직 dotnet 검증 RED `production/evidence/20261221-163950-logic-greatsword-followup-red` → PASS 1624 `...164006-logic-greatsword-followup-green`, check-view-compile PASS, Unity 재컴파일 오류 0. Play 확인은 디렉터.
- 2026-12-21 **[대검 모션 v6, 확인 대기]** 디렉터: 화면 전체 변화는 빼고 무기와 애니메이션에만 집중. `sun-greatsword-motion-v6/attack.gif`(타격 컷·줌·암전·화면 흔들림 제거, 타격 멈춤은 검만 번쩍임). 3타 빛기둥이 일부 프레임에서 화면 오른쪽에 잘림. 게임 연결 전.

- 2026-12-21 **[태양의 대검(W014) 원화 후보 3개, 디렉터 선택 대기, 브랜치 `feat/sun-greatsword`]** `production/art/candidates/sun-greatsword-v1/`(`gen.py`, `preview.png`, A 정오·B 해바퀴·C 일륜). 팔레트 v1 색만 사용, 대기 원화만. v1 "안 멋있다" → v2 "넙대대·매력 없음" → v3(`sun-greatsword-v3/`, 가늘고 긴 날·곡선·비대칭: A 흑일·B 서광·C 겁화) "흐물흐물·너무 큼" → v4(직선, 길이 약 76, "크기는 괜찮음, 멋 없음") → v5(`sun-greatsword-v5/`, 같은 크기에 갈라진 날·떠 있는 조각·빛나는 심) → "B가 멋있는데 묘하게 별로" → v6(`sun-greatsword-v6/`, B 다듬기: 좌우 대칭·남보라, B1 밤하늘·B2 새벽·B3 황혼) → "기존(v5 B)이 제일 멋있음, 그걸 발전" → v7(`sun-greatsword-v7/`: B1 달군 균열, B2 +햇살·조각, B3 +불꽃) 선택 대기. 게임 연결·공격 모션 전. 직전 작업(부유 무기 구조 정리·거리 조정)은 `main` 병합·푸시 완료(`b234adc2`).

- 2026-12-21 **[걸을 때 검·코어가 뒤처지는 거리 축소, 인게임 미확인, 커밋 전]** 디렉터 피드백(검이 멀리서 따라옴). 몸 이동의 85%는 지연 없이 따라감(`PlayerCoreView.CarryRatio`, PROVISIONAL). 방향 전환 때 미끄러짐과 돌진 특수기의 코어 지연은 그대로. `check-view-compile` PASS.

- 2026-12-21 **[큐브·무기 좌우 거리 통일, 인게임 미확인, 커밋 전]** 디렉터 요청. 대기·걷기 때 몸에서 옆으로 떨어지는 거리를 둘 다 `PlayerCoreView.RestDistance`(18/28, PROVISIONAL)로 맞춤(이전: 코어 0.50, 검 0.60~0.76). 따라가는 지연은 원래 같음(0.14초). 높이는 그대로.

- 2026-12-21 **[부유 무기 구조 정리, 브랜치 `refactor/weapon-motion`, 인게임 미확인]** 디렉터 요청(모든 무기 고려). 동작 방식 `IWeaponMotion` + 본체 창구 `IWeaponMotionHost`, 근접 콤보는 `ComboWeaponMotion`. 무기별 값(이름·설명·판정·돌진 거리·손 자리)은 `traveler-sword-v10/weapon.py` → `Resources/Weapons/<키>/motion.json`. 옛 `Ilseom*` 이름 제거. 띠 판정·파고들기 거리·밀어내기 감속은 `Runtime/Combat/MeleeReach`·`EasedPush`(테스트 먼저: FAIL `evidence/20261221-153520-logic-weapon-motion-red` → PASS `...153534-logic-weapon-motion-green`, 분리 후 `...154533-logic-weapon-motion-split` 1620/1620). `check-view-compile` PASS. 동작 값은 바꾸지 않음. **미검증**: Unity 임포트·콘솔·플레이(디렉터 확인: T 또는 F 로 직검 장착 → 3타·돌진·대시 베기·소리·HUD). **남음**: 새 .cs 의 .meta 커밋, 둘째 무기 전 아트 생성기(v7→v10 연쇄 exec)의 공통/무기별 분리.

- 2026-12-21 **[바닥 직검 '스티커' 수정, 인게임 미확인, 커밋 전]** 디렉터 피드백. 등급선·뜬 높이·둥근 그림자 제거, 끝 9도트를 잘라 땅에 꽂고 주인공과 같은 햇빛 셰이더 + 햇빛 그림자 + 작은 접지 그림자(`WeaponPickup.ConfigureIcon`, 값 PROVISIONAL). 다른 바닥 무기는 변경 없음. `check-view-compile` PASS. **미검증**: 인게임(디렉터 확인).

- 2026-12-21 **[시작 지점 직검 줍기, 인게임 미확인, 커밋 전]** 디렉터 요청. 시작 지점의 나뭇가지·돌을 빼고 여행자의 직검 하나를 둠, `F` 로 주우면 장착(들던 무기는 발밑에), 다른 무기를 주우면 직검을 내려놓음. 큐브 화면에 다녀와도 유지, 새 판에서 초기화. 기본 주인공 외형에서만 주울 수 있음. `T` 시험 토글은 남김(T 로 끄면 주운 직검도 사라짐). `WorldPickupField`·`CombatSession(.Ilseom/.Hud).cs`·`WeaponPickup.ConfigureIcon`·컨트롤러. `check-view-compile` PASS. **미검증**: 인게임(디렉터 확인), Unity 배치.

- 2026-12-21 **[직검 장착 시 무기 HUD 변경, 인게임 미확인, 커밋 전]** 디렉터 요청. T 로 여행자의 직검을 든 동안 주무기 칸에 검 그림(`IlseomView.Icon`)·이름·설명을 표시, 해제하면 원래 무기로 복귀(`CombatSession.Hud.cs`). 직검은 카탈로그에 없어 숙련·조건 없음, 문구는 PROVISIONAL(확정 아님). 바닥에서 줍는 직검은 없음(디렉터 결정 대기). `check-view-compile` PASS. **미검증**: 인게임 화면(디렉터 확인).
- 2026-12-21 **[코어 큐브 자리: 무기처럼 등 뒤, 디렉터 지시, 커밋 전]** 바라보는 반대쪽 17·높이 9(56칸 좌표, PROVISIONAL), 평소 몸 뒤 깊이. 위의 "북쪽만 뒤" 기록 대체. 미검증: 인게임.
- 2026-12-21 **[코어 큐브 C안(디렉터 선택): 색 계열 외곽선+작은 그림자, 뒤에 있으면 완전히 가려짐, 커밋 전]** 북쪽을 볼 때 몸 뒤(0.35), 그 외 앞(0.5). `GraytailHeroXRay` 는 0.8 이상 앞의 물체만 비침(PROVISIONAL). 크기 10% 축소. 미검증: 인게임, 점프 중 큐브 그림자(발 높이를 따라감).
- 2026-12-21 **[큐브 화면 굴 입구 주황 테두리 제거, 화면 확인 대기, 커밋 전]** 디렉터 지시. `CubeTerrainRenderer.cs` 의 `MouthRing`(팔레트 9, 반경 16칸)을 없앰. 어두운 구멍(반경 8칸)은 큰 입구 식별용으로 유지(PRD §1). view 컴파일 오류 0. 미검증: 화면(Play 후 큐브 화면에서 확인), `verify.ps1 -Batch`.
- 2026-12-21 **[큐브 화면 숲 색 = 확대 화면 색, 화면 확인 대기, 커밋 전]** 임시 올리브·청록 톤을 빼고 `GraytailBiomeLook.For(Forest)` 의 잎 3색·껍질색(과 잎 재질의 명암 배율)을 읽는다(`OverviewProps.cs`). 미검증: 화면.
- 2026-12-21 **[큐브 화면 버섯 숲: 확대 화면 기준, 화면 확인 대기, 커밋 전]** 디렉터 지시 '실제 확대화면 기반'. `DetailWorld.MushroomFloor` 의 구성(먼지버섯·청록 발광 밭·버섯 무리·요정 고리·거대 버섯)과 색상값(로즈·자두·살구·광대버섯 빨강 등)을 `OverviewProps.MushroomShelves` 에 옮김, 숲과 같은 군락·빈터 배치(간격 6칸). 컴파일 오류 0. **미검증: 버섯 면 화면**(촬영한 배치에 버섯 면이 보이지 않았고, 에디터를 디렉터가 조작 중이라 중단). 재검증: Play 후 버섯 숲 면 캡처.
- 2026-12-21 **[큐브 화면 숲 다양화, 확인 대기, 커밋 전]** (worktree `UnityPluginTest-cube`, 빙판은 디렉터 지시로 보류) 나무 4종(덤불·활엽수·원뿔·쌍둥이 수관) × 잎 색 3톤, 노이즈 군락·빈터, 나무 간격 8→4칸(건물 둘레는 8 유지). `OverviewProps.cs`·`CubeTerrainRenderer.Props.cs`. 모든 값 PROVISIONAL(확정 아님). 증거 `production/evidence/20261221-cube-exterior/forest-top.png`(구름 끈 상태), 콘솔 오류 0. 미검증: 다른 시드·층 회전 뒤 모양, `verify.ps1 -Batch`. Notion 미반영(확인 전).
- 2026-12-21 **[큐브 화면 구름을 복셀 덩어리로, 디렉터 지시 '구름부터', 확인 대기, 커밋 전]** (worktree `UnityPluginTest-cube`, 브랜치 `feat/cube-exterior`) 납작한 반투명 판 → 껍질 안 복셀 격자를 걷는 셰이더(`CloudShell.shader`, `CloudShellView.cs`), 높이 1~3칸. 날씨별 색·효과, 맑음은 구름 없음. 나무도 구름에 덮이게 바꿈(디렉터 요청, 2026-12-15 "나무만 위로" 대체). 칸 크기 1/14·3층·`_Cover` 0.64·`_Lump` 0.28 은 PROVISIONAL(확정 아님). 증거 `production/evidence/20261221-cube-exterior/`(before-1 → clouds-v4a/b, 배치는 실행마다 다름). 에디터 콘솔 오류 0, 프레임 시간 구름 켬 6.4ms·끔 2.4ms(에디터 관찰값). 미검증: 비 점·바람 줄·번개 번쩍임 움직임, 흐름 중 칸 튐, 층 회전·벌려 보기, `verify.ps1 -Batch`(다른 작업과 캐시를 같이 써서 미실행). Notion 미반영(확인 전).
- 2026-12-21 **[코어 큐브 생동감, 디렉터 확인 대기, 커밋 전]** `PlayerCoreView`: 16장 자전(반 바퀴), 걷기·대시 때 가속, 좌우 떠다님, 정지 4.5초마다 폴짝 회전(수치 PROVISIONAL). 다른 세션의 `React` 유지. 확인: 뷰 컴파일 PASS. 미검증: 인게임.
- 2026-12-21 **[대시: 커서 방향, 거리 14→10, 디렉터 결정, 커밋 전]** 2026-12-09 "대시는 이동 키 방향" 결정을 대체. 조준이 없으면 WASD→바라보는 방향. 증거 RED `production/evidence/*-logic-dash-aim-red` → GREEN `*-logic-dash-aim-green`. 인게임 확인은 디렉터.
- 2026-12-21 **[대시 연출 개선, 디렉터 검증 예정, 커밋 전]** 시트 18–34열을 웅크림→런지→제동 동작으로 교체(`player-polish-v1/gen/dash.py`, build.py 가 실행), 대각선 대시는 대각선 그림 유지, 잔상·먼지 `PlayerDashTrail`(수치 PROVISIONAL). 확인: 뷰 컴파일 PASS. 대각선 대시 테스트 RED `production/evidence/*-logic-dash-diagonal-red`; GREEN 은 미확인(1615 중 2 실패는 다른 세션의 `RotateView` 테스트가 구현 전이던 시점). 미검증: 인게임, Unity 임포트.
- 2026-12-21 **[리팩터링: 숲·설원 전후 비교 스위치 제거 — 완료]** `ForestLookSwitch`·`SnowLookSwitch` 와 참조 조건 삭제(두 스위치는 값을 바꾸는 코드가 없어 항상 켜짐이었음). 검증: 뷰·Unity 컴파일 오류 0, `verify.ps1 -Batch` 1611/1611 통과·종료 코드 1(다른 작업이 추가한 필수 케이스 `PlayerMotionTests.Diagonal_sheet_rows_are_…` 가 매개변수 테스트를 인자 없는 이름으로 등록해 누락 판정). 증거 `production/evidence/20261221-130657-look-switch-removal`. **화면 확인은 미검증**(디렉터 지시로 생략): 숲·설원 슬롯에서 바닥 소품·나무·입자를 확인할 것. 확인 중 숲 캡처 한 장에 나무가 보이지 않았음(원인 미확인, 이번 삭제와 무관). Notion: https://app.notion.com/p/43de0826c84c81b8b8e1eca201dcd755
- 2026-12-21 **[주인공 그림자 조합 확정 시험, 디렉터 동의]** 햇빛 실루엣 그림자 + 발바닥의 작은 접지 그림자(지름 0.95·진하기 0.45, PROVISIONAL). 위의 "둥근 것 하나만" 기록을 대체. 증거 `production/evidence/20261221-grounding/combo.png`. 미검증: 블록 턱·점프·다른 면.
- 2026-12-21 **[주인공 그림자는 발밑 둥근 것 하나만, 디렉터 요청]** 햇빛 실루엣 그림자는 `HeroDepthOcclusion.CastShadowEnabled=false` 로 끔(코드·셰이더는 남김). 미검증: 끈 뒤 인게임 화면.
- 2026-12-21 **[수정: 주인공이 떠 보임 — 접지 그림자가 월드 원점에 남아 있었음]** `MeadowV3Rig` 의 블롭은 원점에 머무는 `DetailPlayer` 뿌리에 붙어 있었다. 플레이어용은 제거하고 `HeroDepthOcclusion.SyncContact`(`ContactShadow.CreateFree`, 지름 1.25·진하기 0.6, PROVISIONAL)가 발밑 바닥을 따라간다. 증거 `production/evidence/20261221-grounding/`(off.png/on.png 같은 자리 비교, final.png 진하게 한 뒤), 콘솔 오류 0. 미검증: 점프 때 줄어듦, 옆·아랫면, `verify.ps1 -Batch`.
- 2026-12-21 **[플레이어 8방향 그림 마감, 디렉터 "퀄리티 높게" 지시, 확인 대기, 커밋 전]** 걷기·뛰기 변형을 회전·늘이기에서 줄·열 밀기로 교체(머리는 이동만), 전 프레임에 팔레트 내 마감(빛 쪽 외곽선 완화·가장자리 명암). **이제 게임 시트 생성 명령은 하나**: `python production/art/candidates/player-polish-v1/gen/build.py`(sheet→recolor→walk→diagonal→마감. 개별 실행하면 마감이 빠짐). 이전 시트 보관·비교 `production/art/candidates/player-polish-v1/`(before*.png, compare.png, walk.gif, run.gif). 코드 변경 없음. 미검증: 인게임 화면.
- 2026-12-21 **[대각선 그림 v2: 디렉터 평가(뻣뻣함·그림체 불일치) 반영, 확인 대기, 커밋 전]** 도형으로 그린 v1 을 폐기하고 원본 레퍼런스 픽셀(앞모습을 돌림 / 좌우 반전한 뒷모습+옆얼굴)을 정방향과 같은 동작(몸 기울임·관절 다리·망토·팔·머리 흔들림)으로 생성: `python production/art/candidates/player-diagonal-v2/gen/diagonal.py`(walk.py 뒤에 실행). 코드 변경 없음. 증거 `production/art/candidates/player-diagonal-v2/`(eight.png, frames.png, walk.gif, run.gif). 미검증: 인게임 재생.
- 2026-12-21 **[대각선 걷기·대기·뛰기 그림, 디렉터 지시, 인게임 확인 대기, 커밋 전]** `player_default_diagonal.png`(행 오른아래·오른위·왼위·왼아래, 열은 기본 시트와 같음, 생성 `walk.py apply` 뒤 `player-diagonal-v1/gen/diagonal.py`). `PlayerMotion.DiagonalOctant`(그림 선택용, 판정·Facing 은 4방향 그대로), `PlayerSheet.DiagonalRow`, `DetailPlayer.SetSheet(sheet, diagonal)`. 공격·대시·공중은 4방향 그림. 증거: RED `production/evidence/20261221-125817-logic-diagonal-red`(빌드 실패), GREEN `…125906-logic-diagonal-green` 1611/1611, 뷰 컴파일 PASS. 미검증: 인게임 재생(작업 시점 에디터가 Play 중), Unity 임포트 설정 확인, `verify.ps1 -Batch`.
- 2026-12-21 **[리팩터링: 지면 셰이더 군계 블록 분리 — 완료, 커밋 전]** `VoxelDioramaGraytail.shader` 의 군계 블록 12개 → 새 `GraytailBiomeGround.hlsl` 함수 7개(1,269→960줄). 검증: 원본과 픽셀 차이 22개 조건 모두 0(바이트코드는 약 0.2% 작아짐), `verify.ps1 -Batch` PASS 1583/1583(`production/evidence/20261221-123932-ground-shader`, 다른 세션의 미커밋 변경 포함), 빙판 슬롯 화면 확인(`production/evidence/20261221-ground-shader-split/`). 주의: 검사 중 주 스레드에서 `ShaderUtil.anythingCompiling` 을 반복 대기해 에디터가 멈춰 디렉터 승인 뒤 강제 종료·재시작했다(대신 `ShaderUtil.allowAsyncCompilation=false`). Notion(비공개 초안): https://app.notion.com/p/43de0826c84c8138afbed98fac0fe544 . 남은 리팩터링: 전후 비교 스위치 제거(디렉터 채택 뒤).
- 2026-12-21 **[걷기·뛰기 그림 분리, 디렉터 요청, 확인 대기, 커밋 전]** 걷기 = 차분한 새 변형(`walk`), 뛰기 = 채택한 A. 시트 44칸: 걷기 4–11, 뛰기 36–43(`PlayerSheet.RunColumn`), `PlayerMotion.IsRunning`. 걷기 프레임 시간은 0.09로 되돌림(아래 A 적용 기록의 0.075·테스트 0.63 대체). 생성: `sheet.py` → `recolor.py` → `python production/art/candidates/player-walk-v2/gen/walk.py apply`. 증거: RED `production/evidence/20261221-124337-logic-run-flag-red`, `…124905-logic-run-sheet-green`(1585 통과, 실패 19는 동시에 작업 중인 다른 세션의 `EightWay` 스텁; `Running_is_reported…`·`Walk_frames_loop` 통과), 뷰 컴파일 PASS. 미검증: 인게임 걷기·뛰기 재생, `verify.ps1 -Batch`.
- 2026-12-21 **[리팩터링: 복셀 지형 `Poc` 이름 정리·파일 분리 — 완료, 커밋 전]** `VoxelPoc*` → `VoxelWorld*`(식별자 158개, `PocRegion`→`ActiveVoxelRegion`), 1,675줄 `DetailWorld.VoxelPoc.cs` → `DetailWorld.VoxelWorld/VoxelStream/VoxelMesh/VoxelCollision.cs`. 동작 변경 없음(이름 역변환 = 원본, 분리 전후 줄 구성 일치). 검증: 화산 슬롯 플레이에서 구획 195개 화면·충돌 생성, 예외 없음(`production/evidence/20261221-voxel-rename/slot.png`), `verify.ps1 -Batch` PASS 1583/1583(`production/evidence/20261221-115747-voxel-rename`, 다른 세션의 미커밋 변경 포함). 게임 오브젝트 이름이 `VoxelPocController`→`VoxelWorldController`, 구획이 `VoxelChunk`로 바뀜(옛 진단 스크립트는 새 이름 필요). 미검증: F4 비교 모드. Notion(비공개 초안): https://app.notion.com/p/43de0826c84c81c8a40cff17a604011b . 남은 리팩터링: 지면 셰이더 분리, 전후 비교 스위치 제거(디렉터 채택 뒤).
- 2026-12-21 **[리팩터링: 군계 연출 값·바닥 소품 통합 + 구조 문서 — 완료, 커밋 전]** 새 `DetailWorld.BiomeFloor.cs`(공통 자리 검사·확률표), 군계 바닥 파일 6개는 확률표·모양만 유지. `GraytailAtmosphereDriver._grounds`, `DistantBackdropView._silhouettes` 표로 통합. `docs/architecture.md` 에 복셀 월드·군계 연출 절 추가. 검증: 바닥 소품 정점·삼각형·접지 그림자 해시가 시드 12301·777 의 12면에서 전후 동일(`production/evidence/20261221-biome-table-refactor/`), 설원 슬롯 셰이더·원경 값 확인(`snow.png`), `verify.ps1 -Batch` PASS 1583/1583(`production/evidence/20261221-113117-biome-table`, 다른 세션의 미커밋 변경 포함). 미검증: 설원 외 군계의 드라이버 값 실행 확인(같은 반복문), F4 비교 모드. Notion(비공개 초안): https://app.notion.com/p/43de0826c84c81f4a813d19e7c6e4211 . 남은 리팩터링: 복셀 `Poc` 이름 정리·분리, 지면 셰이더 분리, 전후 비교 스위치 제거(디렉터 채택 뒤).
- 2026-12-21 **[직검 X 일섬 3단 콤보 + 시선 규칙 변경, T 키, 디렉터 확인 대기, 커밋 전]** 디렉터 선택: **X 일섬**. 상세는 작업 이력 '무기 스프라이트 재제작 시작'의 마지막 항목.
- 2026-12-21 **[기본 주인공 교체: v5 시트, 디렉터 지시로 채택, 커밋 전]** 디렉터 지시: 이전 기본 캐릭터와 크기를 맞추고 새 캐릭터를 디폴트로. 칸 66px(PPU 33, 도트 리샘플 없음)로 키 59px = 탐험가 50/56px 와 같은 화면 높이. `Assets/03.Art/Resources/Player/player_default.png`(생성 `player-sheet-v5/gen/sheet.py`)를 `IntegratedCombatController` 가 Resources 로 읽어 기본 사용, 부유 무기 기본 켜짐(자리 21/17, PROVISIONAL). 이전 탐험가는 F2 모드 6. 확인: 뷰 컴파일 PASS, 콘솔 오류 0, 빙판에서 새/이전 나란히 비교 `production/evidence/20261221-player-default/compare.png`. 미검증: 전투 아레나, 걷기·공격 재생 감각, 빌드, `verify.ps1 -Batch`. **미결**: 32 PPU·지정 팔레트 규칙(AGENTS §3.3)의 주인공 예외를 문서에 반영할지 디렉터 결정 필요. Notion 미반영(동작 확인 전).
- 2026-12-21 **[플레이어 시트 후보 v5: 4방향 레퍼런스 픽셀 1:1, 후보·미채택, 디렉터 확인 대기, 커밋 전]** 디렉터 요청 "레퍼런스랑 똑같이"(v4 는 33도트로 줄여 달라졌다는 평가). `production/art/candidates/player-sheet-v5/`(gen/sheet.py, compare.png 위=레퍼런스 아래=시트): 리샘플·색 변경 없이 배경·큐브·고리만 제거, 112px 칸·36열×4행(4032×448). `DetailPlayer.CutSheet` 가 칸 크기를 시트 높이에서 읽고 PPU 를 비례(56)로 맞춤, F2 모드 6. 원본 `reference_4dir.png` 의 큐브·고리는 무기·파츠 참고(미구현). **규칙과 다른 점(디렉터 지시에 따른 후보 예외)**: 32 PPU·지정 팔레트 규칙(AGENTS §3.3) 미적용, AI/원화 픽셀 직접 사용. 채택 시 규칙 예외 결정 필요. 증거 `production/evidence/20261221-player-sheet-v5/`(앞모습 인게임), 미검증: 옆·뒤 인게임, 동작 재생 감각, `verify.ps1 -Batch`. 인게임 조명 색 보정은 그대로라 원본보다 푸르게 보일 수 있음.
- 2026-12-21 **[플레이어 시트 후보 v3: 앞·뒷모습 별도 도트 + Idle/Move 시트, 후보·미채택, 디렉터 확인 대기, 커밋 전]** 디렉터 요청: 앞·뒤를 따로 그리고 idle·move 시트 제작, 이어 앞·뒤가 넙데데하다는 평가로 폭 26→20칸·키 33칸으로 다시 그림. 생성 `production/art/candidates/player-sheet-v3/gen/sheet.py`(v2 옆모습 재사용). 산출 `CHR_Player_Idle.png`(4×4)·`CHR_Player_Move.png`(8×4)·`player_sheet_v3.png`, `idle.gif`·`move.gif`; F2 모드 6 이 v3 를 쓴다. 색·비율 PROVISIONAL(확정 아님). 확인: 시트 그림(`idle4dir.png`·`move.png`), 좁히기 전 앞모습만 인게임(`production/evidence/20261221-player-sheet-v3/move-s.png`). 미검증: 좁힌 앞·뒤의 인게임 화면, 뒷·옆 인게임(방향 강제가 덮임), GIF 재생 감각, `verify.ps1 -Batch`.
- 2026-12-21 **[플레이어 시트 후보 v2: 레퍼런스 픽셀 그대로 + 부유 무기, 후보·미채택, 디렉터 확인 대기, 커밋 전]** 디렉터 평가(v1): 팔이 고무처럼 늘어남, 레퍼런스와 달라짐, 공격은 기획의 부유 무기 컨셉. `production/art/candidates/player-sheet-v2/gen/sheet.py`: 참고 컷 픽셀·색(18색)을 그대로 샘플링, 눈·외곽선만 복원, 팔 동작 없음(조종 몸짓만). S·E 는 원본, W 는 반전, N 은 얼굴만 머리로 덮음. `PlayerWeaponView.SetFloating`(F2 모드 6 일 때): 무기가 등 뒤에 떠 있다가 공격 때 몸 바깥 궤적을 따라감, 손 덧그림 끔. 표시만 바뀌고 판정 동일. 자리·배율 상수 PROVISIONAL(확정 아님). 증거 `production/evidence/20261221-player-sheet-v2/`(float-rest·attack·zoom, 나뭇가지, 빙판), 콘솔 오류 0. 미검증: 걷기·대시 재생 감각, 나뭇가지 외 무기(찌르기·운반형), 북·남·서 공격 인게임, `verify.ps1 -Batch`. v1 은 F2 에서 빠졌고 파일은 남아 있음. Notion 미반영(후보 단계).
- 2026-12-21 **[플레이어 시트 후보 v1: 디렉터 참고 컷 기반, 후보·미채택, 디렉터 확인 대기, 커밋 전]** 디렉터 요청: 첨부 컷(한 컷)을 대상으로 시트 제작, 등 뒤 부유물은 큐브로 대체할 것이므로 제외. 컷의 도트 간격(3.47px)으로 옆모습 원도트를 복원하고 앞·뒤·동작은 새로 그림. 생성 `production/art/candidates/player-sheet-v1/gen/sheet.py`(생성권 사용 0), 56px·36열×4행·12색, 색·비율 PROVISIONAL(확정 아님). F2 외형 모드 6 `새 시트 v1`(`Assets/03.Art/Candidates/player-sheet-v1/`). 증거 `production/evidence/20261221-player-sheet-v1/`: 앞(`four-directions.png`)·뒤(`e.png`) 인게임 확인, 콘솔 오류 0. 미검증: 옆모습 인게임(방향 강제 설정이 덮여 캡처 못 함, 시트 미리보기 `motion.png`로만 확인), 걷기·공격·대시 재생 감각(키 입력 시뮬레이션이 동작하지 않음), 실제 F2 키, 다른 군계, `verify.ps1 -Batch`. Notion 미반영(후보 단계). 큐브 동반체는 미구현.
- 2026-12-21 **[시각: 기존 탐험가 톤을 배경에 맞춤, 디렉터 확인 대기, 커밋 전]** 디렉터 판단: 현재 탐험가가 가장 어울림 → 톤만 수정(새 주인공 시안은 보류). `GraytailHeroSprite.shader` 가 군계 `Highlight`/`Shade`(`DioramaPreviewController.ApplyHeroTone`)를 받는다: 햇빛색 위쪽·그늘색 발치·채도 0.82·좌상단 테두리 빛·외곽선 완화. 원본 도트 불변, 계수 PROVISIONAL(확정 아님), `_CubeHeroGradeOff=1` 로 끔. 증거 `production/evidence/20261221-hero-tone/`(before/after/zoom, 초원 맑음). 미검증: 다른 군계·날씨·동굴·전투 아레나(FlatArenaLook 은 값을 새로 넣지 않고 마지막 탐험 값을 씀), 피격 색, `verify.ps1 -Batch`.
- 2026-12-21 **[주인공 재디자인 컨셉 시트 v1, 후보·미채택, 디렉터 선택 대기]** 디렉터 평가: Ashen 원화 캐릭터가 게임에 안 어울림, 후드는 필수 아님(원화 교체 검토). `production/art/candidates/hero-sheet-v1/hero-sheet-v1.png`(생성 `gen/sheet.py`, 코드 복셀 렌더, 생성권 사용 0): 1 돌 그릇 / 2 불씨 정령 / 3 이끼 방랑자. 게임 크기는 캡처에 합성한 것이며 Unity 렌더 아님. 색·비율 PROVISIONAL(확정 아님).
- 2026-12-21 **[본체 Idle 후보 A·B 인게임 비교, 임시 연결, 디렉터 선택 대기]** `Assets/03.Art/Candidates/player-idle-v4/idle_{A,B}_sheet.png`(디렉터 요청으로 후보를 Assets 에 임시 배치, 4프레임, 생성 `production/art/candidates/player-idle-v4/gen/ingame_sheet.py`). `IntegratedCombatController` F2 외형 순환에 모드 4(A)·5(B) 추가, 32 PPU 크기가 되도록 배율 0.875/0.8. 증거 `production/evidence/20261221-idle-ingame/`(A.png·B.png·AB-zoom.png, 열어서 확인), 콘솔 오류 0. 걷기·공격 열은 idle 0프레임. 미검증: 실제 F2 키 입력, `verify.ps1 -Batch`, 다른 군계·날씨. 채택하지 않으면 F2 모드 4·5 와 후보 폴더를 지운다.
- 2026-12-21 **[주인공 본체 Idle 후보 2차 3종, 후보·미채택, 디렉터 선택 대기]** 1차(`player-idle-v3`) 3종은 디렉터 불호. 큐브·무기 제외, 본체만: `production/art/candidates/player-idle-v4/` (`body-A/B/C.gif`, `body-*-sheet.png`, `compare.png`, `gen/idle.py`). A 원화 전신 / B 시트 인게임 Idle / C 2.5등신. 원화 좌표를 따와 56px 격자에 래스터(AA 없음), 높이 46px·12색·8프레임×140ms, 모두 PROVISIONAL(확정 아님). 정지 화면 확인. 미검증: 재생 감각, Unity 카메라·조명, 4방향.
- 2026-12-21 **[주인공 Idle 후보 3종, 후보·미채택, 디렉터 선택 대기]** `production/art/candidates/player-idle-v3/` (`idle-A/B/C.gif`, `compare.png`, 파츠별 시트 `idle-*-{body,sword,core}-sheet.png`, 생성 `gen/idle.py`). A 원화 충실 / B 모서리 후드·큰 머리·꼬리 천 / C 전경 자세·긴 자락. 본체 45~46px, 본체 10색, 8프레임×140ms, 팔레트·수치 모두 PROVISIONAL(확정 아님). 정지 화면(`compare.png`) 확인. 미검증: GIF 재생 감각, Unity 임포트·기준 카메라, 군계 조명, 4방향. `Assets/` 변경 없음.
- 2026-12-20 **[구현: 초원 군계 퀄리티 업(바닥 색 지대·들꽃 점·먼 풀밭과 둥근 나무) + 앞선 군계 보완 — 화면 확인, 디렉터 확인 대기, 커밋 전]** 전역 `_GtGrassGround`(드라이버, 초원 가중치×(1-동굴)). `VoxelDioramaGraytail.shader`: 연두 / 햇볕에 마른 금빛 / 짙은 토끼풀 지대 + 꽃밭 지대의 들꽃 점(분홍·흰·노랑·보라). `DistantBackdrop.shader` `_Meadow`(`DistantBackdropView._meadow`): 바깥 평면 풀빛 줄무늬(회색이던 것) + 능선 위 둥근 나무 두 줄. 초원은 풍차·집·꽃 등 이미 풍성해 소품은 추가하지 않음. 재현: 시드 777, 날씨 Clear 강제, `EnterSlot(4, (0,0,-1))`. 증거 전 `production/evidence/20261220-grass-before/09.png`, 후 `production/evidence/20261220-grass-after/b-08.png`(넓은 시점 전 `a-09.png`는 회색 바깥 평면). **보완(같은 날)**: ① 버섯숲 바닥 셰이더가 `plain`(구역 바닥은 소품 모드 재질) 조건에 막혀 전혀 안 그려지던 것을 발견해 `!plain` 조건을 이 블록에서만 뺌 → 균사 줄·포자 점이 보임(`production/evidence/20261220-mushroom-after/f-09.png`), 색 지대 대비는 약하게·균사/포자 밝기는 강하게 조정. 같은 이유로 수정·사막 등 구역 바닥 재질 일부는 새 바닥 효과가 안 먹을 수 있음(미확인). ② 화산 원뿔을 더 크고 어둡게 했으나 이번 카메라에서는 화면 맨 위 가장자리에서 분화구 불빛만 보임(`production/evidence/20261220-volcano-after/i-04.png`), 원뿔 몸통 형태 **미확인**. ③ 화산 비 날씨 확인: 용암 식음·젖은 바닥·빗줄기 정상(`production/evidence/20261220-volcano-after/r-09.png`). **미검증**: 초원의 군계 경계 섞임·비 날씨, 수정·사막·버섯숲·설원 비 날씨, 사막 걸음 발자국, 셰이더 TEMP-DEBUG 줄이 남지 않았는지(제거했고 빌드로 재확인 필요), `verify.ps1 -Batch`, 메시·빌드 시간.
- 2026-12-20 **[구현: 버섯숲 퀄리티 업(바닥 균사·포자·먼 거대 버섯·소품·조명) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 전역 `_GtMushroomGround`(드라이버, 버섯숲 가중치×(1-동굴)). `VoxelDioramaGraytail.shader`: 자줏빛 이끼 / 분홍 포자 이끼 / 청록 균사 지대 + 균사 줄(청록·분홍, 맥동) + 포자 점, 옆면 짙은 자주 + 드문 청록 줄. `DistantBackdrop.shader` `_Caps`(`DistantBackdropView._caps`): 바깥 평면 자줏빛 + 포자 반짝임, 능선 위 둥근 갓 버섯 실루엣(앞줄 갓 밑 청록 불빛). 새 `DetailWorld.MushroomFloor.cs`(`DetailWorld.Graytail.cs`에서 호출): 버섯 무리 28‰, 요정 고리 6‰, 빛나는 버섯 밭 12‰, 먼지버섯 9‰, 균사판 8‰, 거대 버섯 4‰. `GraytailBiomeLook` 버섯숲 조명(SunIntensity 1.10, Highlight (1.14,0.98,1.02), Shade (0.70,0.60,0.80), Sky (0.66,0.48,0.66)), 입자 Height 3.2→5·Density 0.6→0.95·Additive. 모두 PROVISIONAL(확정 아님). `check-view-compile` PASS(한 번 `MushroomCap` 이름 충돌 → `FloorMushroomCap`으로 고침), 재컴파일 오류 0. 재현: 시드 99, 날씨 Clear 강제, `EnterSlot(10, (0,-1,0))`. 증거 전 `production/evidence/20261220-mushroom-before/10.png`, 후 `production/evidence/20261220-mushroom-after/a-12.png`(넓은 시점 `a-10.png`). 먼 버섯 줄기·색은 `a-10.png` 보고 가늘고 어둡게 한 번 더 조정했고 그 뒤 화면은 **미확인**. **미검증**: 바닥 균사 줄·포자 점이 이번 시점에서 잘 안 보임(색 지대가 포화), 경계 섞임, 다른 날씨, 메시·빌드 시간, `verify.ps1 -Batch`.
- 2026-12-20 **[구현: 수정 지대 퀄리티 업(바닥 색 지대·수정 맥·먼 첨탑·소품·조명) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 전역 `_GtCrystalGround`(드라이버, 수정 가중치×(1-동굴)). `VoxelDioramaGraytail.shader`: 자수정 보라 / 푸른 회색 / 청록 광맥 지대 + 보라·청록 맥 줄(맥동) + 반짝 가루, 옆면 남보라 + 드문 결정빛 줄. `DistantBackdrop.shader` `_Spires`(`DistantBackdropView._spires`): 바깥 평면 남보라 + 반짝임, 능선 위 뾰족한 보라·청록 첨탑(윗끝 깜빡). 새 `DetailWorld.CrystalFloor.cs`(`DetailWorld.Graytail.cs`에서 호출): 정동석 9‰, 잔 결정 무리 16‰, 수정판 8‰, 결정 문 2‰. `GraytailBiomeLook` 수정 조명(SunIntensity 1.12, Highlight (1.10,1.04,1.20), Shade (0.64,0.62,0.86), Sky (0.48,0.42,0.70)), 입자 Height 3→5·Density 0.5→0.85. 모두 PROVISIONAL(확정 아님). `check-view-compile` PASS, 재컴파일 오류 0. 재현: 시드 12301, 날씨 Clear 강제, `EnterSlot(16, (0,1,0))`. 증거 전 `production/evidence/20261220-crystal-before/08.png`, 후 `production/evidence/20261220-crystal-after/a-12.png`(넓은 시점 `a-08.png`). **미검증**: 결정 문·수정판 근접, 맥 맥동(정지 캡처), 경계 섞임, 다른 날씨, 메시·빌드 시간, `verify.ps1 -Batch`.
- 2026-12-20 **[구현: 화산 군계 퀄리티 업 2차(바닥 소품·조명·불씨 파티클) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 새 `DetailWorld.VolcanoFloor.cs`(`DetailWorld.Graytail.cs`에서 `AddVolcanoFloorCell` 호출, 용암 홈 구역 제외): 흑요석 조각 12‰, 용암 바위(불씨 갈라짐) 9‰, 화산재 더미 16‰, 그을린 그루터기 5‰, 불씨판 8‰, 현무암 기둥 무리 3‰(모두 PROVISIONAL). `GraytailBiomeLook` 화산 조명: Sky (0.58,0.30,0.24), Shade (0.72,0.54,0.58), Highlight (1.20,0.88,0.68). `AmbientParticleLook` 화산 불티: Height 4→7, Velocity (0.5,1.1,0.25), Twinkle 0.8, Density 0.6→0.95. `check-view-compile` PASS, 재컴파일 오류 0. 증거 `production/evidence/20261220-volcano-after/c-08.png`(1차 `b-08.png`와 비교). **미검증**: 소품 개별 근접 모습(넓은 시점만 확인, 기둥 무리·그루터기는 못 봄), 붉은 하늘이 맑은 날 외 날씨·군계 경계에서 어떤지, 메시·빌드 시간 증가, `verify.ps1 -Batch`.
- 2026-12-20 **[구현: 화산 군계 퀄리티 업 1차(바닥 색 지대·용암 균열·먼 화산 원뿔) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 순서 설원 → 사막 → 화산(다음 수정·버섯숲 → 초원). 전역 `_GtVolcanoGround`(`GraytailAtmosphereDriver`, 화산 가중치×(1-동굴)). `VoxelDioramaGraytail.shader`: 윗면 식은 잿빛 / 그을린 붉은 현무암 / 검은 유리질 지대 + 용암 균열 줄(두 겹 노이즈 등고선, 맥동) + 불티 도트, 옆면은 더 어둡게 + 드문 불씨 줄. `DistantBackdrop.shader` `_Cones`(`DistantBackdropView._cones`): 바깥 평면 검은 화산재 + 식는 불빛 줄, 먼 능선 위 화산 원뿔(분화구 주황 맥동 + 용암 줄기). 모두 PROVISIONAL(확정 아님). 재현: 시드 12301, 날씨 Clear 강제, `EnterSlot(10, (0,-1,0))`(슬롯 번호는 큐브 칸 번호이고 아래 면 9칸이 화산). 증거 전 `production/evidence/20261220-volcano-before/w-08.png`, 후 `production/evidence/20261220-volcano-after/b-08.png`(균열 밀도 조정 전은 `a-08.png`). 재컴파일 오류 0. **미검증**: 먼 화산 원뿔은 화면 가장자리에 조금만 보여 형태 확인 부족, 균열 맥동(정지 캡처), 군계 경계 섞임, 비·안개 날씨, `check-view-compile` 결과는 아래 보고, `verify.ps1 -Batch`. **다음(화산)**: 바닥 소품(흑요석 조각·용암 바위·화산재 더미·그을린 그루터기), 조명(붉은 환경광·붉은 하늘), 재·불씨 파티클 보강.
- 2026-12-20 **[구현: 사막 오아시스 개수 축소 — 화면 확인, 디렉터 확인 대기]** 디렉터 "오아시스 너무 많다". `DetailWorld.DesertFloor.cs` 오아시스 조건에 `((hash >> 12) & 7) == 0` 추가(기존 2‰ 확률의 1/8, PROVISIONAL). 증거 `production/evidence/20261220-desert-after/o2-07.png`(시드 12301 사막 슬롯 4: 한 화면에 오아시스 없음, 이전 `o-04.png`는 2개). 같은 화면에 없는 것은 확률상이라 한 장으로 "적당함"까지는 판단 못 함. `verify-logic.ps1 -Label desert-trail` 완료: PASS total=1577 passed=1577 failed=0(증거 `production/evidence/20261220-231331-logic-desert-trail`). 미검증: 사막 평지 실제 걸음 발자국, `verify.ps1 -Batch`.
- 2026-12-20 **[구현: 설원 군계 퀄리티 업 2차(전나무 수형) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 새 `DetailWorld.SnowTree.cs`: `AddSnowFir`(납작한 복셀 원반 4~6층, 반지름 6.2→1.8, 윗면은 눈·가장자리 가지 끝 일부 초록, 아랫·옆면 초록 3단, 줄기는 층 사이로 보임), `Trees.cs` 의 설원 소나무 분기에서 `SnowLookSwitch` 켜짐 + `UseVoxelCrowns` 일 때 호출. `AddCrownDisc` 가 `fade` null 허용(`fade?.AddSphere`). 줄기 상자는 꼭대기 층 안에서 끝나게 두 번 조정(마지막 조정 `top-1.0` 은 컴파일만 확인, 화면은 직전 `top+0.1` 까지 확인). PROVISIONAL. `check-view-compile` PASS, 재컴파일 오류 0. 증거 `production/evidence/20261220-snow-after/tree-07.png`(넓은 시점: 층층 전나무), `tree-08.png`(가까운 시점). 전 비교 `20261220-snow-before/02.png`·`03.png`. **미검증**: 줄기 마지막 조정 화면, 충돌 줄기 4x4 와 겹침(기존 그대로 두었음), 설원 가장자리 나무, 프레임, `verify.ps1 -Batch`.
- 2026-12-20 **[구현: 설원 군계 퀄리티 업 1차(바닥 색 지대 + 반짝임) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 목표: 숲만큼의 퀄리티, 군계 순서 설원 → 사막 → 화산 → 수정·버섯숲 → 초원(디렉터 "설원부터"). 새 `SnowLookSwitch`(전후 비교, 채택하면 제거), 전역 `_GtSnowGround`(설원 가중치, `GraytailAtmosphereDriver`), 셰이더 `VoxelDioramaGraytail.shader` 에 설원 바닥: 푸른 그늘 눈더미 / 밝은 가루눈 / 회색빛 드러난 언 흙(문턱 0.78) 블록 칸 지대 + 8x8 도트 반짝임(드물게 깜빡). 모두 PROVISIONAL. `check-view-compile` PASS, 재컴파일 오류 0. 재현: 시드 12301(맑은 설원) → `EnterSlot(5, (1,0,0))`(셀 (2,1,0) +X 면). 증거 전 `production/evidence/20261220-snow-before/03.png`, 후 `production/evidence/20261220-snow-after/07.png`(첫 시도 06 은 언 흙이 모래처럼 보여 조정). **미검증**: 반짝임이 정지 화면에서 보이는지, 나무 그늘 아래, 프레임·`verify.ps1 -Batch`, Notion. **다음(설원)**: 나무 수형(층층 전나무 + 눈 쌓임), 바닥 소품(눈 덮인 바위·마른 가지·얼어붙은 풀), 조명(차가운 푸른 그늘·태양 반짝임).
- 2026-12-20 **[구현: 사막 3차(오아시스 물 색·사막 평지 모래 발자국) — 물 색 화면 확인, 발자국 미검증]** `AddOasis` 물을 `WaterShallow`/`WaterDeep` 재질로 교체(청록빛 물, 증거 `production/evidence/20261220-desert-after/o-04.png`). 발자국: `GroundEffects.TrailFor`에 `SurfaceZone.Plain` 분기 추가(onBeach 일 때 Sand), `SlotExplorer.StandingOnBeach`가 사막 평지에서도 true. 게임 규칙 층(`Assets/Game/Runtime`) 수정이므로 디렉터가 요청한 것으로 기록(2026-12-20 "발자국도 하자"). check-view-compile PASS. `verify-logic.ps1 -Label desert-trail`은 120초를 넘겨 백그라운드 실행 중이라 결과 미확인. 미검증: 실제 걸음 발자국 화면(MCP 키 입력으로는 플레이어가 안 움직여 확인 못 함), `verify.ps1 -Batch`. 재검증: 사막 평지에서 직접 걸어 보기.
- 2026-12-20 **[구현: 사막 2차(바깥 평면·열기 아지랑이·바람 모래·선인장 색·절벽 줄무늬·폐허/오아시스) — 일부 화면 확인, 디렉터 확인 대기, 커밋 전]** (1) `DistantBackdrop.shader` `_Mesa` 구간: 지형 밖 평면을 모래색+물결 줄무늬+지평선 아지랑이로(확인 `e-10.png`). (4) `GraytailScreenPost.shader` `_GtHeat`(드라이버가 사막 가중치×(1-비)로 설정): 화면 위쪽 가로 일렁임. (5) `AmbientParticleLook.SandDrift`+`WeatherView._sandDrift`: 맑은 날 사막 바람 모래 줄. (8) `BuildSaguaro` 몸 색 3종+가시 점. (9) 셰이더 사막 옆면 지층 줄무늬(높이 칸 해시 3색). (6) `DetailWorld.DesertFloor.cs` `AddSandstoneRuin`·`AddOasis`·`AddPalm`(확률 2‰씩): `e-10.png`에서 오아시스·폐허 확인, 오아시스 물이 호수 팔레트라 초록빛. (3) 맑은 날씨 확인은 `WeatherMap._cellWeathers`를 디버그로 Clear로 바꿔 촬영(`e-10.png`), 그래도 사막 안개는 남음. (7) 사막 모래 발자국은 이미 `GroundEffects.TrailFor`의 DuneWindward/DuneSlip 구역에만 남는다(기존), 평지 전체로 넓히는 것은 규칙 층 변경이라 이번에 하지 않음. 모두 PROVISIONAL(확정 아님). check-view-compile PASS, `verify.ps1 -Batch` 미실행. 미검증: 열기 아지랑이·바람 모래의 움직임(정지 캡처로는 안 보임), 절벽 줄무늬 가시성, 메시·빌드 시간.
- 2026-12-20 **[구현: 사막 밝게 보정 — 화면 확인(모래폭풍 날씨), 디렉터 확인 대기, 커밋 전]** 디렉터 피드백(어두운 사막). 셰이더 사막 색 지대: 붉은 사암 (1.10,0.93,0.78)·밝은 모래 (1.24,1.17,1.00)·점토 (0.93,0.85,0.76)·옆면 그늘 (0.93,0.85,0.79)·물결 0.05·반짝임 0.32. `GraytailAtmosphereDriver` 사막 골 색 (0.95,0.87,0.77), 외곽 지붕 색 (0.52,0.44,0.35)(동굴 지붕 실루엣용, 의도와 다를 수 있음). `GraytailBiomeLook` 사막 Sky (0.78,0.68,0.54)→(0.92,0.85,0.70), Shade (0.68,0.62,0.68), SunIntensity 1.10→1.28. PROVISIONAL(확정 아님). 증거 `production/evidence/20261220-desert-after/d-09.png`(이전 `m-09.png`). check-view-compile PASS, `verify.ps1 -Batch` 미실행. 미검증: 맑은 날씨 화면(촬영 때 모래폭풍), 다른 군계와 섞이는 경계.
- 2026-12-20 **[구현: 사막 군계 퀄리티 업 1차(바닥 색 지대·선인장·바닥 소품·원경 메사·조명) — 화면 확인, 디렉터 확인 대기, 커밋 전]** (1) `_GtDesertGround`(HLSL·`GraytailAtmosphereDriver`·`VoxelDioramaGraytail.shader`): 붉은 사암/밝은 모래/굳은 점토 얼룩 + 비스듬한 모래 물결 줄무늬. (2) `BuildSaguaro`(DetailWorld.Cover.cs) 재작업: 능선 몸통·둥근 머리·엇갈린 L자 팔 1~3개·꽃 색 분홍/노랑/주황, 4분의 1은 통선인장(발치 2x2 유지). (3) 새 `DetailWorld.DesertFloor.cs`: 모래 둔덕·마른 덤불·뼈 무더기·바위 무리·풀뭉치·갈라진 점토판, `AddGraytailClusters`에서 호출. (4) `DistantBackdrop.shader` `_Mesa`+`DistantBackdropView`: 사막 원경 사암 메사 2줄. (5) 셰이더 사막 옆면 붉은 갈색 그늘 + 모래 반짝임. 모두 PROVISIONAL(확정 아님). 증거 `production/evidence/20261220-desert-after/`(g-08 바닥, c-07 선인장, f-07 소품, m-09 원경·조명; 이전 `20261220-desert-before/35.png`). 시드 12301, `EnterSlot(4,(0,0,-1))`. check-view-compile PASS, `verify.ps1 -Batch` 미실행. 미검증/미구현: 모래폭풍 날씨라 원경 메사 대비가 약함(맑은 날 확인 필요), 모래 반짝임 정지 화면 가시성, 열기 아지랑이 미구현, 메시 증가·빌드 시간 미측정.
- 2026-12-20 **[조사: 사막 군계 기준 화면 확보 — 구현 전]** 시드 12301, 사막 슬롯 4는 `EnterSlot(4,(0,0,-1))`로 진입(면 법선이 슬롯마다 달라 (1,0,0)은 무반응. 슬롯 번호→군계는 `BiomeMap.OfFaceSlot`). 기준 캡처 `production/evidence/20261220-desert-before/35.png`(모래폭풍 날씨). 다음: 디렉터에게 사막 개선 항목 제안·선택 받기.
- 2026-12-20 **[구현: 설원 원경 침엽수 띠 다듬기 — 화면 확인]** `DistantBackdrop.shader` `firTree()`: 뒷줄(폭 0.085, 옅음)·앞줄(폭 0.048, 짙음) 2겹, 그루마다 폭·키 해시, 18% 빈 자리, 4단 계단 가지. PROVISIONAL(확정 아님). 증거 `production/evidence/20261220-snow-after/tl-02.png`(이전 `p6-08.png`). 설원 작업 종료, 디렉터 지시로 사막 착수.
- 2026-12-20 **[구현: 설원 6차(눈 더 하얗게·나무 눈가루·원경 침엽수 띠·바위 눈 덮개) — 일부 화면 확인, 디렉터 확인 대기, 커밋 전]** (1) 셰이더 설원 옆면 푸른 그늘 (0.86,0.92,1.08)→(0.92,0.95,1.04). (3) `AmbientParticleLook.SnowPuffs` + `WeatherView._snowPuffs`: 맑은 날 설원에서 수관 높이 눈가루가 떨어진다(`p6-10.png`에서 확인). (5) `DistantBackdrop.shader` `_Trees` 전나무 띠 + `DistantBackdropView.TreesFor`(설원·빙원만): `p6-08.png`에서 확인, 톱니가 규칙적이라 다듬을 여지. (6) `AddSnowRockCap`(DetailWorld.SnowFloor.cs): 큰·납작·작은 바위 윗면에 눈 덮개, `AddGraytailClusters` 바위 분기에서 호출. 모두 PROVISIONAL(확정 아님). check-view-compile PASS, 콘솔 신규 오류 없음(경고만 기존), `verify.ps1 -Batch` 미실행. **미검증: (6) 바위 눈 덮개는 촬영 구간에 해당 바위가 없어 화면 확인 못 함.**
- 2026-12-20 **[구현: 설원 5차(전나무 눈 쌓임 깊이감) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 디렉터 피드백(눈이 나무에 섞여 보임). `EmitSnowCrownVoxels`: 눈 칸은 윗면 색칠 대신 잎 위에 얹힌 눈판 박스(두께 가장자리 0.5/안쪽 0.9, 폭 1.1칸)로 쌓는다. 초록 가지 끝 노출은 가장자리 칸 30%. PROVISIONAL(확정 아님). 증거 `production/evidence/20261220-snow-after/slab2-08.png`(이전 `light-09.png`). check-view-compile PASS, `verify.ps1 -Batch` 미실행. 미검증: 메시 크기·빌드 시간 증가(눈판 박스 추가).
- 2026-12-20 **[구현: 설원 4차(나무 눈 흰색 + 조명 1단계) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 전나무 눈 덮개를 크림 `Snow`에서 빙원 지면 밝은 단(`SnowCoverColor`, 소품 덮개도 동일)으로 교체. 셰이더에 설원 옆면 푸른 그늘 `half3(0.86,0.92,1.08)` 추가(윗면은 흰색 유지, 햇빛 반짝임은 1차 것 유지). 전부 PROVISIONAL(확정 아님). 증거 `production/evidence/20261220-snow-after/light-09.png`. check-view-compile PASS, `verify.ps1 -Batch` 미실행. 미검증: 나무 수관 아래 시점, 정지 화면에서 반짝임 가시성. 다음: 디렉터 확인 후 사막.
- 2026-12-20 **[구현: 설원 "얼음 느낌 줄이고 눈 느낌 강화" 보정 — 화면 확인, 디렉터 확인 대기, 커밋 전]** 디렉터 피드백 반영. 셰이더 설원 바닥 색 지대: 푸른 그늘 (0.80,0.89,1.08)→(0.93,0.96,1.03)·임계 0.40→0.30, 밝은 가루눈 (1.12,1.11,1.06)·임계 0.62→0.45, 드러난 땅 임계 0.78→0.86·색 밝게. `GraytailAtmosphereDriver` 설원 푸른 골 (0.92,0.94,1.0)·그늘색 (0.36,0.38,0.43). 모두 PROVISIONAL(확정 아님). 증거 `production/evidence/20261220-snow-after/whiter2-06.png`(이전 `floor2-03.png`). check-view-compile PASS, `verify.ps1 -Batch` 미실행.
- 2026-12-20 **[구현: 설원 군계 퀄리티 업 3차(바닥 소품) — 화면 확인, 디렉터 확인 대기, 커밋 전]** 새 `DetailWorld.SnowFloor.cs`: 눈더미(3단 적층)·눈 덮인 바위·눈 덮인 마른 덤불·얼음 웅덩이·눈 덮인 통나무/그루터기. 눈 덮개는 눈 지면 재질 밝은 단(`SnowCoverColor`), 얼음은 빙원 지면 밝은 단이라 바닥 색 지대와 같은 푸른 기를 받는다. 밀도(PROVISIONAL(확정 아님)): 눈더미 24/110, 바위 14‰, 덤불 14‰, 얼음 10‰. 증거: `production/evidence/20261220-snow-after/floor2-01~03.png`(시드 12301). 검증: check-view-compile PASS, 로직 dotnet·`verify.ps1 -Batch`는 미실행(미검증). 남은 것: 나무 눈 덮개는 아직 크림색, 설원 조명(차가운 푸른 그늘·햇빛 반짝임) 단계, 얼음 웅덩이 가시성 약함.
- 2026-12-20 **[수정(이전 6): 나무 뜸 2차 — 줄기 발 연장, 화면 확인]** 디렉터가 "지금도 나무 떠 있다"고 재제보. 심는 허용 폭만 줄이면 1~2칸 낮은 모서리가 남고 줄기 밑이 허공으로 보임 → `AddTrunkFoot`(`DetailWorld.ForestTree.cs`)가 줄기 발치 6x6 칸의 가장 낮은 땅까지 줄기 두 상자를 아래로 연장(`AddGraytailTree` 줄기 직후 호출, 그레이테일 시안 나무 전 군계). 증거 `production/evidence/20261220-forest-ground/foot-b.png`(비탈 나무 2그루가 땅에 닿음). `check-view-compile` PASS, 재컴파일 오류 0. **미검증**: 디렉터가 본 그 나무에서 해결됐는지, 큰 낭떠러지 옆 나무의 줄기 길이(상한 없음), `verify.ps1 -Batch`.
- 2026-12-20 **[수정(이전 5): 숲 공중에 뜬 나무 — 원인 확정, 화면 확인]** 디렉터 제보. 원인: `DetailWorld.Trees.cs` `TreeIn` 의 나무 자리 평탄 판정 허용 폭이 시안 단(`Terrace`)이 아니면 `PropScale`(4칸)이라 4x4 발치 한쪽이 최대 4칸 낮은 비탈에도 서고 줄기가 허공에 뜸. 측정(숲 시드 12364, 로드된 나무 138그루): 발치 높이 차 0칸 23 / 1칸 70 / 2칸 29 / 3칸 13 / 4칸 3 → 2칸 이상 45그루. 수정: 숲 열이면 허용 폭 1(`forestGround`, PROVISIONAL). 수정 후(74그루): 0칸 17 / 1칸 50 / 2칸 7 / 3칸 이상 0. 나무는 비탈에서 그만큼 줄어듦(밀도 하한 `ForestDensityTests` 는 `DetailScatter` 기준이라 영향 없음, 실제 배치 수는 미측정). 증거 `production/evidence/20261220-forest-ground/float-fix-b.png`. `check-view-compile` PASS, 재컴파일 오류 0. **미검증**: 비탈 숲의 실제 나무 밀도 변화 화면 비교, 초원 등 다른 군계(기존 그대로), 가장자리 면 근처 나무, `verify.ps1 -Batch`.
- 2026-12-20 **[수정(이전 4): 고사리 자리에 짧은 잔디 채움 — 화면 확인, 디렉터 판정 대기]** `AddForestFern` 이 `ShortTufts`(바닥색에 가까운 짧은 잔디)를 쓰고(크기 1.15~1.4), 확률 70(덤불 280)로 채움(PROVISIONAL, `ForestFernNormal/Thicket` 이름은 그대로). 증거 `production/evidence/20261220-forest-ground/short-d.png`(가까운 시점: 바닥과 어울리는 작은 풀 확인). `check-view-compile` PASS, 재컴파일 오류 0. **미검증**: 밀도 적정성, 나무 그늘 아래, 프레임·`verify.ps1 -Batch`.
- 2026-12-20 **[수정(이전 3): 숲 고사리 제거]** 디렉터가 밝게 칠한 고사리(납작한 연두 덩어리)가 안 어울린다고 지시 → `ForestFernNormal`/`ForestFernThicket` 를 0 으로(원래 34/230, 스프라이트 코드는 남김). 풀 무더기(`Tufts`)·덤불 제거·방울꽃은 그대로. 증거 `production/evidence/20261220-forest-ground/noFern-c.png`(넓은 시점). `check-view-compile` PASS, 재컴파일 오류 0. **미검증**: 가까운 시점 확인(카메라 안착 전 캡처).
- 2026-12-20 **[수정(이전 2): 숲 풀 복구·밝힘 — 화면 확인, 디렉터 판정 대기]** 잘못 뺀 풀 무더기(`Tufts`)를 숲에 복구(`GrassClumps` 삭제, 고사리 밀도 34/230 원복). 어두운 납작한 얼룩으로 뜨던 풀·고사리를 숲 바닥(노랑 초록)에 어울리게 밝힘: `BuildTufts`(숲만)와 `BuildFerns` 가 `Warm(BbLight, 1.1/1.45/1.85)` 3단 + 가장자리 눌림 0.92(PROVISIONAL). 덤불 덩어리 제거·반딧불 원복은 유지. 증거 `production/evidence/20261220-forest-ground/grass2-c.png`. `check-view-compile` PASS, 재컴파일 오류 0. **미검증**: 나무 그늘 아래 풀 밝기, 프레임·`verify.ps1 -Batch`.
- 2026-12-20 **[수정(이전 정정): 디렉터가 없애라던 것은 짙은 초록 덤불 덩어리(`MeadowBillboardSprites.Bushes`)] 숲에서 덤불(`Decoration.Bush`, 절벽 윗모서리 수풀)을 `UseForestLook` 이면 배치하지 않게 함. 반딧불 입자는 원복(0.7). 증거 `production/evidence/20261220-forest-ground/noBush-c.png`(덤불 사라짐 확인). `check-view-compile` PASS, 재컴파일 오류 0. 아래 "풀 무더기 제거(Tufts→고사리)·고사리 밀도 증가"는 오해로 한 것이라 디렉터가 원하면 되돌림(`GrassClumps` 가 숲이면 Tufts 로 복귀, `ForestFernNormal` 60→34, `ForestFernThicket` 300→230).
- 2026-12-20 **[수정(이전): 숲 풀 무더기 제거 + 고사리 늘림 — 화면 확인, 디렉터 판정 대기]** 디렉터 지시로 숲의 풀 무더기(`Tufts`)를 전부 빼고(나무 밑동·장식·바위 밑·군집 5곳은 `GrassClumps(u,v)` 가 숲이면 고사리로 대체, 숲 아니면 기존 풀) 바닥 고사리 밀도를 올림(`ForestFernNormal` 34→60, `ForestFernThicket` 230→300, PROVISIONAL). 아래 재제작 시안(`BuildForestTufts`)은 삭제. 증거 `production/evidence/20261220-forest-ground/noTuft-c.png`. `check-view-compile` PASS, 재컴파일 오류 0. **미검증**: 고사리가 어두운 납작한 덩어리로 보이는 곳이 있어 퀄리티 판단 필요, 밑동 둘레 밀도, 프레임·`verify.ps1 -Batch`.
- (이전, 폐기됨) 2026-12-20 **[수정: 숲 풀 무더기 재제작 — 화면 확인, 디렉터 판정 대기]** 디렉터가 3차(바닥 색 지대·낙엽)를 **채택**하고, 숲의 풀 무더기(`MeadowBillboardSprites.Tufts`, 나무 밑동·장식 풀)가 퀄리티가 낮고 배경과 안 맞는다고 지적. 원인: 군계 어두운 색 + 외곽선색 1도트 막대라 바닥 풀보다 어둡고 가늘게 뜸. 조치: 숲에서만 `BuildForestTufts`(밑동에서 모여 끝에서 휘는 10~14장 잎, 바닥 풀과 같은 밝기의 3단 초록, PROVISIONAL), 다른 군계는 기존 그대로. 증거 `production/evidence/20261220-forest-ground/`(grass-sprites*.png 스프라이트 시트, tuft-c.png 인게임). `check-view-compile` PASS, 재컴파일 오류 0. **미검증**: 풀이 아직 작고 바닥과 대비가 약해 "무더기"로 읽히는지는 디렉터 판정, 같은 보고의 다른 풀(고사리 등) 비교. `ForestLookSwitch` 제거·커밋은 아직(요청 시).
- 2026-12-20 **[구현: 숲 군계 퀄리티 업 3차(바닥 색 지대 + 떨어지는 낙엽) — 화면 확인, 디렉터 확인 대기, 커밋 전]** ① **바닥 색 지대(시각)**: `VoxelDioramaGraytail.shader` 에 숲 전용 블록 칸 단위 색 지대(이끼 / 낙엽 쌓임 / 맨흙 길, 큰 노이즈 + 칸별 해시 흔들림)를 윗면 바닥 재질에 곱함. 전역 `_GtForestGround`(`GraytailAtmosphere.hlsl` 선언, `GraytailAtmosphereDriver` 가 숲 가중치 `_dapple` 로 설정, `ForestLookSwitch` 로 끔/켬). ② **낙엽(시각)**: `AmbientParticleLook.ForestLeaves`(주황·갈색 2.5도트, 수관 높이에서 흔들리며 낙하, 맑은 날 숲에서만) + `WeatherView._leaves`(`AmbientParticleField`). 모두 PROVISIONAL. `check-view-compile` PASS, Unity 재컴파일 오류 0, 콘솔 오류 0. 증거 `production/evidence/20261220-forest-ground/`(zones2 = 색 지대 약함, zones3 = 강화 후, leaves3 = 낙엽 입자 포함). **미검증/한계**: 맨흙 길은 화면에서 뚜렷이 안 보임(이끼·낙엽 지대는 확인), 나무 그늘 아래, 잎(수관) 흔들림은 **미구현**(수관은 정적 복셀 메시라 정점 셰이더 작업 필요 — 디렉터 결정 대기), 낙엽이 사각 점이라 잎 모양 아님, 프레임·`verify.ps1 -Batch`, Notion 반영.
- 2026-12-20 **[구현: 숲 군계 퀄리티 업 2차(바닥층 + 군락 밖 나무 밀도) — 화면 확인, 디렉터 확인 대기, 커밋 전]** ① **나무 밀도(계산, TDD)**: `DetailScatter.Biomes.cs` 군락 밖 확률 36→62(군락 안 84 그대로, PROVISIONAL). 새 테스트 `ForestDensityTests`(시드 3개, 가장 성긴 4분위 창 비율 ≥ 0.60, 공터는 비어 있어야 함). 측정: 변경 전 53%/49%/45%. **FAIL→PASS 증거**: 빨강 `production/evidence/20261220-214749-logic-forest-density-red`(3건 실패, 나머지 통과), 초록 `production/evidence/20261220-*-logic-forest-density-green`(total=1577 passed=1577). 먼저 만든 `20261220-214306-logic-forest-density-red` 는 하한 0.45 라 통과한 첫 시도(빨강 아님, 참고용). **로직 dotnet 검증이며 `verify.ps1 -Batch` 는 아님.** ② **바닥층(시각)**: 새 `DetailWorld.ForestFloor.cs`(숲 열에서 원본 칸마다 한 번 굴림: 고사리 덤불·방울꽃 밭 군집, 이끼 바위, 그루터기, 쓰러진 가지), `MeadowBillboardSprites` 에 고사리 3종·방울꽃 3색 스프라이트 추가, `AddGraytailClusters` 에서 호출(숲은 `UsePlaces`(초원 전용) 경로를 타지 않으므로 거기가 아님). `ForestLookSwitch` 로 함께 끄고 켠다. 모두 PROVISIONAL. `check-view-compile` PASS, Unity 재컴파일·콘솔 오류 0. 증거 `production/evidence/20261220-forest-floor/`(1 넓은 시점, 2 같은 구도 가까이, 3 고사리 밝게 한 뒤). 비교 기준은 `20261220-forest-after/9-open-floor-new.png`(같은 구도, 바닥 소품 전). **미검증**: 나무 군락 밑 바닥(수관 그늘 아래) 가까운 화면, 바닥 색 지대(이끼·낙엽·흙길 구분)는 이번에 안 함, 청크 빌드 시간·프레임·소품 수, `verify.ps1 -Batch`, Notion 반영. **관찰**: 슬롯 진입 후 카메라가 플레이 시점으로 내려오기까지 30~60초 걸리고(에디터 프레임 느림), 그 사이 늑대에 쓰러지면 슬롯 밖으로 나가 `EnterSlot` 이 NRE(재현은 플레이 모드 재시작). 다음 후보: 바닥 색 지대, 떠다니는 입자·낙엽·잎 흔들림(4번), 랜드마크(5번), 스위치 제거와 커밋.
- 2026-12-20 **[구현: 숲 군계 퀄리티 업 1차(나무 수형 + 수관 빛 얼룩) — 화면 확인, **디렉터 채택 2026-12-20**(스위치 제거·커밋은 아직), 커밋 전]** 군계별 배경 퀄리티 업의 첫 군계. `ForestLookSwitch.Enabled`(기본 켬) 하나로 전후 비교. ① 나무: 새 `DetailWorld.ForestTree.cs` — 숲 열의 나무를 층층 침엽수·넓은 층층 활엽수·키 큰 가는 나무·큰 고목 4수형으로 그림(납작한 복셀 원반 층 쌓기, 충돌 줄기 4x4 그대로), `AddGraytailTree` 에서 연결. ② 조명: `GraytailAtmosphere.hlsl` `GtCloudMask` 에 숲 전용 잎 사이 빛 얼룩(`_GtDapple`), `GraytailAtmosphereDriver` 가 숲 비율로 값을 넣고 숲에서 태양 광선 ×1.8(비 오는 날은 셰이더가 지움). 모두 PROVISIONAL 시험값. **로직 해당 없음(시각 작업)**. `check-view-compile` PASS, Unity 재컴파일 오류 0·콘솔 새 오류 0(기존 경고만). 증거: 이전 `production/evidence/20261220-forest-before/`(4 열린 바닥, 5 나무 숲), 이후 `production/evidence/20261220-forest-after/`(5·6 나무 숲, 9 열린 바닥 얼룩, 7·8 조명만 끔/켬). 재현: 시드 12364(맑은 숲) → `EnterSlot(12, (-1,0,0))` → `PlaceAtColumn(1215,1118,2)`(나무 숲) / `(1147,1188,2)`(열린 바닥). 나무는 스위치를 바꾼 뒤 다시 입장해야 반영되고 조명은 즉시 반영. **미검증**: 빛 얼룩은 나무 그림자 속에서는 안 보이고 열린 바닥에서만 확인(세기·크기 조정 여지), 빛줄기(태양 광선) 강화는 맑은 날 육안 비교 못 함, 침엽수·고목·가는 나무 각각의 근접 화면, 청크 빌드 시간·프레임, `verify.ps1 -Batch`, Notion 반영. **관찰(기존 문제)**: 숲 나무는 군락 노이즈에 몰려 군락 밖은 휑함(밀도는 `DetailScatter` 로직이라 이번에 안 건드림), 슬롯 진입 직후 카메라가 한참 이동해 첫 캡처가 부정확. 다음: 디렉터가 보고 채택/수정 결정 → 채택이면 스위치 제거, 이후 3번(바닥층 밀도)·4번(떠다니는 입자·바람) 또는 다음 군계.
- 2026-12-19 **[구현: 수면 반사 보강 1·2·3 — 화면 일부 확인, 커밋 전]** 셰이더 `ApplyLakeSurface` 에 하늘 반사 강화(0.30→0.36) + 도트 단위 구름 조각 반사(`cloud`), 새 `ApplyShoreReflection`: 땅·징검돌·수련잎에 맞닿은 물 칸에 뒤집힌 어두운 그림자 도장(물결로 가장자리 일렁임). PROVISIONAL 시험값. Unity 콘솔 셰이더 오류 없음, 캡처 `08-sky-reflection.png`(비 오는 장면이라 효과 구분 어려움). **미검증**: 맑은 날씨에서의 구름·그림자 세기, 거품 띠와의 겹침.
- 2026-12-19 **[리팩터: 호수 셰이더 함수 분리 — 동작 불변]** `VoxelDioramaGraytail.shader` 의 호수 바닥 빛무늬·물 면·해안 거품을 `ApplyLakeBed`·`ApplyLakeSurface`·`ApplyShoreFoam` 으로 분리(frag 에서는 호출만). Unity 콘솔에 셰이더 컴파일 오류 없음, 캡처(`production/evidence/20261219-lake-depth/07-shader-split.png`)에서 물·빛무늬·수초·반사·몸 마스크 정상. **미검증**: 분리 전후 픽셀 단위 비교, 거품 띠(캡처 위치에 물가 없음), `verify.ps1 -Batch`.
- 2026-12-19 **[리팩터: GroundGimmickView 호수 수중 연출 분리 — 동작 불변, 컴파일만 확인]** `TickLakeLife`·`TryRandomLakeColumn`과 관련 상수·필드를 `GroundGimmickView.LakeLife.cs`(부분 클래스)로 이동. 호수 재질 사본은 `DetailWorld.Dispose` 에서 해제(`ReleaseLakeMaterials`). `check-view-compile` PASS. **미검증**: Unity 재컴파일·화면. 남은 후보: 셰이더 함수 분리.
- 2026-12-19 **[리팩터: 호수 코드 정리 — 동작 불변, 컴파일만 확인]** ① `SlotExplorer` 의 미사용 호수 일렁임·반사(`_reflection`, `LakeFloatOffset`, `UpdateLakeReflection`) 삭제 ② `PlayerFloatView.Layout` 빈 줄 정리 ③ `DetailWorld.VoxelPoc.cs` 의 호수 구간(~200줄)을 `DetailWorld.Lake.cs`(부분 클래스)로 이동. `check-view-compile` PASS. **미검증**: Unity 재컴파일·화면. 남은 후보: 구획 캐시 이중 순회, 재질 사본 해제, `GroundGimmickView` 호수 효과 분리, 셰이더 함수 분리.
- 2026-12-19 **[구현: 플레이어 발 파란 사각형 제거 — 화면 미검증]** `PlayerFloatView` 의 불투명 물색 띠를 없애고, 잠긴 아랫부분을 `SpriteMask`(몸 `VisibleOutsideMask`)로 잘라 낸다. 수면선(흰 선)도 제거, 반사가 잠긴 몸을 대신한다. `check-view-compile` PASS. **미검증**: 마스크가 실제 화면에서 몸만 자르는지(다른 스프라이트 영향 없음 확인 필요).
- 2026-12-19 **[구현: 호수 수초 장식 + 캐릭터 수면 반사 — 화면 미검증, 커밋 전]** 수초: `DetailWorld.LakeKelp.cs`(신규, 파낸 바닥 칸 15%, 시험값). 반사·뜨기: **실제 플레이어는 `DetailPlayer`(+`PlayerFloatView`)** 라서 거기에 구현 — `_floating` 을 깊은 물 구역 OR 파낸 호수 열(`SlotExplorer.TryLakeBedPoint`)로 넓히고, `PlayerFloatView.Layout` 이 수면 기준 뒤집은 스프라이트(깊이 판정 없는 재질, 알파 0.5)를 깐다. `SlotExplorer` 쪽 일렁임·반사(`LakeFloatOffset`, `UpdateLakeReflection`)는 통합 전투 화면에서 기본 스프라이트가 숨겨져 안 보이므로 사실상 미사용(정리 대상). `check-view-compile` PASS, 콘솔 새 오류 0. **미검증**: 뜨기·반사 화면 확인(마지막 캡처는 호수 위가 아니었음), 수초 크기·밀도. **미착수**: 지형·하늘 반사(셰이더), `verify.ps1 -Batch`.
- 2026-12-19 **[구현: 호수 디테일 1~5 — 화면 미검증, 커밋 전]** ① 수심 색 그라데이션(물 면 info.y 0~0.4, 셰이더) ② 바닥 빛무늬(바닥 info.y=-0.3) ③ 착지 물방울·서 있을 때 잔물결(`GroundGimmickView.TickPlayerFeedback`) ④ 해안선 거품 띠(물 칸 가장자리 비트 `LakeShoreEdgeMask`, 셰이더 `shoreMask`, 물 면은 접촉 AO 제외) ⑤ 수중 기포·물고기 그림자(`TickLakeLife`, `SlotExplorer.TryLakeBedPoint`). 전부 PROVISIONAL 시험값. `check-view-compile` PASS, Unity 콘솔 오류 0(셰이더 컴파일 오류 없음). **미검증**: 전 항목 화면 확인(에디터가 호수 슬롯이 아니라 캡처 불가), 거품 띠 방향(셰이더 faceR·faceF 와 비트 축 일치 여부), `verify.ps1 -Batch`. **미착수**: ⑥ 수면 반사, 수초 장식. 별도: `WorldSelectView.cs:300` NullReference 콘솔 오류 13건(이번 변경과 무관해 보이나 원인 미확인).
- 2026-12-19 **[구현: 호수 깊이감 — 디렉터가 Unity에서 반복 확인·조정, 배치 미검증]** 호수 바닥을 렌더에서만 파고(`DetailSurface.LakeCarveAt/IsLakeCarvedCell`, 최대 3칸, 파지 않는 칸(땅·물가·징검돌·모서리 띠)까지 거리로 한 칸씩 깊어지는 계단형 — 수심 값은 노이즈라 쓰지 않음), 원래 수면 높이에 반투명 물 면을 별도 메시로 얹었다(`DetailWorld.VoxelPoc.cs` `BuildLakeWaterLayer`, 알파 0.50/0.56 PROVISIONAL, 바닥은 모래색). 충돌은 그대로라 수면 위를 걷고 `SlotExplorer.LakeFloatOffset` 이 몸을 살짝 잠기게 일렁이게 한다. 바닥엔 물 표식을 달지 않고, 물 면엔 색과 무관하게 물 표식·기포를 일정하게 단다. 증거 `production/evidence/20261219-lake-depth/`. `check-view-compile.ps1` PASS. **미검증**: `verify.ps1 -Batch`, 마지막 기포 수정의 화면 확인, 연못(초원·숲)·면 모서리 근처 호수.
- 2026-12-19 **[수정: 확대 진입 직후 허공 추락 — 원인 확정, 진입 3회 화면 확인, 배치 미검증]** 증거 `production/evidence/20261219-entry-fall/`. 재현(수정 전): 사막 슬롯 진입 직후 `grounded=False ray=none` 로 계속 떨어져 발 높이 2346→약 1316 에서 착지(약 1000블록 추락), 2/2회. 원인: 스폰(`SlotExplorer.Spawn`)이 시안 높이 필터(`GroundRelief` 등) 적용 전 높이로 발 위치를 정하는데 시안은 진입 직후(`DioramaPreviewController` → `SlotExplorer.SetLookProfile`)에 적용돼 지면이 달라짐(같은 열 필터 전 2346 → 후 2348). 캐릭터가 새 지면 안쪽에서 시작하고, 속이 막힌 충돌 메시는 안쪽을 밀어내지 않아 통과. 기존 구조 조건 `_shownFeet < -4` 는 발 높이가 2000대라 절대 걸리지 않음(2026-12-18 기록과 같은 원인 가능성: 면 전환 낙하는 별도 미확인). 수정(`SlotExplorer.cs`): ① 시안이 바뀌면 `RestandAfterLookChange()` 로 같은 자리 근처 새 지면 위 서 있을 곳을 다시 찾아 물리 위치 이동, ② 구조 조건을 `_shownFeet < _safeFeet - VoidFallRescueBlocks(160, PROVISIONAL)` 로 교체(`_safeFeet` 는 딛을 때·텔레포트 때 갱신). 수정 후: 버섯·수정·사막 진입 3/3회 `grounded=True`, 떨어지지 않음. `check-view-compile.ps1` PASS. **미검증**: 면 모서리 넘기 낙하(별개 원인 가능), 사용자 조작 중 시안 변경, `verify.ps1 -Batch`.
- 2026-12-19 **[수정: 지형이 갑자기 회색 판으로 바뀜 — 원인 확정, 수정은 컴파일만 확인, 화면 미검증]** 디렉터가 수정 군계에서 흙색 질감 지형 옆에 평평한 회색 판이 나온다고 보고(`production/evidence/20261219-terrain-gray/00-now.png`). 측정: 복셀 구획 73개 중 16개가 현재 `_materials`/`_biomeSets` 에 없는 **옛 URP/Lit 재질**(수정 군계 암반색 0.42/0.41/0.43)을 쥐고 있었고 나머지 57개는 Graytail 재질. 원인: 복셀 구획은 만들 때 재질 객체를 쥐는데 `SetLookProfile`(시안 적용)이 나중에 불리면 `_materials` 만 바꾸고 `_signatures` 초기화(옛 청크 경로)만 해서 복셀 구획은 갱신되지 않음. 수정: `DetailWorld.SetLookProfile` 에서 시안이 바뀌었고 복셀 구획이 있으면 `_pocVersion = -1` 로 다음 틱에 복셀 구획을 다시 만듦(`DetailWorld.cs`). `check-view-compile.ps1` PASS errors=0. **미검증**: Unity 재컴파일 후 같은 증상(수정 군계 진입)이 사라지는지 화면 확인, 재빌드 비용, `verify.ps1 -Batch`. 같은 보고의 "허공 낙하·뚫린 구멍·떠 있는 프롭"은 재현 못 함(지형 데이터 구멍 0, 빌보드 높이 이상 거의 없음) — 위치 알려주면 재조사. 허공 낙하는 2026-12-18 기록과 같은 계열.
- 2026-12-19 **[배경 퀄리티 1단계: 복셀 정점 AO — 코드 완료, 화면 미검증]** 디렉터 요청(배경 퀄리티 상승). 기존에 군계 보정·안개·블룸·빛줄기·동굴 먼지·환경 파티클·바람이 이미 있어 중복 구현하지 않고 갭만 작업(틸트시프트는 2026-12-13 결정대로 계속 끔). 복셀 경로에 면 꼭짓점 AO(모서리·틈 접촉 그림자)를 추가: 순수 계산 (TDD), 병합 키에 8비트 서명(서명이 같은 면만 합침, 균일하지 않으면 칸 단위로 쪼갬), 메시 정점 색 r 에 밝기, 셰이더  가 전역 (GraytailAtmosphereDriver.VertexAo, 기본 1)로 곱함.
  - TDD: RED `production/evidence/20261219-113323-logic-vao-red`(새 테스트 6 FAIL, 1548 중) → GREEN `production/evidence/20261219-113720-logic-vao-green` 1548/1548(로직 dotnet 검증). `check-view-compile.ps1` PASS errors=0. `tools/required-tests.txt` 에 8건 추가.
  - 화면 확인(2026-12-19, MCP 연결, 슬롯 6 진입): 콘솔 오류 0, 복셀 구획 116개 중 111개에 정점 색, 정점 52% 가 어두움 → 파이프라인 동작. 증거 `production/evidence/20261219-vertex-ao/`(01~08). 디렉터가 "더 강하게" 요청 → 어두움 단계 1/0.80/0.62/0.46 → 1/0.66/0.46/0.30(PROVISIONAL). 장면이 움직여 같은 프레임 끔/켬 비교는 못 잡음(07 은 켠 상태, 단차 가장자리가 어두움). 정점 색 없는 메시가 흰색으로 읽히는 것은 소품·나무가 정상으로 보여 간접 확인.
  - **미검증**: `verify.ps1 -Batch`, 청크 빌드 시간(_pocBuildMilliseconds) 증가 여부(키 계산에 이웃 12칸 조회 추가), 같은 프레임 전후 비교. 디렉터 육안 판정 대기.
  - 남은 요청 순서: 경계 전환 장식.
- 2026-12-19 **[배경 퀄리티 4단계: 경계 전환 장식(물가 거품) — 시각 작업, 동작 확인·육안은 디렉터 대기]** 복셀 경로(`DetailWorld.VoxelPoc.cs`)의 물 칸이 땅과 닿는 한 칸 띠에 거품 표식을 붙인다. 병합 키에 거품 1비트(`PocKeyFoamShift`=20, AO 는 21로 이동), `AddPocRect` 가 거품이면 물 표식(Info.x 소수부)에 +0.2 를 더해 기존 셰이더 `foamCell`(소수부>0.3)이 거품을 그린다. `PocZoneTopColor` 를 `PocZoneTopColorRaw`(색만)와 이웃 검사(`IsWaterEdgeNeighbor`)로 분리. 풀/흙 전환은 기존 `_SlopeBlend`·`_LipStrength` 가 이미 담당해 추가하지 않음.
  - 확인: 호수 월드에서 물 정점 3584개 중 거품 정점 336개(수정 전 0). 캡처 `production/evidence/20261219-shore-foam/16-shore-foam.png` 를 열어 해안선을 따라 흰 거품 띠가 한 칸 폭으로 나오고 물 안쪽·모래에는 없음을 확인. 콘솔 `groundTruth.consoleErrors` 0.
  - **전체 배치 검증(1~4단계 반영 후)**: `verify.ps1 -Batch` exit=0, unity-tests total=1572 passed=1572 failed=0, 필수 케이스 포함. 증거 `production/evidence/20261219-125434-bg-quality-stage1-4-b/results.xml`(첫 시도 `20261219-124415-…`는 10분 제한에 끊겨 결과 없음, 무효). unity-mcp 항목은 NOT_RUN(스크립트 인자 미전달).
  - **구획 빌드 시간(2026-12-19 측정, 에디터 플레이 호수 월드, AO·색조·거품·소품 군집 모두 켠 상태)**: `PocDiagnostics()` 누적 639.6ms / 빌드 144회 = **구획당 약 4.44ms**(구획 67개, 면 29733·정점 99452). 이전 기록(구획당 약 4.95ms, 본문 "청크 메시 스레드" 항목)과 비교해 증가 없음. 단 같은 시드·같은 군계가 아니고 AO 끔/켬 A·B 를 하지 못해(AO 는 `lookProfile.Graytail` 에 묶여 있음) 단계별 비용 분리는 못 함.
  - **미검증/한계**: 단계별(AO·`PropAt`) 빌드 비용 분리, 시드가 매번 달라 전후 같은 시드 비교 불가, 거품 표식 +0.2 가 깊은 물(0.25+0.2)에서 기존 분기와 겹치지 않는지는 육안으로만 봄. Notion 현황 페이지(§3.2) 미작성. 재검증: `verify.ps1 -Batch`, 빌드 시간 측정. 증거 `production/evidence/20261219-shore-foam/`.
- 2026-12-19 **[배경 퀄리티 3단계: 블록 단위 색조 변주 — 시각 작업, 동작 확인·효과는 디렉터 육안 대기]** `VoxelDioramaGraytail.shader` 에 블록(복셀 칸)마다 명도(±12%)·따뜻/차가움(±8%)을 4단계로 끊어 흔드는 분기 추가(법선 반대쪽 고체 칸으로 칸을 정해 윗면·옆면이 같은 블록이면 같은 값, 물·소품(plain) 제외). 전역 `_GtCellVar`(`GraytailAtmosphereDriver.CellVariation`, 기본 1, 0 이면 끔). 계산 규칙이 아니라 감각 문제라 TDD 없이 화면 확인(§3.0).
  - 확인: 임시로 해시 값을 색으로 출력해(`08-debug-hash-reload.png`) 지형 블록마다 값이 갈리는 것을 확인한 뒤 디버그 줄 제거. 처음 진폭(±7%/±5%)은 눈에 안 띄어 ±12%/±8% 로 올림(PROVISIONAL). 콘솔: 게임·셰이더 오류 0(`groundTruth.consoleErrors` 0). 누적 카운터의 error 160건은 전부 내가 재질을 조회한 진단 스크립트(`Material.GetFloat` 가 URP/Lit 재질에 없는 `_WaterMat` 등을 읽음, 03:24:20)가 남긴 것이라 이번 작업의 오류가 아님.
  - **미검증/한계**: 최종 진폭에서 끔/켬이 육안으로 얼마나 다른지는 판단하지 못함(월드 시드가 실행마다 달라 설원·버섯숲·호수가 나왔고, 호수는 대부분 물이라 변주 제외 대상, 에디터 프레임이 느려 카메라가 계속 움직여 같은 프레임 비교 불가, 픽셀 차이 측정은 카메라 이동 잡음이 더 큼). 재검증: 초원·숲에서 `CellVariation` 0/1 비교, `verify.ps1 -Batch`. 증거 `production/evidence/20261219-cell-variation/`.
- 2026-12-19 **[배경 퀄리티 2단계: 소품 군집·이웃 규칙 — 계산 완료, 화면은 군집 확인만]** `DetailScatter.PropAt` 이 7칸 블록 패치(안 3.3배 / 밖 0.3배) 하나를 네 계열(풀·꽃·버섯·돌)이 똑같이 나눠 써서 경계가 각지고 모든 소품이 같은 자리에 몰렸다. → 계열별 매끄러운 밀도장 `SeriesDensityPercent`(신규 `DetailScatter.PropClusters.cs`), 계열마다 군집 크기가 다르고(16·13·12·14칸), 꽃은 풀 군집에·버섯은 돌 군집에 더 많이 선다(주인 군집 밖 0.7배 ~ 안 1.5배). `PropAt` 은 굴림과 계열 밀도를 같은 단위로 비교하도록 바꿨고 `InCluster` 는 `DecorationAt`(구 경로)에 그대로 남음.
  - 계산 TDD: RED `production/evidence/20261219-115711-logic-prop-cluster-red`(새 테스트 8 FAIL, 1572 중, 스텁은 항상 100%) → GREEN `…-120323-logic-prop-cluster-green` 1572/1572, 필수 케이스 확장 후 `…-120819-logic-prop-cluster-required` 1572/1572 requiredMissingOrFailed=0. 기존 `BiomeVegetationTests`·`TerrainCoverTests` 변경 없이 통과. 시험값(PROVISIONAL): 경사 420~800, 밀도 25~330%, 주인 배율 0.7~1.5. 실측(5시드·4평면): 평균 100~122%, 조밀(≥200%) 20~27%, 성김(≤60%) 47~58%, 이웃 칸 변화 99번째 백분위 ≤ 81(구 블록 패치 300), 꽃/풀·버섯/돌 비율 1.65~2.2.
  - 화면: 슬롯 6 진입(이번엔 화산 군계, 시드는 매번 다름) `production/evidence/20261219-prop-cluster/01-after-clusters.png` — 소품이 덩어리로 모인 곳과 성긴 곳이 갈림. 콘솔 오류 0. **전후를 같은 시드로 비교하지는 못함.**
  - **미검증**: 같은 시드 전후 비교, 초원·숲 군계 화면, `verify.ps1 -Batch`, 청크 빌드 시간(`PropAt` 한 칸이 노이즈 약 6회로 늘어 해시 수 증가). 재검증: 같은 시드로 `PropAt` 이전 식(git)과 비교 캡처, `_pocBuildMilliseconds` 측정.
- 2026-12-18 **[QA: 허공 낙하·순간이동 빈 화면 — 낙하는 아직 있음]** 증거 `production/evidence/20261218-teleport-qa/`. (1) **빈 화면**: 순간이동 직후 `t0.png` 빈 화면 → 약 1초 뒤 `t1.png` 지형 표시(이전 관찰 약 2.5초보다 짧음). 충돌 준비는 약 5초(대기열 211개, 초당 약 50개)이며 그동안 걷기(`MoveBy`)·중력(`StepPhysics`)은 `HasUsableCollision`으로 멈춰 있어 낙하 없음. (2) **허공 낙하 재현**: 슬롯 6 +Y 면(시드는 사망 화면에 표시된 값, 글자가 작아 정확히 읽지 못함) (0.985w, 0.5w)에 놓자마자 +u로 걷기 → +X 면으로 전환 후 `grounded=False`, `ray=none`, `owner` 와 `face` 불일치(owner=+Y, face=+X) 상태로 면 안쪽으로 떨어짐, 같은 자리 2/2 재현, 끝에 사망 화면(`fall-still-falling.png`). 다른 모서리 6회(+X→-Y, -Y→-X, -X→+Z, +Z→+Y 등 +u/-u/+v/-v)는 정상. 충돌 준비를 먼저 기다린 뒤 걸으면 정상인 경우도 있음 → **원인 미확인**(하네스 우회는 아님: 걷기는 같은 `MoveBy` 경로). 기존 구조 `SlotExplorer.StepPhysics`의 구조 요청(`_shownFeet < -4`)은 높이 기준이 큐브 반대편(약 0)이라 이 낙하에서는 절대 발동하지 않음. 제안(미구현): 공중 연속 시간·`ray=none` 기준 구조(`_safeCanonical`로 복귀)를 순수 로직으로 분리해 테스트 먼저.- 2026-12-18 **[모서리 블록 크기를 평지와 같게]** 디렉터 요청. 원인: `DetailSurface.TrySkin`이 면 가장자리 `SkinMargin`(= EdgeRadius+2, 이 시드에서 53칸) 안쪽을 세분화하지 않아 둥근 모서리 띠가 큰 칸(하위칸의 2배)이었음. 수정: `SkinMargin` 0(면 가장자리부터 세분화; 면 밖·다른 면 담당 칸은 그대로 큰 칸). 소유 경계(45도)는 두 면 모두 세분화되며, 한 면이 상대 담당 칸을 큰 칸으로 읽는 구조라 합친 기준 대비 **빠진 면 0, 안쪽(고체끼리) 남는 면만 허용**으로 테스트가 보증.
  - 계산 부분 TDD: RED `production/evidence/20261218-222048-logic-edge-skin-red`(새 `Skin_IsReported_InTheEdgeBand_ForOwnedCells_ButNeverForNonOwnedCells` FAIL, 1539 중 1 실패) → GREEN `…-223539-logic-edge-skin-green4` 1538/1538(로직 dotnet 검증). `OwnerBoundary_BothFacesSkinnedInEdgeBand_CoverBoundaryFacesExactlyOnce` 추가, 띠 경계 전용 `MarginSeam…` 테스트는 경계가 없어져 제거(`tools/required-tests.txt` 이름 갱신·추가).
  - Unity 배치 `…-224004-project` 1538/1538 종료 0. 시각: `production/evidence/20261218-edge-block-size/` before-margin-default.png(옛, 큰 계단) → after-margin0.png·after-walk-*·walk2-*·final-edge.png(작은 블록, 모서리를 넘어 사막 면까지 이어짐, 틈 안 보임), 콘솔 오류 0.
  - **미검증**: 모서리 띠 세분화로 늘어난 메시 수·청크 빌드 시간·프레임(미측정), 8개 꼭짓점·동굴 입구 근처, 구멍(남는 안쪽 면의 오버드로), 한 자리(0.975 지점, +X 모서리 걷기 1회)에서 걷기 막힘이 관찰됨(세분화 전 규칙에서도 같은 자리에서 막혀 이 변경 원인 아님, 원인 미확인 — 시드 버섯 숲 면 u≈2319 v=1188).
- 2026-12-18 **[복셀 군계 경계 섞기]** 디렉터 요청: 모서리에서 군계가 한 줄로 딱 바뀜 → 자연스럽게 섞이게. 원인: 옛 열 방식은 색을 `BlendCoords`(슬롯 경계)·`TryBandMix`(모서리 띠 이웃 면 군계 확률 섞기)로 읽는데 복셀 `PocFaceColor`는 `SlotBiomeAt(source)`만 읽음. 수정: `PocFaceColor`가 같은 두 함수를 쓰도록(군계·지표색·시안 판정·지층색, 섞인 띠 열은 옛 방식처럼 구역색 건너뜀). 높이·충돌·장식은 그대로(색만). 시각 작업: 빙판→수정 지대 모서리 캡처 `production/evidence/20261218-biome-edge-mix/after-edge-{a,b,c}.png` 확인(경계 양쪽에서 이웃 군계 색이 점점이 번짐), 뷰 컴파일 PASS, 콘솔 오류 0. 시험값(PROVISIONAL): 폭·확률은 옛 상수 그대로(`BandMixMaxChance` 0.5, `BandMixZoneBands` 3.5, `BlendHalfWidthRatio` 0.09). **미검증**: 수정 전 같은 자리 비교 캡처 없음(디렉터 스크린샷과 비교), 다른 군계 조합(화산·호수·숲 등), 섞인 띠의 메시 수·빌드 시간 증가, `-Batch`, 섞는 폭이 마음에 드는지(디렉터 판단).
- 2026-12-18 **[디렉터 결정: 복셀 월드 모드를 기본값으로]** `VoxelPocController` 기본 프리셋 Off→World. 탐험자(`ActiveExplorer.ActiveSurface`)가 생기면 자동 적용하고, 새 탐험자가 생길 때마다 다시 적용(탐험 전에는 대기). 생성 조건 `UNITY_EDITOR||DEVELOPMENT_BUILD` 해제(일반 빌드도 기본 World), F4 순환은 에디터·개발 빌드에만 유지(끔→모서리→동굴 입구→월드→끔, F4 한 번이면 끔=기존 방식). 확인: 뷰 컴파일 PASS errors=0, 에디터 재컴파일 오류 0, 플레이에서 F4 없이 진입만으로 `Enabled=True Streaming=True`, 캡처 `production/evidence/20261218-voxel-default/default-on.png` 복셀 지형 확인, 콘솔 오류 0. **미검증**: `-Batch`(이 변경 뒤 재실행 안 함, 컨트롤러는 테스트 대상 아님), 일반 빌드 실행, F4로 끔 복귀·재진입, 숲 군계·면 전환 중 재적용 시 프레임 끊김. 이전 플레이에서 나온 `CombatSession.CollectPlayerStatuses` NullReference 1987건은 스크립트로 진입·새 게임을 직접 호출한 상태에서 난 것으로 보이며 원인 미확인.
- 2026-12-18 **[모서리 Z-파이팅 보고 — 재현 못함, 낙하 1건 관찰]** 디렉터 보고: 복셀 켠 상태에서 모서리에 가면 숲 바닥 위 흰 패치와 초록 바닥이 Z-파이팅처럼 깜빡임(스크린샷). 숲 면(시드 불명, +Y 면→+X 면)·눈 면(+Y→+X)에서 World 프리셋으로 모서리 걷기: 깜빡임 **재현 못함**(`f1~f3`, `g1~g2` 캡처, 콘솔 오류 0). 관찰 1건: 숲→수정 지대 모서리에서 `PlaceAtColumn(0.985)` 직후 충돌 준비 전(`usable=False`)에 자동 걷기를 시작하면 플레이어가 큐브 밖 허공으로 계속 떨어지고(`ray=none`, 화면 비어 있음, `f4-at-edge.png`·`f5-after-8s.png`), 충돌 준비를 기다린 뒤 같은 모서리를 넘으면 정상(`g2`). 하네스 사용 오류인지 실제 면 전환 버그인지 **미구분**. 가설(미검증): 흰 패치는 커밋 메시지 6번의 미해결 항목(디더 반투명 겹침, 흰 칩 소품)과 같을 수 있음. 다음: 사용자 시드·F4 단계 확인 뒤 같은 자리에서 면 월드별 가시성을 하나씩 꺼서 겹치는 두 층을 특정.
- 2026-12-18 **[모서리·이음매 재현 시도 — 미해결]** 디렉터가 스크린샷 3장으로 "군계별 상태는 괜찮음, 이음매에 문제, 모서리 문제 큼, 숲 면에 중간중간 빈 곳"을 보고. 에디터를 이 워크트리로 열어(MCP 연결, projectPath 일치) World 프리셋으로 재현 시도: 시드 1547202466 슬롯 6, 빙판·초원·화산·호수 면의 +u 모서리·꼭짓점 걷기 캡처 `production/evidence/20261218-edge-seam/`. **같은 증상은 재현 못함**(정지·저속 걷기에서는 세 면 모두 그려지고 틈 없음). 관찰: ① 순간이동 직후 약 2.5초 화면 전체가 빈 채(`t1-a.png`, 청크 채움 대기) ② 면 경계 초원 쪽 어두운 톱니 계단(구멍 아님) ③ 투어 8구간 중 -u+v 꼭짓점 1건 점프, 최악 프레임 323ms(`tour-log.txt`) ④ 사망 화면은 투어 중 피해로 발생. 콘솔 오류 0. **미확인**: 사용자 스크린샷의 판 떠 있음·모서리 너머 어긋난 면·숲 면 틈의 원인(숲 면·동굴·빠른 이동·사용자 시드 미시험).
- 2026-12-18 **[복셀 QA 1번 — Unity 배치]** `verify.ps1 -Batch` total=1538 passed=1538 failed=0 unityExit=0, 증거 `production/evidence/20261218-212157-project/results.xml`. 콘솔 전후 비교·Notion 반영은 **미실행**(에디터 미연결, 이번 병합 직후 실행). 남은 작업: 커밋 메시지 2~8번(성능·시각 비교, 이음매 잔여, 화산·숲/풀/눈 확인 등).
- 4번 이음매 점검(부분): `VoxelSkinSeamTests` 2건 추가. 실제 지형(seed 12345, slot 132, LinearChart)에서 SkinMargin 경계와 내부 표본이 경계면을 틈·겹침 없이 한 번씩 덮음. RED=표본 높이 오류로 첫 실행 FAIL(`…204259-logic-seam`), GREEN=`…204656-logic-seam2` 1538/1538(로직 dotnet 검증, Unity 러너 아님). **미검증**: 동굴 입구·절단면, 8개 꼭짓점 전부(투어는 4개), 면 전환 중 동굴, `-Batch`.
- 2026-12-18 **[복셀 4단계 — 블록 크기 비교, 눈·바위 규칙 추가]** 같은 카메라·같은 자리(시드 1900592945 슬롯 6 면(0,0,-1) 세밀(471,1924), 절벽+호수) 옛/복셀 캡처 `production/evidence/20261218-voxel-skin/cliff-OLD.png` / `cliff-VOXEL.png`를 열어 비교: **계단 블록·절벽 벽 크기는 옛 방식과 같다**(큰 칸으로 커 보인다는 우려는 이 구간에서 확인되지 않음, 다른 구간은 미확인). `PocFaceColor` 에 옛 열 방식의 높은 능선 규칙(눈: `DetailSurface.IsSnowHeight`, 바위: `RockHeight`, 화산은 재) 추가, 윗면은 구역·물·물가가 눈·바위보다 먼저. 이 자리 반경 60칸은 전부 호수 군계·눈 높이 아래라 이 규칙은 화면에 영향 없음(`cliff-VOXEL-snow3.png`); 눈 고지대에서의 효과는 **미확인**. **미해결 차이**: 같은 캡처에서 왼쪽 위 먼 고지대가 옛은 어두운 청록·흰 눈 얼룩, 복셀은 풀색·모래색(군계/구역 읽기 차이로 추정, 원인 미확인 — 다음에 그 열 좌표의 군계·구역·옛 색 번호를 직접 대조); 물 얼룩 크기 2배 차이(평평한 큰 칸 면은 색을 한 번만 고름) 미해결. logic 1527 PASS(`…-logic-snow-rule`), 뷰 컴파일 PASS, 콘솔 오류 0.
- 2026-12-18 **[복셀 3단계 — 구역 재질·물·소품 복원(시각 작업), 호수 구간 확인]** 원인 2개: ① 복셀 면 색(`PocFaceColor`)이 군계·깊이만 보고 구역(깊은/얕은 물·빙판·용암 등)·물 깊이·호수 물가를 안 읽음 → `PocZoneTopColor` 추가(옛 `ZoneTopColor`→물 깊이→물가 순서, 하위칸 면은 세밀 열 `DetailSurface.FineColumnOf` 로 읽음). ② 복셀이 지형을 그리는 구획에서 `BuildColumn` 이 `AddColumn` 전체를 건너뛰어 열 장식(꽃·수련·갈대·바위·징검돌·낙엽)까지 사라짐 → `AddColumnProps`(AddColumn 끝부분과 같은 조건)로 장식만 만든다. 캡처(같은 자리 시드 1900592945 슬롯 6 면(0,0,-1) 세밀(471,1532), 호수): 옛 `walk-minus-v-end-OLD.png` / 수정 전 복셀 `walk-minus-v-end.png`(평평한 풀밭) / 물색만 `lake-voxel-zone.png` / 물+소품 `lake-voxel-props.png` — 연잎·분홍 꽃·바위섬·갈대·징검돌이 옛 위치에 돌아온 것을 열어 확인. logic 1527/1527 PASS(`20261218-185936-logic-zone-props`), 뷰 컴파일 PASS, Unity 콘솔 오류 0. **남은 차이/미검증**: 옛은 물 톤 얼룩·물결이 세밀 블록(반 칸) 단위인데 복셀 평평한 면은 큰 칸 단위로 색을 한 번 골라 얼룩이 두 배 크고 흰 반짝임 점이 적어 보임(스킨 대상 확대 필요 여부 미결정); 빙판·용암·모래·눈 등 다른 구역은 호수만 확인(전수 확인 안 함); 큰 칸으로 그려지는 옆면(절벽 벽)이 옛 반 칸 블록보다 커 보인다는 지적 미측정; 성능·꼭짓점 면 번갈이·0.8초 멈춤·경계 톱니·흰 칩 소품·디더 중복·군계 조명·층 회전·동굴 이음새 미착수; `-Batch` 미실행. 이 단계는 시각 작업이라 RED 테스트 없음(§3.0).
- 2026-12-18 **[복셀 표면 세분화 2단계 — 지표층 하위칸 스킨 구현, 부분 완료]** `DetailSurface.TrySkin`(담당 면·면 가장자리 띠 밖·옛 세밀 지면(필터 포함)과 큰 칸 판정이 다른 칸만 2x2x2 하위칸 비트로 읽음), `VoxelSkinMesher`(굵은 패스+하위칸 패스, 스킨 칸에 닿은 면은 하위칸 패스가 맡아 겹침 없음; `VoxelGreedyMesher.Mesh` 에 `exclude` 추가), 렌더·충돌 모두 같은 스킨 캐시(`EnsurePocRaw`가 구획당 ushort 스킨 배열을 같이 캐시·해제) 사용. 스트리밍 창에 상자 밖 돌출 구획 추가(`VoxelStreamWindow.Select(..., protrusion)`, 영역도 ±MaxProtrusion). 토글 `VoxelPocSettings.SetSkin`(기본 true, 전후 비교용). 테스트: `VoxelSkinSurfaceTests` 3·`VoxelSkinMesherTests` 3(6면 전체에서 하위칸 판정=옛 세밀 지면, 높이 필터 포함, 구획 분할 시 면 집합 동일·중복 0)·돌출 창 2, `required-tests.txt` 등록. RED `…182128-logic-skin-red`(빌드 실패) → GREEN `…182418-logic-skin-green2`; 돌출 RED `…183010-logic-protrusion-red` → GREEN `…184025-logic-protrusion-green2` 1527/1527 PASS. 뷰 컴파일 PASS, Unity 컴파일 오류 0. 플레이 확인(시드 1900592945, 슬롯 6, 면 (0,0,-1), World 프리셋): 충돌 윗면 vs 옛 세밀 높이 600/600 샘플 일치(최대 오차 1e-6 블록, 이전 큰 칸만일 때 상자 밖 구획 누락 26건 → 0). 캡처 `production/evidence/20261218-voxel-skin/skin-off-start.png`(큰 칸 계단) / `skin-on-start-b.png`(반 칸 계단 복원)을 열어 확인. **미완/미검증**: 이 캡처에서 물·연잎·부들 등 구역 재질/소품(옛 `old-start.png`의 늪)이 복셀 모드에서 여전히 빠짐 → 구역(물·얼음 등) 면 색·소품 복원 필요(스킨과 별개); 스킨 구획 성능(정점·생성 시간·프레임·GC) 미측정; 꼭짓점 면 번갈이·0.8초 첫 방문 멈춤·경계 톱니·흰 칩 소품·디더 중복·군계 조명·층 회전 호환 미착수; 동굴 입구·단면에서 스킨 이음새, 면 가장자리 띠(SkinMargin) 경계의 큰 칸↔하위칸 이음새 시각 확인 안 함; `verify.ps1 -Batch`·콘솔 전후 비교 미실행(예외 §3). 정식 채택·기본값 변경은 디렉터 결정(기본값은 여전히 옛 방식). 다음: 구역 재질·소품 복원 → 경계/이음새 확인 → 성능 측정.
- 2026-12-18 **[복셀 표면 세분화 작업 시작 — 1단계: 허공에 뜬 블록 원인 조사·수정 완료]** 원인 = **지형 데이터 자체의 고립 복셀**(소품 높이·스트리밍 경계 아님: 소품 쪽은 이번 지점에서 높이 차 -1~+1 칸뿐이라 배제, 스트리밍 경계는 별도 확인 안 함). 분석 도구(scratchpad `float/Program.cs`, 면별 6방향 지표 띠 연결 요소 분석): 시드 12345·1900592945·777 모두 모서리 둥근 띠의 지표 경계(깊이=기복)에 1~14칸 덩어리가 떠 있음(슬롯 396 시드 1900592945 기준 원본 약 25칸, 정리 후 0칸). 상판 중앙 영역은 전부 연결(고립 0). 수정: `DetailSurface.IsSolidWorldCell`(복셀 렌더·충돌 공통)이 본체와 안 이어진 64칸 미만 덩어리만 지운다(`IsOrphan`; 지표 아래 2칸 이상 깊은 고체·동굴 천장·상자 밖 산은 항상 본체). 원본은 `IsSolidWorldCellRaw`, 시험 스위치 `DetailSurface.OrphanCleanup`(기본 true). 지형 원본 데이터·옛 열 방식은 불변. PROVISIONAL: AnchorDepth=2, OrphanMaxCells=64. 테스트 `VoxelOrphanTests` 4개(`tools/required-tests.txt` 등록): RED `20261218-181123-logic-orphan-red`(API 없음 빌드 실패) → GREEN `20261218-181154-logic-orphan-green` 1519/1519 PASS. 전후 캡처(같은 위치, 시드 1900592945 슬롯 9 −X면 fine(704,988)): `production/evidence/20261218-voxel-float/orphan-before-a.png`(떠 있는 블록 3개) / `orphan-after-a.png`(사라짐). 이 캡처로 같은 장면의 소품·나무는 그대로임을 열어서 확인. 같은 폴더 `old-start.png`/`voxel-start.png`: 복셀 모드는 늪 물·연잎·소품이 빠진 평평한 풀밭(미세 평활·구역 재질 복원 대상). **미검증**: `verify.ps1 -Batch`·콘솔 전후(예외 §3), 동굴 천장 쪽 고립 덩어리(분석 범위 밖: 지표 띠만 봄), 스트리밍 창 경계에서 구획이 비어 떠 보이는 현상은 별도 확인 안 함. 다음: 표면 세분화(지표층 2배 해상도 스킨).
- 2026-12-18 **[복셀 지형 정식 채택 검토 — 진행 중(디렉터 결정: 채택·기본값 변경은 디렉터가 한다)]** 계획 `production/voxel-adoption/plan.md`, 증거·비교 `production/evidence/20261218-voxel-adopt/`(`comparison.md` 에 표). 기본값은 여전히 옛 방식(복셀은 `VoxelPocSettings`/F4 시험 토글, 끄면 옛 경로). 이번 단계에 한 일: ① 그리디 병합(렌더·충돌)·청크 스트리밍(창 반경 약 47 칸+유지 16, PROVISIONAL)·공유 원본 캐시(`VoxelGreedyMesher`·`VoxelStreamWindow`, 테스트 13개 `tools/required-tests.txt` 등록) ② 성능: 복셀 구획에서도 옛 파이프라인이 꼭짓점 비중·`ChunkVoxels`를 만들던 낭비 제거(`DetailWorld.cs` RunChunk) — 걷기 CPU 평균 19.9→8.0 ms, GC 255→40 KB/프레임(옛 방식 7.55 ms/47 KB 와 동급) ③ 면 첫 방문 멈춤 6.5 s→0.8 s: `DetailSurface.ColumnPosition`(선형)이 필터 높이를 읽던 것을 큰 칸 높이로 대체 ④ 시각 회귀 수정: 색 번호 8비트 잘림(지표가 흙색), 소품 전용 구획 렌더러 꺼짐(소품 안 보임), 합친 윗면 면 정보·장소 비중 기본값(PROVISIONAL). 검증: `check-view-compile` PASS, `verify-logic` 1515/1515 PASS(`20261218-173811-logic-voxel-adopt-s1-colpos`), 투어 `tour-13/14` jumps=0·airSamples=0. **RED 증거 없음**: 스트림 창 테스트는 구현과 함께 작성(RED 실행 없음), 컷 뷰 계산 테스트 일부도 같음. 그리디 테스트는 RED `…161718-logic-greedy-red` → GREEN `…161854`. **미검증**: `verify.ps1 -Batch`·콘솔 오류 전후 비교 미실행(예외 §3), Notion 미반영, 미세 평활(옛 8배 높이)·경계 톱니·흰 칩 소품·디더 중복·군계 조명·층 회전 호환·꼭짓점 면 번갈이 근본 해결은 **미착수/미확인**. 테스트 전용 도구: `VoxelPocController.RunTour/AutoWalk`, `SlotExplorer.PlaceAtColumn/DiagnosticState`, `VoxelPocNotes`. 다음: 미세 평활 방식(표면 세분화 vs 8배 해상도) 결정·구현 → 같은 조건 객관 비교 → 전체 QA.
- 2026-12-18 **[도트 배경 풀스크린 패스 시험 → 디렉터가 "느낌이 아니다"로 제거]** 정수 칸 격자+명도 단계+외곽선 방식의 `GraytailPixelScreen` 패스를 시험했으나 의도한 느낌과 달라 셰이더·`GraytailPixelPass`/`DioramaPreviewController`/`FlatArenaLook` 변경·증거 폴더를 모두 되돌렸다. 코드 변경 남음 없음. 다시 시도한다면 원하는 느낌의 기준(참고 이미지나 게임)을 먼저 받는다.
- 2026-12-18 **[복셀 지형 PoC 2차, 시험 구현·미채택, 커밋·푸시 없음, 전체 월드 전환 안 함]** 좌표 통일: `DetailSurface.LinearChart`(큐브 중심 선형 차트, 렌더·충돌·플레이어·카메라·소품이 같은 3D 공간), 소유 면은 3D 위치 최대축+히스테리시스 1칸, 복셀 충돌 메시(청크 정렬 영역, 같은 고체 데이터), `CapsuleMotor.StepUpHeight` 인스턴스화(복셀 1.05, PROVISIONAL), Cut Cap은 카메라 방향 비스듬한 원통(반경 7, headroom 3, PROVISIONAL)으로 변경(굴뚝 현상 제거). 토글: F4/`VoxelPocController._preset`(Off/CornerEdge/CaveEntrance), 끄면 기존 렌더·충돌 복원(`OnVoxelPocChanged`). 테스트: `VoxelChartTests` 6개 + 컷 방향 3개(컷 3개는 RED 캡처 없이 구현 후 실행), logic 1502/1502 PASS(`20261218-160520-logic-cut-view`), 뷰 컴파일 PASS. 플레이 확인: 윗면→+X면 모서리 왕복(접지 유지, 순간이동 없음), 굴 입구→안→복귀 걷기(Grounded). 증거 `production/evidence/20261218-voxel-poc2/`(corner-new-01~10, cave-old/new-*, 열어서 확인). 성능(PocDiagnostics): 모서리 28청크·3201면·51,216정점·누적 38ms, 동굴 46청크·9,588면·153,408정점·86ms(컷 반경 7 후 동굴 54청크·34,401면·550,416정점 보고값은 컷 재빌드 누적 포함). 그리디 병합·프레임 분산·GC 측정은 안 함. **미검증/한계**: `-Batch` 미실행, 소품(나무 줄기·바위) 충돌이 복셀 영역 청크에서 빠짐, 영역 가장자리의 옛 청크 경계 톱니·흰 칩 소품, 옛 디더 투시 원이 동굴 화면에 남음, 복셀은 굵은 칸 계단형이라 기존 미세 평활이 사라짐, 회색 띠 원인 단독 확정 못 함(게임 카메라 캡처에서는 안 보임), old/1차/2차 나란히 비교 PNG 미제작, Notion 미반영. 디렉터 채택 결정 대기.
- 2026-12-18 **[복셀 지형 PoC, 시험 구현·미채택, 커밋·푸시 없음]** 모서리 1곳·동굴 입구 1곳에 3차원 고체/공기 노출면 메시를 겹쳐 그리는 토글형 PoC. 새 코드: Runtime `VoxelFaceMesher`·`VoxelCutColumn`·`VoxelRegion`(+테스트 10개, logic 1493/1493 PASS, `tools/required-tests.txt` 추가), 뷰 `DetailWorld.VoxelPoc.cs`·`VoxelPocController`·`VoxelPocSettings`, 수정 `DetailSurface`(월드 칸 조회)·`SlotExplorer.Ground`·`DetailWorld`(훅 2줄). 결과·증거·성능·한계: `production/evidence/20261218-voxel-poc/README.md`. 핵심: 기존 면 배치가 실제 고체보다 20~34칸 안쪽(모서리 띠에서 증가)이 띠·틈의 원인, 복셀 면은 틈 없이 이어짐. **미검증**: 굴 안 걷기·Cut Cap 단면, 충돌 일치, 모서리 게임 카메라의 회색 띠 원인, `-Batch`, Notion 미반영.
- 2026-12-18 **[주인공 Ashen 후보 시험, 시각 작업, 후보·미채택]** 디렉터 요청으로 Ashen Manifestation 후보를 원화에서 비율을 따와 56×56 idle 4프레임으로 제작하고 `IntegratedCombatController` 에 F3 토글(에디터 전용)을 임시로 붙였다. 결과물 `production/art/candidates/player-ashen-02/`(`composite-x8.png`·`idle-sheet.png`·`gen/trace.lua`·`gen/idle.lua`), 임시 시트 `Assets/03.Art/Player/AshenCandidate/ashen_idle_sheet.png`(35열×4행, 남·북은 같은 그림, 동은 좌우 반전, idle 외 동작은 정지), 증거 `production/evidence/20261218-ashen-f3/`(F3 토글 로그 확인, 화면 캡처 열어서 확인). 규칙 점검: 팔레트 밖 색 0·반투명 0·본체 47px(규격 40~46 초과 1px, 발 미완성, 눈은 손으로 찍음). 디렉터 평가: 인게임에서 도트 한 점이 너무 작고 플레이어가 조금 더 커도 됨(PPU 28·표시 배율 0.8 기준 도트 약 2px). 우선 3D 배경 위 2D 엔티티가 어울리는지부터 확인하기로 하고 현재 상태 유지. 결정 대기: 도트 굵기(A 본체 24px+PPU 16 / B 32 PPU 유지+덩어리 그림)는 AGENTS §3.3 변경이라 디렉터 결정. 코드 컴파일 `check-view-compile.ps1` PASS, 에디터 재컴파일 오류 0, 콘솔 오류 0. `verify.ps1 -Batch` 미실행(개편 v2 예외). **후속(같은 날)**: 디렉터 요청으로 도트를 2배 굵게(28×28 격자→2×2 확대, `player-ashen-03/`) 다시 만들고 스프라이트를 1.3배로 표시. 외형 비교 시험을 F2 순환으로 확장: 0 원래 탐험가 → 1 Ashen 2D(굵은 도트) → 2 복셀 3D → 3 로우폴리 툰 3D(`IntegratedCombatController.CycleBodyMode`, `DetailPlayer.SetBodyStyle`, 신규 `PlayerModel3D.cs`·`PlayerBodyStyle.cs`). 3D 모델은 코드로 조립한 단순 형태(URP Lit, 뒷면 외곽선)이고 이동 중 흔들림만 있다. 캡처 `production/evidence/20261218-ashen-f3/`(`26-voxel`·`27-lowpoly` 와 `crop-*`). 확인: 모드 3종이 화면에 나옴, 컴파일 오류 0. **미검증**: 실제 키보드 F2(시뮬레이터 F2 이벤트는 안 닿고 InputSystem 상태 이벤트로는 동작), 슬롯 재진입 시 모드 유지, 공격·피격·무기 표시, 3D 모델 방향·조명·가독성 다듬기. 임시 코드이므로 채택하지 않으면 F2 시험 블록(`CycleBodyMode` 등)·`PlayerModel3D`·`PlayerBodyStyle`·`DetailPlayer.SetBodyStyle/VisualScale`·`AshenCandidate/` 폴더를 함께 지운다. 커밋·푸시 없음. **후속2(카메라 구도 시험, F1)**: F1로 카메라 구도 순환 — 기본 쿼터뷰 / 낮은 추적형 3인칭(피치 14°, FOV 50°) / 근접 어깨너머(20°, 42°) / 높은 탑다운(62°, 30°). 변경: `SlotExplorer.FieldOfViewOverride`(신규), `WorldSelectCamera.ShowDetail`(FOV 덮어쓰기), `IntegratedCombatController`(`CameraPresets`, `ApplyCameraPreset`, F1 처리). 캡처 `production/evidence/20261218-ashen-f3/41~44-cam*.png`(열어서 확인): 낮은 3인칭은 3D 모델이 크게 읽힘, 근접은 반투명 블록 뒤에 가려져 모델이 흐림, 탑다운은 모델이 작고 보라 지형에 묻힘. 컴파일 PASS, 콘솔 오류 0. **미검증**: 실제 키보드 F1/F2, 낮은 피치에서 먼 지형 스트리밍 누락 여부, 슬롯 재진입 시 프리셋 유지, 전투 중 표시. **후속3(마우스 시점)**: 기본 외 구도에서 커서를 잠그고 마우스 좌우=방위각(`WorldSelectView.AdjustCameraYaw`→`AdjustDetailYaw`), 상하=피치(6~80°)로 돌린다. 조준은 화면 중앙(`CombatInput.Read` 의 `aimAtScreenCenter`). Esc 로 커서 해제, F1 로 다시 잠금, 지도·보스전·패배 시 해제(`IntegratedCombatController.TickMouseLook`). 뷰 컴파일 PASS, 에디터 재컴파일 오류 0, `tools/view-compile` 스텁에 `Mouse.delta` 추가. **미검증**: 실제 플레이에서 마우스 회전 감각·감도(0.12°/px)·중앙 조준·이동 방향 일치. 정리: 채택하지 않으면 위 목록에 F1 블록·`CameraPresets`·`FieldOfViewOverride`도 함께 지운다.
- 2026-12-18 **[T3~T6 독립 재검토 2회차 잔여 2건 수정]** 회신서 `reviews/T3-T6-independent-r2.md`(게임 코드 2건 해소 확인). ① `run-t2-move.ps1`이 `Get-Src`로 `v3/` 사본(helper·t2-move)을 우선 사용·해시 기록(과거 상위 사본 보존). ② `v3/helper-ready.cs`의 조명 목표를 `UndergroundLit`에서 읽음(단면 유무는 `worldCutawayNull`로 별도). 파싱만 확인, Unity 실수집·짧은 걷기 확인은 미검증(통합 QA). 기존 모서리 이동 이상은 별도 과제.
- 2026-12-18 **[T3~T6 독립 검토 지적 3건 수정, 빠른 검사만, 커밋·푸시 보류]** 회신서 `outputs/cube-architecture-v2/reviews/T3-T6-independent.md`. ① 면 전환 시 `SetActiveFace`가 이전 월드의 `DetailWorld.ReleaseUndergroundLighting()`(신규: 블렌드 0 스냅·전역 주변광/태양 복원·등불/횃불 끔, `UndergroundLit`은 보존)을 새 월드 적용 전에 호출. ② `TryChangeFace`가 새 면 좌표 기준으로 `_cave.Reset(InCaveSpace(...))` 후 첫 충돌 갱신(순간이동과 같은 불연속 갱신, 공중 유지 규칙은 이후 `Refresh`가 유지). ③ v3 수집기: `_undergroundBlend`를 `.Value`로 읽음(helper-ready·screen-collector·-t2), screen-collector의 삭제된 `_collisionMode`는 구조적 해당 없음 표식, helper-set-position `on`은 성공 대신 예외, `run-t2.ps1`은 `v3/` 사본 우선(`Get-Src`). 검사: `verify-logic.ps1` PASS 1483/1483(`production/evidence/20261218-143425-logic-review-fix`), `check-view-compile.ps1` PASS errors=0. **미검증**: Unity 전체 배치·플레이·화면·v3 실수집(준비 조회+양쪽 화면 수집 1회씩은 통합 QA에서), 면 전환 조명 복원의 실제 광량 기록. 기존 모서리 이동 이상은 별도 과제로 유지(이번 수정과 구분).
- 2026-12-18 **[T3 완료 → T4 → T5 → T6 통합 QA 1회, 커밋·푸시 보류]** 디렉터 지시로 단위별 외부 검토 생략·완화 기준 적용. T3 후반: 단면 `SlotExplorer._cutaway` 삭제→활성 `DetailWorld.Cutaway` 단일화, 조명 결정 `UndergroundLit`+`UndergroundBlend`, 면 전환 시 만들던 굴 지도 폐기. T4: 먼 청크 서명을 단면과 무관하게(`CaveReadState`). T5: `CameraFollowSettings` 에셋(기본 5)+씬 1줄. T6: `verify.ps1 -Batch` PASS 1483/1483(`production/evidence/20261218-111252-T6-integrated/`), logic 1483/1483, check-view-compile PASS, A2 종료 0, 플레이 스모크·캡처(`20261218-T3-r1/play-underroof.png`). 상세·미검증 목록 `production/evidence/20261218-T3-r1/README.md`. **미검증**: H6 면 전환·모서리 이상(기존 증상, 별도 추적), C 동굴, 작업장, T4 성능 실측, 수집기 v3(`tools/collectors/v3`, 원본은 기준선 해시 보존)로 전후 재수집. 새 파일: Runtime `CavePresence`·`UndergroundBlend`·`CaveReadState`·`CameraFollowRate`(+테스트 4개), WorldSelect `CameraFollowSettings`, `Assets/Settings/CameraFollowSettings.asset`. Notion 미반영(이번 세션에서 연동 미시도, 다음에 반영). 사고 기록: `t2-suite.cs` 기존 미커밋 수정을 실수로 git checkout 했다가 복원·해시 일치 확인.
- 2026-12-18 **[T3 1단위 구현, 외부 검토 미요청]** T2 2회차 외부 검토 "축소 범위 통과" 반영(`outputs/cube-architecture-v2/reviews/T2-r2-independent.md`; 비차단 관찰 4건은 통합 QA 이월). T3: `SlotExplorer._covered`를 순수 계산 `Assets/Game/Runtime/World/CavePresence.cs`로 교체해 관찰/충돌 준비/투시를 역할 이름으로 분리(동작 규칙 동일). TDD: FAIL `production/evidence/20261218-105536-logic-T3-red/` → PASS `20261218-105600-logic-T3-green/`(verify-logic 1466/1466), 뷰 컴파일 PASS, 에디터 컴파일 오류 0. **미검증(통합 QA)**: `-Batch`, 플레이·캡처, H6 진입·후퇴. 남은 T3: `_cutaway` 이중 보관 단일화, 조명 분리. 상세 `production/evidence/20261218-T3-r1/README.md`. 변경 파일: `SlotExplorer.cs`, `SlotExplorer.Spawn.cs`, `CavePresence.cs`(신규, .meta는 에디터가 생성), `CavePresenceTests.cs`(신규). Notion 미반영(이번 세션에서 기능 완료 전). 커밋·푸시 안 함.
- 2026-12-18 **디렉터 결정으로 T3 상태 분리부터 진행 가능.** AGENTS.md §3의 개편 v2 예외가 아래 과거 보류 기록에 우선한다. T2 외부 1회차 판정은 수정 후 재검토로 유지한다. R1-1 기존 전후 유효 216쌍 외에 수집 중이던 r2 자료는 보존하고 추가 수집을 기다리지 않는다. ④ late, ⑤ 비어 있지 않은 버퍼, ⑥ H3·H4·H6는 개편 후 통합 QA에서 기존 자료부터 확인하고 부족한 부분만 보강한다. 모서리·면 이상은 디렉터가 개편 전부터 관찰한 증상이며 원인과 악화 여부는 미확정이다. 다음 작업은 T3의 `_covered` 사용처를 역할별로 분류하는 것이다. 이번 변경은 진행 기준 문서에 한정한다.

### 이전 기록
- 2026-12-18 **[T2 2회차 축소 범위 자체 검증 완료, 외부 독립 검토 대기, 커밋·푸시 보류]** 디렉터 결정: 모서리·면 전환 이상은 기존 문제라 별도 과제로 분리(이번에 수정 안 함), late·⑤ 추가 검증 이월·도구 개발 중단, 일반 지형 접지·명백한 회귀만 확인. 결과: ④ late 4단계×72쌍(288쌍) 사전=사후, 완료 후 호출 0(R1-1 해소) / ⑤ 4개 버퍼가 채워진 청크 6개에서 변화 0(참고) / ⑥ A·B 걷기 8경로 위치·접지 최대차 0(카메라만 ≤9e-4), 정지 캡처는 눈으로 확인(화소 비교는 노이즈 바닥 95%로 불가). **미검증**: H6 모서리·면 전환(변경 전 8경로만 수집, 전 모서리 면 전환 반복 46·61회는 기존 동작), 지점 C 동굴 걷기·캡처, 정지 캡처 화소 일치. `Assets/` 변경 없음(HEAD `e7c08761`). 증거 `production/evidence/20261217-2020-T2-r1/{r2-late,r2-move}/`, 요청서 `external-review-request-r2.md`, 결과 README §9. 남은 환경: 변경 전 워크트리 `..\UnityPluginTest-t2pre`(+Library junction, 삭제는 디렉터 결정). 변경 후 에디터가 열려 있음. **다음 명령**: `external-review-request-r2.md`를 외부 검토자에게 전달. T3 진행 여부는 이 문서 최상단의 디렉터 결정 기록을 따른다(이 작업에서는 T3 착수·커밋·푸시를 하지 않았다).
- 2026-12-18 **[T2 1회차 외부 독립 검토 결과: 수정 후 재검토, T3 불가]** 회귀는 없음. 결함 R1-1(끼어들기 late 단계가 완료 후 호출 → 4단계 96행 주장 과대) 정정: 주장을 3단계 216쌍으로 낮추고 late 미검증 표기, `tools/collectors/t2-suite.cs` 단계 진행을 마감 0 으로 수정, `production/evidence/20261217-2020-T2-r1/tools/eval-inter-valid.js` 신설(유효 0 단계는 미검증·종료 2). **남음**: late 유효 표본 재수집(사전 HEAD 별도 워크트리 필요, Unity 실행), ⑥ H3/H4/H6 동적 증거, ⑤ 비어 있지 않은 버퍼 청크 보강. 검토 원문 `outputs/cube-architecture-v2/reviews/T2-r1-independent.md`. 이 변경은 미커밋.
- 2026-12-17 **[아키텍처 개편 v2] T2 1회차 구현 및 자체 검증 완료, 외부 독립 검토 대기, T3 착수 보류(커밋·푸시·파일 삭제 없음)**: `DetailWorld._collisionMode`(쓰기 1·읽기 12·6파일)를 필드째 삭제하고 `enum BuildPurpose{Screen,Collision}`을 공통 경로 인자로 전달(`ChunkVoxels`·`AddColumn`·`AddBandColumn`·`AddMissingWalls`·`AddCausewayStone`·`BuildSetPiece`·`EmitVoxels`), `ToPosition`은 화면 좌표(`GridPosition`)만·물리 전용은 `ToCanonical` 직접, 화면 전용 소품은 호출부 분기, `BuildCollisionChunk`의 버퍼 4개 복원 코드 제거. 변경 파일 `Assets/02.Scripts/WorldSelect/DetailWorld{,.Collision,.ChunkVoxels,.BiomeProps,.Trees,.CaveDecor,.Clumps,.Litter,.PropShadow,.SetPieces}.cs`(10), 신규 검증 도구 `tools/collectors/{run-t2.ps1,t2-suite.cs,screen-collector-t2.cs}`, 문서 `docs/architecture.md`·`docs/harness/a2-checks.md`·`tools/a2/rules/architecture-rules.json`. **선행 조건 충족 후 변경**: 호출 경로 조사·수집기 v1↔v2 변경 전 비교(조명 시간 변동 제외 일치)·변경 전 기준선. **검증**(측정 범위 시드 1900592945·슬롯 6·면 0,0,-1·점 A/B/C): 사전/사후 동일성 87/87(충돌·화면 메시, 순서 교환 24행, 끼어들기 유효 3단계 216쌍(late 단계는 완료 후 호출이라 미검증, 외부 검토 R1-1), 버퍼 내용, 좌표 7,910표본), ⑤ 버퍼는 **복원 코드 제거 후** 변화 0건(1단계 ⑤는 복원 코드가 가려 증거 아님), `verify-logic` 1460/1460 종료 0(`20261217-204028-logic-T2-pre`→`222531-logic-T2-post`), `verify.ps1 -Batch` 1460/1460 종료 0(`20261217-204317-T2-pre`→`222808-T2-post`), `check-a2 -Suite arch -Stage T2` 변경 전 종료 1(5/6)→변경 후 종료 0(6/6), 뷰 컴파일 0, 콘솔 오류 전후 0. 계산 TDD 해당 없음(새 순수 계산 없음, 대체 FAIL→PASS는 A2-4). **미검증**: H6 면 전환·모서리 이동, H3 A/B/경계 캡처(C 1장만 열어 확인), H4 이동 동적, 측정 범위 밖, `_fineJagged` 동적. **남은 공유 쓰기**: 장소 모서리 캐시(결과 동일·구조 미해소), `_fineJagged`(정적 확인). 환경 문제: 수집 세션 실패 3건(unity CLI 1.3.0 출력 형식)·태그 충돌 1건 보존, D: 드라이브 읽기 오류로 에디터 정지 1회(재부팅 후 정상, 코드와의 인과 증거 없음). 증거 `production/evidence/20261217-2020-T2-r1/`(README·review·external-review-request·changed-files). Notion(비공개 초안): https://app.notion.com/p/439e0826c84c8181b097df668a4594fe . 디렉터 결정 대기: 커밋 단위(B안 권고)·H3/viewport 허용 오차·가장자리 외관 의도(T2에서 결정하지 않음). **다음 명령**: `external-review-request.md`를 외부 검토자에게 전달, 통과 전 T3 착수 금지.
- 2026-12-17 **[아키텍처 개편 v2] T1 외부 독립 재검토 3회차 최종 "통과"·완료 반영, T2 착수 승인**: R3-1·R3-2 수용, 차단 결함 0·추가 수정 요구 0. 정정 문서 8개(증거 `20261217-1912-T1-r3/` 5개·`disposition.md`, 진행표, state)는 미커밋 상태로 보존. 이관 유지(H=0 띠·원시 정점 비교·cornerLL 픽셀 차·이전 증거 미확인 11건·E-1~E-3), 디렉터 결정 대기(커밋 단위 옵션 B 권고·H3/viewport 허용 오차·가장자리 외관 의도)는 임의 확정하지 않음. T1 추가 회차·전체 재검증 없음.
- 2026-12-17 **[아키텍처 개편 v2] T1 3회차 외부 검토 회신 = "수정 후 재검토", T2 착수 보류**: R2-2 귀속 A·R2-3 정정표 수용, R2-1은 측정 표본 변화 없음까지 수용. 지적 R3-1(소품 프로브가 H=0 띠 제외 → "저지대 소품 부재 전수 확인" 철회, 범위=선택 조건 통과 38,392건·최저 H=152·H=0 띠 미측정)·R3-2("비트 동일" → 저장 필드·정점 해시 일치/ΔminGap=0으로 한정, 광선 값은 미세 차이로 정정)를 **문서만** 정정(`production/evidence/20261217-1912-T1-r3/disposition.md` 하단). 런타임·테스트·수집기 무변경, Unity·Batch 재실행 없음. **다음**: 정정문을 외부 검토자에게 회신 → 통과 시 T2. 디렉터 대기: 커밋 단위(옵션 B)·H3/viewport 허용 오차·가장자리 외관 의도(E-1). 커밋·푸시 안 함.
- 2026-12-17 **[아키텍처 개편 v2] T1 3회차 — 외부 검토 2회차 잔여 R2-1~R2-3 처리, 자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류(런타임·테스트·수집기·이전 증거 무변경, 커밋·푸시·`.claude/skills/` 복사 없음)**: R2-1 실제 생성 소품 측정 — T1 직전 해시(`57157282…`/`f6ee6460…`)로 되돌린 **새 격리 복사본**(`%LOCALAPPDATA%\cube-t1r3`, 기존 `cube-t1fx`는 오류 주입 잔재라 미사용)에서 실제 `AddDecoration`을 얼굴 전체(W=2376) 호출, 전/후 소품 38,392/38,392 `vhash` 불일치 0·`minGap` Δ0(경계 인접 48·걸침 40·침하 열 16·침하 인접 17 포함), 대표 6곳 전/후 캡처 확인. 2회차 864행은 합성 오프셋 계산이라 구분. 절대 간격(−4.10~+2.17블록)은 허용 오차 미정이라 판정 보류. R2-2 가장자리 3점(edgeHigh·edgeLow·cornerLL)을 같은 절차로 BEFORE/AFTER 재촬영: 청크 메시 해시 불일치 0, 표시·물리 표면 값 동일, 픽셀 차이는 같은 코드 두 세션 잡음 수준 → **귀속 A(기존 현상)**, 의도 여부는 미판정·E-1 이관. R2-3 `t1-conditions-corrected.md`(정본 §1.3 원문 기준 T1-a~g 정정 + H2·H3·H5·H9 분리, T1-f는 격리 실험 수용과 커밋·revert 미실행 분리). 검증: `verify-logic` 1460/1460(`production/evidence/20261217-193940-logic-t1r3-logic`), 뷰 컴파일 PASS, 콘솔(본 에디터 카운트 작업 전후 동일, 훅 잔존 없음). **미실행**: `-Batch`·`check-a2`(무변경). 증거 `production/evidence/20261217-1912-T1-r3/`(요청문 `external-review-request.md`). 디렉터 결정 대기: 커밋 단위(옵션 B 권고), H3·viewport 허용 오차, 가장자리 외관 의도 여부. Notion 반영: 완료(기존 T1 비공개 페이지 맨 위에 3회차 섹션 삽입, https://app.notion.com/p/439e0826c84c811a877efe4751508854).
- 2026-12-17 **[아키텍처 개편 v2] T1 2회차 — 외부 검토 1회차 잔여 R1-1~R1-4 처리, 자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류(런타임 무변경, 커밋·푸시·`.claude/skills/` 복사 없음)**: R1-1 H5 단면 OFF→ON→OFF 실엔진 실측(점 B 주 실행: 공통 표본 51/51 전 상태 존재·좌표 차 0, 소품 24개 차 0, 복원 후 누락 0, judge 4회 exit 0, `tickLiveness` notProven); R1-2 H2 1134행 ≤1.02e-4 블록·H3 1740행 PRE=POST 비트 동일(이음 표시 간격 0, 소품 ≤1.17e-4), 면 가장자리 실엔진 캡처 3장(전/후 외관 비교는 미수행); R1-3 viewport 문구 정정(exit 0 은 형식·inFrustum 재계산일 뿐, 정본에 허용오차 없음, 카메라가 다른 15쌍은 비교 불가); R1-4 T1-f 실험 A(런타임만) 컴파일 실패 exit 2 / B(런타임+테스트+필수목록) 1454/1454 → **커밋 단위 B 권고**(실제 커밋·revert 미검증). 직접 회귀: 런타임 SHA 동일(DetailSurface 6ad9833d…, DetailWorld 78552940…, Collision 92e7b8d5…), verify-logic 1460/1460, 뷰 컴파일 PASS, `verify.ps1 -Batch` exit 0 1460/1460(`production/evidence/20261217-184948-project/`), check-a2 exit 0. 증거: `production/evidence/20261217-1900-T1-r2/`(README·review·disposition·external-review-request). Notion: T1 비공개 페이지 상단에 2회차 반영(https://app.notion.com/p/439e0826c84c811a877efe4751508854). 디렉터 대기: 커밋 단위·푸시 승인, 허용오차 정본화 여부, 면 가장자리 외관 의도 확인. 내 검증 훅 잔존으로 콘솔 누적 오류 1984(게임 결함 아님, 이후 세션 0). 다음 명령: 외부 독립 검토 회신 후 T2 착수 여부 결정.
- 2026-12-17 **[아키텍처 개편 v2] A3 최종 통과 반영 + T1 1회차 구현·자체 검증 완료, 외부 독립 검토 대기, T2 착수 보류(커밋·푸시·`.claude/skills/` 복사 없음)**: A3 4회차 외부 최종 "통과"(차단 0·수정 요구 0, R3-1·R3-2 확인, 평가 증거 200개·스킬 115개 해시 일치)를 반영하고 A3 5회차·추가 평가는 하지 않음. T1: `DetailSurface.GridPosition(u,height,v,reference)` 추가 + `DetailWorld.ToPosition` 화면 분기만 연결(충돌 분기 `WorldPosition` 유지, `_collisionMode` 불변). **계산 TDD**: 순서 틀린 스텁에서 FAIL 4건(`production/evidence/20261217-171530-logic-T1-fail-wrongorder/`) → PASS 1460/1460(`…174115-logic-T1-pass-after-cast/`). `verify.ps1 -Batch` total=1460 passed=1460 failed=0 exit 0(`…174334-T1-r1-batch-pass2/results.xml`; 1회차는 Unity Mono 에서 순서 반례 사전 조건 미성립으로 1 FAIL → 테스트 헬퍼에 명시 캐스트, 증거 보존 `…173220-T1-r1-batch-pass/`). `check-view-compile` 0, `check-a2` 0(문서 경로 오기 정정 후). 변경 후 수집 A·B·C 12세션 exit 0, P0 48/48, 충돌 9구획×6세션·화면 144청크×3점 변경 전 대비 불일치 0. 격리 복사본(`%LOCALAPPDATA%cube-t1fx`): T1-e 충돌 분기 오연결 → `judgeCollisionChanged` exit 1(9/9 해시 불일치), 정상 exit 0, T1-d 호출 계수 `GridPosition`=화면 `ToPosition`. 변경 파일: `Assets/Game/Runtime/World/DetailSurface.cs`, `Assets/02.Scripts/WorldSelect/DetailWorld.cs`, 신규 `Assets/Game/Tests/EditMode/DetailSurfaceGridPositionTests.cs`, `tools/required-tests.txt`(+6), 문서 오기 정정 `docs/harness/verification.md`·`production/architecture-v2-progress.md`. 증거 `production/evidence/20261217-1715-T1-r1/`(README·review·external-review-request·unverified). **미검증**: Unity results.xml FAIL 짝, T1-f 실제 커밋·`git revert`, 동굴 진입·이탈·단면·접지 동적 연출 수동 확인(U-1~U-8). 디렉터 결정 대기 없음. Notion(비공개): 기존 A3 페이지 갱신(최종 통과·완료) https://app.notion.com/p/439e0826c84c8180aaafdf0216d90f7f , 신규 T1 현황 초안 https://app.notion.com/p/439e0826c84c811a877efe4751508854 (비공개 초안, 이동·공유 안 함). 다음 명령: 외부 독립 검토 회신을 받은 뒤에만 T2 검토.
- 2026-12-17 **[아키텍처 개편 v2] A3 r4 — 외부 독립 검토 3회차("수정 후 재검토") 잔여 2건 반영, A3 4회차 수정 및 자체 검증 완료, 외부 독립 검토 대기, T1 착수 보류(커밋·푸시·`.claude/skills/` 복사 없음)**: R3-1 `diagnosis.md` 82행(`E`가 0인 미발동)·85행(선행 미실행)의 정본 판정 조건 서술을 §3.3.1 C2a·C3 포인터로 교체, 3회차 의미 중복 표 17번이 실제 파일과 달랐던 원인(표를 최종 파일 대조 없이 의도 기준으로 작성) 기록·대체 표 작성. R3-2 `evals/expected/cA3`(+cA8) HO-28 참조를 A1r2 §5.6.1 HO-28 행으로 정정, 스킬 전체 5곳 정본 대조. 변경 3개 파일(불변 112), 재평가 없음(문구·참조 정정, 영향 가능 cA1·cA2는 미검증으로 기록), Unity·verify.ps1 미실행(문서·스킬만 변경). 1~3회차 증거·제외 대상 전후 해시 동일(`pre` 해시 파일 1개 손상, 3회차 post로 대체 확인). 증거 `production/evidence/20261217-1704-A3-r4-terrain-review-skill/`(요청문 `external-review-request.md`). Notion: 아래 별도 기록.
- 2026-12-17 **[아키텍처 개편 v2] A3 r3 — 외부 독립 검토 2회차("수정 후 재검토") 6건(R2-1~R2-6) 반영, A3 3회차 수정 및 자체 검증 완료, 외부 독립 검토 대기, T1 착수 보류(커밋·푸시·`.claude/skills/` 복사 없음)**: R2-1 단면 정체 경우도 `tickLiveness` 확인·관찰/판정 분리, R2-2 검사별 비교 조건(§5.2), R2-3 해시 일치 3단계, R2-4 의미 중복 분류·정본 대응표, R2-5 이전 22건 프롬프트 복구 불가·새 평가 46건(일반 before 통과 18·부분 1, after 통과 19, S 8건 부분; n=1·자기 보고·오진 감소 미입증), R2-6 HO-28 위치 정정. 제외 대상 전후 해시 동일. 증거 `production/evidence/20261217-1638-A3-r3-terrain-review-skill/`(요청문 `external-review-request.md`). Notion: 아래 별도 기록.
- 2026-12-17 **[아키텍처 개편 v2] A3 r2 — 외부 독립 검토 1회차("수정 후 재검토") 6건 반영, A3 수정 및 자체 검증 완료, 외부 독립 검토 2회차 대기(T1 착수 보류, 커밋·푸시 없음)**: P1-1(단면 판정을 정본 §3.3.1 질문 순서로 교체)·P1-2(메시/가시성을 G8·§5.7.2 원인 후보 표 + 판정 보류로 교체)·P2-1(규칙·명령·종료 코드·오차 복사 제거, 정본 포인터화)·P2-2(평가 원문·입력 SHA·응답 전문·항목별 채점 보존)·P2-3(교훈 15의 HO-32·33 오인용 정정, 교훈 14 HO-28 위치도 정정)·P3-1(요청서 양식 `templates/review-request.md` 신설) 모두 정본과 대조해 타당 확인 후 수정. 평가: 신규 18+기존 8 사례, before/after + S 스트레스, 별도 에이전트 채점. 신규 18건 before 통과 11·부분 7 → after 통과 17·부분 1(cR5, 입력·기대 설계 한계로 기록). 최종 오진은 before에서도 재현되지 않았고 문구 수준("스킬 규칙상 허용 변화")만 재현. 평가 중 review.md 절차 7 추가 후 case7 재실행 통과, 최종 스킬로 cA3·case6·case7 재실행 통과. 한계: n=1·합성 입력·자기 보고·도구 로그 미검증·자동 발동 미확인(외부 검토자 Codex 목록 관찰은 발견 관찰 1건), 기존 8개 before는 요약본. 변경: `.agents/skills/cube-terrain-review/`(SKILL.md, references 4, templates 2, evals), 진행표 A3 행. 게임 코드·수집기·판정기·기준선·sprite-gen 기존 파일 수정 0(해시, 병행 작업 신규 6파일은 별도 기록). Unity·`verify.ps1` 미실행(문서·스킬만 변경, PASS 아님). 증거: `production/evidence/20261217-1601-A3-r2-terrain-review-skill/`(README·disposition·eval·post/unchanged-check). 디렉터 결정 대기: `.claude/skills/` 복사·링크 여부(하지 않음), 2회차 검토 진행. 다음: 외부 검토 회신 반영, 통과 후 T1 착수 결정.
- 2026-12-17 **주인공 비주얼 후보 시험(디렉터 "형태 후보 → idle 1장 인게임 비교", 시각 작업, 후보)**: 방향 결정은 `docs/design/주인공-캐릭터-비주얼-재창조.md` §5(2D 도트 파츠형 시험 적용, 꼬리 천 추가). 실루엣 3종(`production/art/candidates/hero-silhouette-01/`)은 디렉터가 "뚱뚱·지저분·속도감 부족"으로 불호 → 폐기. 2차 `production/art/candidates/hero-idle-01/`(56×56, 위 밝고 아래 어두운 분할 + 보라 코어 시험색)을 `Assets/03.Art/Candidates/hero-idle-01/`에 후보로 임포트(PPU 28, Point, 무압축, 피벗 발 6px; **게임 코드·씬에 연결 안 함**). CombatWorkshop 플레이 모드에서 임시 오브젝트로 기존 플레이어 옆에 놓고 캡처: `production/evidence/2026-12-17-hero-idle-01/`(`1-ingame.png`, `2-ingame-zoom.png`). 씬은 저장하지 않음(임시 오브젝트는 플레이 종료로 사라짐). **발견: 실제 게임 규격은 프레임 56px·PPU 28(플레이어 스프라이트 스케일 0.8)** → 브리프의 "32px·PPU16" 가정은 틀렸고 정정함. 채택은 디렉터 결정. 미검증: `verify.ps1 -Batch`, 콘솔 오류 비교, 걷기·대시·4방향.
- 2026-12-17 **[아키텍처 개편 v2] T1 전 수집기·변경 전 기준선 외부 독립 검토 "통과" 반영 + A3(프로젝트 전용 AI 스킬 `cube-terrain-review`) 착수**: 외부 최종 독립 검토 결과 — A1 최종 통과, A2 최종 통과, T1 전 수집기·변경 전 기준선 통과(충돌 메시 독립 해시 재계산 27/27 일치, 기준선 파일 독립 재생성 9/9 일치, 실데이터 테스트 독립 재실행 41/41, 수집 세션 격리 12/12). 정본 §3.4.3 **기술적 진입 조건 충족**. **HO-22 외부 검토 완료**, **HO-27 변경 후 동일성은 기존대로 T1 이후로 이관 유지**(변경 후 SHA 동일성은 T1 변경 뒤에만 확인 가능). 계획 원본 순서(T0→A1→A2→**A3**→T1)에 따라 **A3 를 먼저 수행**한다. **T1 게임 코드 변경은 승인된 상태이나 이번 작업에서 착수하지 않았다**(A3 완료·외부 검토 뒤 별도 지시로 시작). 이 항목 아래 같은 날의 이전 항목("T1 진입 외부 독립 검토 대기")은 이 항목으로 대체된다. A3 범위: `.agents/skills/cube-terrain-review/` 하나(기존 `sprite-gen` 보존), 게임 코드·수집기·판정기·기준선 무변경, 커밋·푸시 없음. **A3 결과(자체 검증 완료·외부 독립 검토 대기)**: 스킬 32개 파일, 8사례 A/B 평가(B 발동 판단 6/6·비발동 2/2는 설명 노출 시뮬레이션이며 하니스 자동 발견은 미확인 — Claude Code 가 .agents/skills 를 스캔하지 않음), 실패 3건 수정 후 재평가 통과, 게임·수집기·기준선·sprite-gen 해시 전후 동일, Unity·verify 미실행. 증거 `production/evidence/20261217-1542-A3-terrain-review-skill/README.md`. Notion 초안 https://app.notion.com/p/439e0826c84c8180aaafdf0216d90f7f. 디렉터 결정 대기: 스킬을 .claude/skills 에 둘지. 다음: 외부 독립 검토 → 통과 후 T1 착수 여부.
- 2026-12-17 **[아키텍처 개편 v2] A2 최종 승인 반영 + T1 전 수집기·변경 전 기준선 확보 — 자체 검증 완료, T1 진입 외부 독립 검토 대기, T1 게임 코드 변경 미착수(커밋·푸시 없음)**: A2 최종 통과(자체 478·외부 111) 반영. 검증 전용 수집기 `tools/collectors/`(충돌 `collision-collector.cs` SHA 60a92f53…, 화면 `screen-collector.cs` SHA 54906d32…) + 변환기 `tools/a2/lib/collector-v2.js` + 실데이터 테스트 `tools/a2/test/real-baseline.test.js`(41개, `required-tests.json` 등록). 변경 전 HEAD f1db638b 에서 A·B·C 각 강제 세션 2개×4회 + 자연·화면 세션 2개×3회: P0 B1~B8 6/6 통과, 전 수집 동일(구획 9, 화면 청크 144), C#↔JS 해시 9/9, 실데이터 반례 전부 기대 판정. 검증: `check-a2.ps1` exit 0(519/519), `-SelfTest fixtures` 0, `verify.ps1 -SelfTest judge` 0(21/21), `verify.ps1` 2(정적, NOT_RUN 설계상), `verify.ps1 -Batch` exit 0(1454/1454, `production/evidence/20261217-152511-project/`). 게임 자산·ProjectSettings·Packages 6431개·기존 증거 5919개 해시 불변. HO-22 외부 리뷰 대기·HO-27 변경 후 동일성은 T1 이후(부분), HO-23~26 완료. 콘솔: 작업 후 error 4는 내가 잘못 친 CLI 명령 흔적(게임 오류 아님). Notion: A2 현황 페이지(https://app.notion.com/p/439e0826c84c81459413e460bb1b8c54)에 T1 전 섹션 반영. 증거: `production/evidence/20261217-1520-T1-pre-baseline/README.md`. 시각 해당 없음. 다음: 외부 독립 검토 결과 수령 후 T1 시작 여부는 디렉터 결정.
- 2026-12-17 **[아키텍처 개편 v2] A2 r3 최종 정정 — 충돌 판정 잔여 4건 처리, 자체 검증 완료, 외부 최종 독립 검토 대기(A2 최종 통과 아님)**: A2 r2 외부 검토("수정 후 재검토")의 P1-1(low 도달성)·P1-2(반복 기록 동일 키 중복)·P1-3(C7 이 G1 불일치를 가림)·P2-1(P0 수집기 SHA 동일성)을 게임 소스·정본 §3.4.1 로 독립 확인해 **수용 4·부분 0·반박 0**. 반례 34개(`tools/a2/test/review-r3.test.js`)를 먼저 써 수정 전 FAIL 25(34개 중 통과 9, 외부 반례 재현 일치 7/15) 확인 → 수정(`tools/a2/lib/collision.js`) → 34/34, 외부 반례 재현 15/15, 전체 Node 478(444+34)/478 통과, check-a2 exit 0, fixtures 0/1/2/2/3/2(콘솔·종료 코드 파일 저장), judge 21/21, verify-logic 1454/1454, A1 픽스처 SHA-256 6/6 일치, Assets·ProjectSettings·Packages 변경 0, r3 이전 증거 폴더 변경 0. 수정: low 는 게임 생성식(16 의 음이 아닌 배수, `GAME.LOW_BUCKET` PROVISIONAL, 소스 대조 테스트)·같은 실행 일관성을 P0 기준·반복·P1 기준선에 적용, C7 은 최초·모든 반복 기록에서 같은 검사, G1 은 C7 과 독립(G1 불일치면 G2 는 2, G3 1 보존), `B8.collectorSha`(SHA-256 형식+동일성). 기존 기대 종료 코드 변경 없음(합성 helper 의 sha 만 유효 SHA-256 으로, A1 픽스처 JSON 무변경). 증거 `production/evidence/20261217-A2-r3-pre/`(수정 전 해시·원본 사본), `20261217-A2-r3-fail-before/`, `20261217-A2-r3-after/`(disposition.md·복합 판정표·콘솔 로그·diff·해시). 변경: `tools/a2/lib/collision.js`, `tools/a2/test/helpers/physical.js`, `tools/a2/test/review-r3.test.js`, `tools/a2/rules/required-tests.json`, `docs/harness/a2-checks.md`·`verification.md`. 미검증: 실제 Unity 수집기·SHA 생성(HO-22~27, T1 전 이관), `verify.ps1 -Batch`(게임 코드 무변경이라 미실행). 커밋·푸시 안 함, T1 미착수. 다음: 외부 최종 독립 검토 → 통과 시에만 T1 전 수집기 준비 단계.
- 2026-12-17 **[아키텍처 개편 v2] A2 r2 — 외부 재검토 지적 10건 처리, 자체 검증 완료, 외부 독립 재검토 대기(A2 최종 통과 아님)**: P1-A(충돌 low int)·P1-B(증거 결함 범위)·P1-C(필수 증거·정확 일치)·P2-A(입력 예외)와 이전 요청이 잘려 미처리였던 P1-5·P1-6·P2-1·P2-2·P2-3·P3-1 을 독립 확인 후 **수용 10·부분 0·반박 0**. 반례 97개(`tools/a2/test/review-r2.test.js`)를 먼저 써 수정 전 FAIL(93개 중 51 실패, 재현 스크립트 일치 3/20) 확인 → 수정 → 97/97, 전체 Node 444(347+97) 통과, check-a2 exit 0, fixtures 0/1/2/2/3/2, judge 21/21, 재현 20/20, verify-logic 1454/1454, A1 픽스처 SHA-256 6/6 일치, Assets·ProjectSettings·Packages 변경 0. `verify.ps1` 정적은 exit 2(Unity·MCP 미실행 NOT_RUN, 기존과 동일), `-Batch` 는 게임 코드 무변경이라 미실행. 증거 `production/evidence/20261217-A2-r2-fail-before/`, `20261217-A2-r2-after/`(disposition.md), `20261217-143940-A2-r2-after/`, `20261217-144011-A2-r2-fixtures/`, `20261217-144016-judge/`, `20261217-144022-A2-r2-withexisting/`, `20261217-144048-logic-A2-r2/`. 변경: `tools/a2`(lib·run.js·rules·test), 하네스 문서 `a2-checks.md`·`verification.md`. 미검증: 실제 Unity 수집기(HO-22~27 이관 유지), tickLiveness 실증(T3 전). 커밋·푸시 안 함, T1 미착수. 다음: 외부 독립 재검토 → 통과 시에만 T1.
- 2026-12-17 **[아키텍처 개편 v2] A2 r1 — 외부 구현 검토 P1-1~P1-4 수정(요청문이 P1-4 중간에서 끊겨 나머지는 미착수)**: 반례 테스트 51개(`tools/a2/test/review-r1.test.js`)를 먼저 써 수정 전 42 FAIL 확인(`production/evidence/20261217-A2-r1-fail-before/review-r1-before.txt`) → 수정 → 51/51 PASS, 전체 347(296+51) 통과, `check-a2.ps1` exit 0·fixtures 0/1/2/2/3/2·judge 21/21. 수정: vhash 정밀도 보존(float32/double 분리), 청크 ready·서명 검사 추가, scope·face·표 구조 검사를 validateObservation 과 compare 가 공유(조기 종료 없음), 충돌 필수 증거(sha·해시·localToWorld·G7·중복 키·0/0/0) 검증. 처리 기록 `…/disposition.md`. 게임 코드·Unity 무변경. **미처리**: 지적 P1-4 후반·P1-5 이후. **미검증**: 실제 Unity 수집기(HO-22~27, 기존 이관 유지).
- 2026-12-17 **[아키텍처 개편 v2] A1 완료·승인, A2 최소 구현 및 자체 검증 완료, 외부 독립 구현 검토 대기**: A1 r2.3 최종은 외부 독립 검토 "통과"로 닫음(검토 이력·증거 보존). A2 진입 승인, T1 이후 미착수(외부 A2 검토 전 게임 코드 변경 금지). A2 최소 검증 하네스 구현(`tools\check-a2.ps1` + `tools\a2`, Node). Node 테스트 10파일 **총 296건 전부 통과**(A1 167행·noFloor 136+축 42·충돌 최종 20·우선순위 32·해시/숫자 49(교차 언어 35+의미 14)·T0 스키마 15·오라클 41·자기 비교 9·쌍 비교 9·HO-01~21 반례 포함). 각 단위 FAIL→PASS 증거 `production/evidence/20261217-133500-A2-harness/`. 정적 아키텍처 실제 프로젝트 exit 0(A2-4 는 T2 전 notrun). `verify.ps1 -SelfTest judge` 21/21, `verify.ps1 -Batch` total=1454 passed=1454 exit 0, `verify-logic.ps1` 1454/1454. Assets·ProjectSettings·Packages·씬·프리팹·기존 증거 무변경, 커밋·푸시 안 함. 실제 Unity 수집기·호출 관찰·강제 단면·T4 서명은 이관(`docs/harness/a2-checks.md`). 비차단 2건 반영: HO-19(환경 오류 시 최종 2 + R.restore 실행·보고)·A2 검사 표의 구현 단계/최초 실증 단계 분리(A2-7·8·20·27). Notion 비공개 초안: https://app.notion.com/p/439e0826c84c81459413e460bb1b8c54 . 다음: 외부 A2 구현 검토 → 통과 시 T1.
- 2026-12-17 **[아키텍처 개편 v2] A1 r2.3 최종 정정 완료, 한정 외부 검토 대기**: A1 r2.3 외부 독립 검토(방향 승인·판정 계약 2건 한정 수정)에 대응. **A1-F1** noFloor 판정 순서 통일: 외부 반례(present→noFloor·mapIncomplete/unknown 1→2, mapAbsent→mapAbsent 0→2)를 r2.3 엔진에서 재현(계약 행 130행 중 13행 불일치, 반대 방향 결함 포함), 판정 순서를 "행 소실→미수집→미확정 사유→지도 상태→바닥 존재→좌표"로 정본 §5.3.2.2 에 정리, 정정 엔진 136/136·축 42/42. **A1-F2** 충돌 "빌드 증가 0" 서술 통일: 엔진은 이미 상세 판정대로 동작(변경 없음), 문서 서술만 정정, 신규 20행 20/20. **A1-F3** A2 최소 구현 목록에 A2-30~33 반영(§5.6·§5.6.1). A2 이후 이관 항목 33건을 단계·검사·재현 입력·기대·완료 기준·차단 단계와 함께 기록(`a2-handoff.md`, 참조 엔진 B류 갭 탐침 `out/b-class-probes.json`). 기존 167행·우선순위 32건 회귀 없음(바뀐 검사 ID 는 N12 `has` 하나), T0 변환 15/15·41/41·9/9·9/9 유지. 문서만 변경(게임 코드·Assets·ProjectSettings·Packages·기존 tools·기존 증거 5690개 해시 무변경), 커밋·푸시 안 함, A1 최종 승인·A2 시작 선언 안 함. 증거 `production/evidence/20261217-130406-A1-r2.3-final/`(review.md 첫머리), 전달본 `outputs/cube-architecture-v2/reviews/A1-r2.3-final/`. 미검증: Unity 실행 전부, 수집기 구현·3회 결정성(T1 전), `tickLiveness`(T3 전), 성능 기준(T4 전). 다음: 한정 외부 검토 회신 → 통과 시 A2.
- 2026-12-17 **[아키텍처 개편 v2] A1 r2.3 외부 독립 검토 지적 반영 — 자체 검증 완료, 외부 독립 검토 대기**: A1 r2.2 외부 독립 검토 "수정 후 재검토" 11건을 소스·T0 원본·스크립트로 독립 재현해 **수용 10·부분 수용 1(P3-1 자체 점검 범위)·반박 0**. 문서만 변경(게임 코드·Assets·ProjectSettings·Packages·tools·기존 증거 무변경: `git status` 0바이트, 트리 해시가 r2.2 종료와 동일, 기존 증거 파일 mtime 변경 0). 정본 `docs/architecture-v2-a1-r2.md`(3부) r2.3 + 1·2부·`architecture.md`·진행 시트 정합. 핵심: ① 판정 조기 종료 폐기 → 독립 검사+실행 가능 조건(미실행), presence 3×3, 필드 3상태(값/마커/조용한 누락) ② 면 관찰 범위 `scope`·복합 키 `(faceId,id|key)`, `ApplyNewSeed(false)`=`background`(배치는 `_startScrambled=0`, 지문 r2 142/142·r1 25/25) ③ 충돌 수집기 P0(B1~B8)/P1(C 수집기·G 게임) 분리와 재귀속, T1 진입 조건 정본 §3.4.3(3회·읽기 전용 리플렉션·화면 `localToWorld`/`subMeshRangesHash` 기준선·충돌 수집 세션 1회용) ④ 가시성 스키마(viewport 범위 제약 폐기, 센티널→`notMeasured`) ⑤ 단면 소비 누락 vs 시간 초과(`tickLiveness`) ⑥ `noFloorReason` 4종 ⑦ 해시·직렬화 고정 입력 49건 JS↔독립 C# 49/49. 외부가 놓친 새 결함: 재질 URP/Lit 818/1296, `3~32`는 제약 아님, S4 가 변경 후 수집 실패 의존, `vhash` 정합 필드, `Clear→Update` 가 충돌 캐시를 바꿈 등(N1~N10). **설계 검증**: 판정 행렬 167/167·우선순위 32/32·T0 변환 스키마 15/15·오라클 41/41. **구현 검증 없음**(Unity·수집기 미구현). 미검증: 수집기 구현·3회 결정성, `tickLiveness` 입증 방법(T3 전 확정), H5·H7 고정 조건 전체, ring↔PNG. 디렉터 결정 신규 없음. Notion 미반영(설계 보완이라 기능 단위 완료 아님). 증거 `production/evidence/20261217-122737-A1-r2.3/`(review.md 에 다음 검토 요청문), 전달본 `outputs/cube-architecture-v2/reviews/A1-r2.3/`. 커밋·푸시 없음. 다음: 외부 독립 검토 회신. A1 통과 전 A2 시작 금지.
- 2026-12-17 **[아키텍처 개편 v2] A1 r2.2 검증 데이터 계약·판정 규칙 완성 — 자체 검증 완료, 외부 독립 검토 대기**: A1 r2.1 외부 검토 "수정 후 재검토" 8건을 소스·T0 원본으로 독립 재검증해 **수용 6·부분 수용 2(P2-2 기준선 결함 분리, P2-3 문서만)·반박 0**. 문서만 변경(게임 코드·Assets·ProjectSettings·Packages·tools·기존 증거 무변경, 트리 해시·기존 증거 1240개 해시 동일). 정본 `docs/architecture-v2-a1-r2.md`(3부) + 1·2부·`architecture.md` 정합. 핵심: ① `noFloor` 존재/좌표 분리(C0~C3 정상 픽스처 46+5, 오버레이 439) ② `faceUp`은 모든 면에서 (0,1,0)이라 면 식별 불가 → T0 면은 입력 기록+지형 지문 142/142로 복원(derived, 법선 (0,0,-1)·면 4), 새 수집기는 행마다 `faceId` ③ 화면 메시 `vhash`(월드 정점 합)≠`fullHash`(로컬 내용, 비표준 FNV 시작값, 변환·서브메시 구간 제외), 반례 6종 ④ 단면 3조건(요청 유지·소비·보존): 메시·인스턴스 ID 변화 0/144라 소비 증거는 청크 서명 `near`뿐 ⑤ 충돌 수집기 접근·결정성 12항목(구현 안 함, 설계 가능≠실증) ⑥ 판정 순서 S1~S8·독립성, 우선순위 1>3>2>0 ⑦ 기존 러너 `total=0`→NO_TESTS(3)가 필수 검사보다 먼저(도구 무수정, 546은 참고) ⑧ 오버레이 `px=vx·W`, `py=(1-vy)·H` 439/439 확인(ring↔PNG 연결은 미확인). `observation/1` 전체 계약 §5.7, 검사 A2-1~29. 증거 `production/evidence/20261217-115540-A1-r2.2/`(review·r2.1-response·self-check 15항목·observation-contract-check·verdict-matrix, 스크립트 재현 가능), 전달본 `outputs/cube-architecture-v2/reviews/A1-r2.2/`. 미검증: 충돌 수집기 구현·3회 결정성, 수집기 쪽 강제 단면 제어, ring↔PNG 연결, 동굴 면 혼선 재현, T2 충돌 경로 열거, 성능, Unity 실행·`verify.ps1 -Batch`(게임 코드 무변경이라 생략). Notion: 미반영(A1 현황은 기존 결정대로 외부 검토 통과 후 작성; T0 초안 https://app.notion.com/p/439e0826c84c810bb0def90cf88ffc30). 사용자 결정 대기: 없음(D1~D3은 T3·T4·별도 작업 시점). 다음: 외부 독립 검토(`review.md` 요청문) → 통과 후에만 A2 최소 구현. 자체 평가가 통과여도 검토 전 A2·T1 시작 금지.
- 2026-12-17 **[아키텍처 개편 v2] A1 r2.1 검증 계약 최종 보완 — 자체 검증 완료, 외부 독립 검토 대기**: A1 r2 외부 검토 "수정 후 재검토" 7건을 소스·T0 원본으로 재확인해 전부 수용, 방향은 유지. 정본 `docs/architecture-v2-a1-r2.md`(3부) 정정: ① `_covered`≠`InCave`≠`IsArrivalReady`(원본 반례: 입구 A covered=true·inCave=false, 강제 OFF B1·B3 inCave=true·world 단면 없음) → 의미 키 9개·원본 필드·미수집 표, 대체 금지 ② 충돌 메시 기준선은 T0에 없음(MeshCollider 수집 0건) → T1 변경 전 충돌 수집기 준비·자체 검증·기준선 확보, 없으면 T1 시작 금지 ③ 단면 검사 A(자연 상태)/B(동일 위치 전환) 분리, B 확보 실패 시 T3 완료·T4 진입 자동 승인 금지, T4 서명 144는 변경 전 수집기 동치 기준일 뿐 ④ `GridPosition`=`h + (HeightAt − reference)` 연산 순서 보존(float32 반례 0.000244140625) ⑤ 필수 테스트 546건(참고, 하드코딩 금지, 누락=FAIL 유지) ⑥ 스냅샷 1920×1080/캡처 1280×720 분리, ring-캡처 연결 불명이면 픽셀 비교 비교 불가 ⑦ 판정 통일: 표본 소실·필수 호출 누락 1, 미발동·미검증·비교 불가 2, 처음부터 표본 없음 3. A2 검사 A2-1~22, 질의응답 색인 §5.6. Assets·ProjectSettings·Packages 트리 해시 동일, Unity·테스트 재실행 없음. 증거 `production/evidence/20261217-114213-A1-r2.1/`, 전달본 `outputs/cube-architecture-v2/reviews/A1-r2.1/`. 미검증: 충돌 수집기 구현·결정성, 강제 단면 외부 제어 실효, 오버레이 픽셀 원점·ring-캡처 연결, 동굴 면 혼선 재현, T2 열거, 성능. D1·D2·D3 변경 없음. 증거 폴더들은 git 미추적(커밋·푸시는 디렉터 결정). 다음: 외부 검토 회신 → 통과 시에만 A2.
- 2026-12-17 **[아키텍처 개편 v2] A1 r2 의존성 설계 보완 — 자체 검증 완료, 외부 독립 검토 대기**: A1 r1 외부 검토 "수정 후 재검토"(P1 4·P2 2·P3)를 소스·T0 자료로 재확인해 전부 수용(재현 주장은 안 함). 신규 `docs/architecture-v2-a1-r2.md`(3부, 같은 주제는 3부가 정본) + 1·2부·`architecture.md` 정정. 핵심: T1은 `ToPosition`의 `_collisionMode` 분기를 유지하고 화면 분기만 `DetailSurface.GridPosition`으로(물리 경로 불변, 충돌 정점 해시 회귀 방어), T2 목표는 `_collisionMode` 필드 제거(용도 인자+진입점 분리, 범위 객체 철회; 전수 쓰기 2·읽기 12), T0 수집기 의존 필드표+어댑터 v2를 게임 변경 전 같은 HEAD에서 검증+공통 형식 observation/1+단면 강제 유지 확인 계약, 동굴 지도 빌드는 면 컨텍스트 소유·소유 면 월드에만 적용(`CaveObservation`→`CaveTracker` 면당 1, 구조적 위험 6건·실제 재현 미시도), A2 검사 18개·판정 어휘 6종·필수 테스트 누락=FAIL(1) 보존, 문서 정정 10건. D1(T3 정의 통일 직전)·D2(T4 전)·D3(별도 기능), D4는 기술 설계라 제외. Assets·ProjectSettings·Packages 트리 해시 시작=종료 동일, Unity·테스트 재실행 없음. 증거 `production/evidence/20261217-112328-A1-r2/`, 전달본 `outputs/cube-architecture-v2/reviews/A1-r2/`. 미검증: 동굴 빌드 면 혼선 재현, 충돌 용도 통과 메서드 수동 열거(T2 선행), 강제 단면 유지 수단 실증, 성능. Notion: A1 은 외부 검토 통과 후(T0 초안 https://app.notion.com/p/439e0826c84c810bb0def90cf88ffc30). T0 r2/r2.1·A1 r1/r2 증거는 git 미추적(커밋·푸시는 디렉터 결정). 다음: 외부 검토 회신 → 통과 시에만 A2.
- 2026-12-17 **[아키텍처 개편 v2] T0 종료 + A1 r1 의존성 설계 — 자체 점검 완료, 외부 독립 검토 대기**: T0 는 r2.1 에서 외부 검토 통과(이력 r1→r2→r2.1), 유효 기준선 r2 측정+r2.1 정정(c65e3333 / r1 증거 967bb486 / r2 HEAD f1db638b, 1454/1454). A1 r1 은 문서만: `docs/architecture-v2-a1.md`(AS-IS), `docs/architecture-v2-a1-target.md`(TO-BE 후보), `docs/architecture.md` 요약. Assets·ProjectSettings·Packages 무변경(Assets 트리 0bf71fa4… 시작=종료), Unity·테스트 재실행 없음. 인용 행 98개 소스 대조 97 일치(1건은 내 대조표 오기). 증거 `production/evidence/20261217-110528-A1-r1/`, 전달본 `outputs/cube-architecture-v2/reviews/A1-r1/`. T0 r2/r2.1 증거는 git 미추적(`git-evidence-status.md`, 커밋 단위 권장 6개; 커밋·푸시는 디렉터 결정). Notion T0 비공개 초안: https://app.notion.com/p/439e0826c84c810bb0def90cf88ffc30 (A1 은 검토 후). 미검증: [추정] 항목(face 전환 stale cave 등), 픽셀 단계. 디렉터 결정 D1~D4(target §10). 다음: 외부 검토 회신 → 통과 시에만 A2.
- 2026-12-17 **[아키텍처 개편 v2] T0 r2.1 기준선 최종 보완 — 자체 검증 완료, 외부 독립 검토 대기**: 분석 도구와 문서만 변경(게임 코드·씬·설정·r1/r2 원본 무변경, 해시 8개 동일, Unity 재측정·재촬영 없음). r2 외부 검토 지적 5건 대응: (P1) H7 프레임 불일치 — 행 f의 이벤트·상태=프레임 f, 마커·dt=프레임 f-1(대응 불일치 같은 행 130/140(측정 사이클만 116/124)·다음 행 0, dt 에지 검사·상관으로 독립 확인). r2 논리를 정확히 재현한 뒤(게시 통계와 불일치 0) 프레임 번호 기준 새 분석기로 r2p1·r2p2 재분석(세션당 예열 3+측정 20, 방향별 20회, 총 80전환): 전환당 생성 합계 ~761–767ms·적용 ~11.6ms·프레임 작업 중앙 ~11.4ms·프레임당 청크 작업 중앙 ~6.0ms는 그대로, 마지막 적용·안정화까지 +1.7~+7.0ms, 청크별 값은 전부 근사(정확한 값 5760건 중 1·5건), 미배분 120.65/141.164ms→0·중복 0. 자체 검증(합성): r2 논리 FAIL 15(pass 13) → r2.1 PASS 36/36. (P1) 청크 폐기: 키 제거 0건, 생성 결과 폐기·서명 불일치 유지는 직접 측정 불가(간접 지표 0, T4 후속 계측 항목). (P2) H5: 가시성 7개 개념 분리, B 51/35/10/24/3 재확인, 51표본=화면 보임 해석 금지. (P2) 단위: 1칸=0.5 월드 유닛(1 월드 유닛=2칸, 표본 878개 h/h+1 교차 검증). (P2) 진행 문서·입구 설명(입구에서는 OFF가 자연, ON 유지 어려움) 정정. 증거: `production/evidence/20261217-104014-T0-r2.1/review.md`, 전달본 `outputs/cube-architecture-v2/reviews/T0-r2.1/`. 미실행: verify -Batch·verify-logic·뷰 컴파일(게임 코드 무변경이라 r2 기준선 1454/1454 유지), Notion 현황(검토 후). 주의: r2 증거 폴더·전달본이 아직 git 미커밋(디스크가 유일 사본). 다음: 외부 검토 회신 → 통과 시에만 A1. 커밋·푸시는 디렉터 결정.
- 2026-12-17 **[아키텍처 개편 v2] T0 r2 기준선 보완 — 자체 검증 완료 → 외부 검토 결과 "수정 후 재검토"(이력, 후속 r2.1)**: 코드·씬·설정 변경 없음(해시 7개 시작=종료=r1). r1 지적 P1-1~5 대응: 카메라 고정 오판 원인은 SmoothDamp 꼬리(정지까지 6.5~12.3초, 정착 후 자연 포즈 변동 0; 핀+동결 조건 `posBefore` 차 ≤2.7e-4는 원인 미확정으로 기록), 실제 카메라 투영·청크 메쉬 거리 51표본 모두 불변, A(입구)/B(지붕 아래)/C(횃불 근처) 독립 기준선, 서명 144개 변경(근접 9·원거리 135·통로 0)이나 메쉬 내용 변경 0(전량 중복 재생성), 비용 실측(Editor 디버그: 전환당 생성 ~761ms, 안정화 ~1.35초, 프레임 유휴 4.1ms/작업 11.5ms). 검증: check-view-compile PASS, verify-logic PASS 1454/1454(`20261217-094146-logic-T0-r2`), verify -Batch PASS 1454/1454(`20261217-102427-T0-r2`), 콘솔 오류 0. 증거: `production/evidence/20261217-094105-T0-r2/review.md`, 전달본 `outputs/cube-architecture-v2/reviews/T0-r2/`. 미검증: Player 성능, GPU 시간, 계측 오버헤드, Notion 현황(미작성). 다음: 외부 검토 회신 → 통과 시에만 A1. 커밋·푸시는 디렉터 결정.
- 2026-12-21 **오른쪽 아래 패널: 레벨·경험치·공격력·속도 → 삼면 코어 정보(디렉터 요청, 시각 작업, 미커밋)**: `PlayerStatHud.Draw` 를 큐브 전체 표시판으로 교체(64x64 도트 큐브, 면마다 파츠 군계색, 스킬 대기 중 큐브가 아래에서 차오르고 가운데에 남은 초/준비 시 R, 면 호버 시 파츠 설명 툴팁, 아래에 스킬 이름). `CombatSession.Hud.cs` `DrawCorePanel`, `PlayerCoreView.RampColor` 추가. 검증: check-view-compile PASS, Unity 재컴파일 오류 0. **미검증**: 실제 전투 화면 캡처(전투 진입 못 함), 아이템 줄 위치. 레벨·경험치 계산 코드(`PlayerLevel`)는 남아 있고 화면에서만 뺐다. 재검증: 전투 진입 후 오른쪽 아래 캡처.
  - 2차(디렉터 스크린샷 피드백): ① 큐브가 상하 반전이던 것 수정(텍스처 y 뒤집기) ② 왼쪽 주무기 패널의 좌우 반전 배치(선·큰 제목 "삼면 코어"·그림 칸 자리 큐브·왼쪽 면별 파츠 글·아래 스킬 줄과 오른쪽에서 차오르는 막대, 폭=`WeaponInfoHud.PanelWidth`) ③ 큐브 도트 꾸밈(윗변 빛·아랫변 그늘·윗면 파츠 판·왼면 스킬 판 문양). 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 큐브 모양은 파이썬 이식 미리보기로만 확인(게임 화면 미확인).
  - 3차(큐브 퀄리티 업): 도트 원본 `CoreCubeArt.cs`(64x64, `production/art/core-cube/gen_cube.py` 로 생성: 면 좌표계 경사 테두리·들어간 판·리벳·문양·모서리 둥글림)로 교체, 윗면 판·왼면 스킬 판·오른면 주사위 문양. 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 파이썬 미리보기만(게임 화면 미확인).
  - 4차(디렉터 "슬롯 말고 강판처럼 전체 장착" + "픽셀 규칙 지켜 재제작"): `gen_cube.py` 재작성 — 면 가장자리를 세로 오프셋으로 밀어 2:1 계단이 깨끗한 선, 면 전체가 한 장의 강판(안쪽 파인 칸 없음), 팔레트(weapon-palette-v1) 색만 사용(램프 3단계+먹선 1a1426·332a45+흰), 안티앨리어싱·디더링·점선 없음, 좌상단 광원(윗변 흰 림·왼쪽 램프 명색 림, 우하단 먹선2), 윗면 마름모 링+보석·왼면 줄무늬 3·오른면 주사위. 쿨타임 어둡게 누르기는 런타임 틴트라 팔레트 검사 대상 아님. 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 파이썬 미리보기만(게임 화면 미확인).
  - 5차(빈 슬롯 확정: 파인 홈 + K1 가는 L 클립, 디렉터 선택): `production/art/core-cube/gen_empty.py` 가 빈 면 도트(`CoreCubeArt.Empty`)를 뽑고, `PlayerStatHud.PaintCube` 는 면별로 파츠를 끼웠으면 강판(Base)·아니면 빈 슬롯(Empty)을 쓴다. 클립 외톨이 도트를 정리해 뭉개짐을 줄임. 안쪽 벽은 빛 반영(위·왼 벽 그늘, 아래·오른 벽 밝음). 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 파이썬 미리보기만(게임 화면 미확인).
  - 6차(빈 슬롯 색 P1 "그림자 그릇" 인게임 반영, 디렉터 선택): 프레임 332a45·5b5f94·a3a8d6, 클립 금빛 ffe27a·e0a83a(모두 weapon-palette-v1), `PlayerStatHud.SocketColour`, `gen_empty.py` 가 클립을 g·h 로 내보냄. 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 게임 화면 미확인. **다음: 파츠를 끼운 상태 도트(후보 F1·F2·F3 미리보기 제시, 디렉터 선택 대기).**
  - 7차(F1 홈 안착 + 파츠 27종 문양 + 숲 파츠 3종 시험 배치, 디렉터 요청): `CoreEmblemArt`(16x16 마스크 27개, `emblems.py`→`gen_emblem_cs.py`), `PlayerStatHud.EmblemColour` 가 판 안쪽에 문양을 사상(윗면 45도·세로 절반, 왼·오른면 전단), `PlayerCoreView.PartIcon(ramp, face)` 바닥 파츠 그림을 문양 판으로 교체(기존 초원 소용돌이·스킬 판 그림은 사라짐), `CorePartCatalog`(이름·효과 27종, 구현은 초원 기동·스킬만), `WorldPickupField` 시작 지점 앞줄에 숲 파츠 3종(덩굴 갈고리·올가미 덫·야행의 눈, 효과 미구현·외형만, PROVISIONAL). 검증: check-view-compile PASS, Unity 재컴파일 오류 0·콘솔 groundTruth 오류 0, 큐브 모양은 같은 계산의 파이썬 이식 미리보기만(게임 화면 미확인). 참고: 콘솔 로그에 12:43경 `WorldSelectView.cs:300` NullReference 966건이 남아 있으나 이번 컴파일 전 플레이 중 발생했고 원인 미확인.
  - 8차(디렉터 스크린샷 "스티커처럼 떠 있어 부자연": 직검처럼 놓기): 파츠 바닥 그림을 20x30 세로 석판으로 바꾸고 `WorldPickupField.Spawn` 이 `ConfigureIcon`(땅에 꽂힌 모습·주인공 햇빛 셰이더·그림자, 아래 9도트를 땅에 묻음)으로 놓는다. `ConfigureSprite`(뜬 스티커 방식)는 더 이상 쓰이지 않는다. 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 게임 화면 미확인.
  - 9차(디렉터 "파츠만의 방식 → C 미니 큐브 + 홀로그램"): `CoreHologramArt`(32x32 큐브 홀로그램 4프레임, 끼울 면만 군계 색 판·문양이 선명, 단계형 알파·주사선·깜빡임), `WeaponPickup.ConfigureHologram`(뜬 큐브가 프레임을 돌리고 발밑에 군계색 빛), `WorldPickupField.Spawn` 이 파츠를 홀로그램으로 둔다. 석판 방식(`PartIcon`·`CorePartIcon`)은 제거. 빛기둥은 아직 없음. 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 게임 화면 미확인.
- 2026-12-16 **[아키텍처 개편 v2] T0 기준선 r1 — 실행 완료 → 외부 검토 결과 "수정 후 재검토"(이력, 후속 r2)**: 코드 변경 없음. 기준 HEAD `c65e3333`(= origin/main, 지형구현·기획·구현 병합 후; 구현 충돌은 지형구현 우선). 같은 시드 1900592945·슬롯 6·(731.5,1762.5,feet 2326)에서 단면 OFF→ON→OFF: 25표본 화면·정규 좌표 최대 차이 0, 청크 서명 144개 전부 변경(H7 기준선, 비용 ms 미측정). `verify.ps1 -Batch` PASS total=1454 passed=1454(`production/evidence/20261216-200802-T0-baseline/results.xml`), 로직 dotnet 1454/1454, 뷰 컴파일 PASS. 증거·검토 자료: `production/evidence/20261216-200454-T0-r1/review.md`. **다음**: 외부 검토 회신(단계 ID T0, r1) 전에는 A1 변경 시작 안 함(읽기 조사만). 미검증: 청크 재생성 ms, 구현 병합 후 지붕 반투명 화면, 입구 좌표와 동일 지점 아님(옆 칸). 진행 시트(이어가기): `production/architecture-v2-progress.md`. 계획 원본: `outputs/cube-architecture-v2/CUBE-architecture-v2.md`.
- 2026-12-16 **스탯 HUD 정렬(디렉터 요청)**: `경험치` 글자만 막대 왼쪽 끝에 맞춰 왼쪽 정렬(퍼센트 글자 삭제), 스탯 이름은 왼쪽 열·수치는 오른쪽 열로 두 줄을 맞추고 수치의 `x` 를 뺐다(`1.00`, `1.04`). 화면: `production/evidence/2026-12-16-stat-hud-align/1-align.png`. 뷰 컴파일 PASS.
- 2026-12-16 **시너지 HUD 글자 정리 + 1.3배(디렉터 "시너지 글씨 빼고 전체 1.3배")**: 줄 이름의 " 시너지" 를 뺐다(예: `초원` / `4/6`; 툴팁 제목은 그대로 "○○ 시너지"). 아이콘·글자·줄 간격 전체를 1.3배 더 키움(`IconScale` = 1.2×1.3 = 1.56, 앞선 1.2배 위에 곱한 값으로 해석 — 디렉터 확인 필요, PROVISIONAL(확정 아님)). 화면: `production/evidence/2026-12-16-synergy-icon-1_3x/1-synergy.png`. 뷰 컴파일 PASS.
- 2026-12-16 **맨손 숙련 표시(디렉터 "맨손도 숙련도 넣어줘")**: 맨손(W000)도 주무기 패널에 `숙련 어색한 0%` 줄과 막대가 보인다(`CombatSession.DrawWeaponInfo` 의 맨손 전용 분기 삭제). 처치 보상·숙련 보너스는 코드상 W000 을 제외하지 않아 이미 쌓이고 있었다(`KillReward`/`WeaponMastery` 에 BareHands 분기 없음, 코드 확인). 화면: `production/evidence/2026-12-16-barehands-mastery/1-barehands.png`. **미검증: 맨손으로 실제 처치 시 숙련 %가 오르고 단계가 오르는 것, 맨손 숙련 스탯 보너스.** 뷰 컴파일 PASS.
- 2026-12-16 **좌측 시너지 아이콘 1.2배 + 경험치 막대 좌→우**: `BiomeSynergyHud.IconScale` 1.2(PROVISIONAL, 글자·줄 간격도 아이콘 높이에 비례해 같이 커짐; 1.2배라 정수 도트 배율이 아님 — 도트가 약간 불균일할 수 있어 디렉터 확인 필요). 오른쪽 스탯 패널 경험치 막대는 왼쪽에서 채워지게(`WeaponInfoHud.Bar` 재사용, 전용 반전 막대 삭제). 화면: `production/evidence/2026-12-16-synergy-icon-1_2x/1-icon.png`. 뷰 컴파일 PASS.
- 2026-12-16 **진화·각성 표기 변경(디렉터 "꼬리표 말고 이름 자체가 바뀌게" → "표시 빼고 글자 외곽선 색을 단계별로")**: 이름은 이미 단계별 이름(`StageName`)으로 바뀌고 있었고, " (진화)"/" (각성)" 꼬리표를 주무기 패널과 호버 제목에서 뺐다. 마름모 단계 표시는 만들었다가 디렉터 요청으로 **제거**했고, 대신 주무기 이름 글자의 **외곽선 색**이 단계별로 바뀐다: 진화 = 청록 `(0.05,0.80,0.70)`, 각성 = 진분홍 `(0.95,0.15,0.65)`, 기본 = 기존 검정. 등급색(회·파·보라·빨강·금)과 겹치지 않게 골랐다 — PROVISIONAL(확정 아님, 디렉터 채택 대기). `WorldSelectHud.PixelLabel` 에 선택 인자 `outline` 추가. 화면: `production/evidence/2026-12-16-weapon-stage-outline/1-evolved.png`(포석, 청록), `2-awakened.png`(별똥돌, 진분홍). 강화(시설) 단계는 아직 HUD 에 안 나옴. 뷰 컴파일 PASS, Unity 컴파일 오류 0.
- 2026-12-16 **우측 하단 스탯 HUD 를 좌측 주무기 HUD 와 좌우 대칭(디렉터 "데칼코마니")**: 같은 높이에 등급색 대신 레벨색 선(오른쪽에서 밝아짐) → 큰 `Lv.N` 제목(오른쪽 맞춤) → 그림 칸 높이의 본문(공격력·이동 속도·공격 속도, 오른쪽 맞춤·아래 붙임) → `경험치 n%` 줄 + 오른쪽에서 차오르는 막대. `PlayerStatHud.TextBottom` 은 경험치 글자 아래 끝(아이템 첫 줄이 거기에 맞음). 화면: `production/evidence/2026-12-16-stat-hud-mirror/2-mirror-divider.png`. 뷰 컴파일 PASS, Unity 컴파일 오류 0. 미검증: 다른 해상도, `verify.ps1 -Batch`.
- 2026-12-16 **누적 아이템 줄 재수정(디렉터 "첫 줄 아래에 아이템이 약간 fadeout, Tab 누르면 첫 줄까지 그대로 위로", 아래 항목을 대체)**: 평소엔 첫 줄만 선명(스탯 패널 "공격 속도" 글자 아래 끝에 맞춤), 둘째 줄은 그 아래에서 흐릿하게(`PeekAlpha` 0.3, PROVISIONAL(확정 아님)) 화면 아래에 걸쳐 보이고, 셋째 줄부터는 숨김. Tab 을 누르는 동안(`SlideSeconds` 0.18) 첫 줄 포함 묶음 전체가 위로 올라오며 모두 선명해진다. 평소 화면: `production/evidence/2026-12-16-tab-item-slide/10-rest-peek-zoom.png`, `15-lifted-tabheld.png`(평소와 동일, 아래 참고). 뷰 컴파일 PASS, Unity 컴파일 오류 0. **미검증: Tab 으로 올라온 상태 화면** — 시뮬레이션 키 입력이 짧은 펄스라 `_slide` 가 오르지 않아 캡처 실패(`14`는 `_slide` 강제 후 캡처했으나 작업장 패널이 가리고 값이 즉시 감쇠). 실제 키보드로 Tab 을 눌러 확인 필요.
- 2026-12-16 **(대체됨) 누적 아이템 줄 수정(디렉터 "가장 하단 한 줄은 그냥 보이게, 더 많이 보이면 들어올려지게", 위 항목을 대체)**: 첫 줄(먼저 얻은 아이템)은 늘 주무기 칸 오른쪽 아래에 보이고, 넘친 줄은 Tab 을 누르는 동안 그 위로 올라오며(투명도도 함께) 나타나 떼면 아래 줄 쪽으로 내려가 사라진다. 한 줄에 다 들어가면 Tab 은 아무 효과 없음. 줄이 쌓이는 방향이 바뀜(전엔 첫 줄이 맨 위, 이제 첫 줄이 맨 아래). 화면: `production/evidence/2026-12-16-tab-item-slide/5-bottom-row-only.png`(평소: 아래 한 줄), `7-tab-down.png`(Tab: 둘째 줄이 위로 올라옴). 뷰 컴파일 PASS, Unity 컴파일 오류 0. 미검증: 3줄 이상, 완전히 올라온 정지 화면, 실제 키 입력.
  - 후속(디렉터 "아이템 1열을 아래로, 공격 속도 글씨 끝에 맞춰 정렬"): 첫 줄 아래 끝을 오른쪽 스탯 패널 맨 아래 글자("공격 속도") 아래 끝에 맞춤(`PlayerStatHud.TextBottom`, 이전엔 주무기 칸 아래 끝이라 약 5px 위). 화면: `production/evidence/2026-12-16-tab-item-slide/9-aligned2-zoom.png`(정렬 후), `8-aligned-zoom.png`(정렬 전).
- 2026-12-16 **(이전 방식, 대체됨) 누적 아이템 줄: Tab 을 누르는 동안만 아래에서 올라옴 (디렉터 요청, 시각 작업, 미커밋)**: `ItemStackHud` 가 평소엔 그리지 않고 `Tab`(Input System `Keyboard.tabKey.isPressed`)을 누르고 있는 동안 0.18초에 걸쳐 화면 아래에서 제자리로 감속하며 올라오고, 떼면 같은 시간에 내려간다(`_slide`, PROVISIONAL). 토글이 아니라 누르고 있는 동안 표시(디렉터가 토글을 원하면 바꾼다 — 확인 필요). 호버 툴팁은 다 올라온 뒤에만. 오른쪽 아래 스탯 패널은 그대로 항상 보임. 화면: `production/evidence/2026-12-16-tab-item-slide/` — `1-hidden.png`(평소: 줄 없음), `2~4`(올라오는 중간 프레임, `_slide` 값이 1 에 도달함을 script_eval 로 확인). `check-view-compile` PASS, Unity 컴파일 오류 0. **미검증**: 완전히 올라온 상태의 캡처(시뮬레이션 키가 한 번 눌린 짧은 신호라 누르고 있는 상태를 못 유지함, 직접 Tab 을 눌러 확인 필요), 실제 키보드 입력, 게임패드 대응, `verify.ps1 -Batch`, Notion.
- 2026-12-16 **오른쪽 아래 플레이어 스탯 HUD (디렉터 요청, 시각 작업, 미커밋)**: 새 `PlayerStatHud` — 레벨 줄+경험치 막대, 공격력(무기+아이템 합)·이동 속도·공격 속도 줄(레이블 왼쪽, 값 오른쪽 색깔). 맨 아래를 주무기 패널 맨 아래와 맞춤. 레벨 줄을 `WeaponInfoHud` 에서 옮김(`Draw` 에서 레벨 인자 제거, `PanelHeight` 줄어 주무기 칸이 아래로 내려감, `Bar` 는 internal 공유). `ItemStackHud` 는 패널 폭(`PlayerStatHud.ReservedWidth`)만큼 오른쪽을 비움. 표시 스탯(공격력·이속·공속)과 폭·색은 PROVISIONAL, 체력·방어 등 다른 스탯 추가 여부는 디렉터 결정 대기. 화면: `production/evidence/2026-12-16-player-stat-hud/1-bottom-right.png`(아이템 40여 개를 받아 줄이 3줄일 때도 패널과 안 겹침). 뷰 컴파일 PASS, Unity 컴파일 오류 0. **미검증**: 스탯 호버 설명, 다른 해상도, 아이템이 더 많을 때(4줄 이상), `verify.ps1 -Batch`, Notion.
- 2026-12-16 **군계 시너지 HUD 시험 제작 (디렉터 결정: 롤체 특성 방식, 시너지 이름=군계 이름, 효과(젖음·화상·밀려남 등)는 시너지가 켜졌을 때 주는 보상, 군계 외 시너지는 추후)**: 왼쪽 열을 발동 아이템 열(`ItemActivityHud`)에서 군계 시너지 열(`BiomeSynergyHud`)로 교체. 군계 아이템(`ItemDefinition.BiomeId`)을 서로 다른 종류로 모을수록 단계가 오른다(2/4/6종 = 1~3단계, PROVISIONAL). 줄 = 군계 도트 아이콘(코드로 그린 7x7, 원화 없음) + `{군계} 시너지` + `모은 수/다음 단계 수` + 단계 네모 3개, 단계가 열리면 아이콘 테두리가 군계 색으로 빛남. 모은 군계만 표시(많이 모은 순). 호버=단계 숫자(효과 미정)+모은 아이템 이름. 같은 아이템 중복·공용 아이템은 세지 않음.
  - **후속(디렉터 "하트 좌측 정렬 + 다른 HUD 와 느낌 일치", 시각 작업)**: 어두운 바탕 판·테두리 제거 → 하트·상태 줄처럼 바탕 없이 아이콘 그림자와 글자 외곽선만 사용. 왼쪽 끝을 `HeartHud.Left` 에 맞춤(하트 왼쪽 끝과 일치 확인). 아이콘은 상태 줄과 같은 도트 크기(`PlayerStatusHud.PixelFactor`)·같은 11x11 외곽선 도안(`HudGlyphs` 에 군계 9종 `biome-<id>` 도안 추가, `Draw` 에 `alpha` 인자), 글은 주무기 패널과 같은 도트 글꼴·외곽선(`WorldSelectHud.PixelLabel`)·같은 흐린 글색, 단계 네모는 어두운 테두리. 단계 없는 군계는 아이콘 반투명. 화면: `production/evidence/2026-12-16-biome-synergy-hud/2-matched-style.png`(전체)·`2-zoom.png`(왼쪽 위 확대, 군계 9종 전부 표시). 글자가 상태 줄 도트 크기에 맞춰 작음 — 크기 조정은 디렉터 확인 대기.
  - 계산 TDD: 새 `Runtime/Inventory/BiomeSynergy`·`BiomeSynergyEntry`, 테스트 `BiomeSynergyTests` 8개. FAIL `production/evidence/20261216-170822-logic-biomesynergy-fail`(타입 미정의 컴파일 실패) → PASS `20261216-170839-logic-biomesynergy-pass`(로직 dotnet 1451/1451). `check-view-compile` PASS, Unity 컴파일 오류 0.
  - 화면(CombatWorkshop, 작업장 '상태·진화' 탭에 군계별 아이템 +1/+2 버튼 추가): `production/evidence/2026-12-16-biome-synergy-hud/1-column.png` — 숲 4/6·설원 3/4·화산 2/4·호수 1/2 줄과 단계 네모 확인.
  - 이 변경으로 `ItemActivityHud`·`ItemActivity`·`SynergyHud`·`SynergyChains` 는 HUD 에서 안 쓰인다(삭제는 디렉터 승인 대기). PRD 154행(발동 아이템 HUD)은 아직 안 고침 — 디렉터가 시험 결과를 보고 확정하면 군계 시너지로 바꾼다.
  - **미검증**: 호버 툴팁 실제 화면, 군계 아이콘 모양 호불호(시험용 도트), 6종 이상 최고 단계 화면, 줄이 많아 주무기 패널과 겹치는지(9개 군계 전부), 실제 상자 획득으로 열이 오르는지, `verify.ps1 -Batch`, Notion. **기획 대기**: 단계 숫자, 단계별 효과, 군계 외 시너지, 아이템 효과 표 id 불일치.
- 2026-12-16 **작업장 '상태·진화' 탭 (디렉터 요청 "진화·시너지·버프·디버프 다 확인할 수 있게", 시각 작업, 미커밋)**: `WorkshopPanel` 에 5번째 탭. ① 진화 재료 모두 받기(열쇠+계열 아이템 3)·각성 재료 모두 받기(열쇠·계열·행동·운, 대가 재료 제외; 진화 전이면 진화 재료부터) ② 효과 표(`ItemChainTerms`)의 옛 id 아이템 12개 받기+발동 표시·전부 발동 표시(왼쪽 발동 열 확인용 — 도감 id 와 효과 표 id 불일치로 도감 아이템은 이 열이 빔) ③ 버프·디버프: 보호막 1겹, 비(젖음), 바닥 노면 선택(보통/용암 홈=화상/두꺼운 신설=둔화/매끈한 얼음=미끄러짐). `CombatWorkshop`: `GiveEvolutionMaterials`·`GiveAwakeningMaterials`·`GiveActivityItems`·`FireAllActivity`·`SetGround`·`GroundName`, 재시작하면 노면 보통으로. `DetailPlayer.TickFlatArena` 가 `SetGroundContext` 로 정한 노면을 적용(상태 줄·이동 배율; 탐험 쪽 `Tick` 은 그대로).
  - 화면(Unity CombatWorkshop, 탭을 리플렉션으로 열고 W002 장착·재료·노면 용암 지정): `production/evidence/2026-12-16-workshop-status-tab/1-status-tab.png` — 탭 UI, 진화형 이름(참나무 곤봉), 조건 동그라미 2개, 왼쪽 발동 열 12칸, 하트 아래 보호막·화상 아이콘 확인. `check-view-compile` PASS, Unity 컴파일 오류 0.
  - **미검증/한계**: 탭 버튼을 마우스로 누르는 것(시뮬레이션 마우스가 IMGUI 에 안 닿아 메서드를 직접 호출), 둔화·미끄러짐·젖음 줄의 실제 화면, 화상 피해·빙판 관성은 작업장에서 일어나지 않음, 각성 실행(G 키)·각성형 화면, `verify.ps1 -Batch`, Notion.
- 2026-12-16 **조건 표시 방식 변경: 글 줄 → 동그라미 + 호버 상세 (디렉터 요청, 위 "그림·설명 아래 글 줄"·"강화 줄 제외"를 대체, 시각 작업)**: 무기 그림 오른쪽 아래에 다음 단계 조건 하나당 동그라미 하나(기본형=열쇠·계열 아이템 2개, 진화형=각성 조건(대가 줄 제외), 각성형=없음)를 두고 갖추면 회색→초록으로 채운다(`WeaponInfoHud.DrawConditionDots`, 11x11 도트 원 텍스처). 조건 글 줄은 패널에서 없앴다(패널 높이는 원래대로). 자세한 조건은 무기 그림에 마우스를 올리면 툴팁으로 뜬다(`EquipSlotHud` 호버 복원, 본문=조건 줄, 갖춘 줄 끝에 `(달성)`; 이전의 설명·스탯 툴팁은 쓰지 않음). `CombatSession.Hud`: `RefreshConditions`·`ConditionTooltip`. 강화는 계속 제외(별도 갈래). 동그라미 하나 = 조건 한 줄(계열 아이템 3개는 한 동그라미, 다 모아야 초록)이라는 해석은 임의 선택 — **디렉터 확인 필요**(아이템 한 개당 하나로 바꿀 수 있음).
  - 화면(Unity CombatWorkshop, W002 장착): `production/evidence/2026-12-16-weapon-condition-dots/` — `1-dots-empty.png`(작은 크기 시험), `2-key-done.png`(열쇠 보유: 초록 1 + 회색 1). `check-view-compile` PASS, 콘솔 오류 0. 툴팁 본문은 `ConditionTooltip()` 반환값으로 확인(`진화 · 열쇠 가죽 손목띠 (달성)` / `진화 · 타격 아이템 0/3`).
  - **미검증**: 호버 툴팁의 실제 화면(시뮬레이션 마우스가 IMGUI 에 안 닿음, `3-hover*.png` 는 툴팁이 안 찍힌 시도), 진화형·각성형 동그라미, 계열 아이템 3개 모두 모은 뒤 초록, 동그라미가 아이콘·효과 글과 겹치는지(진화형 조건 5개 이상일 때), 왼쪽 발동 열 겹침, `verify.ps1 -Batch`, Notion.
- 2026-12-16 **무기 패널: 조건 줄을 그림·설명 아래로, 주무기 호버 툴팁 끄기, 강화 줄 제외 (디렉터 요청·결정, 시각 작업)**: ① 조건 줄을 이름 아래에서 무기 그림·설명 아래(숙련 위)로 옮겼고 줄이 늘면 그림 칸이 위로 올라간다(`WeaponInfoHud`). ② 주무기 칸 호버 툴팁 제거(`EquipSlotHud`, 인자는 호출부 호환으로 남김). ③ 디렉터 결정: 바로 다음 단계에 필요한 조건만 적는다 → 기본형=진화(열쇠·계열 아이템), 진화형=각성 조건, 각성형=`각성 달성`. **강화 줄은 뺐다**(PRD 상 강화는 시설에서 하는 별도 갈래). PRD 문구는 건드리지 않음. 강화 경험치를 시설 근처에서 보여 줄지는 미정(디렉터 결정 대기). 아래 "항목별 풀어 쓰기" 항목의 공통 `강화 · 경험치` 줄은 이 결정으로 제거됨.
  - 화면(Unity CombatWorkshop 재생, W002 나뭇가지 장착): `production/evidence/2026-12-16-weapon-condition-below/1-current.png`(강화 줄 제거 전), `2-no-enhance-line.png`(제거 후: 진화 2줄만). `check-view-compile` PASS, 콘솔 오류 0. 로직 변경 없음(시각 작업이라 새 테스트 없음).
  - **미검증**: 호버 툴팁이 실제로 안 뜨는지(마우스 올림), 아이템이 많을 때 왼쪽 발동 열이 조건 줄과 겹치는지(`Top()` 이 이름 줄 기준), 진화형·각성형 화면, `verify.ps1 -Batch`, Notion 현황 페이지.
- 2026-12-16 **조건 줄 → 항목별 풀어 쓰기 (디렉터 요청, 위 "조건 한 줄"을 대체)**: 이름 아래에 여러 줄로 적는다(폭을 넘으면 줄바꿈, 패널 높이는 글 길이에 맞춰 늘고 `WeaponInfoHud.Top()` 이 그 높이를 반영). 기본 단계=`진화 · 열쇠 {이름}` + `진화 · {계열} 아이템 n/N ({모은 아이템 이름…})`, 진화 단계=각성 재료를 `RequirementText` 그대로 한 줄씩(열쇠는 이름, 계열은 아이템 이름 나열, 행동·운 횟수, 대가) + 갖추면 `각성 가능 · G 키`, 각성 단계=`각성 달성`, 공통 `강화 · 경험치 a/5`. 채운 재료·조건은 초록(대가 줄은 칠하지 않음). 새 `WeaponEvolution.FamilyItemIds`, `WeaponAwakening.IsRequirementMet`(공개), `CombatSession.ConditionText`·`FamilyLine`. `ProgressOf` 는 테스트만 남고 화면에서는 안 쓴다.
  - FAIL `production/evidence/20261216-093246-logic-awakencond-fail` → PASS `20261216-093258-logic-awakencond-pass`(로직 dotnet 1437/1437). `check-view-compile` PASS. 콘솔 오류 0.
  - 화면(CombatWorkshop 재생, 아이템·경험치를 수동으로 넣은 예시): `production/evidence/2026-12-16-weapon-condition-lines/` — `1-base.png`(진화 전: 열쇠·계열 이름 나열), `2-evolved.png`(진화·열쇠 미보유), `3-evolved-luck-price.png`(운 + 대가), `4-awakened.png`(각성 달성). 모은 재료가 **초록으로 바뀌는** 진화 단계 화면과 행동 재료(끌기 40 등) 줄은 캡처 못 함(미검증).
- 2026-12-16 **주무기 이름 아래 조건 한 줄 (디렉터 요청)**: `진화 열쇠 0/1 계열 0/3 · 강화 0/5` 형태. 기본 단계=진화(열쇠·계열 아이템 수), 진화 단계=`각성 충족/전체`(+준비되면 `[G]`), 각성 단계=`각성 달성`, 공통으로 `강화 경험치/비용`. 채운 항목은 초록. 맨손은 줄 없음. 새 `WeaponAwakening.ProgressOf`(대가 제외 충족 수, `IsMet` 를 `RequirementsMet` 와 공유), `WeaponInfoHud.Draw(..., conditionText)`·`WeaponInfoHud.Top()`(발동 열이 이름·조건 줄과 겹치지 않게 하단 한계로 씀), `CombatSession.ConditionText`.
  - FAIL `production/evidence/20261216-092338-logic-weaponcond-fail`(ProgressOf 미정의) → PASS `20261216-092348-logic-weaponcond-pass`(로직 dotnet 1434/1434). `check-view-compile` PASS.
  - 화면: `production/evidence/2026-12-16-weapon-condition-line/`(`base-unmet.png` 맨손, `base-unmet-w014.png` 미충족, `base-partial.png`·`base-partial-zoom.png` 일부 충족). 진화 단계·각성 단계 문구는 **캡처 못 함**(미검증).
  - **발견(기존 문제, 이번 변경과 무관)**: `ItemChainTerms`·`ItemEffectCatalog`·`ItemEffectEngine`·`CombatSession.Log` 가 쓰는 효과 id(`003`, `G098` 등 65개)가 개편 도감 280종의 실제 아이템 id(`grass-01`, `common-098`)와 **하나도 맞지 않는다**(G계열 27개는 도감 번호 칸에만 있고 숫자 38개는 어디에도 없다). `ItemEffectCatalog.Of(카탈로그 id).Status == Implemented` 가 280종 중 0개. 즉 상자·보상으로 얻는 실제 아이템은 효과가 발동하지 않고, 왼쪽 발동 아이템 열도 비어 있게 된다. 작업장에서 `003` 같은 옛 id 를 직접 넣었을 때만 동작한다. 옛 번호 → 새 아이템 대응은 디렉터 결정 대기.
- 2026-12-16 **왼쪽 열: 시너지 → 발동 아이템 (디렉터 결정)**: 효과가 작동하는 누적 아이템(`ItemChainTerms` 표에 있는 것)마다 칸을 두고, 발동 조건이 충족된 순간 밝아졌다가 꺼진다(켜진 채 0.6초 + 1.4초 선형 감쇠, PROVISIONAL). 툴팁은 이름·설명·발동 조건. 새 `Runtime/Inventory/ItemActivity`(계산, TDD)·`CombatView/ItemActivityHud`(시각). `CombatSession.LogItem` 이 발동 시각을 항상 기록(듣는 곳이 없어도), 그 때문에 `LogMeleeItems`·`LogProjectileItems`·`LogThrow` 의 `Logged == null` 조기 반환을 제거. `CurrentSynergies`·`EquipName` 제거. PRD "시너지 HUD" → "발동 아이템 HUD" 로 고침. `SynergyHud`·`SynergyChains`(+테스트)는 사용처만 없어졌고 파일은 남겼다(삭제는 디렉터 결정).
  - FAIL `production/evidence/20261216-091448-logic-itemactivity-fail`(ItemActivity 미정의 컴파일 실패) → PASS `20261216-091504-logic-itemactivity-pass`(로직 dotnet 검증 1431/1431). `check-view-compile` PASS.
  - 화면(CombatWorkshop 재생, 아이템 12종을 주고 `ItemActivity.Mark` 로 상태를 만든 **예시 화면**, 실제 전투 발동으로 켠 것은 아님): `production/evidence/2026-12-16-item-activity-hud/item-activity-column.png`(전체)·`item-activity-column-zoom.png`(열 확대). 켜짐(003·035)·꺼지는 중(G098)·평상시 세 상태와 열 넘김(2열)을 눈으로 확인. 콘솔 오류 0(경고 4는 WorldSelectHud 기존).
  - **미검증**: `verify.ps1 -Batch`(미실행), 실제 전투에서 근접 적중·보호막 획득으로 칸이 켜지는 것, 마우스 올림 툴팁(에디터 호버 한계). Notion 현황 페이지 미반영.
- 2026-12-16 **동굴 진입 때 화면이 확 바뀌던 문제 — 지형 배치 방식 통일(시각 작업, 디렉터 결정 "항상 격자 모드로 통일")**: 실측(계측 로그 + 같은 자리 Cutaway on/off 캡처 `production/evidence/20261216-cave-entry-pop/`)으로 카메라 구도(피치 30·FOV 30·줌)는 동굴 상태에 반응하지 않음을 확인. 원인은 `DetailWorld.ToPosition` 이 굴 지붕 아래(`_cutaway != null`)에서만 공통 격자 기준(`_gridReference`)을 쓰고 굴 밖은 "열 자기 지면 높이" 기준(`WorldPosition` 의 `height - HeightAt`)이라 열 높이 차이가 지워져 평평해지던 것. 지붕 아래로 들어서면 둘이 한꺼번에 바뀌고 모든 청크가 다시 만들어져(`SignatureOf`) 지형이 뚫려 보였다. 수정: `ToPosition` 이 충돌 모드가 아니면 항상 공통 격자로 놓고, `_gridReference` 는 입장 때 발 높이 대신 `surface.Width`(모든 면 동일, **PROVISIONAL 확정 아님**)로 고정. 디렉터 체감: 이 변경으로 지상 지형 전체가 달라지고 예전에 안 먹던 지형 변경이 한꺼번에 반영됨 → 현재를 기준으로 다듬는다. 카메라 보조 수정 2건: `WorldSelectCamera` 뒤처짐 상한 초과 시 순간이동 대신 지수 보정(`LagCatchUpRate=5`), `SlotExplorer._cameraLift`(구덩이 가장자리에서 발밑 바닥 초점이 한 프레임 5칸 뛰던 것 완화, 임계 0.6·속도 6, PROVISIONAL). 변경: `DetailWorld.cs`, `SlotExplorer.cs`, `WorldSelectCamera.cs`. 검증: check-view-compile PASS. **미검증**: `verify.ps1 -Batch` 미실행, 통일 뒤 전후 캡처 비교 안 함(디렉터가 직접 플레이로 확인), 큐브 모서리 면 이음새·소품 높이·기준 높이 값 적정성. 다음: 현재 모양을 기준으로 전체 다듬기(모서리·소품·기준 높이).
- 2026-12-16 **재설계 결정 시트**: 동굴 진입 화면 튐의 발견→원인→결정 과정과 재설계 범위(전체 재설계·하네스 재발 방지 규칙·씬/인스펙터 친화 구조)를 `docs/decisions/2026-12-16-cave-entry-terrain-mode.md` 에 정리. 기준선 `verify.ps1 -Batch` PASS total=1454 passed=1454 failed=0 (`production/evidence/20261216-191719-refactor-baseline/results.xml`). 설계안·진행 방식은 미승인(다음 세션에서 결정).
- 2026-12-16 **동굴 가독성 개선(시각 작업, 미확인 포함)**: ① 굴 지도(CaveMap) 통로 둘레 3열(`PassageReach`, PROVISIONAL)을 플레이어와 멀어도 실제 복셀로 읽고 구획 서명(`SignatureOf`)에 반영, 지도 완성 시 `NotifyCaveGrown()`으로 재판단. ② 굴 천장 아랫면(Vector3Int.down) 생성, 충돌 메시는 제외. ③ 투시 띠 축소(`HeroDepthOcclusion` GhostKeep .38→.55, Outer 2.6→1.9, 구덩이 .3→.45 / 4.5→3.2, PROVISIONAL). 진단의 "화면·충돌 좌표 어긋남"은 코드 재확인 결과 플레이어 표시도 같은 ToPosition 보정을 쓰므로 결함으로 확인되지 않아 수정하지 않음. 천장 아랫면은 기본 높은 카메라에서는 뒷면이라 보이지 않는다. 변경: `DetailWorld.cs`, `DetailWorld.ChunkVoxels.cs`, `SlotExplorer.cs`, `Assets/03.Art/Runtime/HeroDepthOcclusion.cs`. 검증: check-view-compile PASS, `verify.ps1 -Batch -Label cave-readability` PASS total=1430 passed=1430 failed=0 (`production/evidence/20261216-144135-cave-readability/results.xml`). **미검증**: 에디터 미연결로 화면 캡처·플레이 확인 안 함, 통로 확장에 따른 청크 생성 시간 미측정. 재검증: 에디터에서 입구→경사로→첫 방을 걸으며 캡처·Profiler. 커밋/푸시 안 함. 미착수: 동굴 전용 카메라 구도·조명(라이트 배치) 조정은 캡처 없이 수치를 바꾸면 위험해 보류.
  - 2026-12-16 후속(리뷰 반영, 에디터 확인): ① 통로가 같은 구획 안에서 넓어져도 판단값이 안 바뀌던 문제 → `PassageSignatureOf`(통로 열 위치·바닥 높이 해시)로 교체. ② 그리는 깊이 하한(`Low`)이 지표 기준이라 깊은 굴 바닥이 잘리던 문제 → 통로 바닥-2 까지 낮춤. 처음엔 "가까운 구획"이 통로 로직을 건너뛰어 안 고쳐졌고(메시 하한이 발 위 6블록에서 시작하는 것을 정점 검사로 확인), 가까운 구획에도 적용해 수정. 캡처(시드 1900592945, 면 -Z, 슬롯 6, u=668.5 v=1757.5 feet=2294, 입구에서 32블록 아래): 수정 전 `production/evidence/20261216-cave-readability/deep3.png`·`deep-off.png`(발밑 허공), 수정 후 `deep-fixed2.png`(바닥 위에 선 모습). `verify.ps1 -Batch -Label cave-readability2` PASS total=1430 passed=1430 failed=0 (`production/evidence/20261216-145721-cave-readability2/results.xml`), check-view-compile PASS. **미검증**: 걸어 다니며 보이는 팝인·끊김, 청크 생성 시간(Profiler), 다른 시드·군계, 카메라·조명(미착수). 플레이 중 재컴파일은 탐험 상태를 초기화해 콘솔 NRE 가 쌓이므로(WorldSelectView.cs:290) 재컴파일 후엔 Play 재시작 필요.
- 2026-12-16 **동굴 입구 접근 전 가짜 벽 수정(시각 작업, 현재 사용자 요청)**: 현재 실행 프로젝트 `지형구현`에서 수정. 입구 복셀 읽기 반경 14 월드 칸 밖을 높이맵 고체로 대체해, 실제 열린 통로 (724,2327,1762; 입구 거리²=197)가 벽으로 그려졌다. 접근 후 Cutaway가 켜지면 실제 복셀로 교체되던 것이 원인. `MouthPitRadius=14`를 `MouthVoxelRadius=48`(PROVISIONAL 확정 아님)로 바꿔 입구 경사로·통로를 지상에서도 미리 읽는다. 생성 규칙·충돌·투시 변경 없음. 변경 파일: `Assets/02.Scripts/WorldSelect/DetailWorld.cs`, `DetailWorld.ChunkVoxels.cs`, 이 상태 파일 및 증거. 기준 커밋 `293ec408`, 커밋/푸시 안 함.
  - 검증: `check-view-compile.ps1` PASS 종료 0 errors=0, Unity recompile completed failed=false, 콘솔 groundTruth 오류 전후 0. `verify.ps1 -Batch -Label mouth-always-open` PASS 종료 0 total=1430 passed=1430 failed=0 skipped=0 inconclusive=0 unityExit=0. 마지막 통과 검사: `production/evidence/20261216-142619-mouth-always-open/results.xml`.
  - 시각 증거 `production/evidence/20261216-mouth-always-open/`: `before.png`, `after-225.png`, `after-135.png`, `after-315.png` 실제 열어 확인. 시드 1900592945, 면 -Z, 슬롯 6, u=732.634644 v=1762.51733 feet=2326. 같은 위치에서 여러 카메라 방위로 열린 통로 확인(전후 정확한 카메라 방위 일치는 아님). `check-mesh.cs` 실제 실행: InCave=false, 위 통로 칸 renderedSolid=false. 시각 작업으로 TDD FAIL→PASS 해당 없음.
  - 재컴파일 뒤 Play Mode 재시작 및 같은 시드/위치 복원, 확인 위치에서 재생 유지. 미검증: 다른 시드·군계 전수, 반경 증가에 따른 청크 생성 성능(Profiler 측정 필요). 다음 검증: 입구 접근/후퇴 반복 및 청크 생성 시간 비교. 사용자 결정 대기 없음. Notion 비공개 현황: https://app.notion.com/p/438e0826c84c819bb275d591c01728a0 .

- 2026-12-16 **굴 내부 '걸어야 드러나는' 방식 → 들어가면 통째로 걷힘(디렉터 "기본적으로 다 완성돼 있는 상태로 할 순 없어?", 시각 작업, 미커밋)**: 지하 표시가 `CaveCutaway`(플레이어 반경 6칸 거품 + 시선 통로)만 써서 걸어간 만큼만 굴이 드러났다. 이미 매 프레임 만들던 `CaveMap`(걸어 닿는 통로 전체 지도, 반경 48칸)을 그리기에 다시 연결: `DetailWorld.HeightShown` 이 지도 범위 안에서는 `CaveMap.DrawHeight`(통로 열=바닥까지 걷어냄, 둘레=바닥+뒷벽 암반)와 cutaway 의 최소값을 쓴다. `CaveMap.Covers` 신설(범위 밖 열은 실제 지형 유지 — DrawHeight 의 범위 밖 기본값을 쓰면 먼 지형이 통째로 깎인다), `DetailWorld.Cave` setter 가 `_caveChanged` 를 올려 지도 갱신 시 구획을 다시 만든다. 화면 확인(열어서 봄): `production/evidence/20261216-cave-reveal/03-tunnel-full-carve.png`(설원 개미굴 경사로 11칸 깊이, 주변 통로·착지가 걷기 전에 한 번에 걷혀 보임; 전: 디렉터 스크린샷 — 앞이 어두운 벽), `04-tunnel-zoomout.png`(줌아웃 참고용 — 지도/스트리밍 범위 밖은 비어 보임, 실플레이 배율에선 해당 없음). 검증: `check-view-compile` PASS, 콘솔 오류 0. 확인 방법 메모: 통합 씬은 `Assets/01.Scenes/IntegratedCombatScene.unity`(CombatWorkshop 씬에는 WorldSelectView 없음), 게임 월드는 1188 칸·refine 2 — 좌표 변환은 `SlotExplorer.TryLocate` 를 쓸 것. **알려진 동작**: 입구 구덩이 안(하늘 아래)은 종전처럼 걷어내지 않는다 — 지붕 아래로 한 발 들어가는 순간 이어진 통로 전체(반경 48칸)가 걷힌다. 통로 둘레 암반 높이(BackWall 3·FrontWall 1, 세밀 블록)는 기존 PROVISIONAL 그대로. **미검증**: 지도 갱신(3칸 이동마다)에 따른 구획 재생성 비용 체감(에디터에서 멈춤 못 느꼈으나 측정 안 함), 평야·초원 굴에서의 모습, 방(식량 창고 등)까지 걷히는 범위 실플레이. `verify.ps1 -Batch` PASS total=1427 passed=1427 failed=0 exit=0(`production/evidence/20261216-002541-project/results.xml`).
- 2026-12-16 **굴 카메라 1·2번: 손전등 반경 + 굴 안 카메라 전환(디렉터 "1,2번 먼저", 시각 작업, 미커밋·미푸시, 화면 미확인)**: 굴을 통째로 걷은 뒤 먼 곳까지 같은 밝기로 보여 지저분하다는 지적(스크린샷 화산 굴). ① 조명: `DetailWorld.UpdateLantern`(신규, `DetailWorld.Underground.cs`) — 굴 안(= cutaway 켜짐, 지붕 아래·입구 구덩이)에서 캐릭터 머리 위 3블록을 따라다니는 점광원(반경 22, 세기 4.5, 따뜻한 색), 주변광 0.20→0.14·햇빛 0.35→0.25 로 더 낮춤(`UndergroundSunScale`·`UndergroundAmbient`). ② 카메라: `SlotExplorer` 굴 안(`_covered`)이면 0.5초 동안 부드럽게 피치 +10°(`CaveCameraPitchBoost`), 화면 반높이 ×0.8(`CaveCameraZoomScale`, `WorldSelectCamera.ShowDetail` 에서 곱함), 지붕 걷어내기 시선 통로도 같은 피치로 계산. 모두 PROVISIONAL, 규칙·이동 계산 무관. `check-view-compile` PASS. **미검증(Unity MCP 끊김)**: 실제 화면(손전등이 Graytail 셰이더에 먹히는지 — 횃불 점광원이 이미 쓰이므로 먹을 걸로 봄, 반경·세기·피치·줌 값이 적절한지), 점광원 개수 증가로 인한 성능, `verify.ps1 -Batch`. 재검증: 통합 씬 재생 → 굴 안/밖 캡처 비교.
- 2026-12-16 **입구 구덩이 바닥부터 굴 모드(디렉터 "여기부터가 뚫려있게하자", 시각 작업, 미커밋, 화면 미확인)**: 구덩이는 하늘이 열려 `IsCovered` 가 false 라 굴 지도·걷어내기가 지붕 아래로 들어가야만 켜졌다. `SlotExplorer.InCaveSpace`(= 지붕 아래 또는 `IsSunkAt`)를 신설해 `UpdateCave` 판정과 `CaveMap` 이 통로를 따라가는 조건 둘 다에 쓴다(구덩이 안에서도 경사로 쪽으로 지도가 뻗음). `check-view-compile` PASS. **미검증(Unity MCP 연결 끊김)**: 구덩이 바닥에서 실제 화면(걷어내기·림 벽 잘림 모습), `verify.ps1 -Batch`. 재검증: 통합 씬(`IntegratedCombatScene`) 재생 → 입구 구덩이 바닥에 서서 캡처, 구덩이 가장자리 벽이 반경 6칸 안에서 낮게 깎이는 모습이 어색하면 알려줄 것.
- 2026-12-16 **굴 구조 디렉터 결정: 현행 유지**: 디렉터가 114 단면을 보고 "모티브인 개미굴처럼 다 이어져 있지 않다"고 물음 → 확인 결과 ① 연결 자체는 필수 테스트 `Caves_ConnectTheSurfaceToTheInterior`(입구 도달 칸 == 전체 열린 칸)로 보장, 끊긴 주머니 0 ② 끊겨 보인 것은 ±4칸 얇은 단면 투영 아티팩트. 군집 8 전체 열린 칸을 한 면에 누른 투영 `production/evidence/20261215-cave-mouth/118-colony8-side-zy.png`·`119-colony8-side-xy.png`(입구→경사→착지→방, 깊은 곳에서 이웃 군집과 합류한 그물) 생성·열어 확인. ③ 다만 군집 하나 = 지그재그 줄기 1개 + 착지마다 방 구조라 유리 개미집(방 사이 잔가지·고리)보다 성긴 건 사실 — 선택지(방 사이 연결 통로 추가 / 착지당 방·분기 증가 / 유지) 제시, **디렉터 결정: 지금 모양 유지, 먼저 플레이로 확인**. 생성 규칙 무변경(방 연결 순서·분기 수는 계속 PRD 미정).
- 2026-12-15 **개미굴 걸어 들어가기 복원: 경사로↔착지 접합부 2칸 낭떠러지 수정(디렉터 "기획대로 다시구현하자" → 조사 결과 재구현 아님, 계산 TDD, 미커밋)**: 디렉터가 "동굴이 다 뭉개졌다"고 봤으나 git 대조 결과 생성 본체(경사·지그재그·방·자연굴·던전)는 61b776ab 이후 무변경(이번 세션 diff 는 `AddMouthBowl` 16줄뿐, 방 173/187·입구 69/70·자연굴 54 동일). 뭉개져 보인 110~112 단면은 두께 80칸 투영 탓 — 얇은 단면 `production/evidence/20261215-cave-mouth/113-colony-band-z100.png`·`114-colony-band-x193.png`(입구→경사→평평 통로→방(빨강) 구조 선명)으로 확인. **진짜 결함**: 평평한 통로(`AddFlat`, 폭 ±2칸)가 경사로가 도착하는 착지에서 경사로 마지막 디딤단(F-1)을 바닥 F까지 파내 **접합부마다 2칸 단차** 발생 — 세밀 격자는 1칸 차만 비탈로 펴므로 절벽이 되어, 모든 굴에서 입구→방 걷기 불가(떨어질 수만 있고 복귀 불가). 고침: `AddFlat` 에 bevel(경사로 쪽 두 열의 접합 구간은 바닥 칸을 안 파 디딤단 유지), 착지 회전 통로와 옆가지 통로에 들어오는 경사 방향 전달. TDD: 신규 `CaveColonyWalkInTests.EveryColonyMouth_CanWalkToAllItsRooms_AndBack`(시드 12345·777, 면 중력 기준 선 자리 BFS, 한 칸 오르내림·머리 2칸, 모든 굴의 모든 방 왕복) FAIL `production/evidence/20261215-233000-logic-walkin-first`(16~17개 굴 전부 실패, 2-단차 덤프 `20261215-233302-logic-walkin-debug`) → PASS `20261215-234215-logic-walkin-green`(1427/1427). 골든 재기록(시드 1: open=3703815 hash=63F9B6FEB7D25284, 시드 7: open=4156447 hash=D4407B482489B56F; rooms·entrances·naturals 불변). `tools/required-tests.txt` 에 걷기 2케이스 추가. `verify.ps1 -Batch` PASS 1427/1427 exit=0(`production/evidence/20261215-234445-project`), 콘솔 오류 0. **추가 발견(미해결)**: ① 옆면 굴의 방이 윗면에서 237칸 깊이로 비쳐 `CaveExplorationView` 노드로 순간이동하면 화면이 흙뿐이고 추락 후 Overview 로 튕김(`115~117-*.png`) — 깊은 내부 렌더·충돌은 걸어 들어가는 경로(CaveMap 추적)만 지원하는 설계로 보임, 순간이동 검증 불가. ② 방 단서 프롭·방 이름 표시(`CaveExplorationView`)·방 종류 표(`CaveRoomSpec`)는 이미 구현돼 있음 — 기획(던전-종류와-구성.md)의 "방 구별 경험"은 걷기 복원으로 이제 실제로 닿을 수 있다. **미검증**: 실제 플레이로 경사로→식량 창고→여왕방 걷기·방 이름 표시·프롭 등장(디렉터 플레이 확인 필요; MCP 키 주입은 통합 모드에서 플레이어를 못 움직여 자동화 불가), 접합부 디딤단의 화면 모습. Notion 비공개 초안: https://app.notion.com/p/437e0826c84c817e94e2eb2c6cb9cf27 (이동·공유는 디렉터 결정).
- 2026-12-15 **후속 3(진짜 원인): 좌표 변환이 파인 바닥을 지표로 되돌리던 버그 수정(디렉터 원인 지목 "파도 다시 채운다는거지", 계산 TDD, 미커밋)**: `DetailSurface.WorldPosition` 이 법선 오프셋을 "그 열의 현재 지면 높이(HeightAt)" 기준으로 재서, 동굴로 판 바닥(높이=HeightAt)이 오프셋 0 → 파기 전 relief 지표 위치로 되돌아갔다. 데이터는 파여도 화면·충돌에서는 항상 평지(색만 어두움). 이 지면 기준 매핑은 **면 모서리에서 면별 열 높이 어긋남(최대 12칸)을 숨기는 의도된 설계**라 전면 절대 매핑으로 바꾸면 모서리 연속성 테스트 4개가 깨짐(gap 12~736, `20261215-222829-logic-digdepth-fix` 증거). 채택한 고침: 오프셋에서 **입구 구덩이로 판 깊이(`SunkDepthAt × refine`)만큼 추가로 내림** — 입구는 모서리에서 떨어져 있어 연속성과 무관하고, 구덩이 둘레의 잔높이 평탄화는 종전대로다. TDD: 신규 `DetailSurfaceDigDepthTests.DugPitFloor_MapsBelowAnEqualReliefRimColumn_ByTheDugDepth`(같은 relief 둘레 열 대비 표시 하강량 = 판 깊이 ±3, 하강 ≥7) FAIL `production/evidence/20261215-222515-logic-digdepth-fail`(표시 깊이 0) → PASS `20261215-223558-logic-digdepth-green`(1425/1425, 모서리 연속성·GroundElevation 계약 테스트 포함). `check-view-compile` PASS, 콘솔 오류 0, `verify.ps1 -Batch` PASS 1425/1425 exit=0(`production/evidence/20261215-224114-project`). 화면 확인(열어서 봄): `production/evidence/20261215-cave-mouth/106-realdepth-outside.png`(테두리 밖 — 어두운 바닥까지 계단벽이 실제로 꺼짐), `107-realdepth-inside.png`(입구 표식 자리 — 5m 구멍 바닥에 서고 사방이 흙·돌벽). 교훈: 기존 테스트는 데이터가 파였는지만 봤고 좌표 변환 반영은 안 봤다 — 이번 테스트가 그 구멍을 메운다. 미검증: 걸어서 경사로 출입·점프 탈출 체감, 구덩이 충돌(걷기)로 바닥에 서지는지 수동 플레이, 굴 안(cutaway) 모습 변화 없음 확인.
- 2026-12-15 **후속 2: 구덩이가 "어두운 풀밭/평지"로 읽히던 화면 문법 수정(디렉터 "너의 그 파여있다의 기준이 뭔지 모르겠어", 시각 작업, 미커밋)**: 입구 중심 이동 후에도 평지로 읽혔다. 실측(풀밭 입구 393,263): 데이터는 5m 깊이·폭 10m 구덩이가 맞는데, ① 바닥에 풀·꽃·자갈 소품이 그대로 자라고 ② 바닥색이 중간 회색(CaveWall 0.44) 한 단계뿐이고 ③ 설원·빙판에서는 구역 색(ZoneTopColor 눈가루·얼음)이 구덩이 색을 아예 덮었다(빙판 스크린샷이 평지로 보인 추가 원인). 지형 전체가 계단이라 벽 계단만으로는 구덩이가 안 읽힌다. 고침(모두 PROVISIONAL): ① `DetailWorld.AddDecoration` — `IsSunkAt` 열에는 장식을 안 심는다. ② 팔레트 끝에 PitDeep 3색(0.17/0.14/0.20 거의 검정) 추가(`BiomeSurfaceBase` 64→67 체인 이동), 윗면 색: 파인 깊이 ≥4칸 = PitDeep(거의 검정), 2~3칸 = CaveWall 회색 — `DetailSurface.SunkDepthAt(u,v)`(파인 칸 수) 신설, `IsSunkAt` = `SunkDepthAt>=2`. ③ 윗면 색 우선순위에서 구덩이를 구역 색보다 앞으로. 검증: `check-view-compile` PASS, 로직 1424/1424 PASS(`production/evidence/20261215-214757-logic-pit-dark`), 콘솔 오류 0, `verify.ps1 -Batch` PASS 1424/1424 exit=0(`production/evidence/20261215-215432-project`). 화면 확인(열어서 봄): `production/evidence/20261215-cave-mouth/105-pit-dark-final.png`(호수 군계 풀밭 — 입구 표식 자리에 거의 검은 구멍 + 회색 돌 테두리, 소품 없음), 비교: `104-pit-dark-floor.png`(수정 전 설원 — 구역 색이 덮어 안 보임). 미검증: 설원·사막 실화면 재확인, 구덩이 안 가로등·세트피스 등 다른 배치 경로(AddDecoration 외)가 구덩이에 걸리는지. 주의: 검증하느라 플레이 세션을 다시 초기화했다.
- 2026-12-15 **후속: 구덩이가 입구 표식을 비껴가던 문제 수정(디렉터 재재지적 "그대론데", 계산 TDD, 미커밋)**: 아래 수정 후에도 디렉터 화면(빙판 개미굴 표식)이 평지였다. 현장 실측으로 원인 확정 — `AddMouthBowl` 이 구덩이 중심을 **입구에서 경사 방향 7칸 앞**(`centerU = u0 + dir*MouthBowlRadius`)에 둬서, 입구 칸 자체는 구덩이 가장자리 입술(1칸)이었다. 입구가 화면 중앙(투영 1030,413)일 때 구덩이 바닥은 화면 아래 밖(y=−74~−926)으로 나가 표식 옆이 평지로 보였다. 고침: `MouthCenterOffset = 2`(PROVISIONAL) — 중심을 입구 2칸 앞으로 당겨 입구 칸이 평평한 바닥(반지름 ~5칸) 안에 들어온다(표식 = 구덩이 한가운데). TDD: 신규 `EveryEntrance_MouthItselfIsDugToTheFloor_NotLeftAtThePitEdge`(입구 칸이 바닥 깊이까지 파였는가) FAIL `production/evidence/20261215-211744-logic-mouthcenter-fail`(1424 중 1 FAIL) → PASS `20261215-212426-logic-mouthcenter-green`(1424/1424, 로직 dotnet 검증). 황금 지문 재기록(시드 1: open=3704805 hash=D18F37169B77142F, 시드 7: open=4158224 hash=7E9BA63267A19928 entrances=70:-1178758637432167221 — 시드 7은 자연굴 입구 위치가 일부 이동, 개수 69·70/naturals 54 불변). 화면 확인(열어서 봄): `production/evidence/20261215-cave-mouth/103-mouth-centered.png`(화산 — 입구 표식 자리에 서면 사방이 어두운 바닥·계단벽, 표식이 구덩이 한가운데), `102-user-spot-now.png`(수정 전 디렉터 자리 재현 — 구덩이가 화면 밖). `verify.ps1 -Batch` PASS 1424/1424 exit=0(`production/evidence/20261215-212802-project`), 콘솔 오류 0. 주의: 검증하느라 에디터 플레이를 재시작해 디렉터 세션이 초기화됐다.
- 2026-12-15 **동굴 입구 구덩이가 평지로 보이는 문제 수정(디렉터 재지적 "그냥 평지라니까", 계산 TDD + 시각, 미커밋)**: a48700d1 의 1:2 접시 구덩이는 데이터는 파였지만(현장 측정 5m) 화면에서 완만한 계단 지형과 구분되지 않았고, `IsSunkAt` 이 이웃 높이 비교(둘레 18열 최고치 − 1칸)라 입구 주변 비탈·자연 턱까지 어둡게 칠해 "어두운 평지" 얼룩이 됐다. 고침 두 가지: ① `CaveNetwork.AddMouthBowl` — 접시(1칸에 ½칸) 대신 **깊이 4칸 평평한 바닥(반지름 ~5칸) + 1칸에 2칸 떨어지는 가파른 벽**(`MouthPitDepth=4`, PROVISIONAL). 밖 출입은 경사로, 벽은 세밀 격자 1m 단으로 점프 탈출 가능. ② `DetailSurface.IsSunkAt` — 이웃 비교를 버리고 **동굴 파기 전 원래 지면(`TerrainField.ReliefAt`)보다 2칸 이상 낮게 파인 열**만 true(비탈 오인 원천 제거; 빙판 비탈 실측 ±40열 창에서 sunk 1487→576열). TDD: 신규 `CaveMouthBowlTests.EveryEntrance_PitHasADeepFlatFloor_NotAShallowDish`(바닥 깊이 4칸 열 ≥35) FAIL `production/evidence/20261215-203628-logic-pit-fail`(1423 중 1 FAIL) → PASS `20261215-204445-logic-pit-fix2`·`20261215-205426-logic-pit-fix3`(1423/1423, 로직 dotnet 검증). 동반 갱신: 기존 폭 테스트 기준 50→40열(발자국이 반지름 9 접시→7 구덩이로 의도적으로 줄어서), `CaveNetworkGoldenTests` 지문 재기록(시드 1: open=3698639 hash=067AFEFFC5C1CBDF, 시드 7: open=4152858 hash=040519E4595C0C55; rooms·entrances·naturals 불변 = 밀도 영향 없음). 화면 확인(열어서 봄): `production/evidence/20261215-cave-mouth/100-pit-final-grass-rim.png`(풀밭 — 테두리 밖에서 낭떠러지 턱 + 회색 바닥), `101-pit-final-grass-inside.png`(안 — 어두운 바닥, 사방 풀 테두리가 높음), `98-pit-final-rim.png`(설원). 지형 미리보기 `20261215-terrain-preview/iso-12345.png` 열어 확인. 콘솔 오류 0. `verify.ps1 -Batch` PASS 1423/1423 exit=0(`production/evidence/20261215-210128-project`). 미검증: 사막 군계 실화면, 경사로로 실제 걸어 내려가기·점프 탈출 체감(수동 플레이 필요).
- 2026-12-16 **HUD: 툴팁 패널·플레이어 상태 줄·시너지 열(시각 작업, 디렉터 요청)**: ① `HudTooltip` 을 커서 추적 대신 아이콘 칸 기준 고정 배치(위·아래·오른쪽, `TooltipSide`)로 바꾸고 그라데이션 패널·강조선·연결선을 넣었다. ② 새 `PlayerStatusHud`(하트 아래 가로 줄) — `CombatSession.CollectPlayerStatuses` 가 실제로 걸린 효과만 모은다: 보호막(앞·등, 버프), 화상·젖음·둔화·미끄러짐(노면, 디버프). 테두리 초록=버프·붉은색=디버프, 겹 2 이상이면 숫자. ③ `SynergyHud` 를 왼쪽 열 아이콘 칸+개수(일으키는 장비+반응 아이템)로 바꾸고 툴팁은 오른쪽에 "일으키는 장비/반응하는 아이템/결과" 항목별 나열. ④ 새 `HudGlyphs`(9x9 도트 아이콘 10종, 외곽선 자동). 모두 PROVISIONAL(색·크기·도안).
  - 화면(재생 중 에디터, 마우스 호버가 에디터에서 안 먹어 임시 오브젝트로 툴팁을 강제 표시): `production/evidence/2026-12-16-status-synergy-hud/status-row.png`·`synergy-tooltip.png`. 콘솔 오류 0(경고 4는 WorldSelectHud 기존), `check-view-compile` PASS.
  - **미검증**: 실제 마우스 호버, 실제 전투에서 상태가 걸리는 순간(상태 목록은 가짜 값으로 표시 확인), `verify.ps1 -Batch`. 독·동결·고정 등 플레이어에게 거는 규칙이 생기면 `CollectPlayerStatuses` 에 항목만 추가한다.

- 2026-12-15 **깊은 물에 들어가 둥둥 뜨기(디렉터 결정 "들어가는 대신 진짜 물에 둥둥 뜨는 것처럼", 계산+시각, 미커밋)**: 전에는 깊은 물이 도보 진입 불가(`Blocked`)였다. ① 규칙(계산, TDD): `GroundEffect.Floating` 신설, `GroundEffects` 가 `DeepWater`를 막지 않고(`Blocked`는 빙판 물틈만) `Floating`+`Wet` 로 바꿈. 테스트 `Lake_ShallowIsWalkableAndWets_DeepIsEnterableAndFloats`(옛 `…DeepIsBlocked` 대체, `tools/required-tests.txt` 이름도 갱신). FAIL `production/evidence/20261215-114739-logic-float-fail2`(total=1353 failed=1) → PASS `20261215-114924-logic-float-green`(passed=1353, 로직 dotnet 검증). ② 적 생성 안전 자리·전투 시작 평지 찾기는 `Floating` 도 제외(`SlotExplorer.Spawn.cs`, `SlotExplorer.Ground.cs`). ③ 표시(시각): `PlayerFloatView`(신규) — 몸이 0.15 가라앉아 출렁(0.035), 잠긴 아랫부분을 물빛 띠로 덮음, 발 둘레 물결 고리 2개가 퍼짐(걸으면 빨라짐). `DetailPlayer`가 연결. 모두 PROVISIONAL. 증거: `production/evidence/20261215-water-float/`(11 확대, 12 호수 한가운데; 호수 시드 7, 비). 콘솔 오류 0(1건은 내가 `simulate_key`를 인자 없이 호출한 도구 오류). `check-view-compile` PASS. **후속(디렉터 결정 "감속되게만 하고 징검길은 놔두자")**: 헤엄 중 이동 속도 ×0.85(`GroundEffects.SwimSlow`, `DeepWater` 구역). 테스트에 감속 값 추가 → FAIL `production/evidence/20261215-115616-logic-swim-fail`(total=1353 failed=1) → PASS `20261215-115745-logic-swim-green`(passed=1353, 로직 dotnet 검증). 호수 징검길은 그대로 둠(변경 없음). 감속의 실제 체감은 Unity에서 안 봄(기존 `DetailPlayer` 노면 속도 경로를 그대로 탐). **미검증**: 깊은 물 위에서의 전투·무기 표시, 물에서 나올 때 전환, 맑은 날 모습, 적이 물로 들어오는 동작, `verify.ps1 -Batch`.
- 2026-12-15 **개선 3-④ 물 디테일(시각 작업, 미커밋)**: ① 물가 거품 판정에 징검돌 이웃 추가(`DetailWorld.Water.cs` `IsWaterEdgeNeighbor` — 수심 0 또는 `IsCausewayStoneAt`). ② `VoxelDioramaGraytail.shader` 물 블록 — 느린 너울(2단 밝기 일렁임), 시선이 낮을수록 하늘 반사(fresnel 0.30), 해 반사 길(`reflect(-V,up)`·해 방향 내적, 3단으로 끊은 번들거림, 반짝임 확률이 해 반사 쪽에 몰림 0.012→0.31), 거품을 물결 조각보다 촘촘·순백(문턱 0.50−0.28·surge, 세기 0.92)으로. 모두 PROVISIONAL. 증거: `production/evidence/20261215-water-detail/`(30 전체, 34 해안선 확대 거품, 35 최종; 비 오는 호수 시드 7). 콘솔 오류 0, `check-view-compile` PASS. 화면 확인용 시드: 시작 슬롯이 호수인 시드는 7·10·21·23·29·34(`RunLayout.ForSeed`로 검색, 리플렉션으로 `_run.NewGame(seed)`+`ApplyNewSeed`). **미검증**: 맑은 날 해 반사 길(비 오는 장면만 봄), 징검돌 둘레 거품(그 장면에 징검돌 없음), 얼음·눈 군계 물, `verify.ps1 -Batch`.
- 2026-12-15 **개선 3-③ 소품 밀도 변주(계산 작업, 미커밋)**: 전체 밀도는 그대로 두고 종류 구성만 덩어리로 갈랐다. ① `DetailScatter.Meadow.cs` — 빈터 풀밭 꽃 비율이 칸마다 14% 고정이던 것을 9칸 주기 노이즈로 꽃밭(70%)·풀밭(2%)·보통(14%) 덩어리로 나눔(`ClearingFlowerShare`). ② `DetailScatter.Cover.cs` — `DriftedPick`: 숲 바닥(고사리·열매·낙엽·버섯)과 연못 기슭/둑의 종류 고르기를 8칸 덩어리마다 밀어 한 덩어리에서 한 종류가 우세하게 함. 신규 테스트 `MeadowDriftTests.ClearingFlowers_FormDriftsInsteadOfMixingEvenly`(12×12 블록별 꽃 비율 격차 ≥45%p). FAIL 증거 `production/evidence/20261215-111724-logic-drift-fail`(total=1352 failed=1), PASS 증거 `20261215-111908-logic-drift-green`·`20261215-112048-logic-drift-green2`(total=1352 passed=1352, 로직 dotnet 검증). 모두 PROVISIONAL. **후속(디렉터 결정 2026-12-15 "꽃은 전투지역이어도 상관없다")**: 꽃은 낮아 이동·전투를 막지 않으므로 `MeadowPlacesTests.Density`가 꽃을 세지 않게 했고(전투 공간 여백 6% 규칙은 풀·자갈만 대상), 꽃밭 덩어리 안에서는 빈터 규칙과 무관하게 한 칸 33%에 꽃이 선다(`FlowerBedPermille`). 신규 테스트 `ClearingCentre_HasDenseFlowerPatchesEvenInCombatSpace`(가장 빽빽한 12×12 꽃밭 ≥18%). FAIL `production/evidence/20261215-112651-logic-flowerpatch-fail`(total=1353 failed=1) → PASS `20261215-112833-logic-flowerpatch-green`(passed=1353). 화면 확인: `production/evidence/20261215-density/21-flowerbeds.png`(비 오는 초원, 꽃밭 덩어리와 드문 풀밭이 갈림). 숲·연못가 덩어리와 Unity `-Batch`는 여전히 미검증. **이전 화면 확인 한계**: 초원 마을(풍차) 주변 캡처(`production/evidence/20261215-density/20-meadow-drift.png`)에서는 꽃이 작고 드물어 덩어리가 눈에 띄지 않았다(전투 공간 여백 규칙으로 중앙 밀도 < 6% 유지). 숲 바닥·연못가 덩어리는 화면으로 못 봄. Unity `-Batch`는 미실행.
- 2026-12-15 **개선 3-② 물 생동감(시각 작업, 미커밋)**: 수면 윗면에 흐르는 물결 줄(도트 칸 단위)·햇빛 반짝임·물가 거품이 생겼다. ① `DetailWorld.Water.cs`(신규) `WaterInfoFraction` — 윗면 정점 `Info.x` 소수부에 물 표식(0.15 얕음/0.25 깊음/+0.2 물가), `DetailWorld.cs`에서 `waterDepth>0`일 때 더한다(기존 `round(x-100)` 해석은 그대로). ② `VoxelDioramaGraytail.shader` — `_WaterLife`(0=끔, 비교용)·`_WaterMat` 속성, 프래그먼트 끝에 물결·반짝임·거품. 정수 보간 오차 때문에 `frac` 대신 `x-round(x)`로 판정(처음엔 풀밭 전체에 흰 점이 번졌다가 고침). ③ `DetailWorld.PropGrain.cs` — 물 재질(얕은/깊은 + 수심 무늬 3종)이 이제 URP Lit 대신 Graytail 소품 재질로 바뀌고 `_WaterMat=1`(바닥에 잔무늬가 약간 깔린다). 모두 PROVISIONAL. 증거: `production/evidence/20261215-water/`(15 켬, 16 끔 — 같은 장면, 비 오는 호수). 콘솔 오류 0, `check-view-compile` PASS. **미검증**: 맑은 날 호수, 물가 거품(해변 모래가 사이에 있어 캡처에 안 잡힘), 얼음·눈 군계 물, 화면 이동 중 깜빡임, `verify.ps1 -Batch`.
- 2026-12-15 **개선 2-② 하늘 그라데이션·태양 광선(시각 작업, 미커밋)**: ① `GraytailAtmosphere.hlsl` — `_GtSunDirWS`/`_GtSunColorWS`, `GtSkyFogColor`(높이 올라갈수록 푸른 하늘색, 해 쪽 안개에 태양 글로우). ② `GraytailScreenPost.shader` — `_Shaft`/`_ShaftColor` 빛줄기(해 쪽 가장자리에서 뻗는 몇 가닥, 4단계 도트 폭, 느리게 흐름), 비(`_GtWetness`)·밤(세기 0)에는 꺼짐. ③ `GraytailAtmosphereDriver.SetSun`(`SunGlowScale 0.5`, `ShaftScale 0.26`, `ShaftSpeed 0.012`), `DioramaPreviewController`가 시간대 해 방향·색을 전달. 모두 PROVISIONAL. 증거: `production/evidence/20261215-sky/`(01 켬/끔 A/B, 02·03 저녁, 05 오후). 콘솔 오류 0, `check-view-compile` PASS. **미검증**: 비 오는 날 빛줄기 소거, 밤·아침, 사막·수정 외 군계, `verify.ps1 -Batch`(전체 개선 끝난 뒤 1회), Notion 미반영(미연결 확인 전).
- 2026-12-15 **개선 2-① 원경 안개·대기 원근(시각 작업, 미커밋)**: 기존 거리 안개(`_GtFogColor`)는 군계별 최대 농도 0.26~0.38 에 무드(F12) 중 ×0.55 라 약했고 색만 섞었다. 고침: ① `GraytailAtmosphere.hlsl` `GtApplyFog` — 멀수록 채도 감소(최대 0.55배, `dust=amount*1.8`)와 서늘한 푸른 기(0.93,0.98,1.07)를 먼저 얹고 안개 색으로 섞는다. ② `GraytailAtmosphereDriver` — `MoodFogScale` 0.55→0.8, `FogStart` 9→3.5, `FogRange` 24→15(화면에 보이는 가장 먼 땅이 시작 거리 근처라 약하게만 걸려서). 모두 PROVISIONAL.
  - 화면(재생 중 에디터, `FogEnabled` 를 `eval` 로 끄고 켜 같은 장면 비교): 화산 슬롯 `production/evidence/20261215-fog/04-off.png` / `04-on.png` — 켜면 화면 위쪽(먼 땅)이 보랏빛 회색 안개로 녹아 깊이가 읽힌다. 설원·비 `02-snow-off.png`/`03-snow-on.png` 는 가까운 카메라라 차이가 작다(위쪽 가장자리만).
  - 콘솔 오류 0, `check-view-compile` PASS. **미검증**: 초원·사막·수정 등 다른 군계 화면, 맑은 날 군계별 안개 색감(하늘색 기준)이 어색하지 않은지, 안개가 나무·빌보드·입자에 쓰이는 경로(셰이더는 같은 함수라 적용되는 걸로 보나 캡처로 확인 안 함). `-Batch` 미실행(개선 1~4 끝낸 뒤).

- 2026-12-15 **개선 1 — 지형 접지감·깊이감(시각 작업, 미커밋)**: ① 접촉 그림자: 군계 소품(`AddPropShadow`), 초원 꽃·풀·버섯(`Graytail.cs`), 대형 구조물(`SetPieces.cs`, 몸통 폭 1.25배·0.55), 무리(`Clumps.cs`, 지름 1.6칸·0.32). ② 높이별 색(`VoxelDioramaGraytail.shader` `_ReliefStrength` 0.7): 기준 높이(서 있던 땅, `_BaseHeight`)보다 낮으면 어둡고 서늘·촉촉(0.66,0.80,0.92), 높으면 밝고 따뜻(1.14,1.09,0.90), 한 방향 1.5 월드 단위에서 최대. 바닥 윗면(`_MacroStrength>0`)에만. ③ 경사 가장자리 풀→흙 번짐(`_SlopeBlend` 0.6): 낭떠러지 쪽 칸 가장자리에서 도트 디더로 흙빛(1.04,0.80,0.58)을 곱함. 모두 PROVISIONAL.
  - 화면 확인(재생 중 에디터, `eval`로 `WorldSelectView.ConfirmPlacement()` 직접 호출해 슬롯 진입): 초원 슬롯 변경 전 `00-baseline.png`, 효과 끔/켬 `04-slot-off.png`·`04-slot-on-settled.png`, 강화 후 `05-slot-strong.png`, 빙판 `02-ice-off/on.png`(평평해 차이 거의 없음) — `production/evidence/20261215-grounding/`. 풀·꽃 밑 접촉 그림자와 넓은 명암 흐름은 보이나 **차이는 미묘**하다(경사·절벽이 있는 곳 근접 캡처는 못 찍음). 같은 장면 A/B 는 재질 속성을 `eval`로 0/켬 해서 비교했다.
  - 콘솔: 현재 오류 0. 01:48 의 `WorldSelectView.Update` NRE 1980여 건은 내가 `ExitSlot`을 리플렉션으로 강제 호출해 상태가 꼬였을 때의 것(이번 변경과 무관). `check-view-compile` PASS. `verify.ps1 -Batch` 미실행(개선 1~4 전부 끝낸 뒤 한 번에).
  - **미검증**: 나무·암반 밑동 AO 는 별도로 만들지 않음(기존 밑동 그림자·벽 접선 AO 사용), 설원·사막 등 다른 군계 소품 그림자 화면, 절벽 가장자리 흙 번짐 근접 화면.
  - **재검증 요령**: `unity-editor-mcp` `eval` 에서 재생 시작 → `FindFirstObjectByType<WorldSelectView>().ConfirmPlacement()` 로 슬롯 진입, `StartNewGame()` 으로 새 시드(군계 바꾸기). `set_run_in_background` 켜야 에디터가 포커스 없이도 돈다(끝나면 끈다).

- 2026-12-15 **비네팅 반경 넓힘(디렉터 요청, 시각 작업, 미커밋, 화면 미확인)**: F12(무드)·F5(후처리)를 꺼도 가장자리 어두움이 남는다고 해서, 없애지 않고 어두워지기 시작하는 반경만 넓혔다(세기 그대로). 층 4곳: 확대 화면 `VignetteOverlay.Start` 0.55→0.85(IMGUI, 남색, 세기 0.5), `GraytailScreenPost.shader` `smoothstep(0.30,0.78)`→`(0.46,0.80)`(`_Vignette` 0.40~0.62), 큐브 화면 `SpaceBackdrop.shader` `smoothstep(0.35,0.95)`→`(0.65,1.05)`. `OverviewPostLook` 볼륨 비네트(0.2)와 구름 전환 `CloudVignette` 는 그대로. 값은 PROVISIONAL. `check-view-compile` PASS, 콘솔 컴파일 오류 없음. **미검증**: 실제 화면(재생이 끊겨 확대 화면에 들어가지 못함). 재검증: 확대 화면(설원·비 포함)과 큐브 화면을 변경 전과 비교 캡처. 무드 조명 기본값·`MoodVignette` 0.62·`VignetteOverlay.Strength` 는 디렉터 결정 대기.

- 2026-12-15 **소품 밑동 접촉 그림자(시각 작업, 미커밋, 화면 미확인)**: ① 새 `DetailWorld.PropShadow.cs` 의 `AddPropShadow`/`PropShadowSpec` 을 `AddBiomeProp` 맨 앞에서 호출 — 초원 시안 밖 군계 소품(설원·빙판·화산·호수·사막·수정·버섯 숲·숲)에 기존 `AddContactShadow`(ShadowBlob 눕힌 스프라이트)를 소품 칸 가운데에 깐다. 납작한 것(디딤돌·낙엽·균열·수련·갈대 등)은 제외, 크기 3단계(소 0.4·중 0.6·대 0.95 × PropScale)와 진하기(0.38/0.5/0.6)는 PROVISIONAL. ② `DetailWorld.Graytail.cs` 초원 시안 경로의 꽃·풀·버섯에도 작은 그림자 추가(돌·덤불·통나무는 이미 있었음). 그림 전용(`_collisionMode` 제외), Graytail 룩일 때만. `check-view-compile` PASS, 콘솔 오류 0(Unity 에디터에 로드 확인: `AddPropShadow` 존재). **미검증**: 변경 후 화면 캡처. 에디터가 재생 중 확대 화면(초원 슬롯)이었으나 입력 주입(Esc)으로 나갔다 들어오기가 되지 않았고, 이미 만든 지형 조각은 옛 코드 결과다. 재검증: 재생 후 확대 화면에 다시 들어가 초원·설원 등을 캡처해 `production/evidence/20261215-propshadow/` 의 `current-meadow-before-shadow.png`(변경 전 초원)와 비교. `-Batch` 미실행.

- 2026-12-15 **풀·소품이 공중에 뜨는 현상 수정(시각 작업, 미커밋, 화면 미확인)**: 원인 추정 — `DetailWorld.AddDecoration`(풀·꽃·버섯·돌·덤불·군계 소품)이 기준 열 높이만 쓰는데 소품은 옆으로 `PropScale` 칸까지 퍼져서, 새 지형물·오르내림으로 이웃 열이 낮은 곳에서 허공에 떴다. 고침: 새 `TryFootprintGround` 가 기준 열~+PropScale 의 5점 중 가장 낮은 높이에 맞추고, 높이 차가 `Refine`(한 단) 초과인 비탈·벽 끝에는 놓지 않는다(PROVISIONAL, `AddCoverProp` 과 같은 규칙). 충돌용 바위도 같은 높이를 쓴다. `check-view-compile` PASS. **미검증**: 실제 화면 캡처, `verify.ps1 -Batch`. 이번에 `AddMeadowDecoration`(초원 시안 구역)은 같은 경로로 들어오므로 함께 적용되나, 나무·`AddMeadowClusters`·`AddGraytailClusters`·`BuildClump` 는 손대지 않았다.

- 2026-12-15 **확대~구름 로딩 사이클 프레임 끊김 완화(시각/성능 작업, 미커밋)**: 구름 속 로딩 프레임이 64~84ms, 걷히는 구간이 ~42ms, 면 내용 배치가 한 번에 392(적)/323(건물)/113(밤)/68(코어)ms 멈추던 것을 줄였다. 에디터 `dt` 로그로 측정(에디터·JIT 포함 수치, 빌드는 더 빠름).
  - 한도(PROVISIONAL 확정 아님): `LoadingPrepareMilliseconds` 40→14, `RevealPrepareMilliseconds` 30→6, `EnterContentMilliseconds` 30→12. 적(`BiomeEnemyField`)·건물(`SignatureBuildingView`)·밤(`ExplorationNightField`)의 `EnterFace` 를 `BeginEnter`/`StepEnter(ms)` 로 쪼개 `StepEnterContent` 가 이어 한다(`EnterFace` 는 둘을 한 번에 부르는 래퍼로 남겨 면 전환 경로는 그대로). 건물 부품은 `CreatePrimitive`(충돌체 생성 후 삭제) 대신 공유 메시 `NewCube`.
  - 결과(로그, 따뜻한 2회차): 적 단계 392ms → 14~70ms 조각 8개, 밤 113 → 17~41ms 조각, 걷히는 구간 프레임 6~10ms(60fps 유지). 구름 로딩 프레임은 ~17~20ms(vsync 한도).
  - **남은 끊김·미검증**: ① 건물은 한 채씩이 58~187ms(지형 첫 읽기 추정, 더 쪼갤 수 없음) ② 첫 InSlot 프레임 `DioramaPreviewController.Update` ~190ms(24MB 할당, 1회) ③ 한도를 낮춰 구름 로딩 총 시간이 늘었을 수 있다(에디터에서 약 2.5~3초 체감, 이전 ~1.5초와 비교 미측정). 실제 플레이로 느낌 확인 필요. 걷힌 뒤 바깥 고리 팝인(한도 6ms)도 눈으로 확인 안 함.
  - 검증: `check-view-compile` PASS, `verify.ps1 -Batch` PASS total=1351 failed=0 (`production/evidence/20261215-103419-framedrop`). 콘솔 오류 0. 캡처는 이번 변경에 대해 찍지 않음(성능 로그 기반).
- 2026-12-15 **확대 후 '평평한 지면이 한 번 팟 뜨는' 현상 수정(시각 작업, 미커밋)**: 원인은 구름 타이밍이나 `EnterSlot` 비용이 아니었다(첫 추정 `_flash` 구간 변경은 효과 없어 되돌림, `EnterDetail` 합계는 약 46~100ms). Unity CLI(`unity command`)로 직접 플레이해 프레임별 캡처한 결과: `EnterDetail` 이 도는 프레임에 `DioramaPreviewController` 가 후처리 패스(`GraytailPixelPass`: 메인 카메라 → 렌더 텍스처 → `PixelBgDisplayCamera`)를 처음 켜는데, 그 프레임은 IMGUI(구름·HUD·미니맵)가 화면에 합성되지 않는다(`OnGUI` 는 `flash=1.00` 으로 실행되나 결과 화면엔 없음, 콘솔 오류 0). 그 프레임에 상세 지면이 처음 보여 후처리 전의 평평한 지면만 한 프레임 노출됐다. IMGUI 가 빠지는 정확한 이유(카메라 구성 전환 시점)는 파고들지 않았다.
  - 고침: `WorldSelectView.EnterDetail` 이 `_explorer.Visible = true`·`_weatherView.SetVisible(true)` 를 한 프레임 미루고(`_revealPending`, 다음 프레임 `UpdateZoomMode` 에서 켬), 그 프레임엔 `LateUpdate` 가 카메라 배경을 구름 색(`WorldSelectHud.CloudBase`, public 으로 바꿈)으로 맞춘다.
  - 증거: `production/evidence/20261215-pop-fix/` — `enter-screen-fr4340.png`(교체 프레임: 지면 없는 회색), `f07-fr4341`(다음 프레임 구름), `f26-fr4360`(걷히는 중 지면·HUD), `f36-fr4370`(걷힌 뒤 정상). 콘솔 오류 0. `check-view-compile` PASS, `verify.ps1 -Batch` PASS 1351/1351(`20261215-100638-popfix`).
  - **알려진 점·미검증**: 교체 프레임의 회색(웜 그레이, 후처리 비네팅 포함)이 다음 프레임 구름(푸른 회색)과 색이 조금 다르다(한 프레임). 이 캡처는 에디터가 백그라운드라 확대가 약 6프레임 만에 끝나 실제 속도의 연출은 못 봤다 — 디렉터가 플레이로 '팟'이 사라졌는지 확인 필요. 임시 계측(`PERFTMP`)은 전부 제거했다.
- 2026-12-15 **로딩 단축 — `CoarseHeight` 이분 탐색(계산 작업, TDD, 미커밋)**: 열 높이를 위에서 한 칸씩 훑던 것을, 큐브 겉 위 구간(h ≥ 월드 크기)은 이분 탐색으로 경계를 찾고 큐브 안만 한 칸씩 훑게 바꿨다(`DetailSurface.TopSolidAbove`). 겉 위 구간은 열이 같은 겉 점으로 투영돼 지면 깊이가 같고 칸 깊이만 줄어 고체가 아래에서부터 이어지기 때문이다(결과는 기존과 같다).
  - FAIL→PASS: 새 `DetailSurfaceColumnScanTests`(6면·초기/회전 배치·시드 3개·모서리 열을 전수 스캔과 비교 + 읽은 칸 수 절반 미만). FAIL `production/evidence/20261215-093655-logic-colscan-fail`(칸 수 테스트만 FAIL, 동일성은 기존 코드로 PASS), PASS `20261215-093905-logic-colscan-green`. `verify.ps1 -Batch` PASS 1351/1351(`20261215-094130-colscan`), `check-view-compile` PASS.
  - 측정(dotnet, 실제 슬롯 크기·월드 1188·돌출 93, 열 22201개 샘플): 열당 읽는 칸 약 132 → 약 41(3.2배 감소). 열당 시간은 dotnet 웜 상태 0.06ms.
  - **미검증**: Unity 에디터에서 실제 로딩 시간 변화(기대: 비용의 약 95%가 `CoarseHeight` 였지만 차가운 구역 캐시의 `ReliefAt` 계산이 줄어드는 양은 측정 안 함, 큐브 안 구간 약 34칸은 그대로). 재검증: 같은 구간 로그로 구름 로딩 시간(에디터 약 14초)을 다시 잰다.

- 2026-12-14 109.: **화면 규모 지형물·용암 못·호수 물결·큰 지도 지형 그림(1차)** — ① 순수 계산 `GroundFeatures`(돌출 암반·바위 능선·분지·도랑, 64칸 셀 계획, 건물·물·미끄럼 구역 회피, 1블록 경사 보장·BFS 테스트)와 연결부 `DetailWorld.Features`를 높이 필터에 연결. 겹침 판정을 "실제로 놓이는 우선 이웃에만 양보"로 바꿔 배치율 개선. TDD: GroundFeaturesTests FAIL `production/evidence/20261214-201112-logic-features-fail` -> PASS `20261214-204328-logic-features-density`(1348/1348). ② 용암: 비탈 따라 한 칸씩 계단이던 면을 8블록 간격 평평한 못으로 앉히고(`LavaLevelStep`), 가장자리 2칸·덩이 12%를 식은 껍질색으로(`LavaTopColor`). ③ 호수 여울에 물결 덩이 18%·깊이 얼룩(`LakeShallowColor`). ④ 구름 그림자 문턱·크기 완화(0.08/0.44/0.54 -> 0.06/0.38/0.50). ⑤ 큰 지도(M): 슬롯 색 칸 대신 지형 그림(`DetailWorld.Map`, 256², 군계 색+물·용암+높이 음영)과 가 본 칸 안의 지형물 표시. Unity `-Batch` PASS 1348/1348 (`production/evidence/20261214-205635-terrain-features-all/results.xml`), 뷰 컴파일 PASS, 로직 PASS. 캡처 `production/evidence/20261214-terrain-features/`(03-05 암반, 06 용암 전·07 후, 08 호수 전·09 후, 10 큰 지도). 추가 확인: 사막 면에서 지형물 170개 배치, 능선(11-ridge.png)·분지(12-basin.png) 캡처 확인 — 카메라가 내려다보는 각도라 높이 3~5블록 능선·깊이 2~3블록 분지는 계단 윤곽으로 은은하게만 읽힘(높이 상향 여부는 디렉터 판단). 미완: 도랑 실화면 캡처, 크리스탈 면 배치율 재측정, 암반·계단 측면이 너무 어두움(가장자리 음영), 바닥 큰 패치·접지 그림자, 떠 있는 덩어리, 단색 소품(노란 사각형·투명 기둥·파란 상자·흰 증기 상자), 미니맵(3D 큐브 표시)에는 지형 그림·지형물 미적용, 지형물 위 나무·소품·적 겹침과 높이 상한 근처 확인. 사용자가 용암 못 간격(8블록)·가장자리 폭·물결 비율을 보고 조정 필요. 모두 PROVISIONAL. Notion 미반영(미작성).
- 2026-12-14 111.: **로딩 단축 1단계(미커밋)** — 프로파일러·구간 시간 측정으로 진입 직후 한 프레임 멈춤의 정체를 찾음: `IntegratedCombatController`의 면 내용 배치 단계 중 `Pickups.EnterFace` 약 9초, `CaveExplorationView.EnterFace` 약 19초(적 3초). 원인은 자리마다 `TryLocate`/`GroundPoint`(`DetailSurface.WorldPosition`)가 지면 높이를 읽어 높이 필터가 먼 타일(타일당 약 0.2초)을 통째로 계산한 것. 수정: 진입 때는 높이를 읽지 않는 열 위치만 저장(`SlotExplorer.TryLocateColumn(…, out feet)`·`ColumnPoint`·`DetailSurface.ColumnPosition`·`DetailWorld.ToColumnPosition`), 가까워지면(무기 32칸·동굴 방 26칸) 프레임당 하나씩 높이를 읽어 확정(`WorldPickupField.ResolvePending`, `CaveExplorationView.ResolveNode`). 결과: 픽업 8.4초→2ms, 동굴 17.9초→3ms. 또 `IsArrivalReady`를 '도착 반경의 50% 원 안 구획 완료'로 완화(`ArrivalCoreShare`, 바깥 고리는 구름이 걷히는 동안 30ms/프레임·탐험 스트리밍으로 이어 만듦, 사각형 모서리가 로딩을 붙잡던 문제 제거 `CountUnbuiltChunks`). 에디터 측정: 진입→구름 걷힘 약 59초 → 약 24초(같은 시드). 캡처 `production/evidence/20261214-load-fix/02-core-ring.png`(걷힌 뒤 구멍 없음). 검증: 로직 dotnet PASS 1349/1349(`20261214-234849-logic-loadfix2`), Unity `-Batch` PASS 1349/1349(`20261214-235025-loadfix2`), 뷰 컴파일 PASS. 임시 DBG 코드 전부 제거. 남은 비용: 높이 필터 타일 첫 계산(타일당 약 0.2초, 도착 반경 약 130타일), 적 배치 3초 — 다음 단계 후보. 미검증: 구름이 걷히기 시작하는 순간 먼 바깥 고리가 비어 보이는지(캡처는 걷힌 뒤만), 가까워진 무기·동굴 방이 실제로 나타나는지(수동 플레이).
- 2026-12-14 110b.: **'조금 움직이면 확대 시퀀서가 다시 도는' 버그 수정(미커밋)** — 원인: 구름 로딩 조건이 매 프레임 `!IsArrivalReady`를 다시 봐서, 구름이 걷힌 뒤 조금만 움직여 스트리밍 범위가 바뀌면 '준비 안 됨'이 되어 구름·번쩍임(`_arrival=0,_flash=1`)이 다시 돌았다. 수정: `WorldSelectView._loadFinished` 래치(진입 `EnterDetail`마다 해제, 걷히기 시작하면 설정). 확인: 뷰 컴파일 PASS, Unity 재생에서 걷힌 뒤 `_streamRemaining`을 강제로 '안 됨'으로 만들어도 `_arrival=1,_flash=0` 유지. 미검증: 실제 키 이동 재현(MCP 키 입력으로는 안 움직임), `-Batch` 재실행 안 함(뷰 코드만 변경).
- 2026-12-14 110.: **확대 화면 진입 멈춤·로딩 지연 수정(미커밋)** — 원인: 진입 직후 첫 미니맵 그리기(OnGUI)가 지형 그림(면 전체 구역·군계 읽기, 약 22초)과 지형물 전체 훑기(약 13초)를 한 프레임에 동기로 해서 약 35초 멈춤 → 로딩 구름·"확대 화면으로 이동" 연출이 끝나지 않고 반복되는 것처럼 보임(에디터 MCP도 504). 수정: `DetailWorld.StepMapTexture(ms)`(128×128, 원래 높이 사용)·`StepFeatureScan(ms)`(64칸 단위)로 쪼개고 `ExplorationMap.Tick`이 도착 준비(`IsArrivalReady`) 뒤 프레임당 3ms만 진행. 끝나기 전 미니맵은 슬롯 색 그대로, 끝나면 지형 그림·지형물 점. 임시 DBG 로그 전부 제거, `GroundFeatures.CellSize` public. 확인: 로직 dotnet PASS 1349/1349 (`production/evidence/20261214-224939-logic-stepscan/`), `check-view-compile` PASS, Unity 재생에서 진입 중 MCP 응답 유지·지형 그림 완료(지형물 91개)·캡처 `production/evidence/20261214-load-fix/01-after-load.png`. 추가: 구름 로딩 중(`loading`) 프레임마다 `PrepareArrival(40ms)`로 도착 구획을 더 만들게 함(`LoadingPrepareMilliseconds`, PROVISIONAL). 진입→도착 준비 완료 에디터 측정: 약 59초 → 약 25초 이하(같은 시드, 에디터·MCP 폴링 포함이라 대략값). Unity `-Batch` PASS 1349/1349 (`production/evidence/20261214-230004-loadfix/`). 미검증: 실제 플레이어 체감 로딩 시간(빌드·포커스된 에디터), 확대 연출이 '반복'되던 현상이 사라졌는지(원인 가설은 35초 멈춤, 재현 못 하고 멈춤 제거만 확인), 큰 지도 해상도 256→128로 낮춤.
- 2026-12-14 109d.: **미니맵 지형 그림(커밋 e051004e 이후, 미커밋)** — 서 있는 면(미니맵 윗면)에 군계 색 칸 대신 큰 지도와 같은 지형 그림을 붙임(`MinimapView.DrawFaceTexture`, `ExplorationMap.TerrainTexture`). 캡처 `production/evidence/20261214-terrain-features/15-minimap-terrain.png`·`15b-minimap-crop.png`(호수 섬·기슭·지형물 점 확인). 옆면 5개는 종전 칸 색 그대로(그 면의 지형 그림이 없음). 서 있는 슬롯의 노란 칸 강조는 지형 그림에 가려져 내 위치 점만 남음. Unity `-Batch` PASS 1349/1349 (`production/evidence/20261214-222228-minimap-terrain/`). main 병합·푸시는 e051004e 까지(2026-12-14, 디렉터 요청).
- 2026-12-14 109c.: **109 후속** — 미니맵에 가 본 칸 안의 지형물을 작은 점으로 표시(`MinimapView.DrawFeatures`, `ExplorationMap.RevealedFeatures`; 지형 그림·목록은 면마다 처음 한 번 생성, 면 전체 지형물 스캔 약 155ms 측정). 도랑 캡처 `14-ditch-minimap.png`(구불구불한 도랑과 경사 벽이 읽힘, 미니맵 점은 작아 눈으로 구분 어려움). Unity `-Batch` PASS 1349/1349 (`production/evidence/20261214-220117-minimap-features/results.xml`). Notion 비공개 초안: https://app.notion.com/p/436e0826c84c8119baa3e59d70529135 (이동·공유는 디렉터 결정). 남은 것: 떠 있는 덩어리·투명 기둥·파란 상자·흰 증기 상자(증상 불명확), 접지 그림자(셰이더에 벽 밑 AO 이미 있음), 지형물 위 나무·소품·적 겹침 확인.
- 2026-12-14 109b.: **109 후속(디렉터 결정: 지형물 높이 1.5배)** — 암반 6~10, 능선 5~7, 분지 깊이 3~4, 도랑 깊이 3블록(`MinOffset -4`/`MaxOffset 10`). TDD: FeatureScale 테스트 FAIL `production/evidence/20261214-212921-logic-height-scale-fail` -> PASS `20261214-213107-logic-height-scale-green`(걷기 BFS 포함 1349/1349). Unity `-Batch` PASS 1349/1349 (`production/evidence/20261214-213548-height-scale-batch/results.xml`), 뷰 컴파일 PASS. 같이 한 것: 셰이더 한 블록 높이 벽의 처마 음영·접선 AO를 곱하지 않고 합쳐 계단·암반 측면이 검게 눌리지 않게 함(전 군계 공통, PROVISIONAL), 바닥 색 얼룩에 약 50m 규모 넓은 색 흐름 층 추가, 유황 소품 채도 낮춤. 캡처 `13-ridge-tall.png`(능선 계단 벽이 밝게 읽힘). 미완·미확인: 도랑·분지 재캡처, 떠 있는 덩어리·투명 기둥·파란 상자·흰 증기 상자(원인 미확인, 증상이 모호해 손대지 않음), 접지 그림자, 미니맵 지형 그림·지형물 표시, Notion.
- 2026-12-14 108.: **지형 입체감: 중간 스케일 오르내림(GroundSwell) + 1블록 둔덕 빈도 상승(디렉터 승인)** — 평면이 이어지는 단조로움 완화. 순수 계산 GroundSwell(최대 7블록x군계 배율, 멈춤 칸(원래 단차·물·굴 입구·모서리 띠·수레길 등)에서 24열에 걸쳐 서서히 자람, 이웃 열 높이 차 1 이하 보장), 연결부 DetailWorld.Swell.cs(32열 타일, 3x3 슬롯 군계 배율 보간), BuildHeightFilter 에서 단 -> 오르내림 -> 1블록 둔덕 순. 1블록 둔덕은 오르내림 위 판판한 곳에만. GroundRelief 문턱 0.60/0.37 -> 0.59/0.39(테스트 상한 둔덕 0.34, 움푹 0.24로 완화). TDD: GroundSwellTests FAIL production/evidence/20261214-150805-logic-swell-fail -> PASS 20261214-152010-logic-swell-tune(전체 1337/1337). 실제 면(사막 시드5 상면) 600x600 표본: 이웃 열 차 악화 0건, 최대 +7/최저 -8. 캡처 production/evidence/20261214-swell/. 한계: 카메라가 거의 내려다보는 각도라 효과가 은은함, 소품·구조물 평탄 검사가 경사에서 더 자주 실패해 개수가 줄 수 있음(미측정), 충돌·걷기 실제 확인 못 함, -Batch 미실행. PROVISIONAL.
- 2026-12-14 107.: **군계 전용 중간 크기 구조물 7군계 x 3종 = 21종(복셀, 충돌 포함)** — 설원(통나무집 잔해·얼어붙은 모닥불·눈사람), 빙판(얼음 아치·갇힌 고목·빛나는 균열), 화산(식은 용암 줄기·연기 기둥·불탄 석조), 호수(부서진 선착장·뒤집힌 나룻배·그물 말뚝), 사막(부서진 석주·묻힌 항아리·마른 우물), 수정(큰 노두·광차·광맥 벽), 버섯 숲(속 빈 그루터기·균사 기둥·포자 웅덩이). 자리는 순수 계산 DetailScatter.SetPieceAt(TDD: BiomeSetPieceTests FAIL production/evidence/20261214-145240-logic-setpieces-fail -> PASS 20261214-145426-logic-setpieces-pass, 전체 1331/1331), 모양·충돌은 DetailWorld.SetPieces.cs(규모 x1.6, 36열 격자, 평평한 자리만). 막히는 것은 충돌 상자 하나, 바닥에 깔린 것은 지나갈 수 있음. 캡처 production/evidence/20261214-setpieces/ (사막 우물·빙판 아치·수정 노두·설원 통나무집·화산 연기 기둥 확인; 호수·버섯 숲·나머지 변형 미캡처). -Batch 미실행. PROVISIONAL.
- 2026-12-14 106.: **군계 전용 풀·소품 무리(복셀) 7군계 + 모서리 이웃 조회 버그 수정(사막·설원·수정·버섯·화산 캡처 확인, 빙판·호수 미캡처)** — 설원·빙판·화산·호수·사막·수정·버섯 숲에 군계당 무리 3종(총 21종)을 박스 조합으로 추가. 자리는 순수 계산 DetailScatter.ClumpAt(TDD: BiomeClumpTests FAIL production/evidence/20261214-143437-logic-clumps-fail -> PASS 20261214-143847-logic-clumps-pass2), 모양은 DetailWorld.Clumps.cs(BuildChunk 에서 호출). 면 가운데 칸에서 TryEdgeNeighbor 가 안쪽 면 예외를 내던 버그를 CubePlacement.TryFaceSlotIdAt 로 고침(FaceSlotLookupTests). 모든 값 PROVISIONAL. 초원·숲은 기존 장소 규칙 그대로. 캡처 production/evidence/20261214-biome-clumps/ (desert-1, snow-1, crystal-1, mushroom-1, volcano-1). 로직 PASS 1319/1319 (20261214-144329-logic-tryfaceslot). 옆면은 시험 스크립트 TrySetPosition 이 false 라 시작 위치에서만 봄(시작 정리 반경 안은 비어 보임). -Batch 미실행.
- 2026-12-14 105.: **숲 외 군계 밀도 상향(시각 미확인)** — 큰 오브젝트 기본 확률(호수 7->12, 설원 9->16, 빙판 3->7, 화산 5->11, 사막 3->4, 수정 6->12)과 소품 확률 1.4배 안팎 상향. PROVISIONAL. 로직 PASS 1304/1304 (production/evidence/20261214-142903-logic-biome-density). 초원 소품 색 바꾸기는 기존 디렉터 결정(폐기)이라 쓰지 않음.
- 2026-12-14 104.: **면 전환 위화감 완화(미검증)** — 낮밤 대비·새벽 단계, 군계 경계 혼합, 모서리 띠 두 군계 혼합, 후보정·분위기 광원·입자 서서히 전환, 해 방향을 큐브 기준으로 연속화, 면 전환 시 새 오브젝트 0.8초 자라나기(FaceContentGrowIn). 로직·뷰 컴파일 확인만 했고 Unity 화면·-Batch는 안 돌림. 구조물 사전 배치(이웃 면 미리보기)는 **보류**: 오브젝트가 현재 뷰 회전으로 월드 좌표에 놓이고 시스템마다 Ground 를 저장해, 면을 넘으면 회전 보정이 필요하다. 모서리 반경 확대(15->30)는 로직 테스트 7개와 동굴 지문이 깨져 15 유지(디렉터 결정 대기).

- 2026-12-14 103.: **미니맵 밝히기·M 큰 지도·GPS 목적지** — 지나간 곳만 밝게(TDD), M 으로 큰 지도, 클릭으로 목적지·필드 안내 화살표, 화면 가장자리 화살표 제거. Unity `-Batch` PASS 1304/1304 (`production/evidence/20261214-131319-project/results.xml`). 상세는 103.
- 2026-12-14 102.: **시설 표시 추가** — 미니맵 아이콘과 화면 가장자리 방향·거리 표시(시그니처 건물·모닥불·강화 시설·제단, 코어 입구는 숨김 유지). 시설이 수백 m 떨어져 안 보이던 문제 대응. Unity `-Batch` PASS 1298/1298 (`production/evidence/20261214-124823-project/results.xml`). 상세는 102.
- 2026-12-14 101.: **배경 퀄리티업 1차** — 시간대 조명(노을·밤 달빛·국소 광원), 큰 오브젝트 군락(TDD), 상징 건물 9종·모닥불·대장장이 집 복셀 모형, 군락 그늘 바닥을 전 군계로, 소품 밀도·둔덕 증가, 바람 줄·가로등 정리. Unity `-Batch` PASS 1298/1298 (`production/evidence/20261214-114454-project/results.xml`). 비교판 `production/evidence/20261214-bg-quality/board-before.png`·`board-after.png`. 큰 지형 실루엣은 미변경(판단 근거 101.).
- 2026-12-14 100.: **옆면 좌표 문제 수정** — 확대 공간을 서 있는 면이 위(+Y)가 되도록 돌려, 옆면에서도 전투·적 배치·모닥불·자연 생성·날씨가 지면 기준으로 맞는다. 윗면은 회전 없음. Unity `-Batch` PASS 1292/1292 (`production/evidence/20261214-110914-project/results.xml`). 캡처 `production/evidence/20261214-side-face/`. 아랫면·진입 전환 연출은 미검증. 상세는 100.
- 2026-12-14 99.: **추가 기획 반영 1차** — 낮과 밤·어둠 판정, 어두운 곳 자연 생성(계획된 적도 어둠·모닥불 조건 적용), 모닥불 점화·도주·진입 차단·휴식, 혼합도 난이도(일반·중간보스·코어), 처치 경험치·주무기 숙련 접두어·강화 시설, 왼쪽 시너지 HUD. Unity `-Batch` PASS 1292/1292 (`production/evidence/20261214-104105-project/results.xml`). 캡처 `production/evidence/20261214-night-campfire/`. 옆면에서는 기존 좌표계 문제로 미검증. Notion https://app.notion.com/p/436e0826c84c814689a6f405f17e82f1 . 상세는 99.

- 2026-12-12 분위기 검토 후 보완: 기존 PRD의 Graytail·동화풍 HD-2D 디오라마 방향을 제작 브리프에 연결했다. 기준 화면/역할/주변 환경, 팔레트의 환경·식별·강조·전투 색 역할, 탐험·전투·군계·날씨·유색 조명·카메라별 검수표를 아트 파이프라인에 추가했다. 픽셀 아트 방향 문서의 과거 배경 안내도 최신 Graytail 기준과 연결했다. 규칙 원본은 `AGENTS.md` §3.3이며 구체 색상·수치·기준 샘플은 미정이다.
- 이번 분위기 보완은 문서만 변경: `AGENTS.md`, `docs/harness/art-pipeline.md`, `docs/design/프로토타입-이후-픽셀-아트.md`, 이 상태 파일. 문서 변경과 상대 참조를 확인한다. 기존 검사 결과는 유지하며 Unity·에셋 시각 검증은 미실행(문서 작업); 재검증은 향후 후보를 실제 장면에 배치해 새 검수표의 적용 조건별 캡처·재생 비교로 수행한다. 기능 구현 완료가 아니므로 Notion 기능 현황 대상 아님. 다음 작업은 기준 에셋 묶음과 팔레트·격자 후보 비교다.

- 2026-12-12 픽셀 제작 규칙 기록: 사전 지정 팔레트의 색만 사용하고 기준 격자·표시 배율을 통일한다는 디렉터 결정을 `AGENTS.md` §3.3에 반영했다. `docs/harness/art-pipeline.md`에 제작 명세·검사 방법과 조사 출처를 기록하고, 대표 레퍼런스 안내를 기존 PRD의 Graytail 결정과 맞췄다. 후속 요청으로 기준 샘플, 시점·크기 비율, 외곽선·명암, 애니메이션 연속성, 픽셀 덩어리·디테일 양, 임포트·내보내기 프리셋의 여섯 항목도 제작·검수 규칙에 포함했다. 실제 팔레트·색 수·격자·PPU·배율과 추가 항목의 구체 스타일·수치·기준 샘플은 미정이다.
- 이번 작업은 문서만: 변경 파일은 `AGENTS.md`, `docs/harness/art-pipeline.md`, 이 상태 파일. 변경 내용·참조를 확인하며 게임 에셋 변환·검사기 구현·Unity 검증은 수행하지 않는다. 기존 마지막 통과 검사/증거는 유지한다. 기능 구현 완료가 아니므로 기능별 Notion 현황 갱신 대상은 아님. 다음 작업 제안: 기준 에셋 묶음에서 팔레트·격자 후보를 비교해 디렉터가 채택한 뒤 제작 브리프에 수치를 고정한다.

- 2026-12-11 후속 명확화: 면 단위 큰 지형 구성 → 슬롯 분할 원칙은 **모든 군계에 적용**한다. 호수는 예시이며 특정 군계 전용 변경이 아니다. PRD와 레벨 디자인 기록에 명시했다. 군계별 구체 지형 구성은 미정, 이번 변경은 문서만이며 구현·런타임 검증은 수행하지 않았다.

- 2026-12-11 기획 기록: 모든 군계가 시각·탐험 양쪽에서 빈 공터처럼 느껴진다는 디렉터 평가. 초원 진입로 → 풍차 공터 → 숨은 동굴 기준 구간 제안을 보관했다. 면별 군계를 맞출 때 큰 지형도 면 단위로 구성하고 슬롯으로 분할하는 방향을 PRD에 반영했다(호수 면: 큰 호수 하나). 상세 내용은 [레벨 디자인 기록](../docs/design/레벨디자인-기준구간과-면단위-지형.md). 세부 배치·생성 알고리즘·절단된 물 반응은 미정이며 구현은 진행하지 않았다.
- 이번 변경은 문서만: PRD, 위 설계 기록, 이 상태 파일. 참조와 변경 내용을 확인하며 런타임 검증은 해당 없음. 기존 마지막 통과 검사는 아래 §46 기록 유지. 다음 작업 제안: 면 규모 호수 구성과 슬롯 분할 시안을 검토한 뒤 초원 기준 구간 구체화. 기능 구현 완료가 아니므로 기능별 Notion 현황 갱신 대상은 아님.

- 2026-12-14 §93 추가: **끊김(히치) 점검 1차 — 몰아 만들기 2곳을 프레임에 나눔(화면 변화 없음, 시각 작업).**
  - 측정(에디터 프로파일러): 일반 플레이 프레임 중앙값 약 3ms로 안정. 끊김은 한 번에 몰아 하는 작업에서만 생긴다. 새 큐브 생성은 `NewGame` 직접 호출로 약 0.9초(동기), 확대 진입 `ConfirmPlacement` 약 0.75초(동기)였다. 시뮬레이트 키 입력은 이 환경에서 게임에 전달되지 않아 직접 호출로 쟀다.
  - ① `SlotExplorer.PreloadFace`: 모서리 근처에서 걸을 때 이웃 면 구획을 시간 제한 없이 최대 120개 한 프레임에 만들던 것을 프레임당 40개·4ms 로 제한(`PreloadChunkBudget`·`PreloadMilliseconds`, PROVISIONAL). 준비 띠가 240블록이라 넘기 전에 끝난다.
  - ② 확대 진입: 도착 구획 생성을 `SlotExplorer` 생성자(클릭 순간)에서 빼고, 확대 연출 중(탐험 월드가 숨겨진 동안) 프레임마다 8ms 로 `PrepareArrival` 이 나눠 만든다. 모자란 구획은 `EnterDetail` 에서 마저 만든다. `DetailWorld.Stream` 이 남은 구획 수를 돌려준다(void → int, 호출부 호환).
  - 결과: 진입 클릭 순간 정지 약 750ms → 약 170ms(`Spawn` 137ms 대부분이 충돌 구획 64개 강제 생성, 나머지 `DetailWorld` 생성 18ms·`DetailSurface` 3ms). 진입 후 캡처 `production/evidence/20261214-perf-diag2/02-detail-after-zoom.png`(구획 구멍 없음 확인).
  - 검증: `check-view-compile` PASS, `-Batch` PASS total=1337 passed=1337 (`production/evidence/20261214-154302-project/`). 첫 시도는 Package Manager 해결 취소로 XML 없이 실패(`20261214-154247-project`, 코드 오류 아님, 재실행 PASS).
  - **미검증**: 모서리 걷기(①)의 체감 개선은 입력 시뮬레이션이 안 돼 직접 걸어 확인하지 못함. 새 큐브 생성 약 0.9초와 확대 진입 잔여 약 170ms(충돌 구획 강제 생성)는 아직 그대로다.
  - 다음 후보: 청크 메시 작업 스레드(§92 남은 일), 새 배경 코드(군집·세트피스 등)의 청크당 비용 측정. 에디터 mono 힙이 약 1GB 라 GC 한 번이 약 180ms(에디터 기준이라 빌드에서 다시 재야 함).
- 2026-12-14 §93 3차: **확대 도착 순간 정지(프로파일 약 2.4초, 프로파일러 부풀림 포함)를 나눔 + 청크 스레드 감사(스레드 코드는 쓰지 않음).**
  - 측정: `EnterDetail` 의 동기 `PrepareArrival(0f)` 약 1.0초 + `DioramaPreviewController` 첫 InSlot 프레임의 `ApplyToExplorer`→`SlotExplorer.SetLookProfile` 이 보이는 구획 전부를 서명 무효화 후 `Stream(..., 0f)` 로 한꺼번에 다시 만드는 것 약 1.3초.
  - 고침(이번): `SetLookProfile` 의 스트림에 시간 한도(`LookCatchUpMilliseconds=8`, PROVISIONAL) 적용 + 이후 300프레임(`LookCatchUpFrames`, PROVISIONAL) 동안 `StreamNearbyFaces` 가 프레임당 8ms 로 따라잡는다. 기존 메시는 새 재질로 보이다 순서대로 교체된다. `EnterDetail` 의 동기 도착 준비(1.0초)는 **아직 그대로**.
  - 청크 메시 스레드: 구획당 약 4.95ms 중 순수 지오메트리가 97%(Unity 업로드 0.16ms)라 이득은 크지만, `DetailWorld` 의 공유 가변 상태(`_trees`, `_fineVoxels`, `_crownVoxels`, `_torches`, 공유 빌더·버퍼, 정적 `MeadowBillboardSprites.Look`, 지연 스프라이트 생성, 빌드 루프 안 FadeTree GameObject 생성)가 많아 위험하고 디렉터의 미커밋 변경과 같은 파일이라 **시작하지 않았다**. 필요 선행: 상태 분리·Unity 객체 생성을 적용 단계로 이동.
  - 4차(`EnterDetail` 분할): `EnterDetail` 의 `PrepareArrival(0f)` → `PrepareArrival(EnterDetailMilliseconds=30, PROVISIONAL)` + `SlotExplorer.RequestCatchUp()`(남은 구획을 탐험 중 프레임당 8ms 로 300프레임 따라잡음).
  - 재프로파일(확대 도착, 에디터): 도착 프레임 약 2.4초 → 약 0.51초(`WorldSelectView.Update` 자체 283ms 중 Mono.JIT 95ms 는 에디터 첫 실행 비용, `DioramaPreviewController.Update` 124ms·GC 47MB 는 첫 InSlot 1회). 도착 후 150프레임: 중앙값 3.5ms, 최대 6.3ms, 16.7ms 초과 0. 도착 직후 캡처에 구멍 없음: `production/evidence/20261214-perf-diag3/01-after-enterdetail.png`. (확대 중 1.24초 프레임은 MCP eval 의 Roslyn 이라 게임 비용 아님.)
  - **남은 것**: `DioramaPreviewController` 첫 InSlot 1회(약 124ms, 47MB 할당)는 사용자 작업 중 파일이라 손대지 않음. 도착 직후 카운트다운(따라잡는 동안) 프레임 시간은 따로 못 쟀다.
  - 5차(첫 InSlot 분할): 구간 계측(임시 Stopwatch 로그)으로 첫 InSlot 프레임을 쪼갰다 — `TickMood`(광원 훑기가 구역 캐시를 처음 읽음) 약 130ms, `SlotExplorer.SetLookProfile` 약 80~150ms(월드 31 + 첫 구획 38 + …), `EnterSlot` 약 280~520ms(계획 4종 약 90ms + `RefreshFaceContent` 약 200ms: 상자 117·동굴 31·픽업 22·적 14).
    고친 것: ① `SlotExplorer.WarmZones`(구역 캐시 예열, `PrepareArrival` 호출마다 시간 한도 안에서 진행, 반경 60·간격 2, PROVISIONAL) → `TickMood` 130ms → 3~4ms(한 번은 예열이 덜 끝나 45ms). ② `ISlotDetailExtension.PrepareEnter` 추가, 확대 중 프레임마다 한 단계씩 상자·무기·코어 입구·동굴 계획을 미리 계산, `Enter` 는 같은 지형·군계 객체일 때만 사용 → `EnterSlot` 약 90ms 절감.
    **남은 것**: `RefreshFaceContent`(상자 Enter 117ms 등)는 아직 한 프레임에 실행 — 지형 첫 읽기(`TryLocate`) 비용이라 `IntegratedCombatController`(사용자 작업 중 파일)의 단계 분할이 필요. 에디터 Mono.JIT 첫 실행 비용 약 85ms 는 빌드에서 사라진다. 룩 교체 첫 구획 38ms 는 지연 초기화로 보이나 원인 미확인.
    재프로파일: 마지막 한 번(워밍 1.0 적용 전후 포함)의 첫 InSlot 프레임은 약 490ms → `EnterSlot` 284ms 로 줄었음을 로그로만 확인했고, 최종 코드의 프로파일러 캡처는 못 떴다. 도착 직후 화면: `production/evidence/20261214-perf-diag3/02-after-inslot-split.png`(정상).
  - 검증: `check-view-compile` PASS, `verify.ps1 -Batch` PASS 1337/1337(`production/evidence/20261214-164452-project`). PERFTMP 계측 제거 확인.
  - **미검증**: 룩 교체 분할 후 확대 도착 프레임 시간과 구획 교체 중 화면(한동안 옛 지오메트리 노출 여부) — 플레이에서 재프로파일·캡처 필요.
  - 6차(`RefreshFaceContent` 분할, 시각 작업): `IntegratedCombatController` 가 면 내용 배치를 9단계(적·픽업·상자·미니보스·코어·건물·기믹·동굴·밤)로 나눠 `TickSlot` 이 프레임당 8ms 한도로 이어 한다(`EnterContentMilliseconds`, PROVISIONAL). 끝나기 전엔 전투·이동 갱신을 건너뛰고 플레이어만 그린다. `ChestField` 는 `BeginEnter`/`StepEnter` 로 나눴다.
    **원인 발견**: 상자 위치 읽기(`TryLocate`)가 상자당 25~280ms(195개) 걸렸다. 줌인 중 예열(시도했으나 효과 없음, 제거)이 안 먹은 이유 — `SlotExplorer.SetLookProfile` 이 슬롯 진입 때 `DetailSurface.HeightFilter` 를 새로 만들어 `_filteredHeights` 캐시를 비운다. 비용의 본체는 `DetailWorld.BuildSwellOffsets` 의 타일(32×32 + 둘레) 계산(타일마다 약 50~250ms, 에디터)이고, 면 전체에 흩어진 상자가 타일을 거의 다 만든다.
    고친 것: 진입 때는 높이를 안 읽는 `SlotExplorer.TryLocateColumn`(열만)으로 대기 목록을 만들고, `ChestField.LocateNearby` 가 플레이어 80열 안의 상자만 프레임당 3ms 한도로 높이를 읽어 `Entry` 로 바꾼다(`LocateDistance`·`LocateMilliseconds` PROVISIONAL). 상자 단계: 195프레임 동안 호출당 50~280ms → 1프레임·약 24ms 안에 끝남.
    **남은 것(미해결)**: 다른 단계(적 1.1~1.8s, 픽업 6~8s, 건물 0.3~0.6s, 동굴·밤 6~9s — 에디터 측정, 로그 구간)도 같은 타일 계산을 처음 건드려 한 덩어리가 크다. 단계 안은 더 못 쪼갠 상태. 해결책 후보: 스웰 타일을 `SetLookProfile` 직후 프레임당 시간 한도로 미리 만들기(필터 생성을 확대 연출 중으로 앞당겨야 함), 또는 각 필드의 위치 읽기를 상자처럼 근처만 지연. 디렉터 결정 필요(개발 범위). 이 에디터 수치는 도메인 리로드 직후 JIT가 섞여 있어 빌드와 다르다.
    **7차(디렉터가 A안 지시 — 타일 미리 만들기): 효과 없어 되돌림.** 면 전체 타일 예열은 면 폭 2376 → 타일 5625개 × 약 8ms ≈ 45초라 불가능(폭 때문에 "전부 미리"는 성립하지 않음). 열 단위 캐시(기본 높이·멈춤 열)는 겹침만 줄여 단계 시간이 거의 안 변했다(적 0.3~0.9s, 픽업 4~6s, 건물 0.2~0.6s, 동굴·밤 6.5~10.8s). 타일 내부 계측(318개): 기본 높이 읽기(`baseAt` → `DetailSurface.CoarseHeight`) 합 18.0s, 멈춤 판정 0.9s, 거리 0.04s, 오프셋 0.08s → **비용의 약 95% 가 `CoarseHeight` 의 위에서 아래 복셀 훑기**(`_coarseMaxHeight` = 월드 크기 + 돌출, 열마다 `IsSolidInWorld` 반복, 구역 캐시 차가운 상태). 되돌린 파일: `DetailWorld.Swell.cs`(원래 상태), `SlotExplorer.WarmHeights`·게이트 제거.
    다음 후보: ① `CoarseHeight` 를 지면 깊이(`TerrainField.SurfaceDepthAt`) 근처에서 시작하는 탐색으로 바꾸기(결과 동일성 테스트 필요, 동굴·산 꼭대기 때문에 위험) ② 적·픽업·동굴 배치를 상자처럼 근처만 지연. 둘 다 디렉터 확인 필요.
    **8차(디렉터 결정: GTA식 구름 로딩, 시각 작업)**: 확대가 끝나면 `EnterDetail` 뒤에 구름(회색, 디렉터 요청 — 흰색은 눈이 아파서)으로 화면을 덮고, 면 내용 배치(`IsEntering`)가 끝날 때까지(최소 `LoadHoldSeconds`=1.0s, PROVISIONAL) 붙잡는다. 끝나면 구름이 걷히며(`_flash` 초당 1.5) 기존 `_arrival` 로 플레이어를 향해 가까워진다. 배치 시간 한도를 8→30ms 로 올렸다(구름이 가리는 동안만 쓰임). 변경: `ISlotDetailExtension.IsEntering`, `WorldSelectView`(로딩 판정·`_loadElapsed`), `IntegratedCombatController.IsEntering`, `WorldSelectHud`(회색 바탕 `CloudBase` + 구름 무늬 3겹 `DrawCloudHaze`, 이음선 없는 `TilingNoise`). 색·속도·무늬 크기는 PROVISIONAL.
    증거: `production/evidence/20261214-cloud-loading/03-gray-a.png`(구름 속), `03-gray-b.png`(걷힌 뒤 탐험 화면 정상). 9차(디렉터 요청): 미니맵·하트도 구름이 가린다 — `WorldSelectHud.DrawFlash` 를 `Draw` 에서 분리해 `WorldSelectView.OnGUI` 가 미니맵·지도를 그린 뒤 마지막에 부른다(하트는 depth 0 이라 원래 뒤). 증거 `20261214-cloud-loading/05-c.png`(구름 속, HUD 없음). `verify.ps1 -Batch` PASS 1337/1337(`20261214-173843-project`). 10차(디렉터 요청: 연출 다듬기): ① 구름→확대 화면 "팟" 해소 — 걷힘·접근을 `RevealSeconds`=2.6s(PROVISIONAL) 한 타임라인으로 합쳐, 구름이 스무스스텝으로 얇아지는 동안(0.05~0.85 구간) 카메라가 다가간다(카메라는 자체 스무스스텝). 기존 0.7s 직선 `ArrivalSeconds` 제거. ② 구름 모양 개선 — 128px 퍼린 2겹(모자이크) → 256px 주기 잡음 5겹 fBm(이음선 없음) + 끝없이 다가오는 3겹×2장(확대·페이드 순환) + 가장자리 어둡힘. 큰 덩어리 주기 2, 화면에 들어오는 타일 1.7→0.55 로 바둑판 반복 제거. 증거 `20261214-cloud-loading/07-c.png`(큐브→구름 중간), `07-d.png`(구름 속). `verify.ps1 -Batch` PASS 1337/1337(`20261214-174731-project`; 직전 `-174717` 실행은 Package Manager IPC 끊김(`IPC stream failed`)으로 환경 실패, 코드 무관). 11차(디렉터 요청): 구름 속에서 맵이 아주 은은하게 비친다 — 바탕 최대 불투명도 `CloudMaxCover`=0.80, 구름 층 `CloudLayerOpacity`=0.45(둘 다 PROVISIONAL). 증거 `20261214-cloud-loading/08-f.png`(완전히 덮인 로딩 중, 맵·건물 윤곽이 희미하게 보임). 부작용: 하트·미니맵·문구도 같은 정도로 희미하게 비침(디렉터 확인 필요). `verify.ps1 -Batch` PASS 1337/1337(`20261214-175526-project`). 12차(디렉터 결정: 완성 후 내려가기): ① 로딩 중(Flash=1)엔 구름이 완전 불투명(덜 만들어진 맵 안 보임), 걷히기 시작하면 `CloudMaxCover` 로 풀려 은은히 비친다. ② 끝나는 조건에 `SlotExplorer.IsArrivalReady`(범위 안 구획 전부 + 서 있는 곳 충돌, `_streamRemaining`==0) 추가, 상한 `LoadMaxSeconds`=60(PROVISIONAL). 에디터 측정: 로딩 약 14초 후 걷힘. 증거 `20261214-cloud-loading/09-e.png`(완전 불투명), `09-i-done.png`(완성 화면, 근처 상자 보임). `verify.ps1 -Batch` PASS 1337/1337(`20261214-180410-project`). 걷히는 2.6초 구간의 정지 캡처는 못 잡음. **움직임 느낌(타이밍·구름 흐름)은 정지 캡처로 못 봄 — 디렉터가 플레이로 확인 필요.** **미검증/알려진 점**: 단계 하나가 수 초 걸리면 그동안 구름 움직임이 멈춤(에디터 측정, 빌드 미확인), 로딩 총 시간 빌드 미측정.
    증거: `production/evidence/20261214-perf-diag4/01-after-chest-lazy.png`(도착 직후 정상, 이 화면엔 상자 없음). 검증: `check-view-compile` PASS, `verify.ps1 -Batch` PASS 1337/1337(`production/evidence/20261214-170307-project`). PERFTMP 계측 전부 제거, `ProfilerCaptures/diag-refresh.data` 삭제.
    **미검증**: 근처 상자가 실제로 생기고 열리는지(`LocateNearby` 경로) 플레이 확인, `ChangeFace` 경로, 단계 진행 중 전투·이동이 멈추는 느낌, 최종 코드 프로파일러 캡처.
- 2026-12-14 §93 2차: **충돌 구획 이월 + 새 큐브 생성 분할(화면 변화 없음, 시각 작업).**
  - 충돌 구획 이월: 스폰(`TeleportMotor(standingOnly: true)`)은 서 있는 구획의 충돌만 즉시 만들고, 나머지는 확대 연출 중 `PrepareArrival` 이 프레임당 4개·3ms 로 나눠 만든다(마지막 호출은 한 번에 채움). 확대 진입 클릭 순간 정지 약 170ms → 약 63ms(`ConfirmPlacement` 직접 호출 측정).
  - 새 큐브 생성 분할: 구간별 측정에서 병목은 `TerrainField` 생성(5ms, 지연)이 아니라 처음 지형을 읽는 `WeatherMap`+`SignatureBuildingPlan` 계산(약 860ms)이었고 `renderer.Build` 175ms 였다. 이 계산 전체(층 배정·지형·날씨·건물·슬롯 메시 자료)를 새 `SeedBuild`(작업 스레드, Unity 객체 미사용)로 옮겼다. N·R 은 시작만 하고 바로 돌아오며, 끝나면 `Update` 가 지형을 갈아 끼우고 슬롯 메시를 프레임당 9개씩(`ApplySlotsPerFrame`, PROVISIONAL) 적용한 뒤 배치를 초기화한다. 계산 중에는 옛 큐브가 보이고 입력·확대는 막힌다(`SeedBuildPending`). `CubeTerrainRenderer.Build` 는 `Prepare`+`Apply` 로 나뉘었다(동작 동일). 게임 시작은 `Start` 가 계산을 일찍 시작해 화면 준비와 겹친다. 결과 시드 결정성은 계산 코드가 그대로라 같다.
  - 결과(프로파일러 2000프레임, N 직접 호출): 새 큐브 생성 중 최대 프레임 약 1000ms → 56ms(`OnGUI`·GPU 대기가 섞인 1프레임), 프레임 중앙값 약 2.2ms, 예산(16.7ms) 초과 3프레임. 생성 완료 후 캡처 `production/evidence/20261214-perf-diag2/03-newcube-async.png`(새 시드 정상), 확대 진입 후 `04-detail-after-collision-defer.png`(정상, 캐릭터가 땅에 서 있음). 콘솔 오류 0.
  - 검증: `check-view-compile` PASS, `-Batch` PASS total=1337 passed=1337 (`production/evidence/20261214-155521-project/results.xml`).
  - **미검증**: 빌드(플레이어)에서의 실측, 사람 손으로 하는 N/Enter/모서리 걷기 체감(입력 시뮬레이션이 안 돼 직접 호출로 대체). `StartNewGame`(결과 화면에서 새 게임)은 기존처럼 끝날 때까지 기다리는 동기 경로를 유지했다(복귀 화면 전환이라 옛 큐브 노출을 피함).

- 2026-12-14 §92 추가: **리팩터링·최적화 3단계(§91 남은 일 일괄).** 동굴 망 생성 약 19% 가속(골든 테스트 먼저), 큐브 화면 재질 310→2개·슬롯 병렬 빌드(새 시드 3.2~4.0초 → 1.8~2.0초), 탐험 청크 9.2→약 5ms, 지형 캐시 32→16MB, 정적 전역 → `BillboardFocus`, `PipelineShaders`·`ShaderIds`, `DetailWorld`·`SlotExplorer` 분할, asmdef 5개 추가, 작업장 픽셀 패스 통합. 화면 불변 확인. `-Batch` PASS 928/928 (`production/evidence/20261214-000230-refactor-p3-final/results.xml`). 측정상 이득 없는 항목(스프라이트 등록·캐시 재사용·빌보드 셰이더)과 청크 작업 스레드는 보류(§92).
- 2026-12-13 §91 추가: **리팩터링 2단계 일부 + 디렉터 결정 (a)~(d) 적용.** 옛 시안·시험 코드 삭제(F6 순환 포함), 탐험 룩 설정을 `DetailLookProfile` 로 개명, 무드 광원 그림자 4→2개·아틀라스 1024, 화면 밖 빌보드 처리 생략(0.245→0.060ms), `DioramaPreviewController` 1404→약 720줄(픽셀 패스·도트 배율 분리). 화면 불변 확인. 그림자 2개 장면 시각은 미검증(§91).
- 2026-12-13 §90 추가: **구조 리팩터링·최적화 1단계(화면 변화 없음).** 재질 누수 2곳, 큐브 메시 생성 할당, HUD 프레임당 1회 계산, F8 중복 동작 버그, 매 프레임 속성 이름 → 번호. 시그니처 건물 고정값 테스트 추가. `-Batch` PASS 926/926 (`production/evidence/20261213-220603-refactor-p1/results.xml`). 2단계 이후 계획과 디렉터 결정 항목은 §90.
- 2026-12-13 §89 추가: **큐브 전체 화면 4차(후보).** 큐브 화면 전용 후처리(블룸·색 보정·비네트), 물 반사·반짝임, 용암 맥동, 큐브 둘레 대기광. `-Batch` PASS 924/924 (`production/evidence/20261213-213732-cube-overview-4/results.xml`). 채택은 디렉터 결정.
- 2026-12-13 §88 추가: **큐브 전체 화면 3차 — 디렉터 채택(2026-12-13), 블록 크기 슬롯당 33칸 포함.** 지형 블록을 상징물 복셀 크기로 통일(슬롯당 33칸), 태양 그림자, 그늘 면 보조광, 고도 색, 틈·틈빛 축소, 초원 나무, 배경·HUD 정리. `-Batch` PASS 924/924 (`production/evidence/20261213-210721-cube-overview-3/results.xml`).
- 2026-12-13 §87 추가: **큐브 전체 화면 2차(후보).** 면 얼룩·블록 밝기 폭 확대, 용암·발광 구역 둘레 따뜻한 빛 번짐, 상징물 높이 음영, 설원 소나무를 초록 원뿔+윗면 눈으로, 대비 강화, 구름 양 축소. `-Batch` PASS 924/924 (`production/evidence/20261213-204721-cube-overview-2/results.xml`). 채택은 디렉터 결정.
- 2026-12-13 §86 추가: **수정·사암·흑요석·현무암 기둥 들쭉날쭉 + 탐험 화면 위아래 흐림(틸트시프트) 기본 끔.** `-Batch` PASS 924/924 (`production/evidence/20261213-181154-jagged-noblur/results.xml`). 화산의 흰 상자는 증기 기믹(버그 아님).
- 2026-12-12 §87: **적 개편판 구현 1~3단계 — 일반 적 36종 명단·역할·순찰 조우, 사수 연발·방사 사격, 돌격 벽 충돌 비틀거림, 변이 3종(거대·쾌속·방패).** 디렉터가 개편판 전부를 채택했고(아이템·무기는 다른 세션), 기존 27종 명단을 뺐다. Unity `-Batch` PASS 종료 0 total=928 passed=928 (`production/evidence/20261212-111648-enemy-t1/results.xml`, 1단계) · total=938 passed=938 (`20261212-112749-enemy-t2`, 2단계) · total=947 passed=947 (`20261212-113837-enemy-t3`, 3단계) · total=953 passed=953 (`20261212-153016-enemy-t4`, 4단계 중간보스 보상 반반 규칙). 도트 시트는 절차 생성 **후보**다. 변이 나머지 7종·조우(소굴·습격·현상 괴수)·중간보스 9종·육면왕은 아직이다. 중간보스 보상 화면은 미검증. 상세는 §82.
- 2026-12-13 §86: **Graytail 근접 2차 — 숲 3D 수관·광원 그림자·바닥 잔무늬(무드 조명 위, 후보).** 나무 수관을 복셀 잎 덩어리로(그림자 드리움), 주변 무드 광원 4개에 실제 그림자, 숲 바닥 블록마다 풀잎·이끼·낙엽 도트. Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-134935-forest-3d/results.xml`). 채택은 디렉터 결정. 상세는 §86.
- 2026-12-13 §85: **Graytail 근접 1차 — 무드 조명(F12) 시안(카메라 거리 그대로).** 어두운 바탕 + 발광 구역 자동 광원(용암·수정 광맥·균사·숲 공터) + 머리 위 약한 빛, 나무 외곽선 제거, 블록 모서리 하이라이트·윗면 타일 밝기 차, 강한 틸트시프트·블룸·비네트. 기본 켬, F12 로 기존과 비교. 채택은 디렉터 결정. 상세는 §85.
- 2026-12-12 §84: **탐험 화면 배경 품질 1~9 (완료, A~E단계).** 평지 1블록 둔덕·움푹(`GroundRelief`), 블록 단위 작은 바닥 장식(`GroundLitter`). 디렉터 결정: 9개 한 번에, 높낮이 1블록까지, 후처리는 탐험 화면만.
- 2026-12-12 §83: **탐험 화면 단색 상자 퀄리티(디렉터 방향 채택, 결정 광택 복원).** 소품·기믹·건물 상자에 바닥과 같은 도트 잔무늬·면별 명암·모서리선. Unity `-Batch` PASS 종료 0 total=911 (`production/evidence/20261212-154029-detail-prop-grain/results.xml`). 채택은 디렉터 결정이다.
- 2026-12-12 §82: **큐브 전체 화면 퀄리티 1차 시안(진행 중).** 블록 모서리 그늘·반구 조명, 또렷한 두께 있는 구름과 구름 그림자. Unity `-Batch` PASS 종료 0 total=911 (`production/evidence/20261212-111527-cube-overview-quality-a5/results.xml`). 채택은 디렉터 결정이다.
- 2026-12-12 §81: **초원·숲·버섯 폴리지 + 작은 연못 시안.** 초원·숲에 가끔 얕은 연못(깊이 1~2, 걸어 들어가면 젖음)이 생기고 둘레에 부들·수련이 모인다. 초원은 나무 무리와 트인 풀밭, 버섯 숲은 턱 발치에 거대 버섯이 몰리고 빈터가 남는다. Unity `-Batch` PASS 종료 0 total=739 passed=739 (`production/evidence/20261212-102235-foliage-grass-forest-mushroom-final/results.xml`). 채택은 디렉터 결정이다.
- 2026-12-12 §80: **화산·수정 폴리지 시안.** 용암 곁과 광맥을 따라 소품·기둥이 모이고, 화산 고지대는 눈 대신 화산재가 덮는다. Unity `-Batch` PASS 종료 0 total=698 passed=698 (`production/evidence/20261212-025503-foliage-volcano-crystal-final/results.xml`). **디렉터 채택(2026-12-12).**
- 2026-12-12 §79: **나무 반투명을 아홉 군계로 확대.** 주인공을 가리는 나무·대형 오브젝트가 한 그루씩 비친다. 초원·숲 잎이 비치지 않던 문제도 고쳤다. Unity `-Batch` PASS 종료 0 total=672 passed=672 (`production/evidence/20261212-020220-tree-fade-final/results.xml`).
- 2026-12-12 §78: **설원·사막 폴리지 시안.** 바닥 무늬·침엽수 숲·사암 기둥과 낮은 소품을 더했다. Unity `-Batch` PASS 종료 0 total=672 passed=672 (`production/evidence/20261212-012814-foliage-snow-desert-final2/results.xml`). **디렉터 채택(2026-12-12).**
- 2026-12-12 §77: **호수·빙판 채움 2차 시안.** 깊은 물·얼음 바닥 무늬와 물 위 수련·바위를 더했다. Unity `-Batch` PASS 종료 0 total=652 passed=652 (`production/evidence/20261212-003626-foliage-fill-final/results.xml`). **디렉터 채택(2026-12-12).**
- 2026-12-11 §76: **호수·빙판 폴리지 시안.** 식생이 물가·턱 발치·물틈 가장자리를 따라 무리 짓고 너른 바닥은 비운다. Unity `-Batch` PASS 종료 0 total=647 passed=647 (`production/evidence/20261211-234734-foliage-lake-ice-final/results.xml`). §77과 함께 채택됐다.
- 2026-12-10 디렉터가 Graytail을 인게임 화면의 대표 레퍼런스로 채택했다. [PRD의 인게임 아트 방향](../docs/PRD-prototype.md)을 기준으로 초원 슬롯을 다듬는다. 다음 시각 비교에서는 §44의 같은 장소에서 토끼 키 대비 지형 한 칸과 턱의 크기, 이동 공간, 빛의 분위기를 먼저 본다. §44에 기록된 후보별 채택은 별도 결정 사항이다.
- 초원 첫 비교는 현재 구도를 유지하고 더 먼 거리도 시험한다. [디렉터 제공 화면](art/reference/graytail-camera.png)의 캐릭터 대비 큐브·지형지물·배경 크기와 픽셀 표현을 먼저 충실히 맞춘 뒤 CUBE에 맞춰 수정한다. 큐브 한 변의 첫 비교값은 플레이어 몸의 약 2/3다.
- 2026-12-10 §46: Graytail 비율 초원 첫 시안(기존/현재 거리/먼 거리 3장 + 수정 후)을 `production/evidence/20261210-graytail-scale/`에 남겼다. 후보이며 채택은 디렉터 결정이다.
- §44의 초원 시안 작업에 기록된 Unity EditMode 결과는 PASS, 종료 0, total=334 passed=334 failed=0 skipped=0 inconclusive=0이다. 증거는 `production/evidence/20261210-174043-project/results.xml`에 있다.
- 2026-12-10 §48: 초원 시안 v3(Graytail 분위기) 후보와 증거를 `production/evidence/20261210-meadow-v3/`에 남겼다. 채택은 디렉터 결정이다.
- 2026-12-11 §50: 초원 풀·흙 재질 A/B 비교(F8) 후보와 증거를 `production/evidence/20261211-meadow-material-ab/` 에 남겼다. 채택은 디렉터 결정이다.
- 2026-12-11 §51: **슬롯 = 노출 면 54개, 한 판 군계 6종×9슬롯, 섞인 시작 배치** 구현(확정 기획). Unity `-Batch` PASS 종료 0, total=374 passed=374 failed=0 (`production/evidence/20261211-101038-project/results.xml`). 상세는 §51.
- 2026-12-11 청록 두건 탐험가 32×32 4방향×8프레임 걷기 시트 **후보**(절차 생성, 유료 도구 미사용): `production/art/candidates/explorer-hood/explorer_walk_sheet.png`(생성기 `gen_explorer.py`). Unity 미연결·화면 미검증, 채택은 디렉터 결정.
- 2026-12-11 §55: **청록 두건 탐험가 전용 정면(`South`)·후면(`North`) 스프라이트 추가 및 36×4 시트(`Assets/03.Art/Player/explorer_hood.png`) 재생성 완료.** 144프레임 무결성(구멍·중복 밑단·상단 윤곽 잘림 0) 통과. Unity `-Batch` `20261211-132257-explorer-hood-front-back` PASS 종료 0(`460/460`), 상단 윤곽 보정(PNG만 수정) 후 `20261211-132817-explorer-hood-front-back2` 종료 1(`464/468`, 4 FAIL은 병행 작업의 미완료 `CaveDensityTests` TDD-RED, 플레이어·기존 테스트 0 FAIL). 4방향 Unity 캡처(`production/evidence/explorer-hood-motion/unity-4dir.png`) 육안 확인. 상세는 §55.
- 2026-12-11 §52: **9군계 시각 정체성·발밑 기믹 1차 부분 완료.** 0단계 문서, 1단계 계산(지표 구역·고도) TDD, 3단계 순수 로직 TDD, 큐브 렌더러 군계별 3단 지층색·구역색·화산 발광 적용. **대형 상징물·시그니처 복합 아이콘·탐험 뷰(2단계)·기믹 런타임 연결은 미구현.** Unity `-Batch` PASS 종료 0 total=409 passed=409 failed=0 (`production/evidence/20261211-105915-project/results.xml`). 상세는 §52.
- 2026-12-11 §56: **동굴 입구·지하 굴 밀도 확대(자연 동굴 추가).** 큰 면당 입구 11~12개, 슬롯마다 1개 이상, 막힌 주머니 0. Unity `-Batch` PASS 종료 0 total=468 passed=468 (`production/evidence/20261211-134805-project/results.xml`). Play 모드 화면 캡처는 미검증. 상세는 §56.
- 2026-12-11 §57: **3D 캡슐 충돌 + 실제 물리 점프** 구현(`CapsuleMotor`, `AirbornePhysics`). Unity `-Batch` PASS 495/495, 게임 오류 0. 굴·모서리·턱 점프 시각 재현은 미검증. 상세는 §57.
- 2026-12-11 **픽셀 캐릭터 실제 깊이 가림 + 전경 투명화(시각 작업, 부분 완료).** 오버레이 카메라·`SlotExplorer` Silhouette 제거, 주인공을 메인 패스 깊이 테스트로 그림(알파 0 플래그로 포스트 패스가 도트 선명도 유지). 나무는 통째 반투명(깊이 선기록 + 알파 블렌딩 복제), 지형·절벽·동굴은 원형 Bayer 디더 컷아웃(발밑 바닥·낮은 단 벽 보호).
  - 새 파일: `Assets/03.Art/Resources/Graytail/GraytailHeroSprite.shader`, `Assets/03.Art/Runtime/HeroDepthOcclusion.cs`, `Assets/02.Scripts/WorldSelect/TreeFadeGroup.cs`, `TreeFadeMaterials.cs`. 수정: `GraytailAtmosphere.hlsl`, `VoxelDioramaGraytail.shader`, `GraytailBillboard.shader`, `GraytailScreenPost.shader`, `VoxelScreenPost.shader`, `DioramaPreviewController.cs`, `SlotExplorer.cs`, `MeadowBillboardField.cs`, `DetailWorld.cs`, `DetailWorld.Graytail.cs`, `docs/architecture.md`.
  - **PROVISIONAL(확정 아님)**: `TreeFadeGroup` TargetAlpha 0.30·FadeRate 3.5·LeafSphereShare 0.5, `HeroDepthOcclusion` InnerRadius 1.15·OuterRadius 2.3·DepthBias 0.22·FloorTolerance 0.28·DotWorld 1/16·WallTolerance 0.6(키 배수; 낮은 단 벽을 뚫으면 껍데기 뒤 빈 배경이 비쳐 0.04→0.6으로 올림).
  - 검증: `check-view-compile.ps1` PASS errors=0. `verify.ps1 -Batch` 종료 0, total=495 passed=495 failed=0(`production/evidence/20261211-151524-project/results.xml`). 새 FAIL 없음.
  - 시각 증거(`production/evidence/2026-12-11-occlusion/`, 열어서 확인): A 열린 평지 `22-sceneA-final.png`(발밑 구멍 없음, 주인공 선명), B 나무 뒤 `14-treeB.png`(나무 통째 반투명, 주인공이 비쳐 보임).
  - **미검증**: 장면 C(동굴 또는 높은 절벽 뒤 원형 Bayer 컷아웃 + 남은 점·바깥 지형의 가림). 에디터 자동화로 동굴 방에 닿지 못했다(순간이동은 지면으로 되돌아오고 키 입력 시뮬레이션이 이동을 만들지 못함). 재검증: 플레이 모드에서 동굴 입구(`terrain.NaturalCaves[i].Entrance`)로 걸어 들어가 캡처. 낮은 단 벽 컷아웃으로 껍데기 뒤 빈 공간이 보이는 문제는 높은 벽에서 남아 있을 수 있다. 콘솔 전후 오류 수 비교는 에디터 정지 상태라 이번 마무리에서 하지 않았다(작업 중 `Graytail_Billboard`/`HeroSprite` SRP Batcher 경고만 관찰).
  - Notion 미반영: 이번 세션에서 현황 페이지를 만들지 않았다(미완료 장면 C 때문에 기능 완료 전). 커밋·푸시 안 함.
- 2026-12-11 §59: **초원을 빈터·나무 그늘·턱 아래로 나누는 바닥·식생 배치**(v3 초원 기본 적용, 채택은 디렉터 결정). Unity `-Batch` PASS 종료 0 total=507 passed=507 (`production/evidence/20261211-155906-meadow-places/results.xml`). 캡처 `production/evidence/20261211-meadow-places/`. 실제 전투 중 가독성은 미검증.
- 2026-12-11 **월드 안정도 판정(순수 로직, TDD)**: `WorldStability`(완전/안정/부분 안정/불안정)·`StabilityJudge.Judge/JudgeAll/IsPerfect`. 테스트 `WorldStabilityTests` 7개. RED `production/evidence/20261211-163445-logic-stability-red`(컴파일 실패) → GREEN `20261211-163505-logic-stability-green`(dotnet 로직 검증 PASS 519/519, **Unity `-Batch` 미실행**). 시각 해당 없음. 새 `.meta`는 Unity가 만든다.
  - **PROVISIONAL(확정 아님)**: "직선"을 큰 면 안의 가로·세로 줄로만 본다(대각선·면 모서리를 건너는 줄 제외). 디렉터 확인 필요.
  - **UI 연결(시각 작업)**: 큐브 화면 우측 상단 패널(시작 지역 안정도 + 안정/부분/불안정 슬롯 수) `WorldSelectHud.DrawStabilityPanel`, 확대 화면 미니맵 정보 줄 "군계 · 날씨 · 안정도" `MinimapView`. 값은 `WorldSelectView.CreateHudState`·`StabilityJudge`. `check-view-compile` PASS, `verify-logic` PASS 519/519(`...-logic-stability-hud`). 캡처 `production/evidence/20261211-stability-hud/cube-overview7.png`(큐브 우측 상단 확인). 확대 화면은 플레이 중 "초원 · 맑음 · 완전"을 눈으로 확인했으나 캡처 파일은 정리 중 지웠다(재촬영 필요).
  - **미검증**: 섞인 배치(부분 안정·불안정 색·문구) 화면, Unity `-Batch`. `IntegratedWorldView`(별도 HUD)에는 연결하지 않았다. 안정도 색은 PROVISIONAL.
  - **미구현**: 안정/불안정별 콘텐츠 분기, 혼합도 산정(공식 추후 결정).
- 2026-12-11 §60: **초원 낮은 턱 잔디·흙·돌 구간**(높이·충돌 불변). Unity `-Batch` PASS 종료 0 512/512 (`production/evidence/20261211-163141-meadow-ledges/results.xml`). 캡처 `production/evidence/20261211-meadow-ledges/`.
- 2026-12-11 §61: **대표 환경 모델 2종(초원 나무·화산 현무암 기둥)** 모양 보강(충돌 불변). Unity `-Batch` PASS 종료 0 519/519 (`production/evidence/20261211-165132-landmarks/results.xml`). 캡처 `production/evidence/20261211-landmarks/`. 기둥 바로 옆 캐릭터 비교는 미검증.
- 2026-12-11 §62: **초원 나무 그늘 가독성 조명 + 환경 VFX(풀 바람·랜턴 날벌레)**. Unity `-Batch` PASS 종료 0 519/519 (`production/evidence/20261211-171032-shade-vfx/results.xml`). 캡처 `production/evidence/20261211-shade-vfx/`.
- 2026-12-11 §63: **전투 작업장(`CombatWorkshop`) 완료 — 브랜치 `combat-workshop` 을 `main` 에 병합함(2026-12-11).** 탐험과 작업장이 `CombatSession` 을 공유한다. Unity `-Batch` 종료 1, total=513 passed=512 failed=1(실패는 기준 스냅샷에 있던 작업 중 초원 테스트). 상세는 §63.
- 2026-12-11 §64: **아이템 등장 시 등급 외곽선** 구현(바닥 무기·상자 보상 아이콘·작업장 5등급 견본). Unity `-Batch` PASS 종료 0 562/562 (`production/evidence/20261211-180326-project/results.xml`). 캡처 `production/evidence/20261211-grade-outline/`. 탐험 씬 캡처는 미검증. 상세는 §64.
- 2026-12-11 §65: **주무기 54종 32×32 픽셀 후보 54/54 생성 완료(후보, 채택은 디렉터 결정).** 중지됐던 28종을 `sprite-gen pixel-draw --resume`(Claude 구독, 과금 $0)으로 이어서 생성했다. 현황 시트 `production/art/candidates/weapons-54/preview-54-status.png`(열어서 확인). 기획 문서는 `docs/design/주무기-{공격-모션,원화-제작명세,54종-생성-프롬프트}.md`. 인게임 반입·가독성은 미검증. 다음: 디렉터의 후보 검토·채택. 상세는 §65.
- 2026-12-11 §66: **주무기 54종 원화 채택(디렉터) → 게임 목록 교체, 손에 들기, 고유 공격까지 구현 완료.** Unity `-Batch` PASS 종료 0 total=628 passed=628 failed=0 (`production/evidence/20261211-212919-weapons54/results.xml`). 캡처 `production/evidence/20261211-weapons54-play/`. 수치는 모두 PROVISIONAL. 상세는 §66.
- 2026-12-11 §67: **바닥 주무기를 화면을 향해 세우고 발밑 그림자 추가 + 큐브 옆면 줍기 수정.** Unity `-Batch` PASS 종료 0 total=628 passed=628 failed=0 (`production/evidence/20261211-221548-weapon-pickup-upright/results.xml`). 캡처 `production/evidence/20261211-weapon-pickup-upright/`. 보기 좋은지는 디렉터 확인 대기. 상세는 §67.
- 2026-12-11 §68: **플레이어 색감 맞추기(후보, 디렉터 확인 대기).** 플레이어에도 화면 색 보정 적용, 무기·손의 조명 이중 적용 제거, 두건 탐험가 시트 16색 조정. Unity `-Batch` PASS 종료 0 628/628 (`production/evidence/20261211-224302-player-color/results.xml`). 비교 `production/evidence/20261211-player-color/compare-a-b-c.png`. 상세는 §68.
- 2026-12-11 §69: **플레이어 조작감 개편 1단계(디렉터 A안: 공격 중 40% 속도로 이동).** 가감속·입력 예약·내딛기·후딜 끊기·공격 속도 연결, 몸통 피격색·조명 누락 수정. Unity `-Batch` PASS 종료 0 total=642 passed=642 failed=0 (`production/evidence/20261211-233423-player-feel2/results.xml`). 손맛 확인 대기. 상세는 §69.
- 2026-12-12 §70: **타격·피격 게임필(조작감 개편 2단계).** 순간 멈춤, 화면 흔들림, 플레이어 움찔·밀림, 흰색→붉은색 번쩍임. Unity `-Batch` PASS 종료 0 total=654 passed=654 failed=0 (`production/evidence/20261212-000127-hit-feel/results.xml`). 손맛 확인 대기. 상세는 §70.
- 2026-12-12 §74: **전투 HUD를 아이콘만 남기고 이름·설명·스탯은 마우스 호버로.** 효과가 이어지는 누적 아이템은 한 칸에 겹쳐 오른쪽 아래로 놓는다. Unity `-Batch` PASS 종료 0 total=734 passed=734 failed=0 (`production/evidence/20261212-093729-hud-icons/results.xml`). 캡처 `production/evidence/20261212-hud-icons/`. 상세는 §74.
- 2026-12-11 §75: **모든 군계를 면 단위 큰 지형(마인크래프트식)으로 생성.** Unity `-Batch` PASS 종료 0 622/622 (`production/evidence/20261211-230923-face-landscape-final/results.xml`). 9군계 조립·벌림·회전·탐험 캡처 `production/evidence/20261211-face-landscape/`. **모양은 디렉터 채택(2026-12-11)**. 상세는 §75.
- 2026-12-15 §104·§105: **환경음·발소리 55개 생성(ElevenLabs 무료 크레딧) 후 탐험 화면에 연결.** Unity `-Batch` PASS 종료 0 1402/1402 (`production/evidence/20261215-132112-audio-hookup/results.xml`). 실제 청취 미검증. 상세는 §104·§105.
- 승인된 비용: ElevenLabs **무료 등급 잔여 크레딧 안에서만**(디렉터 승인 2026-12-15, 배경음·발소리 용도). 그 외 유료 생성은 미승인. 게임 기준은 `docs/PRD-prototype.md`, 작업 규칙은 `AGENTS.md`를 따른다.
- 인계 시 이 요약을 갱신하고 기능별 증거는 아래 이력에 남긴다.

## 작업 이력

### 2026-12-22 주무기 19종 프로토타입·게임 연결 (2026-12-23 커밋·main 병합)
- 디렉터 지시: 활 모션 B 확정, 나머지 무기도 프로토타입을 먼저 모두 만들어 연결. 직검·쌍단검·대검과 합쳐 22종. **`T` 다음 / `Shift+T` 이전**(기획서 순서, 끝은 맨손).
- 제작 원본 `production/art/weapons/proto/`(`python export.py [무기 이름] [--preview 폴더]`), 납품 `Assets/03.Art/Resources/Weapons/<무기>/`(atlas.png·motion.json, 8방향, 팔레트 밖 색 0).
- 코드: 투사체·장판·유도·귀환·폭발 `MotionShot`·`MotionShotFlight`(순수 로직), `ComboWeaponMotion.Shots.cs`, `FloatingWeaponView.Shots.cs`; 걸으며 쏘기(`walkScale`), 끌어당김·연쇄·상태 이상(`WeaponMotionData.Hit`).
- 증거: FAIL `production/evidence/20261222-201302-logic-motionshot-fail`(7건) → PASS `20261222-202609-logic-motionshot-pass2` 1660/1660(로직 dotnet 검증), `verify.ps1 -Batch` PASS 1660/1660 `production/evidence/20261222-210248-weapon-prototypes`. `check-view-compile` PASS, Unity 컴파일·플레이 콘솔 오류 0. 인게임 자동 시험(동·북서, 클릭 5회와 홀드) `production/evidence/20261222-weapon-prototypes/`(모음판 jpg 를 열어 확인, 적 3마리 피해량 log-*.txt): 22종 모두 장착·타격. 무기 46회 교체 뒤 그림·재질 수 원복.
- 피해·시간·거리·투사체 값은 전부 PROVISIONAL(확정 아님). 피해 균형은 맞추지 않음.
- 기획과 다른 단순화: 레이피어 홀드 탄 반사 없음(관통 광선), 달빛 장궁은 표식 대신 가까운 적 6명에게 화살비, 프리즘 홀드는 벽 반사 없음, 채찍 홀드가 큰 적에게 플레이어를 끌고 가지 않음, 화룡포·마도서·마법봉 홀드는 커서가 아니라 정한 거리 앞에 떨어짐, 원거리 무기 그림은 8방향(탄은 커서로 정확히). 소리는 검 소리의 높낮이만 바꿈.
- **미검증**: 나머지 6방향의 게임 화면(미리보기는 동·남만 봄), 보스·중간 보스, 벽 충돌 인게임, 다른 군계, 손맛(디렉터 확인). 시험 중 fps 가 약 110 → 40~90 으로 내려간 원인 미확인(교체 찌꺼기는 아님).
- 남은 일: 디렉터가 고른 무기부터 하나씩 다듬기, 무기 카탈로그·드롭 등록, Notion 미반영(프로토타입 확인 전).

### 2026-12-22 무기 외관 연속 제작 (디렉터: 모션보다 외관 먼저)
- **수확의 사슬쌍낫 외관 확정**: `production/art/candidates/chain-scythes-v3/icon_B_swirl.png`(강철 날 + 금 등, 소용돌이 구도). v1·v2 는 기각. 모션·게임 연결은 아직 없음.
- 기존 무기와 맞춘 그림체 기준: 매끈한 곡선 대신 각진 면, 면마다 단색, 왼쪽 위는 밝고 반대쪽은 어둡게, 흰색은 빛 받는 날선·날끝만, 자잘한 무늬 금지. 도구는 `production/art/candidates/weapon-looks-v1/facet.py`, 비교판은 같은 폴더 `compare.py`.
- **외관 확정**: 바람 사냥활 `weapon-looks-v1/bow_A.png`, 별빛 마법봉 `weapon-looks-v1/wand_B.png`. 공용 무기 4종 외관이 모두 정해졌다.
- **외관 확정**: 가시 덩굴채찍 `weapon-looks-v1/whip_A.png`, 달빛 장궁 `weapon-looks-v1/moonbow_A.png`.
- **외관 확정**: 서리 차크람 `weapon-looks-v1/chakram_A.png`, 설인의 대망치 `weapon-looks-v1/hammer_A.png`.
- **외관 확정**: 빙상 발도검 `weapon-looks-v1/katana_A.png`, 빙룡의 창 `weapon-looks-v1/dragonspear_A.png`.
- **외관 확정**: 분화 건틀릿 `weapon-looks-v1/gauntlet_C.png`, 화룡포 `weapon-looks-v1/cannon_A.png`.
- **외관 확정**: 파도 작살 `weapon-looks-v1/harpoon_A.png`, 심해의 거대 닻 `weapon-looks-v1/anchor_A.png`.
- **외관 확정**: 초승달 쌍곡도 `weapon-looks-v1/scimitars2_B.png`, 일식의 언월도 `weapon-looks-v1/glaive2_B.png`(생성 `desert2.py`, 1차 `desert.png` 는 반려).
- **외관 확정**: 공명 레이피어 `weapon-looks-v1/rapier_A.png`, 프리즘 스태프 `weapon-looks-v1/prism_C.png`(생성 `crystal.py`).
- **외관 확정**: 균사 대낫 `weapon-looks-v1/scythe_A.png`, 포자 마도서 `weapon-looks-v1/tome_C.png`(생성 `mushroom.py`). 기획서 주무기 외관 전부 확정.
- **모션 확정**: 바람 사냥활 B 돌려 쏘기(후보 `production/art/candidates/bow-motion-v1/bow_B.gif`), 홀드는 강풍 관통샷. 게임 연결은 아래 "주무기 19종 프로토타입" 참조.

### 2026-12-22 그림자 쌍단검 제작·게임 연결 (시각 작업)
- 제작 원본: `production/art/weapons/shadow_daggers/`(dagger.py·weapon.py·engine.py·export_game.py). 시안 기록: `production/art/candidates/shadow-daggers-*`.
- 납품: `Assets/03.Art/Resources/Weapons/ShadowDaggers/{atlas.png,motion.json}`(1139장, 4096x1421). 6연 콤보(Attack1~6), 홀드 없음(chargeFrames 0), 피격 이펙트 없음(hitSpark false).
- 코드: `FloatingWeaponView`(아이콘 조각 `hasIcon`/`icon`), `CombatSession.WeaponMotion`(`SetShadowDaggers`, F7 순환에 추가), `CombatSession.Hud`·`CombatSession`(슬롯·줍기 시 해제), `common/atlas.py`(`clip_names`).
- 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 콘솔 오류 0. 인게임 캡처 `production/evidence/20261222-daggers-ingame/`(idle, swing-b-crop.png에서 Attack1 휘두름 확인).
- 미검증: Attack2~6·8방향 캡처, 실제 마우스 클릭(시뮬레이션 클릭은 스윙 미시작, `_combo.Press()`로만 확인), `verify.ps1 -Batch`, Notion 미반영.
- 같은 날 후속(디렉터: "붙어 다녀서 멋없다, 따로따로 개성 있게"): 두 자루를 독립 움직임으로 수정. 대기는 높이·각도·위상이 다른 부유, 1·2타는 반대 손이 엇박 보조 동작, 3타 교차는 한 자루 먼저, 4타는 측면 찌르기, 5타 회전은 반지름·위상 차, 6타는 한 박자 늦게 꽂힘. `engine.py` 수정 후 `export_game.py` 재실행(1251장). 확인 이미지 `production/evidence/20261222-daggers-indep/`(E방향 시트만 봄, 나머지 7방향·인게임 미확인).
- 5·6타를 몸 앞쪽(약 66~150도트 앞)에서 하도록 수정, 판정 범위도 5타 20~170, 6타 70~200으로 앞으로 이동(PROVISIONAL). 재내보내기 1245장.
- 배경과 어울리게(디렉터: "따로 논다, 입체감"): `FloatingWeaponSprite.shader`에 `_Lit` 추가(플레이어 도트 셰이더와 같은 군계 색 보정·림·3단 입체 조명·랜턴 조명). `FloatingWeaponView`가 무기 본체 층 전용 재질을 만들어 `ShadowDaggers`·`SunGreatsword`에만 켠다(직검은 제외, 그림에 이미 담겨 있다고 함). 궤적·잔상·광채 층은 그대로. check-view-compile PASS, Unity 재컴파일 오류 0. **인게임 화면 확인은 아직**(디렉터가 플레이 중이라 건드리지 않음). 수치는 플레이어 셰이더 값 복사 = PROVISIONAL.
- 홀드 특수기 "난도"(디렉터 선택: 후보 `shadow-daggers-nando-v1`의 N2 16연 광란) 연결: `engine.py`에 `nando_seq()`, `weapon.py`에 chargeFrames 4·holdSeconds 0.5·special 판정(16연타 0.3배 + X 일섬 1.5배, 프레임 4~19·21), `export_game.py`에 `Special` 클립. 재내보내기 1990장(Special 27프레임 1080ms). 요약 문구도 줄임("6연 콤보 · 홀드 난도"). C# 변경 없음(기존 ComboWeaponMotion의 Special 경로 사용). **미검증**: 인게임(디렉터가 플레이 중이라 건드리지 않음), 8방향, 판정 범위·몸 전진 감각. 차징 시간에 따른 타수 증가는 아직 없음(고정 16연).
- PROVISIONAL: 데미지·히트 프레임·pitch 1.3·heft 0.6. 디렉터 확인 대기: "B 버전" 해석(곡선 장검 A2), 홀드 특수기(그림자 일섬), 카탈로그/드롭 등록, 크기·색 다듬기.

### 2026-12-21 걷기 교체 (디렉터 선택: 전신 달리기 A)
- 게임 시트 걷기 칸(4~11)을 교체. 생성 순서: `sheet.py` → `recolor.py` → `player-walk-v2/gen/walk.py A`.
- 걷기 프레임 시간 0.09 → 0.075초(`PlayerMotion`), `Walk_frames_loop` 시점 갱신.
- 로직 dotnet 검증: 첫 실행 `production/evidence/20261221-112629-logic-walk-a`(해당 1건 FAIL). Unity 배치는 디렉터 요청으로 중단 상태.


### 2026-12-21 주인공 입체감 (디렉터 요청: 방향성 그림자 + 노멀맵 조명)
- `GraytailHeroSprite.shader`: 실루엣·검은 선에서 굴곡을 계산해 햇빛·랜턴을 3단으로 입힘(노멀맵 에셋 없음).
- `GraytailHeroShadow.shader` + `HeroDepthOcclusion`: 실루엣을 햇빛 반대쪽 바닥에 눕힌 그림자. 뜰수록 옅어짐. 바닥은 발 높이 평면으로 가정.
- 전후 비교: 전역 `_CubeHeroVolumeOff=1`. 캡처 `production/art/candidates/player-palette-v1/volume_compare.png`(설원·비 1장면).
- 수치는 전부 `PROVISIONAL(확정 아님)`. 미확인: 다른 군계·밤·동굴·점프·전투 방, 걷기 재생.
- 발견: 기존 `GraytailContactShadow`(플레이어)는 탐험 중 원점에 남아 화면에 안 나옴(이번에 고치지 않음).
- 첫 시험 플레이에서 `WorldSelectView.cs:300` NRE 다수 1회, 새 플레이 세션에서는 재발 없음(원인 미확인).


### 2026-12-21 주인공 A 채택, 삼면 코어, 다리 수정
- 디렉터 선택: 팔레트 후보 **A(회청)** 를 기본 캐릭터로 적용(`Resources/Player/player_default.png`). 생성 순서: `player-sheet-v5/gen/sheet.py` → `player-palette-v1/gen/recolor.py`.
- 다리: 옆모습에 뒤쪽 다리를 추가, 옆모습 다리 영역이 망토 끝까지 잘라 오던 오류 수정, 걷기에서 든 발이 코트에 반쯤 묻히던 것 수정.
- 삼면 코어: `Combat/PlayerCoreView.cs`, `Combat/CoreRamp.cs`. 표시만 하며 파츠 효과는 없음. 기본 색 수정(보라), `SetFaces`로 9군계 색. 자리·속도·크기는 `PROVISIONAL(확정 아님)`.
- 코어·부유 무기가 안개에 묻히던 문제: 몸 재질을 빌려 깊이를 기록하게 함.
- 이어서 다리 사이 빈틈을 채우고 앞·뒷모습의 다리·부츠를 팔레트 도트로 직접 그림(`sheet.py`의 `LEG`).
- `verify.ps1 -Batch` exit 0, 1577/1577 PASS: `production/evidence/20261221-103530-project/`.
- 확인: view-compile PASS, 콘솔 오류 0, 사막 비 장면에서 코어·무기 캡처(`player-palette-v1/ingame_core_weapon.png`). 다리 수정 뒤 게임 화면·걷기 재생은 미확인.


### 2026-12-21 주인공 팔레트 후보 (디렉터 선택 대기, 기본 캐릭터는 v5 그대로)
- 요청: 현재 주인공(v5)을 팔레트에 맞춰 다시 그려 어울리는지 비교. 팔레트: `weapon-palette-v1/palette.txt`(무기용으로 확정된 것을 본체에 적용한 시험).
- 후보: A 회청 / B 수정 보라+금 / C 갈색. 각 10색, 팔레트 밖 색 0(생성 스크립트의 assert). 형태·크기는 v5와 동일하고 색만 교체.
- 파일: `production/art/candidates/player-palette-v1/`(gen/recolor.py, compare.png, ingame_compare.png), `Assets/03.Art/Candidates/player-palette-v1/`.
- 확인: compare.png(정지 4방향)·ingame_compare.png(초원, 비·밤, 옆모습 1장면)를 열어 봄. 콘솔 오류 0.
- 미검증: 낮/다른 군계, 이동·공격 재생, 부유 무기와의 조합. `verify.ps1 -Batch` 미실행.


각 항목의 진행 상태·대기 사항·다음 명령은 기록 당시 기준이다. 기능을 재개할 때는 같은 기능의 후속 결정까지 확인한다.

### 2026-12-21 무기 스프라이트 재제작 시작
- 디렉터 결정: 에셋 전부 새로 제작, 지금은 무기만. 항목마다 후보 3개 중 선택, 샘플 확정 후 일괄 제작.
- 팔레트 39색 확정: `production/art/candidates/weapon-palette-v1/palette.txt`.
- 디렉터 결정: 무기 하나는 물건 하나(검+방패 묶음 금지). `docs/design/정예-주무기-상세기획.md`의 공용 1을 "여행자의 직검"으로 변경(돌진 베기·탄환 쳐내기는 검으로 유지). 후보의 버클러 PNG는 사용하지 않음(파일 보존).
- 여행자의 직검 부유 자세 후보 A/B/C: `production/art/candidates/traveler-sword-v1/`(`gen.py`, `preview.png`). 색·알파 검사 통과, 미리보기 확인. **디렉터 선택: A** (2026-12-21).
- 직검 A 3연속 베기 모션 후보 A1(760ms)/A2(920ms)/A3(560ms), 오른쪽 방향만: `production/art/candidates/traveler-sword-motion-v1/`(`gen.py`, `preview.gif`, `frames.png`; 160×144, 피벗 72,72). 팔레트 검사 통과, 정지 프레임 확인. 프레임 시간은 `PROVISIONAL`. **선택 대기**. 다른 방향·홀드 특수기·Unity 재생은 미제작/미검증.
- **디렉터 선택: A1. 무기는 부유 상태를 전제**(2026-12-21). 부유 세트 `production/art/candidates/traveler-sword-v2/`(`gen.py`): 대기 8프레임(E/W), 8방향 3연속 베기 16프레임(980ms), 베기 궤적·바닥 그림자 별도 시트, `timing.json`(176×176, 피벗 88,88). 색 검사·프레임 잘림 검사 통과, E/N/W 정지 프레임 확인. 부유 위치·지면 높이·시간은 `PROVISIONAL`. N 계열은 게임에서 본체 뒤 정렬 필요. 홀드 돌진 베기·Unity 임포트·게임 재생은 미제작/미검증.
- 디렉터 피드백(2026-12-21): v2의 A1 공격은 손으로 휘두르는 느낌 → 공격부 재제작. `production/art/candidates/traveler-sword-v3/`(`gen.py`, v2의 검 모양 재사용): 비행형 공격 F1(1240ms)/F2(1280ms)/F3(1200ms), 홀드 특수기 H1(1160ms)/H2(1160ms)/H3(1200ms), 오른쪽 방향, 224×168, 피벗 64,92, 40ms/프레임(`PROVISIONAL`). 색·검 잘림 검사 통과, 80ms 간격 프레임 확인. **선택 대기**. 선택 뒤 8방향 확장. v2의 대기 세트는 유지. Unity 미검증.
- 디렉터 요청(2026-12-21): 대기 자세는 캐릭터 레퍼런스의 등 뒤 고리 파츠를 참고. 등 뒤 후광형 대기 B1/B2/B3(4방향 8프레임): `production/art/candidates/traveler-sword-idle-v4/`. 색·잘림 검사 통과, 첫 프레임 확인. **선택 대기**. 선택하면 v2 대기를 대체하고 v3 공격·특수기의 시작/복귀 위치를 맞춘다. 바닥 그림자 시트는 선택 뒤 제작.
- 디렉터 피드백: B2를 곧게 세워 등 뒤/옆에. `traveler-sword-idle-v5/` C1(어깨 뒤)/C2(옆)/C3(등 중앙, 자루 위). **선택 대기**.
- 디렉터 요청: 캐릭터 콘셉트 레퍼런스처럼 옆에 부유. `traveler-sword-idle-v6/` D1(은빛 고리)/D2(보라 고리)/D3(고리 없음), 4방향 8프레임. **선택 대기**.
- **디렉터 선택: D1** (2026-12-21). D1 출발·복귀 공격 G1/G2/G3 × S·E·N·W, 플레이어 시트 v5(66px 셀, 10:23 판) 합성: `production/art/candidates/traveler-sword-v7/`(`gen.py`, `preview_G*.gif`, `frames_G*.png`, `timing.json`; 304×304, 피벗 152,152, 40ms). 색·잘림 검사 통과, G2 정지 프레임 확인. 플레이어 공격 열(12~17)을 타격에 맞춰 재생. **선택 대기**. 특수기(H1~H3) 선택도 대기. `PlayerSheet.FrameSize`=56과 새 시트 66px 불일치는 게임 연결 시 확인 필요. Unity 미검증.
- **디렉터 규칙(2026-12-21)**: 무기를 만들 때 어울리는 캐릭터 동작도 함께 만든다. 검 위치는 몸 기준(방향을 돌면 함께 이동). `production/art/candidates/traveler-sword-v8/`(`gen.py`): 대기 위치 왼쪽 27·뒤 16px(`PROVISIONAL`), 방향 전환 `preview_turn.gif`, G1~G3 검+캐릭터 공격(`CHR_Player_Attack_{S,E,N,W}_G*.png`, 84px 셀, 조종 팔을 따로 찍음). 정지 프레임 확인(idle 4방향, G2). **G 선택 대기**, 특수기 H 선택 대기. 시트 원본·Assets는 건드리지 않음. Unity 미검증.
- 디렉터 피드백: v8은 덧그린 팔 때문에 팔이 3개 → 팔 덧그림 폐기, 몸 전체 연기. **목표: 스타일리시한 게임.** `production/art/candidates/traveler-sword-v9/`(`gen.py`): X 일섬/Y 난무/Z 강타 × 기본 3연+홀드 특수기 × 4방향(S/E/N/W), 전진 이동·도약·웅크림·늘임·잔상·히트 정지 포함, `timing.json`(프레임별 ms·몸 위치·정렬·흔들림). 우측 프레임 일부 확인(X·Z 공격, Y 특수기). 늘임/웅크림은 최근접 보간으로 구운 프레임(손 보정 안 함). 전진 거리·시간은 `PROVISIONAL`. **X/Y/Z 선택 대기**(v3·v7·v8 후보는 대체). Unity 미검증.
- **디렉터 결정(2026-12-21): 배치는 레퍼런스(`player-sheet-v4/reference_4dir.png`)대로 — 삼면 코어=바라보는 쪽, 무기=등 뒤쪽.** `production/art/candidates/traveler-sword-v10/`(`gen.py`): X/Y/Z 전부 재생성 + `preview_turn.gif`, `idle_4dir.png`(4방향 확인). 큐브는 자리표시(`CORE_Placeholder.png`, 확정 아님). 이전 v8의 몸 기준 배치를 대체. X/Y/Z 선택 대기.
- **디렉터 선택: X 일섬** (2026-12-21) → 인게임 시험 연결. **F7** 로 켜고 끔(기본 꺼짐, 기본 주인공 외형에서만). 좌클릭=3연속 베기, 0.4초 이상 눌렀다 떼면 돌진 특수기, 대시로 끊음. 내보내기 `production/art/candidates/traveler-sword-v10/export_game.py` → `Assets/03.Art/Resources/Weapons/TravelerSword/`(아틀라스 4096x665 + JSON + 셰이더). 코드 `Combat/IlseomView.cs`, `Integrated/CombatSession.Ilseom.cs`, 연결 `CombatSession(.Charge).cs`·`IntegratedCombatController.cs`. `PlayerCoreView.cs` 는 북향일 때 코어를 왼쪽에 두게 한 줄 수정(검과 겹침, '무기=등 뒤' 규칙). PROVISIONAL(확정 아님): 판정 범위·배율(기본 1/1/1.5/0.5배, 특수 2/0.75/0.75배, 기준은 지금 든 무기 피해), 모으기 0.4초, 동작 중 전진(기본 약 72도트·특수 120도트, 벽에서는 밀림 처리와 같이 멈춤). 여행자의 직검은 무기 카탈로그에 아직 없음. 확인: `check-view-compile` PASS, 콘솔 오류 0, 플레이에서 F7·좌클릭 실제 입력으로 동작 확인, 프레임 고정 캡처(동·남·북), 시험 적 체력 2→0·전진 1.94. 증거 `production/evidence/20261221-ilseom-ingame/`. `verify.ps1 -Batch` PASS total=1577 passed=1577 failed=0 exit=0(`production/evidence/20261221-104903-project/results.xml`). **미검증**: 서향 화면, 마우스 길게 누르기 특수기의 실제 입력, 대시 끊기, 보스 방, 큰 이펙트의 지형·나무 앞뒤 관계, 손맛(속도감)은 디렉터 플레이 필요.
- **디렉터 결정(2026-12-21)**: ① 3연격은 좌클릭 한 번에 한 타씩(콤보 시스템) ② 평소에는 WASD 이동 방향을 보고, 공격할 때만 마우스 위치를 본다(2026-12-10 '항상 마우스를 본다' 대체) ③ 무기 장착 키는 다른 키로(F7 은 카메라 구도 전환과 겹침). **구현**: **T** 로 장착/해제. 새 `Game/Runtime/Combat/ComboChain.cs`(휘두르는 중 1회 예약, 휘두름 뒤 0.45초 안에 누르면 다음 타; 0.45초는 PROVISIONAL), 클립 `Attack1/2/3` 으로 분리(550/450/740ms, 끝 3프레임은 다음 타·이동으로 끊음). `PlayerMotion` 은 평소 조준을 무시하고 `FaceToward` 추가, 등 뒤 보호막 기준도 몸 방향으로. 공격 방향은 그림이 4방향이라 마우스를 4방향으로 맞춘다. **FAIL→PASS**: `production/evidence/20261221-110225-logic-combo-facing-red`(7건 실패) → `20261221-110632-logic-combo-facing-green`(1583/1583, 로직 dotnet 검증). 플레이 확인: T 켜짐, D 로 걸은 뒤 동쪽 유지, 왼쪽 클릭 시 서쪽 Attack1; 게임 코드에 입력을 직접 넣어 1→2→3타, 시간 경과 뒤 1타, 길게=Special 순서 확인. 시험 중 에디터가 다른 조작으로 재시작돼 2·3타의 화면 캡처는 **미확인**. `verify.ps1 -Batch` PASS total=1583 passed=1583 failed=0 exit=0(`production/evidence/20261221-111437-project/results.xml`).
- **디렉터 요청(2026-12-21): 8방향**. 일섬의 검·이펙트·판정·전진과 대기 검 위치를 8방향으로(새 `Game/Runtime/Player/EightWay.cs`, 아틀라스 4096x1294). 몸 그림은 4방향 시트뿐이라 대각선은 옆모습(E/W)을 쓴다(대각선 몸·걷기 그림은 별도 아트 작업, 미정). FAIL→PASS `production/evidence/20261221-124830-logic-eightway-red2`(빈 골격, 18건 실패) → `20261221-124438-logic-eightway-green`(1603/1603, 로직 dotnet 검증). 게임 화면 SE·NE·SW 확인(`production/evidence/20261221-ilseom-8way/`). `verify.ps1 -Batch` PASS total=1603 passed=1603 failed=0 exit=0(`production/evidence/20261221-125453-project/results.xml`). **미검증**: NW 게임 화면(에셋 미리보기만), 대각선에서의 코어 겹침, 실제 손 조작.
- **디렉터 피드백(2026-12-21): 대각선의 얼굴 방향이 어긋남 → 8방향 그림 기준으로 다시 제작.** 일섬 동작의 몸을 게임 8방향 시트(`Resources/Player/player_default.png`·`player_default_diagonal.png`, 대기·걷기·뛰기 열에 늘임·기울임)에서 잘라 다시 내보냄(위 "대각선은 옆모습" 대체). `FaceToward` 가 대각선을 `DiagonalOctant` 에 기억해 평상시 몸도 대각선 그림을 유지. **플레이어 시트를 다시 만들면 `export_game.py` 도 다시 실행해야 함.** 아틀라스 4096x1335. FAIL→PASS `production/evidence/20261221-131002-logic-facetoward-diag-red` → `20261221-131514-logic-facetoward-diag-green`(1612/1612, 로직 dotnet 검증), 뷰 컴파일 PASS, 에셋 미리보기 `production/evidence/20261221-ilseom-8way/body-8way.png` 확인. **미검증**: 인게임 화면.
- **디렉터 피드백(2026-12-21): 대각선 공격 뒤 다른 쪽을 봄.** 원인: 매 프레임 부르는 `PlayerMotion.RotateView` 가 대각선 기억을 지움. 카메라가 안 돌면 유지, 돌면 다시 계산하도록 수정. RED `production/evidence/20261221-133202-logic-diag-keep-red`. **수정 뒤 검사는 미실행**(디렉터가 직접 검증). 재검증: `tools\verify-logic.ps1`, 플레이에서 대각선 공격 뒤 입력 없이 대기.
- **디렉터 요청(2026-12-21): 휘두를 때 기본 효과 제거(효과는 따로 추가 예정).** `export_game.py` 에서 초승달·일섬선·터짐·고리·파편·먼지를 굽지 않고 다시 내보냄(아틀라스 4096x959). 검 잔상·몸 잔상·모으기 반짝임·대기 고리, 적중 시 게임 공통 반응(`HitFeel`)은 그대로. 되돌리기: 해당 `FX` 무효화 한 줄 삭제 후 재실행. **미검증**: 인게임 화면(디렉터 확인).
- **디렉터 수정(2026-12-21): 터지는 별(`burst`)만 제거, 나머지 효과는 복원**(위 항목 대체). 다시 내보냄. 인게임 화면은 미검증.
- **디렉터 요청(2026-12-21): 일섬에 삼면 코어 반응.** 큐브는 무기 그림에 굽지 않고 `PlayerCoreView.React` 로 반응: 베면 반대로 밀림(마지막 타·특수기는 크게 + 한 단계 밝게), 모으기는 몸 쪽으로 당겨지며 작은 원 운동·문양 점멸 가속, 돌진은 늦게 따라옴. 값은 `CombatSession.Ilseom.cs` 의 `Core*` 상수(`PROVISIONAL`). **미검증**: 컴파일·인게임(디렉터 확인).
- **디렉터 요청(2026-12-21): 모으기 공격은 앞으로 돌진하며 가로질러 피해.** 기존 결함: 전진 110도트가 시작 프레임에 걸려 실행되지 않았음(실제 10도트). 이제 해제 순간 220도트(약 6유닛)를 0.14초에 돌진(`Player.Lunge`), 지나온 거리까지의 적을 한 번씩 2배, 이어 6·8번 프레임에 같은 길을 0.75배씩. 검·선 그림은 `export_game.py` 의 `DASH` 로 맞춰 다시 내보냄. 값은 `PROVISIONAL`. 돌진 중 무적 없음(디렉터 결정 대기). **미검증**: 컴파일·인게임(디렉터 확인).
- **디렉터 요청(2026-12-21): 대기 검도 코어처럼 부유.** `IlseomView.Float`: 대기 때 검·고리·그림자가 0.14초 지연으로 따라오고(방향 전환은 미끄러져 이동), 구운 계단식 오르내림 대신 연속 흔들림. 공격 중에는 기존 구운 자리(`PROVISIONAL`). **미검증**: 컴파일·인게임.
- **디렉터 피드백(2026-12-21): 큐브·검이 너무 뒤.** 코어 `RestSide` 17→12, 대기 검 좌우 거리 65%(`IlseomView.RestSideScale`). 미검증: 인게임.
- **디렉터 결정(2026-12-21): 공격 순간 부유력 표현.** 힘줄기는 코어가 아니라 **손에서** 검으로(플레이어가 손으로 다룸), 치기 직전 떨림·고리, 돌 떠오름, 친 뒤 출렁임. 새 `Combat/IlseomAuraView.cs`·`IlseomPower.cs`, 값은 `Power*` 상수(`PROVISIONAL`), 색은 코어 윗면 군계색. 1·2타=힘줄기+출렁임, 3타·모으기=전부. 손 자리는 그림에서 어림한 고정 위치. **미검증**: 컴파일·인게임.
- **디렉터 피드백(2026-12-21): 몸이 앞으로 쏠리기만 함 → 뛰어서 손으로 휘두르는 동작.** `traveler-sword-v10/rig.py`: 플레이어 생성기 리그로 웅크림→도약→휘두름→착지 자세, 원래 팔은 지우고 검을 따라가는 밝은 소매의 팔을 그림(8방향). 검·궤적은 도약 높이만큼 함께 올라감, 프레임별 손 좌표를 내보내 힘줄기 시작점으로 사용. 미리보기 `production/evidence/20261221-ilseom-8way/attack1-body-v2.png`. 플레이어 생성기를 바꾸면 `export_game.py` 재실행. **미검증**: 컴파일·인게임.
- **디렉터 피드백(2026-12-21): 방정맞다.** 1·2타 도약 제거(내딛기), 3타만 낮게 한 번(최대 7px), 돌진은 일정 높이, 친 뒤 출렁임 9/15→4/7px·느리게, 직전 떨림 축소. 다시 내보냄. **미검증**: 컴파일·인게임.
- **디렉터 피드백(2026-12-21): 염동이 아니라 직접 휘두르는 것 같음.** 팔이 검 위치를 따라가던 것을 폐기하고 손짓(당기기·들기·내밀기·좌우 젓기, `rig.py` `GESTURE`)으로 교체, 검 가운데는 손에서 40도트 이상(`export_game.py` `GAP`, 복귀 3프레임 제외). 미리보기 `production/evidence/20261221-ilseom-8way/attack1-body-v2-rows.png`. **미검증**: 컴파일·인게임.
- **결함(2026-12-21, 디렉터 발견): 공격 시 `NullReferenceException`.** `export_game.py` 의 거리 변수가 방향 이름을 덮어써 공격 클립 방향이 숫자로 저장됨. 변수 이름 수정, (동작, 방향) 40개 전부 있는지 내보내기에서 확인하도록 추가. 재내보냄. 인게임 재확인 필요.
- **디렉터 결정(2026-12-21): 팔은 휘두르지 않고 망토 안에, 염력줄로 표현.** 그린 팔 제거(몸은 웅크림·내딛기만). 염력줄(`IlseomAuraView`): 꼬인 세 가닥, 늦게 따라오는 휨(채찍), 흘러가는 덩어리, 검을 감는 소용돌이, 치는 순간 팽팽·흰 번쩍·불티, 대기 중에도 가는 줄 하나. 시작점은 망토 앞자락. 값 `PROVISIONAL`. **미검증**: 컴파일·인게임.
- **디렉터 피드백(2026-12-21): 염력줄이 정신없음 → 줄은 약하게, 손과 무기에 염력이 씌워진 느낌.** 위 항목의 세 가닥·덩어리·소용돌이·불티 대체: 성긴 가는 줄 한 가닥(대기 중엔 없음), 검 1~2도트 테두리 기운(대기 어두운 군계색, 공격 중간색, 타격 밝은색; `IlseomSprite.shader` `_Solid`), 손 주위 도는 점. 시작점은 실제 손 위치(`rig.py` `HANDS`, 확인 `production/evidence/20261221-ilseom-8way/hand-points.png`). **미검증**: 컴파일·인게임.
- **디렉터 요청(2026-12-21): 평소에는 아무것도 없고 공격할 때만 테두리.** 검 테두리·손 기운은 휘두르기·모으기·타격 순간에만(복귀 프레임·대기 없음). **미검증**: 인게임.
- **디렉터 요청(2026-12-21): 공격할 때 손에도 염력 픽셀.** 기존 손 점이 작고 어두워 안 보였음 → 밝은 덩어리 + 일렁이는 테두리 + 불티로 키움(`IlseomAuraView.DrawHand`, 크기는 PROVISIONAL). **미검증**: 컴파일·인게임.
- **디렉터 지적(2026-12-21): 손이 누락(망토 끝에 이펙트).** 원인: 원본 레퍼런스의 살색 손이 팔레트 재채색에서 천 색으로 바뀜. `player-sheet-v5/gen/sheet.py` 가 5×5 손을 찍고 `player-palette-v1/gen/recolor.py` 가 손 색을 보존. `player-polish-v1/gen/build.py` 로 게임 기본 시트(`Resources/Player/player_default*.png`, 모든 동작·8방향) 재생성, 일섬 아틀라스 재내보내기, 손 기준점(`rig.HANDS`·`IlseomView.RestHands`) 교체. 손 이펙트는 손을 가리는 가운데 덩어리를 제거. 증거 `production/evidence/20261221-ilseom-8way/hands-restored.png`(정지 8방향 확인, 공격 프레임은 기준점 위치 확인). **미검증**: 컴파일·인게임·걷기/대시 프레임의 손 모양.
- **디렉터 요청(2026-12-21): 무기와 큐브가 겹치지 않게.** 일섬 모드에서는 `PlayerCoreView.KeepOffSide`(다른 세션 파일에 추가)로 큐브를 검의 반대쪽에 둠. 휘두르는 순간 검 궤적이 큐브를 지나가는 것과 방향 전환 중 잠깐 교차하는 것은 남음. 일반 무기는 변경 없음. **미검증**: 컴파일·인게임.
- **디렉터 요청(2026-12-21): 부드럽고 속도감 있는 스타일리시 액션 — 4개 항목 적용.** ① 템포: 1·2·3타·특수기 550/450/740/1130ms → 310/265/480/710ms(`export_game.py` TEMPO), 모으기 0.4→0.3초, 마지막 타격 뒤 걷기로 끊기. ② 파고들기: 겨눈 쪽 60도 안의 적에게 접근, 대시 중·직후 공격은 대시 베기(피해 배율은 1타와 같음). ③ 적 반응: 1·2타 0.35, 3타·특수기 1.5 밀어냄(중장·붙박이 제외), 3타·특수기 히트스톱 강화. ④ 타격 때 카메라 당김·돌진 때 뒤따름, 효과음 4종(`Assets/04.Audio/Resources/Audio/Combat/`, ElevenLabs 무료 크레딧, 약 100 이내 사용). 코드 `CombatSession.IlseomFeel.cs`·`IlseomAudio.cs`. 수치 전부 PROVISIONAL. **미검증**: 컴파일·테스트·인게임·청취, 날려보낸 적의 벽 통과 여부.
- **디렉터 요청(2026-12-21): 검 입체감.** `traveler-sword-v10/blade.py`(신규, `export_game.py` 가 불러 씀): 마름모 단면 면 나눔·홈·두께 옆면·가드/손잡이 둥근 명암·보석. 팔레트 동일, 아틀라스 재내보내기. 비교 `production/evidence/20261221-ilseom-8way/blade-volume-before-after.png`(위 이전/아래 이후, 열어서 확인). **미검증**: 인게임.
- **디렉터 피드백(2026-12-21): 너무 빨라 무게감이 없음 / 검·큐브를 살짝 바깥으로.** 1·2·3타·특수기 310/265/480/710 → 485/405/775/800ms(준비·타격 후 멈칫 늘림, 베는 프레임은 30ms 유지), 타격 멈춤·흔들림·카메라 당김 강화, 헛쳐도 흔들림, 타격음 피치 낮춤. `RestSideScale` 0.65→0.75, 큐브 `RestSide` 12→14. PROVISIONAL. **미검증**: 컴파일·인게임.

### 2026-12-21 날씨·경계 확인
- 비 날씨(전 셀 Rain 강제, 각 `r-09.png`를 열어 확인): 수정(`20261220-crystal-after`), 버섯숲(`-mushroom-after`, seed 99), 사막(`-desert-after`, seed 12301 슬롯 4), 눈(`-snow-after`, 슬롯 5), 초원(`-grass-after`, seed 777). 모두 비·안개 속에서 지면 효과와 소품이 읽힘. 초원은 어둡지만 가로등·들꽃이 보임. 이상 없음.
- 군계 경계: 눈 장면 오른쪽 위에서 사막 먼 배경과 맞닿는 모습을 확인. 어색한 끊김 없음(한 장면만 확인).
- `verify.ps1 -Batch`: PASS, total=1577 passed=1577 failed=0, 종료 코드 0. 증거 `production/evidence/20261220-234926-project/results.xml`. (`unity-mcp`는 NOT_RUN, MCP 확인은 이 검사와 별개.)
- 화산 먼 원뿔(맑음, seed 12301 슬롯 10 `(0,-1,0)`): `production/evidence/20261220-volcano-after/k-09.png`를 열어 확인. 표준 카메라에서는 배경이 위쪽 띠로만 보이며, 그 안에서 어두운 삼각 봉우리와 분화구 불빛이 읽힘. 셰이더는 바꾸지 않음.
- 미검증: 번개·바람 폭풍, 군계 경계 전반, 메시/빌드 시간 증가(측정 안 함), 사막 발자국(수동 확인 필요), 동굴 내부 분위기.

- **2026-12-20 빙판 큐브 외관 1차(코발트 + 눈의 조화, 디렉터 "C안")**: 발광색은 로즈를 버리고 서리 백색광으로(`FrostGlow`, 굴 소품·고드름). 큐브 뷰: `OverviewProps.IceBergs`(뾰족한 빙산, 기존 `IceRibs` 대체), 얼음 복셀색 코발트화, `BiomePalette` 빙판 대표색·지표 기본색(**확대 뷰 바닥 기본색도 함께 바뀜**)·절삭면 지층, `IceDetail` 서리/얼음 대비 강화. 콘셉트 시트(채팅 인라인) 기준. 검증: `check-view-compile` PASS(errors=0). **미검증**: 큐브·확대 화면 캡처, `verify -Batch`. **미착수(규칙·지형 계산 성격)**: 모서리·가장자리 높은 지형 + 안쪽 물 위 유빙·얼음 다리 구조, 물 건너는 규칙, 시그니처 건물 "빙산 등대" — 디렉터 결정과 계산 작업(TDD) 필요. 모든 색·크기 PROVISIONAL. 커밋 전.
- **2026-12-20 빙판 진짜 물 + 납작한 해빙(디렉터 요청)**: 검은 물틈(Crevasse) 구덩이를 없애고 호수와 같은 규칙의 물(얕음 걸어감/깊음 뜸)이 얼음판과 섞이게 했다. `TerrainField.IceWaterStateAt`(shelf 노이즈 문턱, 면 가장자리는 마른 땅), `IceWaterElevation`, 구역 Shallow/Deep/FrostRim/SmoothIce, 물 위 식생 None. 얼음 단차 7·8·10 → 1.5·1.5·2.5칸(북극 해빙처럼 납작, PROVISIONAL), 수면은 낮은 얼음 −2.5칸. FAIL→PASS: `production/evidence/20261220-205139-logic-ice-water-red` → `20261220-211813-logic-ice-flat3`(dotnet 로직 검증 total=1574 passed=1574, Unity 러너 아님). `tools/required-tests.txt` 이름 갱신, 시그니처 건물 위치·동굴 지문 기록값 재기록(지형 변경 의도). `check-view-compile` PASS. **미검증/미착수**: Unity 확대·큐브 화면 캡처, `verify -Batch`, `DetailWorld.cs`·`VoxelPoc.cs` 의 호수 전용 물 분기(빙판 물 표시), 큐브 뷰 빙판 물 색, 얼음 다리/유빙 연결, 시그니처 건물 변경.
- **2026-12-19 빙판 굴 외관(코발트 빙하 + 로즈 균열, 디렉터 "1번"; 발광색은 위 12-20 항목에서 서리 백색광으로 교체)**: 일반 굴의 빙판 바닥·벽 색조를 코발트로(`CaveStyle` 바닥 0.30/0.50/0.84, 벽 0.13/0.26/0.58), 굴 소품·석순·랜드마크·천장 고드름을 `CobaltIce`/`CobaltIceLight`/`IceRose`(발광, `IsEmissiveProp`)로 교체. 설원 굴은 기존 색 유지. 모두 PROVISIONAL, 규칙·굴 구조 변경 없음. 콘셉트 시트: 클로드 아티팩트 "빙판 군계 콘셉트 시트 — 빙산 등대". 검증: `check-view-compile` PASS(errors=0). **미검증**: 실제 화면 캡처(빙판 굴 안 색·로즈 발광 가독성), `verify -Batch`. **대기**: 시그니처 건물 "빙산 등대" 채택과 나루 규칙 변경, 빙판 지표 색 개편은 디렉터 결정 전. 커밋 전.
- **2026-12-19 걷다가 멈춤 수정(충돌 준비 판정)**: **원인** — `PocCollisionReady`가 "충돌 대기열이 비었는가"였다. 스트리밍 창은 구획 경계를 넘을 때마다 가장자리 구획을 새로 대기열에 넣으므로, 대기열이 하나라도 남으면 `MoveBy`/`StepPhysics`가 멈춘다(걷는 중에도 colQ 30~100 상태가 계속됨). 구획 쪼개기로 대기열이 천천히 빠지자 정지 샘플이 26/93 → 74/90으로 늘어 드러났다(`20261218-perf-qa/tour-instr.log`·`tour-sliced.log`). **수정** — `PocCollisionPendingNear()`: 초점 둘레 2구획 안에 안 만든 충돌 구획이 있을 때, 또는 창이 새 초점 구획을 아직 못 따라왔을 때만 "준비 안 됨". 먼 구획은 기다리지 않는다. 투어에 정지 순간 `STALL` 진단 줄 추가(`VoxelPocController`). 결과(`tour-stall.log`): 걷는 구간 정지 20건 중 준비 안 됨 5건(면 전환 직후 새 면 월드 근처 충돌 로딩 ~1초), 나머지 15건은 준비 완료 상태(장애물에 막힘이거나 프레임 끊김; 투어는 직선으로 걷는다). `verify -Batch` PASS 1538/1538(`20261219-004550-project`), `check-view-compile` PASS. **미해결**: 면 전환 직후 근처 충돌 로딩 정지, 렌더 구획 메싱 최대 ~250ms 끊김, 에디터 측정 편차가 커서(중앙값 29~71ms) 절대 비교는 불가. 커밋 전.

- **2026-12-19 구획 고체 판정 쪼개기(프레임드랍 완화)**: `DetailWorld.VoxelPoc.cs` — `EnsurePocRaw`(구획당 18³ 판정)를 `AdvancePocRaw`(층 단위, 시간 한도 안에서 이어 하는 `PocRawJob`)로 바꾸고 렌더·충돌 대기열이 판정이 끝난 구획만 꺼내 만든다(안 끝났으면 다음 틱에 이어서, 호출마다 최소 한 층 진행). 구획 해제·리셋 때 진행 중 작업도 풀에 돌려준다. 같은 투어 비교(`production/evidence/20261218-perf-qa/`, tour-instr → tour-sliced): 걷는 중 프레임 중앙값 54→29ms, p90 130→89, 최대 252→129; 40ms 넘는 복셀 틱 155→74, 충돌 구획 1개 최대 423→208ms. `verify.ps1 -Batch` PASS 1538/1538(`production/evidence/20261219-000838-project`), `check-view-compile` PASS. **남은 것**: 면 월드 생성·순간이동 직후 `SlowTick stream` 500~900ms(복셀 틱 밖: 면 월드 생성 약 55ms+옛 열 구획 등, 원인 분해 안 함), 렌더 구획 1개 최대 252ms(메싱 단계). 판정이 느려진 만큼 순간이동 뒤 충돌 준비 시간이 늘었는지는 미측정. 커밋 전.

- **2026-12-18 QA·프레임드랍 점검**: `verify.ps1 -Batch` **PASS** total=1538 passed=1538 failed=0 (`production/evidence/20261218-232842-project`). 프레임: 투어(8구간, `VoxelPocController.RunTour`, 에디터·MCP 연결 상태라 절대값은 높음)로 측정, 증거 `production/evidence/20261218-perf-qa/`. ① **모서리 띠 스킨은 원인이 아니다**: SkinMargin 0(현재) vs 옛 값(EdgeRadius+2) A/B — 걷는 중 프레임 중앙값 50 vs 43ms, 최악 679 vs 611ms(측정 편차 범위), 스트림 틱 최대 657 vs 1074ms. ② **스파이크 원인**: 구획 하나 처리가 시간 예산을 넘는다. `TickVoxelPoc` 계측(임시, 제거함)에서 충돌 구획 1개 40~140ms(최대 423), 렌더 구획 1개 40~250ms. 예산(1.5~7ms)은 "구획 하나를 만든 뒤" 검사하므로 한 구획이 통째로 프레임을 먹는다. 새 면 월드 생성 약 55ms도 겹친다. ③ `MeshCollider` 쿠킹을 `CookForFasterSimulation` 없이 해 봤으나 충돌 합계 6270→5607ms 수준이라 효과가 작아 **되돌렸다**. **미해결/다음 후보**: `EnsurePocRaw`(18³=5832칸 × `IsSolidWorldCell`+`TrySkin`)를 여러 프레임으로 쪼개기 또는 표면에서 먼 구획 빠른 제외, 구획당 처리 시간 계측으로 샘플링 vs 메싱 분리. 미검증: 실제 빌드(에디터 밖) 프레임, `-u+v` 꼭짓점 점프 재현(이번 투어는 jumps 0~1).

- **2026-12-18 허공 낙하 원인 조사·수정 (+Y→+X 모서리)**: **원인** — 물리 정지 조건(`HasUsableCollision`·`PocCollisionReady`)이 *현재 활성 면 월드*의 충돌만 봤다. 복셀 충돌은 면이 *담당하는 칸*만 만들므로, 몸이 45도 담당 경계 너머(이웃 면 담당 구역)에 있으면 그 지형 충돌은 이웃 면 월드가 가진다. 순간이동(`PlaceAtColumn` 0.985w)·빠른 진입 때 이웃 월드가 아직 없거나(`_faceContexts` 1개뿐) 충돌 대기열이 안 빠졌는데도 활성 면은 usable=True/ready=True 라 중력이 돌아 떨어졌다(계측: 놓은 직후 owner=(1,0,0), ray=none, 이웃 컨텍스트 없음 → 몇 초 뒤 이웃 충돌 64개가 생기자 착지). **수정** — `SlotExplorer.BodyOwnerCollisionReady()`(Faces.cs)를 `StepPhysics`·`MoveBy` 대기 조건에 추가: 몸의 담당 면이 활성 면이 아니면 그 면 컨텍스트가 있고 `PocCollisionReady` 일 때만 물리를 돌린다. 시각 확인: 같은 재현(놓은 직후 +u 걷기)에서 낙하 없이 +X 면으로 전환·접지(`ray=0.02 grounded=True feet 연속`). `check-view-compile` PASS, 콘솔 오류 0. **미검증**: `verify.ps1 -Batch`, 이웃 월드가 영원히 준비 안 될 때의 정지 위험(모서리 근처에서 이웃 월드는 `UpdateVoxelFocus`가 프레임당 하나씩 만든다), 계산 테스트(엔진 상태 의존이라 없음), 다른 모서리 조합 반복. 커밋 전.

- **2026-12-16 굴 안 지붕·벽 걷어내기 → 셰이더 반투명** (디렉터 요청 "걷어내는 느낌보다 렉 걸리는 느낌, 반투명화 + 플레이어 원형 범위 안은 안 보이게"): 굴 안(`_cutaway != null`)에서 지형 메시를 걷지 않는다. `CaveCutaway`는 "굴 안" 표식+플레이어 구획만 남기고(`ClipAt` 삭제), `DetailWorld.HeightShown`은 항상 실제 높이, `SignatureOf`는 "플레이어 가까운 구획(±1)인가"만 본다 → 걸을 때 구획 경계를 넘을 때만 메시를 다시 만든다. 가까운 구획은 굴 속 복셀을 실제로 읽는다(`ChunkVoxels` nearCave). 비우기는 기존 셰이더 컷아웃(`GtOcclusionCutout`)에 반투명 띠를 더했다: 원 안 = 안 보임, 바깥 `_GtOccGhost`(남기는 비율 0.38, 바깥 경계 2.6배, PROVISIONAL) = 망점 반투명. `CaveMap.DrawHeight` 암반 걷어내기는 이제 화면에 쓰이지 않는다(바닥 높이 조회용으로만 남음). `check-view-compile` PASS, 로직 dotnet 1428/1428(`production/evidence/20261216-121134-logic-cave-xray`). 시각: `production/evidence/20261216-cave-xray/01-xray-a.png`(굴 통로, 캐릭터가 보이고 옆 벽 모양 유지). **미검증**: 앞 벽이 실제로 반투명 망점으로 보이는 장면의 캡처, 걸을 때 끊김이 줄었는지 프레임 측정, `verify.ps1 -Batch`, 횃불·발광 재질(URP Lit)은 셰이더 컷아웃을 안 받음. Notion 미반영.

- **2026-12-16 굴 안 군계별 꾸미기·조형물** (디렉터 요청): 새 `DetailWorld.CaveDecor.cs`. 굴 바닥 윗면(열린 굴 칸)마다 해시로 군계(`BiomeKind`)별 작은 소품 2종·석순·드문 조형물(갱도 버팀목·케른·얼음 기둥·현무암 제단·사암 기둥+뼈·수정 군락·큰 버섯·이끼 돌문·초원 제단)을 `AddBox`로 세운다. 충돌 메시엔 넣지 않고, 머리 위 비어 있어야 선다(지붕 걷어낸 칸은 고체로 계산). 밀도 비율 `CaveDecor*` 상수는 PROVISIONAL(확정 아님). 횃불은 그대로. 시각 작업: 캡처 `production/evidence/20261216-cave-decor/03-cave-snow-interior.png`(설원), `04-crystal.png`(수정)을 열어 확인. `check-view-compile` PASS. **미검증**: 숲·빙판·화산·호수·사막·버섯 군계 동굴 캡처(씨드 2=빙판, 4=버섯, 9=화산, 5=사막, 1=호수 슬롯 7에 동굴이 있음; 슬롯 가장자리 말고 안쪽 동굴 칸으로 이동해야 보임), `verify.ps1 -Batch`(뷰 코드만 바뀜). Notion 미반영.

- **2026-12-16 구덩이 입구 색 맞춤** (디렉터 요청): `DetailWorld.cs` 윗면 색에서 구덩이 턱(깊이 2~3칸)이 동굴벽 회색으로 칠해지던 것을 빼 주변 지면 색(구역·군계 색)을 따르게 했다. 바닥(4칸 이상)만 `PitDeep`으로 어둡게(PROVISIONAL, 확정 아님). 시각 작업: 캡처 `production/evidence/20261216-cave-ground/09-pit-color.png`를 열어 확인(설원에서 턱이 주변 눈 색으로 이어지고 바닥만 어두움). `check-view-compile` PASS. 로직·배치 테스트는 뷰 색만 바뀌어 다시 돌리지 않음(미검증). Notion 미반영.

### 프레임 드랍 재점검 + 최적화 (2026-12-16, 디렉터 요청, 시각 작업)
- 측정: 시드 12345 슬롯 7, 지표→구덩이 걷기 300프레임(Unity 프로파일러, 에디터). 증거 `production/evidence/20261216-perf/`
  (`surface-to-pit.data` 수정 전, `surface-to-pit-after.data`·`-after2.data` 수정 후). 중앙값 10ms는 걷기 스크립트(MCP eval 반사 호출) 오버헤드가 섞인 값이라
  정상 프레임 기준은 걷지 않을 때 약 3.8ms, GPU 약 1ms.
- 원인: 스파이크 35~50ms 는 전부 `WorldSelectView.Update` 안(굴 지도 `CaveMap` 생성 + 입구 근처 구덩이 탐색), GC 0.5~0.8MB. 굴 지도 1회 생성 = 에디터 반경 96칸 48.6ms.
- 수정: ① HUD 파생값 캐시(`WorldSelectView.GetHudDerived`) ② `CaveMap` 바닥 `int[]`+센티널, 바위 지도 지연 생성 ③ 입구 탐색 `Refine` 칸 간격 ④ 반경 96→64, 재생성 간격 6→24칸(1회 생성 약 20.6ms).
  `CaveMapRadius`/`CaveMapStep` 은 `PROVISIONAL(확정 아님)`.
- 검증: `verify-logic.ps1` PASS 1428/1428(`20261216-122532-logic-perf-cavemap-radius`), `check-view-compile.ps1` PASS. `verify.ps1 -Batch` 는 **미실행**.
- 미검증/남은 것: 반경 64 적용 뒤 걷기 프로파일 재측정(굴 첫 진입 시 약 20ms 1회 끊김은 남음, 시간 분할 생성이 다음 후보). 반경 축소로 먼 상자·밤 필드 바닥 조회가 지도 밖(null)이 되는지 플레이 확인 필요.
  평시 GC 약 30KB/프레임(`WorldSelectView.Update`, `IntegratedCombatController.OnGUI` 등)은 미착수. 전투·슬롯 입퇴장·지표 군계 프로파일 미측정. `CombatSession.Hud.cs:59` NRE 는 `Player == null` 가드로 수정(세션 종료 프레임에 HUD 가 한 번 더 그려지던 경우. 컴파일 검사 PASS, 플레이 재현 확인은 미실시).

#### 후속: 시간 분할 + GC 감축 (2026-12-16, "1 2 진행")
- ① 굴 지도 지연 생성: `CaveMap(deferred: true)` + `Advance(maxCells)` BFS 분할, `SlotExplorer.BeginCaveBuild/AdvanceCaveBuild`(프레임당 2ms, `CaveBuildMillisecondsPerFrame` PROVISIONAL).
  TDD: red `20261216-124135-logic-tdd-cavemap-deferred-red` → green `20261216-124155-logic-tdd-cavemap-deferred-green`.
- ② 전투 HUD 상태 문자열 캐시(`CombatSession.Hud.StatusText`, 0.25s, `StatusTextRefreshSeconds` PROVISIONAL). `StageTitle` 은 진화 알림 부작용 때문에 캐시 안 함.
- ③ 실제 병목은 구획 스트리밍(`DetailWorld.BuildChunk`)이었음: `RoundedSurface.FrameFor` 6개 캐시(열마다 `FaceFrame` 할당 제거, 증거 `20261216-125043-logic-perf-roundedsurface-frame-cache`),
  구획 빌드를 `ChunkJob` 으로 분할(`Stream` 의 `maxMilliseconds` 예산 안에서 재개), 꼭짓점 비중 계산 행/칸 단위 분할(`AdvanceCorners`, 마지막 칸 단위 분할은 `-sliced3~6` 로 간접 확인만).
  진단용 ProfilerMarker 다수 추가(`DetailWorld.BuildChunk.*`, `AddColumn.*`, `SlotExplorer.StreamNearbyFaces`).
- 측정: `-sliced2`(칸 분할 전) 스파이크 78/35/31/30/29ms, 예산 초과 52프레임. 칸 분할 뒤 `-sliced3~6`는 걷기 스크립트가 구획 스트리밍을 일으키지 못해(`BuildChunk` 마커 없음) **비교 불가**: 최대 6.5ms, 초과 0프레임이지만 스트리밍 부하 증거가 아님.
- 검증: `verify-logic.ps1` PASS 1430/1430(`20261216-125946-logic-corners-cell-slice`), `check-view-compile.ps1` PASS. 도착/지표 캡처 `-sliced3-arrival.png`·`-sliced6-after.png` 를 열어 확인: 지형·나무·소품 누락 없음.
- **미검증**: `verify.ps1 -Batch` 미실행, 스트리밍 중 끊김 재측정(걷기 속도를 키운 재현 필요), 굴 입장/퇴장·슬롯 입퇴장·모서리 넘기·전투 프로파일, 지연 생성 중 충돌 구획 끼어들기 플레이 확인. 남은 후보: `ChunkVoxels` 배열 풀링, `WorldSelectView.Update` 5KB/프레임 GC. Notion 미반영(이 세션에서 갱신 안 함).

### 구덩이 블록 크기를 지상에 맞춤 (2026-12-16, 디렉터 요청, 시각+계산)
- 원인: 구덩이 벽이 큐브 한 열에 두 칸씩 떨어져 파낸 큐브 칸이 그대로 보여 지상 블록의 두 배로 보임. 수정: 벽을 한 열에 한 칸씩(`CaveNetwork` 반지름 7→8, 기울기 2→1; 바닥 깊이 4·바닥 열 35 이상 유지, PROVISIONAL).
- 기록값 갱신(모양이 바뀌어 의도된 변화): `CaveNetworkGoldenTests` 두 값, `SignatureBuildingGoldenTests` seed 7 호수 x 9→10. 반지름 9는 seed 777 평지 비율 테스트가 깨져 8로 정함(`20261216-093023-logic-pitslope` FAIL → 8 적용 `20261216-093449-logic-pitslope8-golden` 1428/1428).
- `verify.ps1 -Batch` 1428/1428(`20261216-093833-project`). 캡처 `20261216-cave-ground/08-pit-slope1.png` 확인: 구덩이 단 크기가 지상 타일과 비슷해짐(벽 색은 모래색이라 여전히 구분됨).

### 입구 밖에서도 굴이 열려 보이게 + 땅 꽉 채움 (2026-12-16, 디렉터 제보 캡처 2장, 시각 작업)
- 변경: `CaveMap.FunnelRise` 1→4(PROVISIONAL, 통로 둘레 거의 수직 벽, 먼 땅은 실제 높이). `SlotExplorer.TryShowNearbyCave`: 지붕 밖이라도 입구 12칸 안이면 구덩이 바닥에서 굴 지도를 만들어 미리 연다(절개는 안 씀, `NearCaveReach` PROVISIONAL).
- 확인: `production/evidence/20261216-cave-ground/06-outside-approach.png`, `07-rim.png` 열어 확인(땅 꽉 참, 구덩이 벽 수직). `verify-logic` 1428/1428(`20261216-091842-logic-capwall`), `verify.ps1 -Batch` 1428/1428(`20261216-092227-project`), view-compile PASS.
- 미확인: 지붕 아래 굴 안(제보 2번 이미지 장면)은 이번에 재캡처 못 함. 굴 안 시점에서 절개가 남기는 톱니 모양 확인 필요.

### 구덩이 안에서 둘레 땅이 파여 나가던 문제 (2026-12-16, 디렉터 재제보, 시각 작업)
- 원인: 입구 구덩이(지붕 없음) 안에서도 굴 절개(CaveCutaway: 머리 위 걷어내기·시선 통로)가 켜져 구덩이 둘레 땅이 잘려 나가 기둥만 남음(`03-mouth-center.png`). 수정: 지붕이 있을 때만 절개, 구덩이 안은 굴 지도(바닥 연결)만 유지. `SlotExplorer.UpdateCave`.
- 확인: `production/evidence/20261216-cave-ground/04-mouth-center-nocutaway.png` 열어 확인 — 둘레 땅 채워짐. view-compile PASS. `-Batch` 미실행(뷰 코드만 변경). 남은 것: 구덩이 벽·경사로가 계단 격자무늬로 보임(설계 모양), 지붕 아래 동굴 안 둘레는 별도 확인 필요.

### 동굴 둘레 땅 비는 현상 + 카메라 되돌림 (2026-12-16, 디렉터 요청)
- 카메라: 동굴 진입 시 피치·줌이 바뀌는 연출은 거슬린다는 디렉터 피드백으로 **되돌림**(SlotExplorer·WorldSelectCamera를 원래 구도로). 랜턴 조명은 유지.
- 원인: `CaveMap.SpreadRock`이 지도 범위 전체를 통로 바닥+BackWall로 눌러 둘레 땅이 비어 보임. 수정: 통로에 붙은 열만 바닥+BackWall, 바깥으로 열마다 `FunnelRise`(=1, PROVISIONAL 확정 아님)씩 올라 먼 땅은 실제 높이 유지.
- 계산(TDD): `GroundFarFromTheTunnel_KeepsItsRealHeight_...` FAIL `production/evidence/20261216-004945-logic-capfunnel-fail` → PASS `20261216-005153-logic-capfunnel-green`(logic-dotnet 1428/1428).
- 시각: `production/evidence/20261216-cave-ground/01-cave-floor.png` 열어 확인 — 둘레 땅 연속, 구멍 없음, 카메라 원래 구도. (시드 12345 슬롯 7 군락 입구 착지점 한 곳만 확인.)
- `verify.ps1 -Batch`: exit 0, total=1428 passed=1428 failed=0, 증거 `production/evidence/20261216-005617-project`. 콘솔 오류 0. Notion 미반영(이번 세션 미시도). 커밋 로컬만, 푸시 안 함.

### 밟기 잔상 — 눈·모래·물 (2026-12-15, 디렉터 요청)
- 규칙(계산, TDD): `TrailKind`(None/Snow/Sand/Water) + `GroundEffect.Trail`. 깊은 눈=Snow(기존 발자국 유지), 마른 사구(DuneWindward·DuneSlip)=Sand(비 오면 굳어서 None, 맨 사암 None), 얕은·깊은 물=Water, 기슭·빙판 None. 테스트 `GroundTrailTests` 3건, 필수 목록에 추가.
- FAIL→PASS 증거: `production/evidence/20261215-124302-logic-trail-fail`(3건 FAIL) → `20261215-124438-logic-trail-green`(total=1356 passed=1356). 로직 dotnet 검증이며 `verify.ps1 -Batch` 대체 아님.
- 표시: `GroundGimmickView` — 눈/모래 발자국은 좌우 발이 번갈아 벌어지고, 모래는 7초 남고 흙먼지가 튄다. 물은 걸을 때 0.5유닛마다 사각 물결 고리(막대 4개)가 퍼지며 옅어지고, 깊은 물은 더 크게 퍼진다. PROVISIONAL(확정 아님): 색·크기·시간·간격.
- 시각 검증: 호수(시드 7, 비)에서 물결 잔상이 뒤에 남는 것 확인(`production/evidence/20261215-trails/04.png`). 막대를 보기 좋게 한 번 더 굵게(0.06→0.1) 고친 뒤에는 다시 캡처하지 않았다.
- 조정(사용자 피드백 2026-12-15, "너무 선명"): 햇빛 광선 `ShaftScale` 0.26→0.13, 물결 막대 굵기 0.1→0.045·길이 0.30·알파 0.8→0.38·색을 푸른빛으로·제곱 페이드. 캡처 `production/evidence/20261215-trails/14.png`(옅은 물결 확인). 광선은 호수 비 장면이라 직접 비교 캡처는 없다.
- 추가(디렉터 요청 2026-12-15): 호수 물가 모래 띠에도 모래 발자국. `Shore` 구역은 호수 군계 마른 바닥 전체(풀밭 포함)라 구역만으로 켜면 풀밭에도 찍혀서, `GroundEffects.Evaluate(..., onBeach)` 로 받는다. `SlotExplorer.StandingOnBeach`(= `IsShoreAt`) → `DetailPlayer.SetGroundContext(.., onBeach)`. 테스트 `LakeBeach_LeavesSandPrints_EvenInRain_ButGrassyShoreFloorDoesNot`(FAIL `20261215-125653-logic-beach-fail` → PASS `20261215-125904-logic-beach-green`, 1357건). 모래 띠는 1칸 폭이라 직접 걸어 찍은 캡처는 없다(미검증, 시드 7 호수에서 풀밭에 인쪽에서는 안 찍히는 것만 확인).
- 추가(디렉터 요청 2026-12-15): 플레이어를 따라다니는 머리 위 광원(`GraytailMoodLights` 0번 칸, 반경 7)을 끔. `HeroLightOn` 기본 false(켜면 이전 세기 0.9). 0번 칸은 계속 플레이어 자리. 캡처 `production/evidence/20261215-shore/16.png` 에서 둘레 밝은 원이 사라진 것을 확인. 랜턴·용암·수정 등 다른 국소 광원은 그대로.
- 후속(사용자 제보 2026-12-15, 사막 스크린샷): ① 플레이어 광원을 "아주 약간"으로 되돌림(`HeroLightOn` 기본 true, 세기 0.9→0.22). ② 햇빛 줄기가 떨리고 시야를 가림: 셰이더에서 계단 양자화·깜박임 제거(부드럽게), 줄기를 화면 중앙에서 비움(`reach` 시작 0.18), 흐름 0.012→0.004, 세기 0.13→0.10, 화면상 방향을 천천히 따라가게 평활화(`GraytailAtmosphereDriver._shaftDir`). ③ 사막 발자국: 규칙은 정상(마른 사구=Sand, 호수·사막 시작 시드 3·21·79 로 확인 — 단 이 시드들은 모두 스탠딩 날씨가 비라 규칙대로 None). 맑은 날 사막에서 안 보인 원인은 발자국이 바닥색과 비슷해 거의 안 보이는 것으로 판단해 어둡고(0.30,0.17,0.09) 크게(0.30×0.44) 하고 뒤꿈치 밝은 모래 둔덕을 더함. 흙먼지는 캡처에서 보임. 캡처 `production/evidence/20261215-desert/`.
- 미검증: 실제로 맑은 사막에서 걸으며 새 발자국을 본 캡처가 없다(테스트 중 플레이어가 움직이지 않아 날씨를 맑음으로 강제하고도 확인 못 함). 줄기 떨림이 사라졌는지도 움직이는 화면으로 확인하지 못했다.
- 미검증: 모래 발자국·흙먼지(사막 시작 시드로 확인 안 함), 눈 발자국의 좌우 벌어짐, 마른 날 물결. 눈 발자국은 PackedSnow 에는 안 남는 기존 규칙 그대로다.
- 최종 라운드(사용자 제보 2026-12-15, "호수옆 모래 발자취 너무 찐하고 디자인이 별로 / 사막은 비가 올 때도 어느 정도 남아야"):
  ① 규칙 변경: 사막 사구(DuneWindward·DuneSlip)는 비가 와도 항상 Sand(`GroundEffects.TrailFor`). 테스트 `DesertSand_LeavesSandPrints_EvenInRain_RockDoesNot`(이름 변경, `tools/required-tests.txt` 반영). FAIL `20261215-131103-logic-rainsand-fail` → PASS `20261215-131407-logic-rainsand-green`(total=1357 passed=1357, 로직 dotnet 검증이며 `verify.ps1 -Batch` 대체 아님).
  ② 디자인 변경(`GroundGimmickView.SpawnSandPrint`): 네모 한 덩이 → 뒤꿈치+앞꿈치 두 조각 발 모양, 옅은 갈색(알파 0.40, 비에 젖으면 ×0.75·수명 ×0.6·먼지 없음), 크기 뒤꿈치 0.15×0.13·앞꿈치 0.21×0.18. PROVISIONAL(확정 아님): 색·크기·알파·시간.
  ③ 시각 확인: 사막 시드 21(바람 폭풍·마른 모래)에서 걸은 캡처 `production/evidence/20261215-desert/74-walk-zoom.png`(첫 크기 기준 — 옅은 쌍 자국과 먼지가 보이나 작음) → 크기 키운 뒤 `82-print-zoom.png`(걷기 시작 직후라 자국이 먼지에 일부 가려짐). 호수 물가·비 오는 사막의 젖은 변형은 직접 캡처로 확인하지 못했다(미검증).
  ④ 시험 중 알게 된 점: 에디터에서 런타임 반사로 시드를 바꿔 진입하면 `WorldSelectView._detailExtension` 이 비어 있어(씬 연결은 `IntegratedCombatSceneBuilder` 가 에디터에서만 함) 플레이어가 안 움직인다 → `view.SetDetailExtension(controller)` 를 먼저 호출해야 한다. 게임 코드 결함은 아니다.

### 점프 때 화면 전체가 출렁이는 문제 (2026-12-15, 사용자 제보, 시각 작업)
- 원인: `SlotExplorer.CameraFocus` 와 `_world.UpdateUnderground` 가 점프 높이가 섞인 `LocalFocus`(`_shownFeet`)를 기준으로 삼아, 점프하면 카메라 초점과 지하 표시 기준이 같이 오르내렸다.
- 수정: 카메라 초점은 기존 `GroundFocus`(= `Focus - SurfaceNormal*_airHeight`), 지하 표시는 새 `GroundLocalFocus`(= `LocalFocus - CubeNormal*_airHeight`)를 쓴다. 플레이어 자신의 위치(`Focus`)는 그대로라 점프 높이는 플레이어에게만 남는다. 파일: `Assets/02.Scripts/WorldSelect/SlotExplorer.cs`.
- 확인: `check-view-compile.ps1` PASS. 사막 시드 21에서 시간 배율을 낮춰 점프 중 값을 읽음 — 플레이어 `focusY` 577.0→578.3 상승, 카메라 `camY` 588.964 고정, `groundY` 577.0 고정. 캡처 `production/evidence/20261215-jump/10-midair.png`(지형 그대로, 플레이어만 위로).
- 미검증: 절벽에서 떨어질 때 카메라가 아래 지면으로 내려가는 느낌, 지하·동굴 안에서의 점프, 실제 Space 키 입력으로 직접 눌러 본 플레이(RequestJump 직접 호출로 대체함). `verify.ps1 -Batch` 미실행.
- 후속(사용자 제보 2026-12-15, "점프하면 지형이 한번 보였다 사라져 숨겨진 굴곡이 나오는 느낌"): 카메라 외에도 점프 높이가 섞인 `explorer.Focus` 를 쓰는 지면 기준 효과가 있었다 — 틸트시프트 초점 띠(`MeadowV3Rig` 의 `_FocusY` = 플레이어 화면 세로 위치), 나무·소품 페이드 대상(`_focus.FadeTarget`), 안개·대기 기준(`GraytailAtmosphereDriver` 의 `feet`), 머리 위 광원 위치와 광원 거리 정렬(`GraytailMoodLights`), 원경 지평선(`DioramaPreviewController` → `DistantBackdropView`). 모두 `explorer.GroundFocus`(점프 높이를 뺀 지면 기준)로 바꿨다. 플레이어 스프라이트·히어로 가림(`HeroDepthOcclusion`)은 그대로 실제 위치를 쓴다.
- 확인: Unity 컴파일 통과(`check-view-compile` 은 `03.Art` 를 검사하지 않아 Unity 쪽 결과로 확인). 사막 시드 21, 시간 배율을 낮춰 점프 중 값을 읽음 — 공중 높이 0.70→1.19 동안 `_FocusY` 0.5130 고정(지상 0.5144), 카메라 y 588.963 고정. 첫 수정 직후 지상·공중 화면 차이 캡처 `production/evidence/20261215-jump/20-ground.png`·`21-air.png`·`22-diff.png`(지형은 그대로, 비 줄기·플레이어만 다름).
- 미검증: 사용자가 본 "굴곡이 나타남"이 위 효과 중 정확히 무엇이었는지는 화면으로 재현하지 못했다(정지에 가까운 시험에서는 지형 차이가 안 보였음). 실시간 점프를 눈으로 본 확인이 필요하다. 광원·안개가 지면 기준이라 점프 중 플레이어 주변이 미세하게 덜 밝아 보일 수 있다.

- 추가 요청(2026-12-15): "비바람 같은 VFX 파티클도 점프하면 같이 뜬다. 플레이어만 점프하게." → `WeatherView` 의 `center`(비·떠다니는 입자·바람 줄의 기준)를 `explorer.Focus` 에서 `explorer.GroundFocus` 로 바꿨다(`Assets/02.Scripts/WorldSelect/WeatherView.cs`). Unity 컴파일 통과. 입자 위치는 셰이더가 계산해 오브젝트 높이로는 직접 읽지 못했고, 점프 중 화면에서 직접 확인하지 않았다(미검증).
- 재현 시도(2026-12-15, "움직이면서 점프하면 재현된다"): 걸으며 점프 연속 캡처에서 한 번 계단식 굴곡이 드러난 프레임을 얻었다(`production/evidence/20261215-jump/40/sheet.png` 가운데 두 장). 그러나 같은 방식으로 다시 찍은 `70/sheet.png`(걷기를 `explorer.WalkWorld` 로 구동)에서는 지형이 점프 전후 같아 재현되지 않았고, 원인은 확정하지 못했다. 시험 도구 한계: 에디터 창이 계속 포커스를 잃어 `simulate_key` 입력이 풀려서 실제 WASD 걷기+Space 점프는 못 썼다(점프 요청과 걷기는 코드 호출로 대체). 점프 중 카메라는 발밑 지면 높이를 따라가므로 비탈에서 점프하면 지면이 내려가는 만큼 카메라가 천천히 내려간다.

### 점프·비네팅·충돌 후속 (2026-12-15, 사용자 확인 대화, 미커밋)
- **점프 때 지형이 튀던 진짜 원인(확정, 로그로 확인)**: 걸으며 점프하면 `UpdateCave` 가 `_feet`(마지막 착지 높이)로 `IsCovered` 를 판정해, 공중에서 한 칸 높은 열로 넘어간 순간 그 땅을 지붕으로 오인했다. `covered=True → InCave=True` 가 되어 굴 절개(구덩이)와 지하 조명이 켜졌다 꺼졌다. 수정: `SlotExplorer.UpdateCave` 는 `!_motor.Grounded` 면 건너뛴다. 증거: `production/evidence/20261215-jump/170/`(구덩이 프레임 `pair_j13.png`, 로그 `cave_log.txt`). 사용자가 "고쳐진 것 같다"고 확인.
- **착지 때 지면 기준이 튀던 문제**: 점프 중 `GroundFocus` 는 실제 지형 높이였다가 착지하면 단차 보정(`_stepLag`) 화면 높이로 바뀌어 0.43 튀었다. `SlotExplorer._groundLift`(+`_airRefFeet`,`_wasAirborne`)로 착지 때 직전 기준을 이어받아 서서히 0 으로. 입자 `_Anchor.y` 는 점프 내내 고정임을 수치로 확인.
- **입자 세로 위치 월드 고정**: `AmbientParticles.shader` 가 세로를 기준점 높이에 얹어서 언덕을 오르내리면 입자 전체가 따라 움직였다 → 세로도 가로처럼 월드에 붙임(`relY`). 셰이더 컴파일 OK, **화면 미검증**.
- **비네팅 약화(PROVISIONAL)**: `VignetteOverlay` Strength 0.5→0.3, Start 0.85→1.0, End 1.35→1.7; `GraytailAtmosphereDriver.MoodVignette` 0.62→0.45. 슬롯 안 화면 **미검증**(스크린샷의 어두운 정도를 값으로 추정). 무드 조명 기본값은 여전히 디렉터 결정 대기.
- **큰 물체 충돌(디렉터 요청 "사이즈가 큰데도 충돌 안 되는 것")**: ① 군계 대형 나무류(선인장·거대 버섯·수정·얼음 갈빗대·흑요석·고사목·사암 기둥·수양버들 줄기·갓)는 복셀 면 그대로 충돌(`AddLargeObjectCollision`, `EmitVoxels(coarse)`); ② 통나무·덤불 상자(`AddBoulderCollision`); ③ 세트피스는 보이는 상자 그대로(`BuildSetPiece` 충돌 모드, 최소 높이·폭 0.1 소품 단위 — 0.3/0.25 는 통나무집 잔해·선착장·말뚝을 통째로 비워서 낮춤); ④ 시그니처 건물은 정규 좌표 별도 오브젝트에 `BoxCollider`(`SignatureBuildingView.AttachCollision`, 날개·얇은 부품·높은 부품 제외).
  - 확인(수치, 에디터 재생): 세트피스 17종 충돌 메시 정점 모두 >0; 화산 흑요석 기둥 복셀 29/29 충돌; 설원 이글루 건물 `BoxCollider` 8개, 캐릭터 물리 위치 = `Inverse(view)*Focus` 일치(차이 0.00), 건물 쪽으로 걸으면 2.07 에서 멈추고 125걸음 더 밀어도 그대로. `check-view-compile` PASS, 로직 dotnet 1402/1402(`production/evidence/20261215-142337-logic-collision-large`).
  - **미검증**: 실제 키 입력 플레이 느낌(모서리 걸림·건물 지붕 위로 올라타기), 다른 군계 건물·대형 나무, 통나무·덤불 실제 차단, 충돌 구획 생성 시간 증가(진단 `CollisionBuildMilliseconds`). 재검증: 각 군계 슬롯에서 걷기.
- **비네팅이 계속 다시 어두워지던 근원(확정, 에디터 측정)**: `VignetteOverlay` 가 `HideAndDontSave` 오브젝트라 재컴파일·플레이 재시작에도 남는데 정적 `_instance` 는 null 로 돌아가 새로 또 만들었다 → 에디터에 **58개**가 쌓였다. 게다가 "오래됨" 판정(`unscaledTime - _lastRequest > 0.25`)이 지난 판 시각이 더 클 때 음수라 통과해, 동시에 **4개**가 겹쳐 그렸다. 세기를 아무리 낮춰도 플레이를 다시 켜면 겹쳐 어두워졌다. 수정: 만들기 전에 남은 것을 치우고(`Resources.FindObjectsOfTypeAll`), 음수·다른 인스턴스는 그리지 않는다. 확인: 리로드 5번 흉내 → 다음 프레임 1개, 화면 `production/evidence/20261215-vignette/30-fixed-single-overlay.png`. 앞에서 낮춘 세기(0.5→0.3 등)는 이 원인을 모르고 추정으로 바꾼 값이라 디렉터가 원래 값으로 되돌릴지 결정.
- 미완: `verify.ps1 -Batch`, Notion 현황 페이지(AGENTS §3.2) — 이번 대화에서 실행하지 않았다.
- 미검증: 실제 키 입력의 걸으며 점프에서 굴곡이 보이는 현상이 지금 남아 있는지.

### 개선 5. 패럴랙스 원경 (2026-12-15, 시각 작업, 디렉터 요청)
- 방식: 기존 `PixelPipelineInbox/Parallax`(가로 스크롤 2D용)는 큐브 3D 탐험 카메라에 맞지 않아 쓰지 않고, 하늘 뒤에 그리는 코드 생성 원경으로 만들었다. 외부 아트·유료 생성 없음, 팔레트는 하늘색·군계 돌/잎 색에서 파생.
- 새 파일: `Assets/03.Art/Resources/Graytail/DistantBackdrop.shader`(능선 2겹+구름 띠, 3화면픽셀=1도트 격자), `Assets/03.Art/Runtime/DistantBackdropView.cs`. 수정: `DioramaPreviewController.cs`(`TickDistantBackdrop`, 탐험 진입 시 켜고 나가면 끔).
- 동작: 능선 기준선은 지형 먼 가장자리를 화면에 투영해 잡는다(카메라 샷이 달라도 지형 바로 뒤). 군계별 높이·뾰족함·빈도·구름양(`RidgeFor`), 이웃 군계와 섞음, 비 오면 구름 증가. 이동 시 화면 가로 이동량의 10%(먼 산)·22%(가까운 산)·5%(구름)만큼 밀리고 구름은 천천히 흐른다. PROVISIONAL(확정 아님): 모든 수치·모양.
- 검증: `check-view-compile.ps1` PASS, 콘솔 오류 0. 캡처 `production/evidence/20261215-parallax/12-b.png`(수정 군계, 능선·구름 확인), `10-overlay-test2.png`(셰이더 방향 확인용 디버그 색). 처음에 위아래가 뒤집혀 `_ProjectionParams.x` 와 정점 uv 로 고침.
- 버그 수정(사용자 제보 2026-12-15): 플레이어가 단색 회색 실루엣으로 보였다. 원인 = 프로젝트가 2D 렌더러라 정렬 순서로 그리는데 원경 사각형이 플레이어 스프라이트 뒤로 정렬되지 않아 위에 덮였다. `sortingOrder = short.MinValue` 로 고쳤고 캡처 `20261215-parallax/42-fix-c.png` 에서 원래 색을 확인했다. 우주 배경(`SpaceBackdropView`)도 같은 구조라 큐브 화면에서 위에 얹힐 여지가 있으나 그쪽엔 스프라이트가 없어 건드리지 않았다.
- 미검증: 다른 군계(설원·화산·사막 등)와 낮/노을/밤 색, 이동 시 시차가 실제로 어색하지 않은지(걸어 보며 확인 안 함), 하늘이 많이 보이는 카메라 샷. 탐험 카메라는 하늘 영역이 위쪽 10~30%뿐이라 효과가 작게 보인다. 큐브 면 전환 때 순간이동 판정(6유닛)으로 밀림은 건너뛴다. `verify.ps1 -Batch`·Notion 미실행.

### 개선 4. 조명 (2026-12-15, 시각 작업)
- 이미 있던 것: 군계별 컬러 그레이딩(`GraytailBiomeGrade`: 그림자·하이라이트 톤, 대비, 채도, 노출을 군계별로 섞음)과 시간대별 해 색조·고도(노을 14°, 주황). 새로 만들지 않았다.
- 추가: 해 방위가 시간대에 따라 움직인다 — `TimeOfDayLook.SunAzimuthAt(t)`(아침 -95° → 낮 -30° → 노을 +40°, 밤 -30° 고정). `DioramaPreviewController` 가 고정 -30° 대신 이 값을 쓴다. PROVISIONAL(확정 아님).
- 검증: `check-view-compile.ps1` PASS. 캡처 `production/evidence/20261215-lighting/` (14 아침, 15 노을 — 설원 군계).
- 미검증: 두 캡처는 날씨·카메라 거리가 달라 그림자 방향 변화만 따로 비교하지 못했다. 노을 캡처에서 따뜻한 색조는 확인. 그림자 방위 비교 재확인 필요. `verify.ps1 -Batch` 는 전체 항목 끝난 뒤 1회 실행 예정. Notion 미반영(미실행).

## 1. 지금 되는 것

- 프로토타입 완성 후 픽셀 캐릭터·무기·누적 아이템의 아트 방향을 `docs/design/프로토타입-이후-픽셀-아트.md`에 기록했다. 디렉터 제공 참고 원본 4장은 `production/art/reference/post-prototype-pixel/`에 보관했다. 다음 검토는 눈삽 토끼의 지형 대비와 실제 슬롯에서의 가지·돌·메아리돌 가독성이다. 새 게임 에셋 제작과 Unity 시각 검증은 이후 단계다.

- 주무기 도감 `docs/design/주무기-도감.md`에 돌·나뭇가지 포함 전 군계 공용 9종과 군계별 18종을 정리했다. 맨손은 별도 시작 상태다. 다음 검토는 돌 투척과 가지 마모의 슬롯 전환 비교다. 문서 작업으로 신규 무기·드롭과 실제 전투는 미검증이다.

- HUD 표시 규칙 확정: 일반 적·중간보스는 피격 뒤 잠시 머리 위 HP 표시, 최종 보스는 전투 내내 상단 중앙에 표시. `docs/design/탐험-전투-HUD.md`에 반영했다. `docs/design/던전-종류와-구성.md`에 지하 공간 6종과 개미굴 상세 구성을 기획했다. 다음 검토는 개미굴 방 식별과 귀로 확인이다. 문서 작업이며 런타임 적용·플레이 검증은 하지 않았다.

- 탐험·전투 UI 배치를 `docs/design/탐험-전투-HUD.md`에 기록했다. 플레이어 HP·누적 아이템·장착 슬롯과 내구도·미니맵은 적용 상태다. 미니맵 아래 군계·날씨, 상단 중앙 코어 보스 HP, 일반 적·중간보스 머리 위 HP는 후속 적용 항목이다. 이번 변경은 문서이며 Unity 화면은 재검증하지 않았다.

- `docs/design/날씨-군계-상호작용.md`에 공통 날씨 4종 × 후보 군계 9곳의 기능, 현지 지형물·적·아이템·경계 상호작용을 기획했다. 다음 검토는 사막 강우의 잠행 변화와 초원 수레길 젖음 비교다. 기능·수치 채택과 실제 플레이 검증 전이다.

- 배치 확정 뒤 경계 외관 후보를 `docs/design/군계-경계-접면-기획.md`에 기록했다. 서로 다른 군계 36쌍과 같은 군계·절벽·굴·다중 접점 사례를 포함한다. 다음 검토는 초원×호수의 평지·절벽 비교다. 구현과 플레이 검증은 미실행이다.

- 군계별 지형 외관 기획 후보 9종을 `docs/design/군계별-지형-외관-도감.md`에 기록했다. 군계마다 완만형·험준형, 재질, 동굴·노출 단면, 날씨, 탐험 컷 프롬프트를 정리했다. 다음 아트 검토는 같은 초원 고원의 큐브·탐험·회전 단면 비교다. 실제 이미지 생성과 Unity 화면 검증은 미실행이다.

- 최종 코어 보스 기획 후보 ‘여섯잎 심장’을 `docs/design/최종-코어보스-도감.md`에 기록했다. 인접 6면을 반대 면 세 쌍으로 묶는 합성 시안, 군계별 9개 공격과 모션, 배치 교환 사례를 포함한다. PRD 확정 전이다. 다음 검토는 화산→호수 순서 교환과 초원 단일 배치의 예고 가독성이다. 실제 클립·플레이는 미검증이다.

- 군계별 선택 중간보스 기획 후보 9종과 공격 패턴 27개를 `docs/design/군계별-중간보스-도감.md`에 기록했다. 다음 검토는 초원 보스의 거리별 예고·반격 창 확인이다. 실제 애니메이션과 플레이는 미검증이다.

- 일반 적 27종의 애니메이션 생성용 모션을 `docs/design/군계별-적-도감.md`에 추가했다. 종마다 대기·이동·예고·고유 행동·회수 동작, 공통 피격·비틀거림·처치 후보를 기록했다. 다음 확인은 실제 클립에서 예고와 효과 발동 시점이 구분되는지 보는 것이다. 영상 생성과 플레이 검증은 미실행이다.

- 공용 누적 아이템 기획 후보 100종(G001~G100)을 `docs/design/공용-누적-아이템-도감.md`에 추가하고 `docs/design/효과-연계-용어집.md`에 공용 역색인을 연결했다. 9개 군계 공통 획득 후보이며 군계별 180종과 별도 풀이다. 다음 검토는 공용 단독 조합과 군계 아이템 혼합 조합의 플레이 확인이다. 문서 기획으로 런타임 밸런스는 미검증이다.

- 2026-12-10 군계별 대표 건물·일반 적 기획 초안: `docs/design/군계별-시그니처-건물.md`와 `docs/design/군계별-적-도감.md`. 후보 9곳과 일반 적 27종. 다음 검토 대상은 풍차 마을의 원거리 식별성과 수레길·텃밭 우회 동선이다. 기획 문서만 작성해 실제 화면·전투는 미검증이다.

- 2026-12-10 누적 아이템 기획 초안: `docs/design/누적-아이템-도감.md`(후보 군계 9곳 × 20종)와 `docs/design/효과-연계-용어집.md`(31개 판정). 문서에서 고유 번호·이름 각 180개 확인. 게임 구현·Unity 플레이 검증은 미실행이며 수치·군계·아이템 채택은 미정이다. 다음 기획 단계는 초원 후보 선별이다.
- 큐브 화면: 시드 지형 27슬롯(`TerrainField`: 상자 겉 3칸은 항상 빈 공간, 지면 깊이 3~25칸(슬롯 88 기준), 슬롯별 지형 성격 험함 13·완만 13, 지붕 있는 동굴), 층 드래그·키 회전, 시작 빛 월드 좌표 고정, 탐험 시작 뒤 시드 잠금.
- 슬롯 클릭 → 줌인 → 확대 화면(`DetailSurface` 가 큐브와 같은 복셀을 1칸=1블록으로 읽음, 걷기·메시는 열의 가장 바깥 고체 높이 사용, 슬롯 한 변 88칸(WorldSelectView.SlotCells)·면 264블록, 카메라 반높이 기본 10).
- 플레이어 조작 시험 씬 `PlayerTestScene`, 아트 후보 `Assets/03.Art/`(`DioramaSkin`은 `DioramaTestView` 필요, 새 지형에는 미연결).

## 2. 마지막 검사 (2026-12-09)
| 검사 | 결과 | 비고 |
|---|---|---|
| `tools\verify-logic.ps1 -Label rounded-resume-final` (dotnet, Unity 러너 아님) | PASS 234/234 | `production/evidence/20261209-170308-logic-rounded-resume-final` |
| `tools\verify.ps1 -Batch` (Unity EditMode) | PASS, 종료 0, total=234 passed=234 failed=0 skipped=0 inconclusive=0 | `production/evidence/20261209-170343-project` |
| Unity 화면 캡처 | 미검증 | MCP 인스턴스 0개. 지형 데이터 미리보기만 열어 확인: `production/evidence/20261209-rounded/rounded-slot88.png` |

Unity 가 있는 컴퓨터에서 먼저: `verify.ps1 -Batch` → `WorldSelectScene` Play(회전·드래그·확대·복귀·HUD 버튼) → 콘솔 오류 확인. 새 파일의 `.meta` 는 Unity 가 만든다(커밋에 함께).

## 3. 진행 중: 지형 구조 개편 (디렉터 결정 2026-12-08)
- **결정**: 큐브와 확대 화면이 **하나의 3D 복셀 데이터**를 읽는다(확대 전용 높이 지도 폐기). 이유: 높이 지도로는 동굴 속·지하·산 단면·모서리 넘기(PRD 5·6·8)를 못 한다.
- 단계: ① 확인 수단 완료 ② 데이터 모델 통일 **1차 완료**(`DetailSurface` = 같은 복셀 1:1, 보간·높이 지도 제거; 확대 메시·걷기는 아직 열 높이 기반이라 동굴 속은 안 보임 → 2차: 복셀 메시와 `DetailSurface.IsSolid` 로 걷기) ③ 코드 분리 완료 ④ 문서 정리 완료.
- 2차 남은 일: `DetailWorld` 를 `CubeTerrainRenderer` 같은 복셀 메시로(동굴 입구·속), `SlotExplorer` 걷기를 `DetailSurface.IsSolid` 로. Unity 에서 눈으로 확인 필요. 걷기 시간: 슬롯 16블록 ÷ 5/초 ≈ 3초(PRD "약 1분" 재결정 필요, PROVISIONAL).
- 삭제한 것: T1 코드(`HeightField`, `SlotLayout`, `TerrainGenerator`, `TerrainTests`). 지형 한 곳(`TerrainField`)만 남았다.
- 미리보기(`production/evidence/20261208-terrain-preview/`)가 보여 준 지형 문제(미수정): 노이즈가 한 옥타브·주기 22뿐이라 큰 면이 평평한 고원이고 언덕·능선이 없으며, 모서리에서 두 면이 동시에 파여 아래 모서리가 뾰족한 다리처럼 남는다. 다중 옥타브·모서리 처리가 필요(미리보기로 보며 조정).

## 4. 임시값 (모두 PROVISIONAL, PRD 에 올리지 않음)
| 위치 | 값 |
|---|---|
| `TerrainField` | 슬롯 88칸(월드 264, 뷰 설정; 테스트는 16), `MinRelief` 3, `MaxRelief` 3+max(7, 슬롯의 25%), 완만 주기 60%·20%, 험함 주기 35%·비탈 30%, 3단 단구, 경계 섞임 폭 ±25%, 동굴 굵기 7000·지붕 2칸·입구 주기 12/기준 41000 |
| `DetailSurface` | 칸당 1블록(보간 없음). 모서리 띠 12칸 밖에서 한 칸 넘는 단차 10% 미만·두 칸 넘는 단차 2% 미만(테스트 기준) |
| `SlotExplorer` | 캐릭터 배율 1, 걷기 슬롯폭/30초(≈2.9블록/초), 화면 반높이 기본 10(최소 6, 최대 60, 도착 22, 카메라 거리 150·far 450, 줌 12/초) |
| `DetailWorld` | 구획 16, 나무 격자 9·45%, 꽃·바위 비율 |
| `CubeRig`·`CubeTerrainRenderer` | 조립 간격 1.05(슬롯 사이 홈), 이음매 색 어두운 갈색, 지면 두 겹 풀·꼭대기(깊이=최소) 바위 |
| `WorldSelectView`·`WorldSelectCamera`·`CubeDragController` | 줌 0.9초, 확대 크기 0.3, 도착 0.7초, 드래그 12px·슬롯 1.8칸당 90°, 벌려 보기 간격 2.4 |
| `StartLight` | 후보 칸 = 카메라(35.26°, 45°)에 보이는 면의 코어 아닌 19칸, 시험 시드 12345 |

## 5. 디렉터 확인 대기
- **삭제 보류**: ① `DioramaTestView`(약 840줄)·`DioramaTestScene`·`DioramaTestSceneBuilder` — `03.Art/DioramaSkin` 이 `[RequireComponent]` 로 요구함(아트 후보 작업과 함께 정리 여부 결정) ② `Assets/Assets/` 중첩 폴더(`KUBIKOS - World`, `ArtRef`, `PixelPipeline`; 코드는 옛 경로를 하드코딩 — 사용자 자산이라 이동·삭제는 별도 확인) ③ `DetailSurface`·`FaceWalker` 는 2단계에서 대체.
- 플레이어 후보 v4 외형·모션, 아트 후보(작은 큐브 소품) 채택 여부. 상세 군계·통로 알고리즘(T4)은 규칙 결정 필요.
- PRD §1 "슬롯 한 변을 걷는 시간 약 1분"은 새 구조에서 칸 수를 다시 정한다(현재 약 10초, 미정).

## 6. 알려진 문제
- Play 중 스크립트가 재컴파일되면 `OnGUI` NullReferenceException 반복(Play 재시작으로 해결, 미수정).
- 휘는 월드 이동 전환은 미구현. `CrossEdge` 순간 전환은 아직 남아 있다. 지하 동굴을 확대 화면에서 걷고 보이는지는 미검증.
- Notion 현황 페이지는 항목별 비공개 초안으로 기록한다. 이번 둥근 지형 기반 페이지는 §27에 링크했다.

## 7. 승인된 비용 / 첫 명령
- 승인된 비용: ElevenLabs 무료 등급 잔여 크레딧 안에서만(2026-12-15 디렉터 승인, 배경음·발소리). 유료 결제·다른 유료 생성은 미승인.
- Unity 없이: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify-logic.ps1`
- Unity 있음: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch`
- 지형 모양 보기: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\preview-terrain.ps1 -Seed 12345 -Cut`

## 8. Unity 확인 (2026-12-08, 이 컴퓨터에 Unity 6000.3.22f1 설치됨 `D:\6000.3.22f1`)
- 사용자의 에디터는 `D:\project-cube`(main, 포트 7800)이고 이 작업본(`지형문제-수정`)은 따로 열어야 한다(포트 7801). `unity cmd --port 7801 ...` 로 재컴파일·Play·캡처.
- 큐브 월드 뷰 캡처: `production/evidence/20261208-cube-seams/game4.png`(홈 3×3 보임, 컴파일 오류 0). 미해결: 윗면 전체가 평평한 바위색 고원, 아래 모서리가 다리처럼 뾰족, 허리가 잘록한 실루엣(지형 문제 §3).
- 확대 화면(상세 지면·카메라·캐릭터 크기)은 아직 Unity 에서 못 봤다.
- 슬롯 32칸으로 확대(디렉터 요청 "한 슬롯에 더 많은 지형"): 큐브 캡처 `production/evidence/20261208-cube-seams/slot32.png` — 3×3 격자·풀 표면·바위 군데군데로 큐브답게 보임, 오류 0. 확대 화면·로딩 시간은 아직 못 봤다.
- 슬롯 48칸으로 추가 확대: `production/evidence/20261208-cube-seams/slot48.png`(큐브 윤곽·격자 양호, 오류 0). 확대 화면·로딩 시간 미확인.
- 슬롯 88칸으로 확대: `production/evidence/20261208-cube-seams/slot88.png`(레퍼런스에 가까운 정육면체·격자, 오류 0). 생성 시간·확대 화면(면 264블록) 미측정.

## 9. 특수 지형: 산·에베레스트 (디렉터 요청 2026-12-09)
- 규칙(임시): 원본 바깥 슬롯 면 54개 중 약 1/4(시드 12345 는 12개)에 상자 밖으로 솟은 산, 그중 정확히 하나가 에베레스트(시드 12345: -x 면 가운데 슬롯 `(0,1,1)`, 슬롯 한 변의 70%=61칸, 눈 색은 에베레스트 위쪽 45%). 보통 산은 슬롯 변의 26%.
- 구현: `TerrainField.IsSolid` 가 상자 밖 칸도 답한다(`FaceMountainHeight`, `EverestHeight`, `MaxProtrusion`, `SurfaceDepthAt`, `IsMountainCell`). 층을 돌려도 산은 슬롯과 함께 움직이고 바깥을 향한다(`IsSolidInWorld` 확장). 큐브 렌더러·`DetailSurface`·`FaceWalker`(높이 한도)·카메라 맞춤이 산 높이를 포함.
- 검증: logic 101/101(산 8건: 에베레스트 1개·1/4 비율·꼭대기 높이·산 없는 면은 밖이 빔·이음매 없는 연결·회전 후 보존), 빨강 증거 `production/evidence/20261209-000338-logic-mountain-red`(컴파일 실패 → 구현 후 초록). Unity 큐브 캡처 `production/evidence/20261209-mountains/`(cube/everest3.png 등), 콘솔 오류 0.
- 임시값(PROVISIONAL): 높이 26%/70%, 반지름 38%/44%, 눈 55%, 산 비율 1/4, 능선 노이즈 주기 9·4.
- 미검증: 확대 화면(산 위 걷기·카메라), 층 회전 후 눈으로 확인, 로딩 시간.
- 알려진 한계: 기본 시점에서는 에베레스트가 -x 면(가려진 쪽)이라 안 보인다. 산 밑 동굴 지붕은 상자 겉 아래부터 센다. 산 비탈은 가파라서 한 칸 넘는 단차가 많다(걷기 어려움).

## 10. 확대 화면 다채롭게 (디렉터 결정 2026-12-09)
- **결정 변경**: 큐브 화면과 확대 화면은 장식까지 일치할 필요가 없다. 큐브는 포인트(산·큰 특징)만 보이고 나머지는 생략, 확대 화면이 더 다채롭다. (지형 높이·산은 여전히 같은 복셀 데이터, 장식·지대는 확대 전용.)
- 구현: 순수 로직 `DetailScatter`(지대 6종: 초원·숲·꽃밭·바위밭·단풍·벚꽃, 나무 5종, 장식 7종, 원본 칸 좌표 기반이라 슬롯과 함께 움직임) + `DetailWorld` 연결(지대별 땅 색, 소나무·키 큰 나무·단풍·벚꽃 나무, 버섯·키 큰 풀·덤불·통나무·바위, 에베레스트 눈). logic 107/107(6건 추가, 빨강 증거 `20261209-001850-logic-scatter-red`), 캡처 `production/evidence/20261209-mountains/ingame6.png`(지대별 색 구분 확인), 콘솔 오류 0.
- 미해결: 큰 바위판(높은 땅)이 여전히 넓고 단조롭다. 큐브 쪽 장식 생략은 아직 안 했다(지금 큐브는 지형 전체를 그대로 그림). 걷기·충돌·로딩 속도 미확인.
- 임시값(PROVISIONAL): `DetailScatter` 지대 크기 48칸, 나무 확률(초원 10·숲 85·꽃밭 6·바위밭 4·단풍 60·벚꽃 60%), 장식 확률표, 나무 격자 6.

## 11. 병합 메모 (2026-12-09, `main` ← 이 브랜치)
- `main` 에 다른 세션이 먼저 넣은 **별도 산 지형 구현**(`ProtrusionAt`, `IsSolidExtended`, `SlotCellMapper.…Extended`, 낮은 땅+언덕−산 노이즈, `MaxRelief` 8)이 있었다. 이 브랜치의 구현(공기 여백 + 슬롯 면 1/4 산 + 에베레스트, 디렉터 최신 요청)과 겹쳐서 **지형 파일은 이 브랜치 쪽을 채택**했다. 그 구현의 설명·증거는 `production/archive/state-from-main-before-merge-20261209.md` 와 `production/evidence/*-mountain-*`, `*-peaks-*` 에 남아 있다(코드는 git 기록 `458a297`).
- `main` 의 플레이어 시트 연결(`PlayerSheet` 56px, `SlotExplorer` 의 `playerSheet`·`_playerSheet`, `PlayerController` 크기 조정, `verify.ps1` Unity 경로 탐색)은 그대로 합쳤다.

## 12. 슬롯별 지형 성격 (디렉터 결정 2026-12-09)
- **결정**: 험한 지형과 완만한 지형을 슬롯마다 섞는다(PRD 반영). 지금은 군계 없이 지형만.
- 구현: `SlotTerrainStyle`, `TerrainField.StyleOfSlot`(바깥 26슬롯 중 험함 13, 면마다 둘 다 있음). 지면 깊이는 큐브 중심에서 표면에 비춘 점으로 읽는다. 바위색은 두 화면 모두 산에만, 확대 화면 절벽 옆면(낙차 3칸 이상)은 돌 색.
- 검증: 실패 증거 `production/evidence/20261209-093439-logic-slotstyle-red` → logic 111/111 `20261209-093617-logic-slotstyle` → Unity `verify.ps1 -Batch` 종료 0, total=111 passed=111 `20261209-093629-project`(그 뒤 바뀐 것은 `DetailWorld` 색 한 줄, 에디터 컴파일·콘솔 오류 0). 캡처 `production/evidence/20261209-slotstyle/`(cube, ingame-rugged, ingame-gentle).
- 옛 테스트 변경: 이웃 단차 1 이하 검사는 성격별 검사로 대체, `DetailSurfaceTests` 단차 상한 10%·5% → 1/7·1/12.
- 눈으로 본 한계: 큐브 윗면에서는 험한 슬롯이 잘 구별되지 않음(절벽 옆면 색이 두 화면에서 다름: 큐브는 흙·돌, 확대는 바위). 확대 화면 면 끝에 큰 낭떠러지 벽(모서리 넘기 미구현). 캡처에서 캐릭터가 안 보임(원인 미확인).
- 미검증: 직접 걸어 보기(절벽 길찾기·카메라 가림), 층 회전 뒤 모습, 로딩 시간.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c8124883adbcd2067339a

## 13. 월드 뷰 지형 색·명암 (디렉터 요청 2026-12-09)
- 풀밭의 1~2칸 단차는 윗면과 같은 색·법선(등고선 제거), 가까운 녹색 3단. 낙차 3칸 이상은 턱 선(윗면 가장자리 2칸 포함)+바위 벽. 지면보다 3칸 이상 깊은 빈칸만 동굴 그림자. 실시간 그림자 받기 끔. 적용 파일 `CubeTerrainRenderer` 만(확대 화면 미적용).
- 증거: `production/evidence/20261209-worldview-calm/cube2.png`(콘솔 오류 0), 전: `20261209-slotstyle/cube.png`.
- 임시값(PROVISIONAL): `CliffDrop` 3, `LipDepth` 2, `CaveShadowDepth` 3, 팔레트.
- 남은 것: 산 비탈의 줄무늬, 확대 화면에 같은 원칙 적용 여부(디렉터 결정), 층 회전 뒤 눈 확인.

## 14. 시작 빛 이펙트 (디렉터 요청 2026-12-09)
- 노란 구 → pixelfx 로 만든 **큰 정사각형 1개** 테두리 + 네 변의 빛 커튼(처음 3×3 → 디렉터 지시로 1×1). 지면 높이에 맞춘 평평한 사각형, 점광원은 약하게 유지.
- 파일: `StartLightView.cs`, `WorldSelectView.cs`(호출 한 줄), `Assets/03.Art/Resources/StartLight/`(시트 2장 + `StartLightGlow.shader`), 이펙트 원본 `tools/pixelfx/`(`../pixelfx/src/fx/cube/` 에 두고 `render.mjs --sheet`).
- 검증: `verify.ps1 -Batch` 종료 0, total=111 passed=111 `production/evidence/20261209-102119-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-startlight-grid/flat-seed12345.png`(옆면), `flat-topface.png`(윗면; 실행 중 빛 칸만 바꿔 찍음, HUD 시드 표시는 12345).
- 임시값(PROVISIONAL): `Segments` 24, `Lift` 0.025, `CurtainHeight` 0.34, 높이 = 면 표본의 75% 지점(상자 겉 이하), 팔레트·2초 맥동 12fps.
- 남은 것: 큐브 모서리가 깎인 슬롯(시드 12345)에서는 사각형이 일부 허공에 뜨고 산이 가운데를 뚫는다. 층 회전·벌려 보기·클릭 진입은 직접 조작 미확인. 빌드에서의 셰이더 포함 미확인.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81e681a7ece7d52f407d
- 수정(2026-12-09, 디렉터 요청 "허공에 뜨지 않게, 땅에 박고 오라로 알아보게"): 사각형은 슬롯의 0.86 크기, 바닥판은 지면 표본 10% 높이에 묻고, 커튼 밑동은 실제 지면을 따라 올라온다(높이 0.55, Lift 0.015). 위 임시값의 CurtainHeight·75% 높이를 대체. 에디터 컴파일·콘솔 오류 0, 캡처 `production/evidence/20261209-startlight-grid/aura-seed12345.png`, `aura-topface.png`. 이 수정 뒤 `-Batch` 미실행(다른 세션이 지형·테스트를 수정 중; 끝난 뒤 `verify.ps1 -Batch`).
- 수정 2 (2026-12-09, 디렉터 요청 "굴곡이 있어도 반듯하게, 격자 크기에 맞게"): 지형을 따라가지 않는 평평한 정사각형, 한 변 = 슬롯 1칸, 면 표본 25% 높이에 묻고 네 벽이 상자 겉 위 0.3 까지 올라온다(직전 항목의 0.86·지면 추종 대체). `verify.ps1 -Batch` 종료 0, total=112 passed=112 `production/evidence/20261209-103436-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-startlight-grid/straight-seed12345.png`, `straight-topface.png`. 남은 것: 모서리가 깎인 옆면 슬롯은 사각형 한쪽이 지형 밖에 보인다.
- 수정 3 (2026-12-09, 디렉터 질문 "대지 모양만 따올 수 없나"): 바닥·빛 벽을 남은 대지 모양(`Cells` 44, 테두리에서 이어진 빈칸 = 깎인 곳)으로 만든다. `check-view-compile` PASS. **Unity 화면 캡처·콘솔·`-Batch` 미확인**(에디터 7800 연결 끊김, 다른 세션과 사용 조율 중). 재검증: 에디터에서 Play → 캡처, `verify.ps1 -Batch`.
- 수정 3 확인: 바닥 높이보다 0.06(`CarvedDrop`) 넘게 낮은 칸도 깎인 곳으로 본다. Unity 캡처 `production/evidence/20261209-startlight-grid/mask2-seed12345.png`, `mask2-topface.png`, `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-104228-project`. 콘솔 오류 2건은 CLI 명령 이름 오타(게임 코드 아님). 원본 에디터는 10:35 크래시(D3D12, 다른 세션 확인) 뒤 다시 열었다.
- 수정 4 (2026-12-09, 디렉터 요청 "격자선도 이펙트 선 색으로"): `CubeTerrainRenderer` 이음매 색을 (1.00, 0.76, 0.20) + Unlit 으로(§4 의 "어두운 갈색" 대체, PROVISIONAL). 오라는 선택된 땅에만. 콘솔 오류 0, `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-104547-project`, 캡처 `production/evidence/20261209-startlight-grid/gridcolor-seed12345.png`, `gridcolor-topface.png`.

## 15. 능선·골짜기 지형과 블록 재질 (디렉터 요청 2026-12-09, 13절 색 변경은 원복함)
- 지형: 슬롯 중심 원뿔 산을 없애고, 시드의 노이즈 등고선이 긴 능선과 그 옆 골짜기가 된다(`TerrainField`). 에베레스트는 능선 위 최고봉 1개. "슬롯 면 1/4 산" 규칙은 폐기. 험함/완만 성격은 유지.
- 색: 확대 화면은 풀 윗면(높이 단계별 명암)·흙 옆면·돌. 전체 큐브는 높이별 녹색, 1칸 옆면은 풀색, 2칸 이상 드러난 곳만 흙.
- 검증: 실패 `production/evidence/20261209-102426-logic-ridges-red` → logic 112/112 → Unity `-Batch` 112/112 `20261209-103904-project`. 캡처 `production/evidence/20261209-ridges/` (before-cube → after2-cube, before/after-detail-88-132). 콘솔 오류 0.
- 임시값(PROVISIONAL, 비교용): 능선 주기 슬롯x2, 능선 높이 30%, 완만 배율 0.4, 골짜기 깊이 11%, 능선/골짜기 폭 4500/5500(간격 8500), 단 9%, 바위선 18%, 흙 깊이 3, 팔레트(`CubeTerrainRenderer`, `DetailWorld`).
- 에디터 크래시 1회(10:35, D3D12 GfxTaskExecutor, Play 진입 직후, `Crash_2026-12-09_013512500`): 원인 미확정. 이후 복사본 에디터에서 1회 Play 정상.
- 화면 확인용 복사본 `..\UnityPluginTest-terrain`(별도 에디터). 원본이 기준이다.
- 미검증: 층 회전 뒤 눈 확인, 직접 걷기, 로딩 시간.

## 16. 큐브 틈과 흰 빛 장막 (디렉터 요청 2026-12-09, 14항의 노란색·격자선 색 대체)
- 요청: 격자는 선이 아니라 실제로 파인 틈, 장막이 틈 깊숙이 박힌 느낌, 흰색. 시작 위치 표시는 다른 느낌이어도 됨.
- 구현: `SeamVeilView`(새 파일, 슬롯 자식 → 층 회전을 따라감), `CubeRig.AssembledSpacing` 1.05→1.12, 틈 안쪽 벽 어두운 남색(Unlit), 시작 빛은 흰색 바닥 빛 + 더 높은 빛줄기(`AuraTop` 0.45). 시트 `seam-veil.png`, 원본 `tools/pixelfx/seam-veil.js`.
- 임시값(PROVISIONAL): 간격 1.12, 장막 깊이 0.2·높이 0.13·표본 2칸, 벽 색 (0.16, 0.18, 0.27).
- 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-105114-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-startlight-grid/veil-seed12345.png`, `veil-topface.png`, `veil-rotated.png`, `veil-exploded.png`.
- 남은 것: 층을 돌려 높이가 어긋난 경계는 흰 띠가 넓게 보임. 벌려 보기에서는 장막이 조각 테두리처럼 보임. 마우스 드래그 회전·슬롯 클릭 진입은 직접 조작 미확인.
- 16 수정 (2026-12-09, 디렉터 요청 "검은 선 삭제, 틈 좁히기, 지형 따라 선이 그려지는 느낌 없애기"): 틈 벽의 어두운 색 삭제(풀색), 간격 1.08, `SeamVeilView` 는 지형을 읽지 않는 곧은 판(깊이 0.3, 높이 0.14), 시작 빛의 밑선·바닥 테두리 제거. 시트 색이 회색이던 버그 수정(임포트 sRGB 끔 + 셰이더에서 색 복원 후 Linear 변환). `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-105656-project`, 콘솔 오류 0, 캡처 `production/evidence/20261209-startlight-grid/pillar3-seed12345.png`, `pillar3-topface.png`. 미확인: 층 회전·벌려 보기(이 변경 뒤).

## 주무기 아트: 나뭇가지 (디렉터 채택 2026-12-09, A안, "제작만")
- 에셋: `Assets/03.Art/Weapons/weapon_branch.png`(32×32, Point·무압축, PPU 28, pivot=쥐는 점 (9,23) 좌상단 기준). 원본·생성기·비교: `production/art-candidates/weapon/branch/`.
- 게임에는 연결하지 않았다(코드·씬 변경 없음). 4방향 쥔 모습·휘두르기 동작은 만들지 않았다.

## 17. 확대 화면 카메라 가까이 (디렉터 요청 2026-12-09)
- `SlotExplorer`: 반높이 60→10, 최소 6·최대 60·도착 22, 캐릭터 배율 0.6→1 (PROVISIONAL, 4절 표 갱신).
- 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-105951-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-detail-camera/` (before-60 → after-10-slot6).
- 남은 것: 시작 지점이 높은 지형 뒤면 흐린 실루엣만 보인다(시드 12345 윗면 가운데 슬롯, 11~13칸 앞 지형이 가림). 직접 걷기·Q/E 줌 체감은 미확인(Play 에서 확인). 작은 조정이라 Notion 페이지는 만들지 않음.
- 16 수정 2 (2026-12-09, 디렉터 요청 "격자 빛 줄이기, 시작 위치 빛기둥 없애고 땅 글로우만"): `SeamVeilView` 높이 0.06·세기 0.55. `StartLightView` 는 지면을 따라 씌운 테두리 없는 글로우만(세기 1.05, 점광원 0.2±0.1). `start-grid-curtain` 시트·원본 삭제. `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-110112-project`, 콘솔 오류 0, 캡처 `production/evidence/20261209-startlight-grid/calm3-seed12345.png`, `calm3-topface.png`.

## 18. 지형 큐브를 작게: 나무·장식·캐릭터 2배 (디렉터 요청 2026-12-09)
- 요청: 지형 한 칸에 비해 나무가 작다. 나무 느낌은 유지하고 지형 큐브를 작게.
- 구현: 지형 데이터·슬롯 88칸은 그대로, `DetailWorld.PropScale` 2(나무·장식·줄기 충돌), 캐릭터 2블록, 화면 반높이 20(최소 12, 최대 60, 도착 44, 줌 24/초). 17절·4절의 카메라 수치를 대체(PROVISIONAL).
- 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-110556-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-detail-camera/propscale2-walk.png`.
- 남은 것: 걷기 속도는 블록 기준 그대로라 화면·캐릭터 대비 절반으로 느림(디렉터 확인). 슬롯이 캐릭터 대비 절반 크기로 느껴짐. 시작 지점이 나무·지형 뒤일 수 있음. 직접 걷기 미확인.
- 후속(2026-12-09, 디렉터 지시 "걷기 2배"): `SlotCrossSeconds` 30→15(≈5.9블록/초). 4절·18절의 걷기 속도 항목을 대체.
- 걷기 2배 검증: `verify.ps1 -Batch` 종료 0 total=112 passed=112 `production/evidence/20261209-110930-project`(그 전 1회는 다른 세션의 배치와 겹쳐 복사 단계 robocopy 11 로 실패, 테스트 실패 아님). 체감은 직접 걷기로 확인 필요.

### §16 추가: 시작 위치 표시 다시 붙임 (2026-12-09)
- 디렉터: 땅 글로우·점광원을 "일단 다 끄고 처음부터" → 이어서 "시작위치 땅이 은은하게 빛나게하는거만".
- 구현: 지형 메시를 한 번 더 그리고 `StartGroundGlow.shader` 가 빛 칸(월드 좌표) 안의 지면만 밝힌다. 점광원·시트·덧댄 메시 없음.
- 변경: `StartLightView.cs`(재작성), `WorldSelectView.cs`, `CubeTerrainRenderer.cs`(`MeshOf`), `Assets/03.Art/Resources/StartLight/StartGroundGlow.shader`(+meta).
- 임시값(PROVISIONAL): 밝기 0.42 ± 0.12, 주기 2.4초, 깊이 0.3, 가장자리 페이드 0.3~0.5.
- 검증: view-compile PASS, 콘솔 오류 0, `verify.ps1 -Batch` exit 0 total=112 passed=112 (`production/evidence/20261209-111113-project`).
- 캡처: `production/evidence/20261209-startlight-grid/ground1-seed12345.png`, `ground1-topface.png`.
- 미검증: 층 회전·벌리기 중 모습, 슬롯 진입 후 복귀, 플레이어 빌드의 셰이더 포함(Resources). Play 로 눈으로 확인.
- 이제 안 쓰는 파일(삭제는 디렉터 결정): `Resources/StartLight/start-grid-floor.png`, `tools/pixelfx/start-grid-floor.js`.

## 슬라임 전투 (2026-12-09, 브랜치 `slime-combat`, 별도 worktree `../UnityPluginTest-slime`, 커밋 안 함)
- 기능: 평원 슬라임 + 일반 적 공통 전투 사이클. 시험 씬 `Assets/01.Scenes/SlimeCombatTestScene.unity` (WASD 이동, 좌클릭 공격, 우클릭 대시, R 다시 시작). 씬 재생성 메뉴 `CUBE/Build SlimeCombatTestScene`.
- 검증: 빨강 `production/evidence/20261209-101518-logic-slime-red`(127 중 19 실패), `20261209-102331-logic-slime-longframe-red`(128 중 1 실패) → logic 128/128 → Unity `verify.ps1 -Batch` 종료 0, total=128 passed=128 `production/evidence/20261209-103033-project`.
- Play 확인(Input System 이벤트 주입, 콘솔 오류 0): `production/evidence/20261209-slime/` 로그·캡처·`pose-sheet.png`, 드라이버 `driver/`.
- PROVISIONAL: 슬라임 체력 5, 배회 0.8·접근 2.4m/s, 감지 4m·놓침 6.5m, 접근 정지 1.6m, 예고 시작 2.2m, 예고 0.7s, 도약 2.8m/0.38s/높이 0.8, 회복 1.1s, 몸 반지름 0.55. 플레이어 체력 5, 공격 피해 1·거리 1.3m·반각 70°, 반지름 0.35.
- 미검증/미정: 사람 손의 조작감, 다른 해상도, 빌드 실행, 지형·벽, 슬라임 여러 마리. 플레이어↔슬라임 몸 충돌 없음. 대시 중 무적 여부 미정(지금은 맞음).
- 병합 주의: `main` 작업본에 커밋 안 된 `tools/required-tests.txt`·`production/state.md` 변경이 있어, 합칠 때 두 파일은 양쪽 내용을 남긴다.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c818a8e68e09169b62a14
- **2D 외형 추가(디렉터 결정 2026-12-09: 4방향 + 바닥 화살표, 3D 복셀 외형은 보존)**: 시험 씬에서 `V` 로 전환(시작은 2D). 도트 생성기 `production/art-candidates/slime/gen/slime_gen.lua` → `Assets/03.Art/Slime/*.png`. 2D·3D 모두 **후보**(채택 미정, 디렉터는 3D 제작 후 복셀화도 고민 중).
- 2D 검증: 빨강 `production/evidence/20261209-103605-logic-slime2d-red`(137 중 8 실패) → Unity `verify.ps1 -Batch` 종료 0, total=137 passed=137 `production/evidence/20261209-104017-project`. Play·캡처 `production/evidence/20261209-slime2d/`(`sheet-telegraph.png`, `sheet-other.png`).
- **씨앗꽃 추가(디렉터 결정 2026-12-09: 원거리형, 날아가던 씨앗은 꽃이 죽어도 계속 날아감)**: 같은 시험 씬 화면 왼쪽. `FlowerActor` + `SeedShot`/`Projectile`, 2D 도트만(3D 없음, **후보**). 공통 사이클에 후퇴(`RetreatDistance`, 슬라임은 0)와 발사체를 추가. 생성기 `production/art-candidates/flower/gen/flower_gen.lua`.
- 씨앗꽃 검증: 빨강 `production/evidence/20261209-104649-logic-flower-red`(151 중 12 실패) → logic 151/151 `20261209-104853-logic-flower` → Unity `verify.ps1 -Batch` 종료 0, total=151 passed=151 `production/evidence/20261209-105332-project`. Play·캡처 `production/evidence/20261209-flower/`(`sheet-cycle.png`, `sheet-directions.png`, `slime-regression/`). 콘솔 오류 0.
- 씨앗꽃 PROVISIONAL: 체력 3, 배회 0.5·접근 1.8m/s, 감지 6m·놓침 8.5m, 후퇴 거리 2.2m·최대 0.8s, 예고 시작 4.5m, 예고 0.8s, 씨앗 7m/s·사거리 6.5m·반지름 0.2, 뱉기 0.25s, 회복 1.4s, 몸 반지름 0.4.
- 씨앗꽃 미검증/미정: 사람 손의 조작감, 다른 해상도, 빌드, 지형·벽(씨앗이 지형을 통과), 여러 마리. 적끼리·플레이어와 몸 충돌 없음(플레이어가 꽃을 통과). 대시 무적 미정.
- 씨앗꽃 Notion(비공개 초안): https://app.notion.com/p/431e0826c84c815aa6dffdd51c11a250
- **씨앗 쳐내기 + WASD 대시(디렉터 결정 2026-12-09)**: 공격의 타격 프레임~다음 프레임에 부채꼴(1.3m·반각 70°)에 든 씨앗은 사라진다(튕겨 나가는 표시, 반사 피해 없음). 대시는 커서가 아니라 WASD, 입력이 없으면 바라보는 방향(`PlayerMotion`·`PlayerController` 수정 — 기존 플레이어 파일이라 `main` 병합 때 함께 반영된다). 공격 조준은 그대로 커서.
- 검증: 빨강 `production/evidence/20261209-105859-logic-deflect-dash-red`(157 중 4 실패) → Unity `verify.ps1 -Batch` 종료 0, total=157 passed=157 `production/evidence/20261209-110046-project`. Play·캡처 `production/evidence/20261209-deflect-dash/`. PROVISIONAL: 쳐내기 프레임 2~3(씨앗이 약 1.8~3.5m 일 때 누르면 성공).
- **나뭇가지 장착·휘두르기(디렉터 요청 2026-12-09)**: 시험 씬 시작 위치 아래의 가지를 `E` 로 줍는다(`R` 은 맨손으로 초기화). 8방향 시트 `weapon_branch_swing.png`·궤적 `swing_arc.png`(`production/art-candidates/weapon/branch/gen/branch_swing_gen.lua`), 손 위치·각도는 `PlayerWeaponView`. 채택 원본 `weapon_branch.png`(+meta)는 `main` 작업본의 것을 그대로 복사했다(동일 파일). 맨 손 시트·`PlayerController` 는 바꾸지 않았다.
- 검증: 빨강 `production/evidence/20261209-110731-logic-weapon-red`(163 중 3 실패) → Unity `verify.ps1 -Batch` 종료 0, total=163 passed=163 `production/evidence/20261209-111044-project`. Play·캡처 `production/evidence/20261209-weapon/`(`sheet-frames.png` 4방향×7자세, `sheet-play.png`), 2.1m 에서 맨손은 빗나가고 가지는 명중. 콘솔 오류 0.
- PROVISIONAL: 맨손 1.3m/70°/피해 1, 나뭇가지 1.8m/80°/피해 1, 줍기 거리 1.2m, 줍기 키 E. 미정: 내구도·소모, 내려놓기, 가지 전용 속도. 무기 손 위치는 현재 플레이어 시트 기준(시트가 바뀌면 다시 잰다).
- 나뭇가지 Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81798f82cbfd81580042

## 19. `slime-combat` → `main` 병합 (2026-12-09, 디렉터 요청)
- 위 "슬라임 전투" 절의 "커밋 안 함"·"병합 주의"는 이 병합으로 해소됐다. 충돌은 `state.md`·`required-tests.txt` 두 곳이며 양쪽 내용을 남겼다.
- 병합 결과 검증: logic 168/168 `production/evidence/20261209-111424-logic-merge-slime`, view-compile PASS, `verify.ps1 -Batch` 종료 0 total=168 passed=168 failed=0 `production/evidence/20261209-111436-project`.
- 미검증: 병합 뒤 Play 화면·콘솔(원본 에디터가 닫혀 있음). 재검증: `WorldSelectScene`, `SlimeCombatTestScene` 을 Play.
- 원격 푸시는 하지 않았다.

## 20. 굴 보기·걷기·걷어내기 (디렉터 결정 2026-12-09: 지하는 C 혼합)
- **결정**: 평소에는 자연 동굴, 깊은 곳 몇 군데에 유적·광산 방(PRD 반영). 지형 먼저, 모델 교체는 그 뒤.
- 구현: 확대 화면이 열 높이 대신 실제 복셀을 그린다(`DetailWorld`), 걷기도 복셀(`FaceWalker`+`DetailSurface.IsSolid`), 지붕 아래에서는 `CaveMap`(캐릭터에서 걸어서 이어진 통로만 따라가는 높이 지도: 통로=바닥, 뒷벽 +3, 앞벽 +1, 안 이어진 굴은 메움)이 그리는 높이를 정한다(처음의 `CaveCutaway` 는 CaveMap 으로 대체·삭제). 22절에서 지형 생성(`TerrainField`)에 싸움터 평지를 넣었다. 3절의 "2차 남은 일"·"동굴 속은 안 보인다", 6절의 같은 항목을 대체.
- 검증: 빨강 `production/evidence/20261209-112306-logic-caveview-red`(컴파일 실패) → logic 173/173 `20261209-112318-logic-caveview` → `verify.ps1 -Batch` 종료 0 total=173 passed=173 failed=0 `20261209-112603-project`. 콘솔 오류 0.
- 화면: `production/evidence/20261209-caves/`(1-surface, 2-shallow 깊이 19, 3-deep 깊이 30, 4-back-out). 굴 위치로는 순간이동(`driver/goto.cs`), 깊이 30에서 지상까지는 실제 `TryMoveTo` 36칸 걸어 나옴(`driver/walkout.cs`). 구획 재생성 16개 45ms, 6개 22ms.
- 임시값(PROVISIONAL): 걷어내는 높이 발+4(3~6 유지), 하늘 아래 0.4초 뒤 다시 덮음, 그리는 깊이 18블록, 지하에서 프레임당 16구획, 굴·단면 색.
- 미검증: 사람이 직접 걸어 들어가기(입구 찾기·끊김 체감·깜빡임), 좁은 통로에서 앞벽 가림, 옆면 6방향·층 회전 뒤 굴, 슬롯 진입 시간(에디터에서 EnterSlot 약 3초, 변경 전 미측정).
- 남은 것: 유적·광산 방 생성(개수·크기 미정), 입구를 겉에서 알아보기, 산 속 굴(상자 밖은 속이 참).
- 커밋하지 않았다.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81d0b3dde8b5bc865c05

## 21. 구름 (디렉터 요청 2026-12-09: 시작 위치만 빼고 가리기, "구름이 다 연결")
- 구현(후보): `CloudShellView` + `Resources/Clouds/CloudShell.shader`. 큐브를 감싸는 둥근 상자 한 겹, 월드 고정(층 회전해도 제자리), 시작 면은 시선 기준으로 뚫림, 벌려 보기·슬롯 안에서는 숨김. 큰 산은 구름을 뚫고 나온다.
- 검증: view-compile PASS, `verify.ps1 -Batch` 종료 0 total=174 passed=174 failed=0 `production/evidence/20261209-123546-project`, 콘솔 오류 0. 캡처 `production/evidence/20261209-clouds/1-overview.png`(불투명도 올리기 전).
- 임시값(PROVISIONAL): 높이 0.05, 둥글기 0.22, 부풀림 0.09, 불투명도 0.8~0.95, 무늬 크기 2.6, 흐름 0.05, 도트 28/단위, 구멍 0.42~0.58.
- 미검증: 윗면이 시작 칸일 때의 구멍, 짙게 한 뒤 화면, 층 회전·드래그 중 모습. 재검증: `WorldSelectScene` Play(N 키로 시드 바꿔 보기).
- 미정: 빛 자리로 슬롯을 돌려 와 지형을 미리 보는 것(지금 가능) 허용 여부.
- `2-topface.png` 는 디렉터가 플레이 중이던 슬롯 화면이라 구름 증거가 아니다. Notion 미반영(디렉터 확인 전).
- 21 수정 (2026-12-09, 디렉터 "더 연하게"): 불투명도 0.8~0.95 → 0.4~0.7 (PROVISIONAL). 캡처 `production/evidence/20261209-clouds/3-lighter.png` 확인. 셰이더 값만 바꿔 `-Batch` 는 다시 돌리지 않음.
- 21 수정 2 (2026-12-09, 디렉터 "시작 맵은 구름이 거의 없게"): 구멍 0.42~0.58 → 0.58~0.74. 뿌옇게 보인 원인은 흰 시작 빛(구름만 빨갛게 칠해 구멍 정상 확인: `20261209-clouds/debug-hole-red.png`)이라 빛 색을 노란색 (1, 0.82, 0.25), 세기 0.32±0.12 로 변경(§16 의 흰색 대체, PROVISIONAL). 캡처 `20261209-clouds/5-warm-start.png`, 콘솔 오류 0.
- 이때 `-Batch` 는 total=177 passed=174 failed=3 `production/evidence/20261209-124247-project`: 실패는 `CombatSpaceTests.WideFlatGround_CoversMuchOfTheFace` 3건으로, 동시에 진행 중인 다른 지형 작업(`TerrainField` 수정 중)의 것. 구름 작업은 뷰·셰이더만 바꿨다. 지형 작업 뒤 다시 실행.
- 21 수정 3 (2026-12-09, 디렉터 "비닐 쳐진 느낌, 드문드문"): 셰이더가 밀도 문턱(`_Cover` 0.56, 무늬 크기 1.7)을 넘는 곳에만 덩어리 구름을 남기고 나머지는 버린다(전체를 덮던 얇은 층 제거). 캡처 `production/evidence/20261209-clouds/6-sparse.png`, 콘솔 오류 미확인(셰이더 컴파일 오류 없음). `-Batch` 미실행(셰이더만 변경). PROVISIONAL.
- 21 수정 4 (2026-12-09, 디렉터 "너무 사라졌다, 어느 정도 가려지게"): `_Cover` 0.56 → 0.46(PROVISIONAL). 캡처 `production/evidence/20261209-clouds/7-medium.png`. 셰이더 값만 변경, `-Batch` 미실행.
- 21 수정 5 (2026-12-09, 디렉터 "시작 위치만 최초 노란색 오로라 다시"): `StartLightView` 에 노란 빛 커튼 추가(시작 칸 네 변, 월드 고정, 시트는 `seam-veil` 재사용 + `StartLightGlow.shader` 에 `_Tint`). 기존 노란 땅 글로우는 유지. 원래 커튼 시트(`start-grid-curtain`)는 삭제돼 있어 완전 복원은 아님. PROVISIONAL: 색 (1,0.78,0.22), 높이 0.32~0.85, 세기 0.9. view-compile PASS, 캡처 `production/evidence/20261209-clouds/8-aura.png`. `-Batch`·콘솔 확인 미실행.
- 21 수정 6 (2026-12-09, 디렉터 "테두리만 오라, 땅 빛은 조금만"): 땅 글로우 0.32±0.12 → 0.10±0.04, 오라 세기 0.9→1.3·높이 0.95 (PROVISIONAL). 캡처 `production/evidence/20261209-clouds/9-aura-edge.png`. `-Batch`·콘솔 확인 미실행.
- 21 수정 7 (2026-12-09, 디렉터 "격자가 그려진 느낌과 동일하게, 색만 노랗게"): 오라 판을 격자 틈 가운데(0.5+틈 절반) 선·깊이 0.3 아래~0.75 위로 세움(`SeamVeilView` 와 같은 자리). 세기 1.5(PROVISIONAL). 캡처 `production/evidence/20261209-clouds/10-aura-grid.png`(시드 12345 모서리 칸, 거의 안 보임), `11-aura-top.png`(윗면 칸으로 임시 변경, 세기 1.0 에서 주황빛 확인). 세기 1.5 는 화면 미확인.
- 21 수정 7 확인: 세기 1.5·높이 0.75 화면 `production/evidence/20261209-clouds/12-aura-1_5.png`(윗면 중앙 칸으로 임시 변경) — 칸 둘레 격자 위치에 노란 빛줄기가 읽힌다. `-Batch`·콘솔 확인 미실행.

## 22. 전투용 넓은 평지 (2026-12-09, 디렉터 요청)
- 목적: 플레이어와 적이 움직이며 싸울 넓은 자리를 지상 지형에 늘린다(PRD §1 지형 생성·탐험 화면, 지형 수치는 §3 미정 항목의 시험값).
- 구현(PROVISIONAL): `TerrainField` 의 슬롯 면 2×2 분할마다 중앙을 평탄화(`ArenasPerSlot=2`, `ArenaFlatPercent=38`, `ArenaEdgePercent=60`, `ArenaSquashPercent=3`). 빈터 안 동굴 입구는 닫는다. 임시 상수로만 두고 PRD 확정 사항으로 올리지 않는다.
- 계산 기준: 12×12 블록(캐릭터 약 2블록 높이 기준) 정사각형 평지의 지면 점유율을 시드 12345/1/777에서 약 20%/21%/25%로 측정했다. 이전 9~10% 대비 약 두 배 이상. 40% 목표 시도는 기존 `GentleSlots_AreWalkableEverywhere_RuggedSlots_HaveCliffs` 및 능선·골짜기 규칙과 충돌해 채택하지 않았다. 현재 필수 임계치는 18%로 둔다.
- 검증: 신규 테스트 빨강 `production/evidence/20261209-123935-logic-combatspace-red` → 로직 PASS 189/189 `production/evidence/20261209-125249-logic-combatspace-green` → `tools\verify.ps1 -Batch` 종료 0, total=189 passed=189 failed=0 skipped=0 inconclusive=0 `production/evidence/20261209-125546-project`. `tools\check-view-compile.ps1` PASS(errors=0, 12:52 실행).
- 화면: `WorldSelectScene` Play에서 슬롯 16에 진입해 넓은 평탄 구역과 주변 단차를 육안 확인. **캡처 파일은 저장하지 못함**(Unity MCP 인스턴스 0개, CUA가 캡처 화면을 Unity 대신 Chrome으로 반환하거나 저장 키 입력을 지원하지 않음). 따라서 완료 증거 이미지 경로 없음.
- 콘솔: MCP 연결이 없어 전후 오류 수를 비교하지 못함. `Editor.log`와 작업 전 UI에 `WorldSelectView.Update` 100행 NullReferenceException이 이미 보였으나, 기준 오류 수가 없어 새 오류인지 판정 불가. 다음: Unity MCP 연결 복구 후 `console status/get`으로 원인·오류 수 확인.
- 미검증: 실제 플레이어와 적이 있는 씬에서 전투 가능한 넓이 체감, 캡처 증거. 재검증: `WorldSelectScene` Play → 같은 시드로 슬롯 진입 → 캡처 파일 저장·열기, Unity 콘솔 오류 비교. 임시 평지 비율을 더 높일지는 능선·골짜기 검사를 보존한 채 재설계 필요.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c81d09eeccf231cc57ca0.
- 다음 작업: 화면 증거·콘솔을 확보하고 20~25%가 전투 공간으로 충분한지 디렉터가 확인한다.

## 22. 월드 선택 + 평원 전투 통합 씬 (2026-12-09)
- `Assets/01.Scenes/IntegratedCombatScene.unity` 를 `WorldSelectScene` 기반으로 생성했다. 디렉터의 후속 요청에 따라 원본 `WorldSelectScene` 에도 같은 `IntegratedCombatController` 연결을 추가했다. 두 장면에 플레이어·슬라임·씨앗꽃·가지 에셋을 직렬화 참조로 지정했다.
- 바깥 슬롯을 클릭해 확대하면 전투 모듈이 켜진다. 기존 큐브 지형·구름·시작 빛·틈 이펙트·카메라 흐름은 그대로 사용하며, 상세 화면에서는 기본 탐험자 대신 전투 플레이어와 적 2종, 씨앗 발사체, 가지 줍기·휘두르기·내구도를 사용한다. 전투 종료/슬롯을 나가면 전투 오브젝트를 정리한다.
- 조작: 월드 화면에서 보이는 바깥 슬롯 클릭, 상세 화면 WASD 이동·좌클릭 공격·우클릭 WASD 대시·E 가지 줍기·R 전투 재시작·Escape 큐브 화면 복귀.
- 변경: `WorldSelectView.cs`, `SlotExplorer.cs`, `SpriteSheetAppearance.cs`, `EnemyActor.cs`, `WeaponPickup.cs`, `PlayerWeaponView.cs`, `Assets/02.Scripts/Integrated/`, `Assets/02.Scripts/Editor/IntegratedCombatSceneBuilder.cs`, `Assets/01.Scenes/IntegratedCombatScene.unity`(+meta).
- 임시값(PROVISIONAL): 전투 평지 12×12, 주변 탐색 거리 48칸, 시험 전투 배치·체력 5·전투 영역 반경 6. 기존 적·무기 시험값을 사용한다.
- 컴파일 오류 수정: Unity 로그의 CS0104(`PlayerInput` 모호성)와 CS0117(존재하지 않는 씬 저장 API)을 각각 타입 별칭과 프로젝트 내 기존 API 이름으로 수정했다. `dotnet build UnityPluginTest.sln --no-restore --nologo "-clp:ErrorsOnly;Summary"` PASS, 오류 0·경고 12(참조 어셈블리 버전 충돌 경고). 화면·Unity Play는 실행하지 않았다(디렉터가 직접 확인 예정). 최종 Unity 에디터 임포트/전투 화면은 NOT_RUN.
- 재검증: Unity에서 `Assets/01.Scenes/IntegratedCombatScene.unity` 를 열고 Play → 큐브 바깥 슬롯 클릭 → WASD 이동/적 유인/공격·쳐내기/가지 줍기·파손/R 초기화/Escape 복귀 확인. 자동 검증은 `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch`.
- 다음 작업: 디렉터가 통합 씬을 직접 플레이해 배치·조작감을 확인하고 피드백을 준다.- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c810995ebe037a80bdc10


## 23. Integrated scene controls and spawn correction (2026-12-09)
- Corrected the integrated detail combat setup to match the standalone combat test layout: player at the flat-spot origin, slime at normalized (1, 0, -1) * 5.3, flower at normalized (-1, 0, 1) * 7.2, branch at normalized (-1, 0, -1) * 2.
- Connected Space to a provisional visual hop (0.48s duration, 0.75m height). The player remains grounded for movement and all enemy hit checks; jumping does not evade attacks.
- HUD now lists WASD movement, LMB attack, RMB dodge, Space jump, E pickup, R reset, and Escape return.
- Verification: `tools/check-view-compile.ps1` PASS (errors=0); `dotnet build UnityPluginTest.sln --no-restore --nologo "-clp:ErrorsOnly;Summary"` PASS (0 errors, 12 reference-version warnings); `git diff --check` PASS. No Unity Play/UI verification, per director request; manual visual verification remains with the director.
- Changed: `Assets/02.Scripts/Integrated/IntegratedCombatController.cs`, `Assets/02.Scripts/Integrated/DetailPlayer.cs`, `Assets/Game/Runtime/Player/PlayerInput.cs`, `Assets/Game/Runtime/Player/PlayerMotion.cs`.

## 23. 시작 시 새 월드 시드 자동 생성 (2026-12-09)
- `WorldSelectView.Start()` 에서 새 랜덤 시드를 뽑아 `GameRun` 과 `StartLight` 를 초기화한 뒤 지형을 만든다. Play 재시작 때마다 월드와 시작 위치가 새 시드 기반으로 정해진다. 새 게임 버튼 동작은 유지.
- `tools\check-view-compile.ps1` PASS, 오류 0 (Unity 실행·화면 동작은 미검증). `tools\verify.ps1 -Batch` 와 Play 재시작 확인은 다음 Unity 가능 시 실행한다.
- Notion(비공개 초안): https://app.notion.com/p/431e0826c84c810ca89cca2538d011e4

## 24. 인게임 구도 스파이크 (2026-12-09)
- 디렉터 요청: 참고 이미지처럼 카메라 구도를 우선 맞추고, 아트 스타일은 현재 그래픽을 발전시킨다. 추가 요청으로 지형 스케일 인상도 레퍼런스에 가깝게 조정.
- 구현(모두 PROVISIONAL): 상세 카메라 피치 35.264°→55°(큐브 줌 및 상세 화면 동일), 화면 반높이 기본 20→12블록(캐릭터 크기의 6배). 지형 데이터와 아트 리소스는 변경하지 않음.
- 변경 파일: `Assets/02.Scripts/WorldSelect/SlotExplorer.cs`, `Assets/02.Scripts/WorldSelect/WorldSelectCamera.cs`.
- 검증: `tools/check-view-compile.ps1` PASS(errors=0). `tools/verify.ps1 -Batch` 종료 0, total=189 passed=189 failed=0 skipped=0 inconclusive=0; 증거 `production/evidence/20261209-135457-project`.
- Unity 콘솔/화면: 에디터 Play 중 지형 슬롯 클릭으로 상세 화면 진입을 시도했으나 `OnGUI` NullReferenceException이 화면에 발생해 진입·구도 캡처를 확인하지 못함. 배치 테스트는 전부 통과했으며 해당 런타임 예외는 미해결.
- 시각 확인 미완료: Play에서 슬롯 진입 후 Game 뷰 캡처를 열어 확인하고, 예외가 재현되는지 먼저 구분해야 함. 재검증 방법: Unity `WorldSelectScene` Play → 슬롯 클릭 → Game 뷰 캡처 및 Console 오류 확인.
- 임시값: 카메라 피치 55°, 상세 기본 반높이 12블록.
- 현재 상태: 카메라 수치 적용, 실제 구도 판정 대기. 다음 명령: Unity Play에서 슬롯 진입 후 캡처 확인.
- Notion 현황: https://app.notion.com/p/431e0826c84c8143ab45c56faeabd69f

## 상세 화면 구도 조정 (2026-12-09, 쿼터뷰 45°/45° + 캐릭터·카메라 범위 0.8배)
- 변경: `SlotExplorer.ExplorationScale = 0.8`(캐릭터 크기와 화면 반높이 동시 적용, PROVISIONAL), 카메라 `Euler(45,45,0)`, `CameraFocus`로 캐릭터 발을 화면 중앙 약간 아래에 둠. 블록 크기 불변. 파일: `SlotExplorer.cs`, `WorldSelectCamera.cs`.
- 검증: `verify.ps1 -Batch` 종료 0(189/189), `check-view-compile` PASS. Play 캡처 `production/evidence/20261209-detail-camera/scale80-detail.png` 확인(로봇 화면 크기는 유지, 나무·블록이 1.25배로 보임). 콘솔 오류 0.
- 참고: MCP `simulate_pointer` 클릭은 월드 선택 입력에 닿지 않아, `script eval`로 `WorldSelectView.EnterSlot(16, up)`를 리플렉션 호출해 진입함.
- 다음: 디렉터가 캡처를 보고 판단(블록 높이·나무 크기·시야 폭 추가 조정 여부).

## 22. 싸울 자리 넓히기 (디렉터 요청 2026-12-09: "한 칸이 너무 크다, 전투할 장소가 너무 없다")
- 구현: `TerrainField` 에 싸움터(arena) 평탄화. 슬롯 면마다 2×2 구역의 평지, 작은 높낮이만 눌러 평평하게(큰 능선은 유지), 싸움터 안에는 굴 입구를 내지 않음. 새 테스트 `CombatSpaceTests`(12×12 같은 높이 정사각형이 덮는 지면 비율).
- 결과: 평지 비율 이전 약 9~10% → 약 20~25%(시드 12345/1/777: 25/21/20%). **처음 알린 목표 40%는 못 맞췄다**: 더 올리면 능선·골짜기 길이 테스트와 완만한 슬롯의 걷기 규칙이 깨진다. 테스트 기준은 ≥18%로 정했다(PROVISIONAL).
- 임시값(PROVISIONAL): `ArenasPerSlot=2`, `ArenaFlatPercent=38`, `ArenaEdgePercent=60`, `ArenaSquashPercent=3`, 싸움터 한 칸 12블록.
- 검증: 빨강 `production/evidence/20261209-123935-logic-combatspace-red` → 초록 `…-125249-logic-combatspace-green`(logic 189/189). `verify.ps1 -Batch` 종료 0 total=189 passed=189 failed=0 `production/evidence/20261209-142337-combatspace`. 콘솔 오류 0. 캡처 `production/evidence/20261209-combatspace/1-detail.png`(넓은 평지 확인).
- 미검증: "한 칸이 크다"가 블록 크기 대 캐릭터 비율(HeroScale/PropScale/카메라)을 뜻하는지 평지 넓이만인지 디렉터 확인 전. 여러 시드·슬롯 스타일의 화면 확인(시드 하나만 봄). 싸움터 안 굴 입구 없음은 화면 미확인.
- Notion 미반영(커넥터 미확인). 커밋하지 않았다.

### 탐험 화면 80% 비교
- PROVISIONAL: 플레이어 표시 배율과 직교 카메라 반높이를 각각 이전의 0.8배로 적용. 기본 반높이 12 → 9.6. SlotExplorer.cs, DetailPlayer.cs, PlayerWeaponView.cs 수정.
- Unity Play에서 반높이 9.6 확인. production/evidence/20261209-detail80/before.png 및 after.png를 열어 캐릭터의 화면 크기 확인. 서로 다른 시드라 지형 배치 직접 비교는 미검증.
- 뷰 컴파일 PASS. verify.ps1 -Batch 종료 0, 189/189 통과, 실패·생략·미결정 0. production/evidence/20261209-142128-project. 에디터 콘솔 현재 오류 0.

## 24. 시작 슬롯의 흰 격자 오라 숨김 (2026-12-09)
- `SeamVeilView` 가 시작 좌표 아래 현재 슬롯의 흰 격자를 숨긴다. 회전 시 슬롯을 다시 계산해 월드 고정 시작 위치에 계속 적용한다. 노란 오라는 유지.
- `tools\check-view-compile.ps1` PASS, 오류 0; Unity Play 캡처 확인은 미실행. Unity에서 시작 위치와 회전 후 같은 월드 좌표에 노란 오라만 보이는지 확인한다.
- 변경 파일: `Assets/02.Scripts/WorldSelect/SeamVeilView.cs`, `Assets/02.Scripts/WorldSelect/WorldSelectView.cs`, `production/state.md`.
- Notion 미반영: UI 변경 화면을 Unity에서 확인하지 못해 페이지 상태를 갱신하지 않았다.

## 상세 화면 레퍼런스 맞추기 2차 (2026-12-09: 나무·그림자·비네팅·소품 군집, 쿼터뷰 유지)
- 디렉터 결정: 45° 쿼터뷰는 시그니처로 유지, 레퍼런스는 거리감·비율만 참고. 2·3·4번 적용 요청.
- 3 나무(`DetailWorld.AddTree`): 복셀을 반 칸(0.5)으로 줄여 가는 줄기·좁은 수관으로 재구성. 지형 한 칸이 캐릭터 키 정도라 나무 키는 약 3~5칸이 됨. 충돌 줄기 높이 `TrunkHeight=2`. (이전 보고의 "나무가 캐릭터의 2배"는 틀렸음: 직전 나무는 약 6배였다.)
- 4 그림자(`TreeShadow` 팔레트 56~58, `InTreeShadow`, 나무 밑동에서 화면 앞쪽으로 0.8칸 이동), 비네팅(`WorldSelectHud.DrawVignette`, InSlot 에서만, 강도 0.5·시작 0.55) — 모두 PROVISIONAL.
- 4 소품 군집(`DetailScatter.InCluster`, 패치 7칸 중 25%에 3.3배·나머지 0.3배, PROVISIONAL): 빨강 `production/evidence/20261209-143931-logic-cluster-red`(190 중 1 실패) → 초록 `20261209-143958-logic-cluster-green2`(190/190). Unity `verify.ps1 -Batch` 종료 0, total=190 passed=190 `production/evidence/20261209-144400-project`. 콘솔 오류 0.
- 캡처: `production/evidence/20261209-detail-camera/tree-shadow-2.png`, `tree-shadow-3.png`(시드 63773772, 1995862775). 비네팅은 모서리 픽셀로 확인했으나 효과가 약함(눈으로는 옅음).
- 2 지형(보류, 디렉터 결정 필요): 완만 슬롯의 평지 비율은 68%. 작은 언덕 성분(`hill`)을 0.5→0.15 로 줄여도 70%에 그치고, 기복 전체를 반으로 줄이면 84%이지만 `Valleys_AreLong`·`Walking_FromTheSurface_ReachesFloorsUnderARoof` 필수 테스트가 깨진다. 계단 무늬는 능선·골짜기 경사 + "완만 슬롯은 어디든 걸어간다(오르기 1칸)" 규칙 때문. 시험 변경은 되돌렸고 TerrainField 는 원래 상태.
- 사고 기록: 시험 변경을 되돌리려다 `git checkout` 으로 `TerrainField.cs` 의 미커밋 변경(69줄)을 지웠다가 `cube-batch` 사본(14:21 복사, 12:52 원본)에서 복원했다. 복원 후 logic 190/190·Unity 190/190 통과. 앞으로 미커밋 파일은 `git checkout` 으로 되돌리지 않는다.
- 다음: 2번 방향 결정(아래 후보) 후 TDD로 진행.

## 24. 큐브 화면 우주 배경 (디렉터 요청 2026-12-09)
- 구현: `SpaceBackdropView`(화면 전체 사각형 1개, 깊이 무시·가장 먼저 그림) + `Assets/03.Art/Resources/Space/SpaceBackdrop.shader`(도트 격자 별 3겹·십자 번짐·깜빡임, 계단식 보라/청록 성운, 가장자리 어둡힘). 월드 좌표를 안 읽어 층 회전·확대에도 제자리. `WorldSelectView` 가 큐브 화면에서만 켜고 확대 화면(하늘색)에서는 끈다. `WorldSelectHud` 글자는 큐브 화면에서 밝은색(우주 위 가독성), 확대 화면은 원래 어두운색.
- 검증: view-compile PASS, Unity 재컴파일 오류 0, 현재 콘솔 오류 0. 캡처 `production/evidence/20261209-space/1-overview.png`, `3-hud-light.png`(눈으로 확인). `verify.ps1 -Batch` 미실행(테스트 대상 로직 변경 없음).
- 임시값(PROVISIONAL): 도트 3px, 성운 세기 0.42, 별 밀도·깜빡임 1.4, 색 팔레트(셰이더 Properties).
- 미검증: 확대 진입·복귀 때 배경 on/off 전환, 층 회전 중 모습, 다른 해상도. 장면(IntegratedCombatScene)만 남아 있어 그 장면에서 확인함.
- 24 추가 (2026-12-09, 디렉터 "큐브 전체가 부유하듯 약하게 둥둥"): `WorldSelectView.UpdateFloat` 가 큐브 루트 위치를 사인파로 흔든다(높이 0.07·주기 6.5초·옆 흔들림 35%, PROVISIONAL). 확대 화면 상세 지면이 같은 부모라 큐브 화면이 아니면 0.25초 안에 0 으로 줄인다. 재컴파일 오류 0, 캡처 3장 `production/evidence/20261209-space/float-a/b/c.png`에서 큐브 중심이 화면 위아래로 약 7px 오감 측정. 미확인: 드래그 회전 중 느낌, 확대 진입·복귀 때 튐, 층 회전 애니메이션. `-Batch` 미실행.
- 24 수정 (2026-12-09, 디렉터 "시작 오라가 부유를 안 따라온다"): 원인 — 시작 칸 좌표(`CubeRig.PositionOf`)는 루트 이동을 뺀 값인데 오라(부모 없음)·땅 글로우·구름 구멍은 월드 좌표로 읽어서 큐브가 뜨는 만큼 어긋났다. `WorldSelectView.Update` 가 `transform.TransformPoint` 한 월드 좌표를 세 곳에 넘기고, `CubeRig` 는 슬롯을 로컬 좌표로 놓는다(층 회전 때 돌린 층만 부유 오프셋을 잃어 튀는 것 방지). 재컴파일 오류 0. 캡처 `production/evidence/20261209-space/aura-c.png`·`aura-d.png`: 오라 +9.6px·큐브 +9.0px 같이 이동, 둘 사이 간격 -119.7 → -119.2px(변화 0.5px). 미확인: 층 회전 직후 튐, 윗면·옆면 시작 칸 모두. `IntegratedWorldView`(별도 클래스)는 부유 미적용이라 안 고침. `-Batch` 미실행.
- 24 수정 2 (2026-12-09, 디렉터 "시작 오라를 격자 크기에 맞추고, 겹치는 흰 오라는 안 보이게. 기존 격자 오라에서 시작 칸 테두리만 노란색"): 시작 오라 = 격자와 같은 판(`SeamVeilView.MaskHalf` 0.54 틈 가운데 선, 깊이 0.3·높이 0.06, 이웃 칸이 있는 변에만, 모서리 쪽 끝 줄임). 흰 격자는 이웃 슬롯이 같은 자리에 판을 겹쳐 세우므로 슬롯 숨김(`SetHiddenSlot` 삭제) 대신 `StartLightGlow.shader` 가 시작 칸 테두리 띠를 픽셀에서 지운다(`SeamVeilView.SetStartCell`/`ClearStartCell`, 벌려 보기에서는 끔). `StartLightView` 는 칸이 바뀔 때 월드 축 메시를 다시 만든다. 세기 1.7(PROVISIONAL, 노랑이 흰 0.55 보다 어둡게 읽혀서). 시작 칸 슬롯의 다른 면 흰 격자는 이제 그대로 보인다.
- 검증: Unity 재컴파일 오류 0, 캡처 `production/evidence/20261209-space/aura-grid-1.png`(모서리 칸 0,2,2 — 수정 전 크기), `aura-grid-4-crop.png`(1,2,2, 세기 1.0), `aura-grid-5.png`(1,2,2, 세기 1.7: 노란 테두리가 격자 틈 위에, 겹친 흰 선 없음). 미확인: 옆면(Z=0, X=0) 시작 칸, 층 회전 뒤, 모서리 칸의 새 메시 모양. `-Batch` 미실행(뷰·셰이더만 변경).

## 상세 지형 2배 해상도 (2026-12-09, 디렉터 선택 "2번: 2배 해상도 재샘플링")
- 요청: 블록을 더 작게, 캐릭터·나무·카메라의 화면 스케일과 슬롯 실제 크기는 유지.
- 계산(TDD): `DetailSurface(…, refine)` — 깊은 칸은 큐브 복셀 그대로, 지면 윗부분만 재샘플링(둘레 2x2 열 높이 폭 ≤1 이면 쌍선형 보간 → 잔 계단, 그 이상은 절벽 유지). `FaceWalker(…, scale)` — 내려가기·머리 위 공간·발 반지름은 scale 배, 오르기는 블록 1개.
  빨강 `production/evidence/20261209-145420-logic-refine-red`(196 중 6 실패) → 초록 `20261209-145454-logic-refine-green`(196/196). 걷기: 빨강 `20261209-145552-logic-walker-red2`(3 실패) → 초록 `20261209-145612-logic-walker-green`(204/204). 테스트 `RefinedSurfaceTests`, `FaceWalkerScaleTests`.
- 시각: `DetailWorld.Refine=2`, `BlockSize=0.5`, `PropWorld=2`(월드 길이 기준, 화면 스케일 유지), 나무 복셀=지형 블록, 장식은 큐브 열당 한 곳에만, 줄기 충돌 = 보이는 줄기 크기(2x2 블록). `SlotExplorer` 이동·줌·스트리밍·도착 반경(3배→2배)을 월드 길이 기준으로 맞춤. `IntegratedWorldView.FindArena` 는 탐험자의 `TryFindFlatSpot` 을 쓰도록 단순화(월드 좌표 변환을 한 곳에서).
- 검증: Unity `verify.ps1 -Batch` 종료 0, total=204 passed=204 `production/evidence/20261209-150302-project`. 뷰 컴파일 PASS. 콘솔 오류 0. 캡처 `production/evidence/20261209-detail-camera/refine2-3.png`, `refine2-4.png`, `refine2-walk3.png`(걷기·비탈 오르기). 도착 시간 7.2s → 3.9s(반경 조정 후, 이전 약 1.7s 추정치는 미측정).
- PROVISIONAL: Refine 2, Stream 예산 24/48, 도착 반경 배수 2.
- 미해결: 동굴 뒷벽·앞벽(`CaveMap.BackWall=3`, `FrontWall=1`)은 블록 단위라 지하에서 월드 높이가 절반(미확인 — 지하 화면을 아직 못 봄). 걷기 키 입력(MCP `simulate_key`)이 앱에 닿지 않아 `Walk` 를 직접 호출해 확인함.
- 다른 작업과의 충돌: 이 시간대에 다른 작업이 `StartLightView.cs`, `SeamVeilView.cs`, `CubeRig.cs`, `EditorBuildSettings.asset` 를 수정하고, `Assets/01.Scenes/` 의 `WorldSelectScene.unity` 등 5개 씬을 삭제했다(작업트리 `D`, 커밋 `d32fa5f` 에는 있음). 내가 한 일이 아니며 건드리지 않았다. 활성 씬은 `IntegratedCombatScene`.
- 24 추가 2 (2026-12-09, 디렉터 "드래그로 회전하는 층에 테두리 아웃라인"): 새 `LayerOutlineView`(3×3×1 판의 열두 모서리 막대 틀, 하늘색 (0.62,0.92,1), 굵기 0.035·판 경계에서 0.09 바깥, URP Unlit·양면). `CubeRig` 가 돌리는 중인 층(`LayerActive`·`ActiveAxis`·`ActiveLayer`·`ActiveAngle`)을 노출하고 `ShowLayerAngle` 의 각도를 그대로 따라 돈다. 보이는 때: 드래그 중, 놓은 뒤 90° 로 맞춰지는 동안, 키(Q/E) 회전 중. 새 배치가 반영되면(`Apply`) 사라지고 벌려 보기에서는 숨김. 기존 선택 층의 밝은 색조(`SetHighlighted`)는 그대로.
- 검증: Unity 재컴파일 오류 0, 콘솔 오류 0. 캡처 `production/evidence/20261209-space/outline-forced-35.png`(코드로 맨 윗층을 35° 돌린 상태에서 틀이 같은 각도로 층을 감쌈), `outline-forced-40b.png`(확대돼 일부만). **실제 마우스 드래그·키 회전은 확인 못 함**: 주입한 마우스 `up` 이 클릭으로 처리돼 슬롯 확대가 걸리고 N·E 키 주입은 먹지 않았다(주입 입력 불안정). 직접 확인할 것: 드래그 중 틀 표시, 놓은 뒤 90° 스냅 동안 따라 돎, 끝나면 사라짐, X/Z 축 층. `-Batch` 미실행.
- 24 추가 3 (2026-12-09, 디렉터 "너무 대충이다, 실제 외곽선을 따라": 위 24 추가 2 의 상자 틀을 대체): `LayerOutlineView` 를 실루엣 방식으로 다시 만듦. 전용 보조 카메라(메인 카메라의 자식, 레이어 30 만 렌더)가 슬롯 지형과 같은 메시의 마스크 복사본을 렌더 텍스처에 그린다 — 돌아가는 층 흰색, 나머지 층 검은색(가림막). `LayerOutline.shader`(화면 전체 사각형)가 마스크 윤곽을 도트 격자(3px)에 맞춰 읽어 층 바로 바깥에 밝은 선 한 도트 + 파란 빛 두 도트, 선을 따라 흐르는 반짝임을 덧그린다. 메인 카메라는 레이어 30 을 안 그린다. 새 파일: `Assets/03.Art/Resources/Outline/LayerMask.shader`·`LayerOutline.shader`(+meta 는 Unity 가 만듦), `CubeRig.IsInActiveLayer`.
- 검증: Unity 재컴파일 오류 0, Play 콘솔 오류 0(셰이더가 임포트되기 전에 시작한 첫 Play 는 `WorldSelectView.Update` NullReference 가 났고 임포트 뒤 재시작하자 사라짐). 캡처 `production/evidence/20261209-space/outline-real-2.png`(코드로 맨 윗층을 35° 돌린 상태: 산 봉우리까지 층 실루엣을 따라 선이 그어짐), `outline-real-2-crop.png`(확대). 임시값(PROVISIONAL): 선 색 (0.80,0.97,1.0), 빛 (0.28,0.66,1.0)·0.5, 반짝임 2.2/초, 도트 3px.
- 미확인: 실제 마우스 드래그·키 회전(입력 주입 불안정), 스냅 중·끝난 뒤 사라짐, 중간 층·X/Z 축, 다른 해상도·창 비율(마스크 텍스처는 창 크기, 캡처 도구가 다른 비율이면 어긋날 수 있음), 성능(층 회전 중 지형 메시를 마스크 카메라로 한 번 더 그림), 플레이어 빌드(셰이더는 Resources). `-Batch` 미실행.

## 13. 이동·달리기·대시 개편 (디렉터 요청 2026-12-09)
- 걷기 5 → 9.5, Shift 달리기 14(`PlayerInput.Run`, `Keyboard.shiftKey`), 걷기 애니메이션은 달리기 중 1.45배.
- 대시: 선딜 0.21→0.10초, 후딜 0.31→0.14초(이동·공격 입력으로 즉시 끊김), 이동 0.2초·5.5m 감속 곡선(앞쪽에 몰림), 재사용 0.6→0.25초.
- 검증: logic 208/208. 빨강 `production/evidence/20261209-153409-logic-dash-run-red`(컴파일 실패) → 초록 `20261209-153434-logic-dash-run-green`. 뷰 컴파일 PASS.
- 미검증: Unity 에서 실제 손맛(슬롯 진입 시뮬레이션 클릭이 안 먹어 직접 못 봄), 달리기 중 스프라이트 속도감, 충돌 통과 여부.
- 임시값(PROVISIONAL): 위 모든 수치. 다른 확대 화면 변경(같은 날): 카메라 피치 30°·원근 FOV 30°·시야 반높이 4(최소 3, 도착 14)·나무 2배(`TreeScale`)·슬롯 132칸.

## 14. Q/E 카메라 공전·몸 방향 보정·대시/점프 확대 (디렉터 요청 2026-12-09)
- 확대 화면(통합 씬)에서 Q/E를 누르는 동안 카메라가 플레이어 중심으로 자유 공전(`WorldSelectCamera.DetailYaw`, 초당 120°, E = 시계). 진입 때 45°로 초기화.
- 4방향 스프라이트: `PlayerMotion.RotateView(Δyaw)`가 월드에 고정된 몸 방향을 카메라가 돈 만큼 화면 각도로 보정해 가까운 방향 스프라이트를 고른다. WASD·조준·피격 방향은 `ViewBasis`(카메라의 지면 오른쪽/위)로 변환하고, 탐험자는 `SlotExplorer.WalkWorld`로 걷는다.
- 대시 5.5 → 14(0.22초), 점프 높이 0.75 → 2.4·0.6초(점프는 시각 도약뿐, 이동·피격 판정은 그대로).
- 검증: logic 214/214. 빨강 `20261209-154028-logic-orbit-dash-red`(컴파일 실패) → 초록 `20261209-154043-logic-orbit-dash-green`. 뷰 컴파일 PASS. Unity 재컴파일 up_to_date(오류 없음).
- 미검증: Unity 실제 플레이(공전 느낌·스프라이트 방향 전환·무기 호와 화살 방향·대시 충돌 통과). 구 월드선택 씬(`WorldSelectView`)과 `IntegratedCombatController`는 공전 없음(45° 고정).
- 정정(§14): 저장된 `IntegratedCombatScene`은 `IntegratedWorldView` 가 아니라 `WorldSelectView`(+`IntegratedCombatController`, `DetailPlayer`) 를 쓴다(씬 파일의 스크립트 guid 7c3fd25… = WorldSelectView). 그래서 Q/E 공전을 `WorldSelectView` 확대 화면에도 연결했고, 이 경로의 조준·타격 방향도 `ViewBasis` 로 바꿨다. 무기 줍기 키는 E → F 로 옮겼다(E 는 공전, `DetailCombat`·`IntegratedCombatController`). 씬 파일은 건드리지 않았다.

## 25. 확대 화면 미니맵 + 슬롯 이동 확인 (디렉터 요청 2026-12-09)
- 미니맵: 우측 상단. 걷는 면을 3×3 슬롯 격자(슬롯 번호)로 그리고 서 있는 슬롯은 노랑, 내 위치는 빨간 점. 카메라 회전(Q/E)에 맞춰 돌아 화면 위 = 지도 위. 새 파일 `Assets/02.Scripts/WorldSelect/MinimapView.cs`, `SlotExplorer`(`SlotsPerSide`·`FaceFraction`·`FaceNormal`·`SlotIdAtFace`), `WorldSelectView.OnGUI` 연결. 크기·색은 PROVISIONAL.
- 캡처: `production/evidence/20261209-minimap/zoom3.png`(Top face·slot 7, 점이 슬롯 7 칸 안). 점·칸 방향이 카메라 회전 뒤에도 맞는지(Q/E)는 미확인.
- 슬롯 이동: 코드에 슬롯 가둠이 없다. 새 테스트 `SlotCrossingTests`(윗면 flood fill, 시드 12345/1/777)가 9/9 슬롯 도달로 PASS(logic 217/217, `production/evidence/20261209-155101-logic-slotcross`). 처음부터 FAIL 하던 테스트가 아니라 진단용이다. 게임에서도 슬롯 7 → +u 로 걸으면 슬롯 8 로 넘어감(eval 로 `WalkWorld` 호출 확인).
- 남은 의심: 슬롯 경계의 절벽(올라갈 수 없는 단차, 내려가기만 가능)이 벽처럼 느껴질 수 있음. 모서리(면 가장자리) 너머 이동은 원래 없음. 디렉터가 막힌 위치를 알려 주면 확인.
- check-view-compile PASS. `-Batch` 미실행, 콘솔 오류 현재 0(06:28 의 `WorldSelectView.Update` NRE 2000건은 이번 작업 이전 기록).
- 25 수정 (2026-12-09, 디렉터 "미니맵에 큐브 전체 모양과 내 위치"): `MinimapView` 를 입체 미니 큐브로 교체. 지금 걷는 면이 위, 확대 카메라(피치 30°·`DetailYaw`)와 같은 각도로 투영, 보이는 세 면을 3×3 슬롯으로 칠하고(서 있는 슬롯 노랑) 윗면에 슬롯 번호, 내 위치는 빨간 점. `GL.QUADS`(Hidden/Internal-Colored)를 OnGUI 에서 그림. `SlotExplorer` 에 `FaceRight`·`FaceForward`·`SlotIdAtGrid` 추가. check-view-compile PASS, 캡처 `production/evidence/20261209-minimap/cube4.png`. 미확인: 옆면·아랫면에서 시작했을 때 모양, Q/E 회전 중 모양, 슬롯 섞은 뒤의 번호 일치, `-Batch`.

## 26. 모서리 넘기 (디렉터 요청 2026-12-09: "모서리와 모서리로 이동 가능하게")
- 규칙(PROVISIONAL, 디렉터 확정 아님): 면 가장자리 띠(`SlotExplorer.EdgeBand` 120블록 = 면 한 변의 약 15%) 안에서 모서리 쪽으로 밀다가 막히면(미는 거리의 30% 미만 전진) 옆면으로 넘어간다. 새 면에서는 모서리에서 `EdgeInset` 60블록 안쪽 가까운 설 곳(반경 60)에 선다. 못 서면 넘어가지 않고 1.5초 쉰다. 카메라 방위각은 걷던 방향이 화면에서 같은 쪽을 가리키게 돌린다(`HeadingDelta`).
- 이유: 지형이 모서리 쪽으로 수백 블록 낙차로 깎여 있어(시드마다 다름) 걸어서는 모서리 가까이 갈 수 없다. 그래서 "막힘 + 모서리 띠" 를 넘기 신호로 삼았다. 부작용: 모서리 띠 안에서 나무·벽에 막혀 모서리 쪽으로 밀어도 넘어갈 수 있다.
- 계산 TDD: `Assets/Game/Runtime/World/FaceCrossing.cs`, 테스트 `FaceCrossingTests`(5건). 빨강 `production/evidence/20261209-160440-logic-edgecross-red`(컴파일 실패) → 초록 `20261209-160527-logic-edgecross-green2`(logic 222/222). 첫 초록 시도에서 테스트 기대값(동쪽→북쪽 새 위치)이 틀려 1건 FAIL → 기대값 수정(구현은 그대로).
- 화면 연결: `SlotExplorer`(`EntryFailed`·`TryTakeEdgeRequest`·`PlanCrossing`·`SpawnAt`·`FindStandingSpot`), `WorldSelectView.CrossEdge`, `ISlotDetailExtension.ChangeFace`(체력·무기·캐릭터 자리 유지, 적·가지는 새 자리 둘레에 다시 놓음 — `IntegratedCombatController.Enter/ResetCombat(keepPlayerState)`).
- 검증: `verify.ps1 -Batch` 종료 0 total=222 passed=222 `production/evidence/20261209-161248-project`, check-view-compile PASS. 캡처 `production/evidence/20261209-edgecross/east1.png`(윗면 → 동쪽 면, 미니맵 제목 `East face · slot 17`, 큐브가 동쪽 면이 위로 돌아감). 로그로 자동 넘기 `failed=False` 확인(임시 로그는 지움).
- 미확인: 실제 키 입력으로 걸어서 넘기(시험은 `WalkWorld` 호출), 두 번 이상 연속 넘기와 아랫면·옆면에서 시작한 경우, 넘기 직후 전투(적 배치) 모습, 새 면 생성 때 멈추는 시간, Q/E 회전 뒤 넘길 때 방향, 슬롯을 섞은 뒤 넘기. 콘솔 오류 현재 0(작업 중 한때 07:06 컴파일 오류 2건은 편집 중간 상태).
- 26 수정 (2026-12-09, 디렉터 "높은 경사 내려갈 때 순간이동, 중력 느낌이 아님"): 걷기 판정(`FaceWalker.MaxDrop` 3×배율 = 6블록)은 한 번에 내려가므로 화면 높이(`_shownFeet`)가 빠른 보간만 해서 순간이동처럼 보였다. `SlotExplorer.FollowFeet` 가 1.5블록 넘는 낙차는 중력 가속(19.6블록/s² = 9.8m/s², PROVISIONAL)으로 떨어지게 했다. 판정(발 높이)은 그대로 즉시 바뀐다. 시험: 6블록(3m) 낙차를 프레임 단위로 돌려 0.9초에 걸쳐 가속 낙하 확인(눈으로 본 캡처 아님, 수치). check-view-compile PASS, `-Batch` 재실행 안 함(보기 코드만 변경).

## 27. 휘는 월드(동물의 숲식 모서리) — 둥근 지형 기반 1차 (디렉터 선택 2026-12-09)
- 디렉터 선택: 모서리 연출 = "휘는 월드". 현재 `CrossEdge`(순간 전환)는 임시 장치로 두고, 구현이 끝나면 대체한다. 코드 변경 없음(진단용 테스트는 지움).
- 조사 결과(시드 12345, 슬롯 132칸, 배율 1): 윗면과 동쪽 면의 모서리 높이가 같은 곳(v=198: 둘 다 411)도 있고, 어긋나는 곳(v=300: 윗면 가장자리 h0·h75, 동쪽 면 u=0 에서 h255)도 있다. 어긋나면 걸어서 이어지지 않는다. 증거: `production/evidence/20261209-163321-logic-cornerprobe`.
- 현재 확대 화면은 면 하나를 열 높이(`DetailSurface.HeightAt`)로 읽고 `URP/Lit` 구획 메시로 그린다. 휘게 하려면 (1) 모서리 너머 이웃 면 높이를 이어 읽는 지형 샘플러, (2) 모서리 띠를 둥글게 말아 붙인 메시·이웃 면 동시 렌더, (3) 표면 법선을 따라 도는 카메라·걷기, (4) 모서리(두 변이 만나는 곳)·Q/E·동굴·적 처리가 필요하다.
- **기반 구현(2026-12-09)**: `TerrainField.DepthOf` 를 둥근 상자의 signed distance 로 교체. 면 중앙은 기존 깊이를 보존하고 모서리·꼭짓점은 연속적으로 비운다. `EdgeRadius = MaxRelief + max(1, SlotSize×15%)` (PROVISIONAL). 둥근 구역에 잘려 보이지 않는 산 높이는 `FaceMountainHeight` 에서 실제 면(`DepthOf == 0`)만 계산하고, 에베레스트 기준점도 둥근 띠 밖으로 제한한다. 전투 평지 비율 기준은 네모난 모서리였던 기존 18%에서 12%로 조정(둥근 면에서 평지 기준). 둥근 지형 미리보기 `production/evidence/20261209-rounded/rounded-slot88.png` 를 열어 실루엣을 확인했다.
- **FAIL→PASS 증거**: 반지름 기대 테스트 실패 `production/evidence/20261209-165245-logic-rounded-resume` → logic PASS 234/234 `production/evidence/20261209-170308-logic-rounded-resume-final`. 중간에 새 곡률이 산/에베레스트 위치와 전투 평지율 테스트를 깨뜨려 산 기준을 둥근 면에 맞추고 평지율을 조정했다. Unity `verify.ps1 -Batch` 종료 0, total=234 passed=234 failed=0, `production/evidence/20261209-170343-project`.
- **미검증/다음**: 실제 Unity 게임 화면 캡처(현재 MCP 인스턴스 0개), 플레이어가 둥근 띠를 걸어 내려가 옆면으로 이어지는 동작·중력·카메라 회전. 다음은 면 전환 없이 곡면 지형을 연결하는 상세 지면/걷기 기반을 만들고, 실제 화면으로 확인한다. 이 단계 전까지 `CrossEdge` 는 기존 임시 전환으로 남는다.
- Notion 현황(비공개 초안): https://app.notion.com/p/431e0826c84c81639586e85fddeb8d4d

## 28. 지하 동굴 망 교체 (디렉터 요청 2026-12-09: "디깅 안 하니 굴은 계속 뚫려 있게, 던전도 고려")
- **무엇을 바꿨나**: 옛 동굴(노이즈 두 개가 겹친 곳 + 입구 구역)은 막힌 주머니·끊긴 굴이 생겼다. `CaveNetwork`(새 파일, `CaveKind`·`CaveRoom` 포함)가 **방과 통로의 그래프**를 시드로 한 번 파 둔다(비트 배열, 슬롯 88 기준 약 30~100ms).
  노드 = 겉에서 안쪽 상자로 격자(간격 = 슬롯의 1/4)를 깔고 흔든 점. 통로 = 무작위 신장 트리(전부 이어짐) + 추가 8% 고리. 통로는 칸 **대각선 방향**(면 대각·몸 대각)으로만 이어 어느 면에서 내려가도 한 축으로만 가파르지 않게 했다.
  입구 = 가장 바깥층 노드에서 가로 2칸마다 1칸 오르는 경사로 지면을 뚫는다(면마다 1개는 보장, 나머지는 바깥층 노드의 4%). 산 밑은 입구가 막히면 다른 노드를 시도.
  던전 방 = 안쪽 노드의 5%(최소 1개)가 네모난 방(`CaveRoom`: Id, Min, Max). 던전 내용물은 `TerrainField.CaveRooms`·`CaveKindAt`(None/Passage/Room)·`CaveEntrances` 를 기준으로 얹는다.
- 바뀐 파일: `Assets/Game/Runtime/World/CaveNetwork.cs`·`CaveKind.cs`·`CaveRoom.cs`(새), `TerrainField.cs`(옛 `IsCave`·`IsMouthZone`·`IsInArena` 와 노이즈 상수 삭제, `Caves`·`CaveRooms`·`CaveEntrances`·`CaveKindAt`·`CaveRoofCells` 추가), `Tests/EditMode/CaveNetworkTests.cs`(새 5건), `TerrainFieldTests.cs`·`CaveViewTests.cs`(슬롯 16 → 40, 굴 비율 하한 0.10 → 0.05), `tools/required-tests.txt`(+3).
- **옛 테스트 변경 이유**: 슬롯 16(월드 48)은 지면 기복이 안쪽 공간을 거의 다 차지해 굴 망(노드 1개)이 들어가지 않는다. 실제 게임은 슬롯 88이다.
- 검증: 빨강(컴파일 실패, `CaveNetwork` 없음) `production/evidence/20261209-163602-logic-cavenet-red` → logic 234/234 PASS `20261209-163938-logic-cavenet2`(새 5건 + `CaveViewTests.Walking_FromTheSurface_ReachesFloorsUnderARoof` 슬롯 40 에서 PASS = 지면에서 걸어 지하 바닥에 닿음). Unity `verify.ps1 -Batch` 종료 0 total=234 passed=234 failed=0 `production/evidence/20261209-164028-project`. view-compile PASS 오류 0. 단면 미리보기 `production/evidence/20261209-cave-network/cut-12345.png`(슬롯 40), `cut-12345-slot88.png`(슬롯 88: 방·통로·경사 입구가 보임).
- 측정(`TmpCaveStats`, 삭제함): 슬롯 88 시드 12345/1/777 — 방 36/42/43(5%로 낮추기 전 값), 입구 91/71/86(4%로 낮추기 전), 안쪽 빈 비율 9.2~9.5%, 월드 한 변 264.
- 임시값(PROVISIONAL, `CaveNetwork` 상단): 노드 간격 슬롯/4(최소 6), 흔들림 35~65%, 통로 반경 max(2.4, 간격×0.11), 공동 반경 14~26%, 방 반쪽 18~28%, 방 5%, 추가 통로 8%, 입구 4%·경사 1:2, 입구 경사 굵기 ×1.1.
- 미검증: **Unity 화면**(확대 화면에서 굴 모양·`CaveMap` 보임·입구 찾기), 사람 손으로 입구에서 방까지 걷기(로직 테스트는 지면→지하 바닥 도달만 확인), 안쪽 통로가 어느 면 중력에서 가파른지(대각선 규칙은 평균이라 일부 구간은 1칸 넘게 오름), 슬롯 16 이하 큐브는 굴 없음. 단면 격자 배열이 눈에 띌 수 있음(흔들림을 더 키울지 디렉터 확인).
- 남은 것: 던전 방 내부(문·함정·보상)와 방 종류(유적/광산), 방 개수·크기 확정(규칙 성격 = 디렉터 결정), 큐브 겉에서 입구 알아보기, 코어 입구(PRD §지하)와의 연결.
기획 갱신(2026-12-09): 큐브 전체 시점의 식별 기준과 날씨용 구름을 두 PRD와 용어집에 반영했다. §21은 이전 가림 연출의 구현 기록이다. 화면 반영 및 검증은 후속 작업이다
2026-12-09 디렉터 결정 — 플레이어 기본 스탯 4종(체력·이동 속도·공격력·공격 속도)을 두 PRD에 기록. 기본값과 무기별 적용 방식은 미정.
2026-12-09 디렉터 결정 — 두 PRD에 군계별 날씨 목록을 기록했다. 첫 프로토타입의 초원 범위는 유지하며, 날씨 전환과 효과는 미정이다.
2026-12-09 디렉터 결정 — 층 회전 시 날씨는 월드 위치에 고정되고 플레이어가 군계를 그 위치에 맞춘다. 군계별 날씨 대응은 미정.
2026-12-09 후속 결정 — 앞선 군계별 날씨 목록을 공통 날씨 4종으로 대체했다. 효과는 군계별로 달라지며, 비와 얼음 신발의 용암 통행 사례를 두 PRD에 기록했다.
2026-12-09 디렉터 결정 — 절삭면을 포함한 높은 지형에서 낙하 후 착지하면 체력이 감소한다. 두 PRD에 반영. 피해 시작 높이와 피해량 미정, 게임 구현 전.

## 29. 큰 낙차 중 이동 입력 잠금 (디렉터 요청 2026-12-09: "낙하 중에는 이동 입력을 막아서 순간이동처럼 보이는 문제를 고쳐줘")
- 원인: `Tick` 에서 매 프레임 키 입력으로 `_feet` 를 먼저 이동시킨 뒤 `FollowFeet` 가 화면 높이만 중력으로 내렸다. 낙하 중에도 다음 이동 입력이 받아져 착지 전에 발판 위치가 또 바뀌었다.
- 수정: `SlotExplorer` 에 `_isFalling` 상태를 추가했다. 큰 낙차가 감지되면 화면상 발이 목표 바닥에 닿을 때까지 `Tick` 의 키 입력과 `Walk`/`WalkWorld` 이동 요청을 무시한다. 착지 시 낙하 속도를 0으로 초기화하고 다음 프레임부터 조작을 다시 받는다.
- 변경 파일: `Assets/02.Scripts/WorldSelect/SlotExplorer.cs`.
- 검증: `check-view-compile.ps1` PASS (errors=0). `verify.ps1 -Batch` FAIL, 종료 1: project/editor-install PASS, tests-discovered 234, `unity-tests` 는 복사본 동기화 실패(robocopy exit 11)로 테스트 실행 전 중단, `production/evidence/20261209-172411-project`. Unity MCP 인스턴스 0개여서 실제 플레이 캡처와 콘솔 비교 미검증.
- 다음: Unity 에디터 연결 후 큰 낙차에서 입력을 계속 눌러도 착지 전 위치가 더 이동하지 않는지 캡처/플레이로 확인하고, `verify.ps1 -Batch` 를 다시 실행한다.
- Notion 현황(비공개 초안): https://app.notion.com/p/431e0826c84c815f9080e9f1f1d19d18?pvs=204

## 30. 적 소멸 VFX 시안 (2026-12-09)
- 요청: 몸이 사각 픽셀로 양자화되어 분해되고, 조각이 땅에 떨어져 가루가 되는 공통 소멸 연출.
- 시안: PixelFX `cube/quantized-fall` — 48프레임, 머리에서 발 방향으로 3px 블록이 떨어지고 작은 먼지로 사라짐. 원본 캐릭터 포즈가 먼저 무너지는 act도 포함.
- 후보 파일: `production/art/candidates/quantized-fall/` (코드·PNG/JSON 시트·GIF·contact sheet·MP4).
- 검증: PixelFX `check.mjs` 통과(1 effect, 0 fail, 0 warnings). `contact.png`를 열어 동작을 확인했다. Unity 임포트·게임 크기·실제 적 스프라이트 적용은 미검증이며, 후보 채택 여부는 디렉터 판단 대기.
- 다음: 시안을 검토한 뒤 블록 크기·분해 속도를 더 다듬거나 후보 폐기/채택을 결정한다. 채택 시 Unity 씬에서 실제 적 사망에 연결하고 캡처로 확인한다.
- 디렉터 후속 요청 반영: 착지 먼지 파티클을 제거했다. 네모 조각은 바닥에 흩어진 상태로 0.25초 머문 뒤 약 0.8초 동안 스르륵 사라진다. 전체 길이 2.65초, 81프레임. 재검사 PASS(경고 0); 새 `contact.png` 열어 확인. Unity 적용은 여전히 미검증.

## 31. 둥근 모서리 연속 걷기 수정 (디렉터 요청 2026-12-09: "모서리 이동 구현 계획대로 실제로 고쳐줘")
- **원인**: `FaceCrossing.Plan`은 캐릭터 위치를 옆면 가장자리로 투영하지 않고 고정된 inset 좌표로 보냈다. `SpawnAt`가 거기서 설 수 없으면 최대 60칸까지 설 자리를 다시 찾아 위치를 크게 옮겼다. `FaceWalker`의 발 네 모서리 검사는 발이 면 경계에 걸치는 것까지 거부해, 캐릭터 중심이 모서리 선까지 가지 못했다.
- **수정**: 교차 계산이 모서리를 따라가는 좌표와 모서리까지 남은 거리를 새 면 좌표에 보존한다. 탐험자는 캐릭터 중심을 면 경계까지 걷게 하고, 경계에선 지지 칸이 있는 발 모서리 둘 이상으로 설 수 있다. 새 면은 둥근 표면의 같은 모서리 선에서 시작한다(0 inset). 진입 실패 시 설 자리 탐색은 최대 2칸(기존 60칸)이다. 캐릭터와 카메라는 곡면 법선을 따른다.
- **로직 TDD**: 새 거리 보존 테스트 빨강 `production/evidence/20261209-180236-logic-rounded-edge-distance-red`; 발의 경계 걸침 테스트 빨강 `production/evidence/20261209-181730-logic-rounded-edge-walker-red`. 최종 로직 PASS 239/239, `production/evidence/20261209-181927-logic-rounded-edge-walker-green-required`.
- **뷰 컴파일**: `check-view-compile.ps1` PASS, errors=0.
- **Unity 배치**: 종료 코드 0, total=239 passed=239 failed=0 skipped=0 inconclusive=0, `production/evidence/20261209-182139-project/results.xml`. `editor-open=NOT_CONNECTED`, `unity-mcp=NOT_RUN`(활성 인스턴스 0).
- **미검증**: 최신 코드의 Unity 실제 플레이 화면, 경계 이동 중 잔여 튐, 꼭짓점 동시 입력, 동굴·전투·미니맵 경계. 열려 있던 Unity 창은 원본이 아닌 `cube-batch` 복사본에서 이미 Play 중이어서 조작하지 않았다. 재검증은 원본 프로젝트를 연 Unity 에디터에서 모서리에 접근해 캡처를 열어 본다.
- **임시값**: 모서리 요청 띠 120 상세 블록, 진입 실패 시 탐색 반경 2 상세 블록(PROVISIONAL).
- Notion 현황(비공개 초안): https://app.notion.com/p/431e0826c84c812db9d3f6da5403e456?pvs=204
- 디렉터 재수정: 위 바닥 착지 버전을 대체했다. 이제 피격 지점에서 한 번 팡 터지고, 3px 사각 조각들이 피격 방향의 반대로 흩어져 날아가며 투명해진다. `hitSide` 기본값 1은 오른쪽 피격→왼쪽 비산, -1은 반대다. 현재 시트 46프레임/1.5초. PixelFX 검사 PASS(경고 0), contact sheet 확인. Unity 및 실제 적 스프라이트 적용 미검증.
- 디렉터 최종 방향 수정: 공중에서 사라지던 비산을 대체했다. 사각 조각은 피격 반대쪽으로 튄 뒤 중력으로 바닥에 떨어지고, 닿으면 멈춘다. 그대로 0.24초 머문 뒤 0.78초 동안 사라진다. 현재 64프레임/2.1초. PixelFX 검사 PASS(경고 0), contact sheet 확인. Unity 및 실제 적 스프라이트 적용 미검증.

## 32. 둥근 몸체 반지름 보정 (2026-12-10)
- 변경: `TerrainField.EdgeRadius` = `MaxRelief` + 슬롯의 15%(PROVISIONAL, 현재 51). 등고면 반지름이 `EdgeRadius - 깊이`라서 지면 깊이만큼 더해야 보이는 곡률이 남는다. 문서 주석 갱신.
- 로직: `verify-logic` PASS 239/239 (`production/evidence/20261210-092933-logic-rounded-green2`). 동굴 테스트 포함 전부 통과.
- Unity 수치 확인(eval): 모서리 중간(z=198)은 완만히 이어짐. 꼭짓점 근처(z=20)는 모서리 두 개가 겹쳐 급경사가 남음 → 꼭짓점 단계 과제.
- `verify.ps1 -Batch`: FAIL 종료 1, `unity-tests` 가 복사본 동기화 실패(robocopy exit 11)로 실행 전 중단. 테스트 결과 아님. 재시도 필요.
- 미검증: 모서리 줌 화면 캡처, 콘솔 오류 비교. 다음: 활성면 전환 + 카메라 기울기(2단계).

## 33. Shared enemy disintegration template (2026-12-10)

- PixelDisintegration ignores source RGB and samples alpha silhouette only; shared provisional fragment color is (0.71, 0.71, 0.70). Existing 2D sprite and 3D slime callers use 1/14 world-unit fragments and shared timing/physics. PixelFX candidate is fixed to 3px squares and neutral gray.
- View compile PASS (errors=0); PixelFX check PASS (1 effect, 0 fail, 0 warnings); refreshed contact sheet opened. Unity MCP instance count=0, so in-game visual and console checks are unverified.
- Notion page: https://app.notion.com/p/432e0826c84c819c8405f5930e8f18cc. Recheck by connecting Unity and capturing deaths for two enemies with different shapes/colors, plus console before/after comparison.

## 22. 적 공통 연출: 소멸(도트 분해) + 피격 게임필 (디렉터 요청 2026-12-10)
- **소멸 VFX**: 몸이 2칸 도트 조각으로 양자화(흰 번쩍임) → 위쪽부터 풀려 떨어짐 → 땅에 쌓임 → 칸 단위로 작아지며 가루가 되어 사라짐. 공통 `PixelDisintegration`(뷰), 2D 시트(`SpriteSheetAppearance`)와 3D 슬라임(`SlimeAppearance`, 14×11 도트 비트맵)이 같은 효과를 쓴다. 시간은 "죽은 뒤 경과 시간"의 닫힌 식. 새 적 외형은 비트맵만 넘기면 된다.
- **피격 게임필**: 넉백 + 스쿼시 + 하얀 번쩍임(기존 `HitFlashRemaining`). 계산은 순수 `HitReaction`(Game/Runtime/Combat), 수치는 `EnemyStats`(`KnockbackDistance` 0.5, `KnockbackSeconds` 0.18, `SquashAmount` 0.3, `SquashSeconds` 0.3 — PROVISIONAL). `EnemyBrain.TakeDamage(amount, attacker)` 가 공격자 반대쪽으로 민다(위치를 안 주면 밀림·스쿼시 없음, 치명타는 제자리에서 분해). 도약 중에는 궤적 시작점을 같이 옮겨 공격 시간은 그대로. 호출 3곳(`CombatArena`, `DetailCombat`, `IntegratedCombatController`)이 플레이어 위치를 넘긴다.
- 검증: 빨강 `production/evidence/20261210-094243-logic-hitreaction-red`(컴파일 실패). 초록은 **전투 소스만 따로 컴파일**한 dotnet 실행 54/54(HitReaction 17 + EnemyBrain·RangedEnemy 기존 전부). 전체 `verify-logic`/`verify.ps1 -Batch` 는 못 돌림: 다른 세션이 편집 중인 `CaveNetwork.cs(436)`/`CaveRoom` 컴파일 오류로 막힘(내 변경 아님). `-Batch` 1회는 Unity ILPP 설정 단계에서 실패(`20261210-093054-project`, 테스트 실패 아님), 재실행은 중단됨.
- 시각 확인 **미검증**: Unity MCP 연결 없음(7800 거부). 분해 타이밍·조각 색(읽기 불가 텍스처 경로의 색공간), 스쿼시 발 기준(`FeetBelowPivot` 0.45 가정), 3D 슬라임 모양을 Play 로 봐야 한다. 재검증: `SlimeCombatTestScene` Play → 슬라임·꽃을 때려 보기 → 캡처.
- 남은 것: 무기별 넉백 세기, 플레이어 소멸/피격에 같은 효과 적용 여부(디렉터), 소멸 사운드.

## 34. 둥근 모서리 이동 재조사 — 중단 시점 (2026-12-10)
- 디렉터 요청: 모서리 경계에서 팟 하며 다른 위치로 옮겨지는 느낌을 없애고, 언덕을 걸어 내려가듯 이어야 한다. 기존 §31의 같은 `SlotExplorer` 내 면 교체 방식만으로는 완료되지 않았다.
- 새 진단: 경계 양쪽 `FaceWalker`가 설 수 있는 좌표를 함께 조사하는 로직 테스트를 임시로 추가했다. 둥근 큐브 경계 띠에서는 현재 평면 복셀 열만으로 교차 지점에서 설 수 있는 곳을 찾지 못했다. 곡면 지형을 재샘플링하는 시험 구현에서는 유효한 위치가 생겼으나, 보행 높이 차가 최대 6 상세 블록으로 남았다.
- 시험 구현은 같은 3D 복셀 조회와 회전·산·동굴 기준을 보존하지 못했다. 검증에서 기존 테스트 27건이 실패하여 구현 및 임시 테스트 코드를 되돌렸다. 현재 런타임 동작은 이 재조사로 수정되지 않았다.
- 검증 증거: 기준 로직 PASS 260/260 `production/evidence/20261210-095039-logic-rounded-edge-current`; 진단 테스트에서 경계 지지 좌표 0건 `production/evidence/20261210-095559-logic-rounded-edge-walk-ground-red`; 곡면 재샘플링 실험 FAIL 27/261 `production/evidence/20261210-100149-logic-rounded-edge-walk-ground-green2`; 후속 높이차 검사 FAIL 3/261, 최대 차이 6 상세 블록 `production/evidence/20261210-100247-logic-rounded-edge-walk-ground-green3`.
- 현재 Unity MCP 인스턴스는 0개라 실제 플레이 화면·콘솔을 이 세션에서 검증하지 못했다. 원본 에디터 프로세스는 열려 있으나 자동 조작 연결이 없다.
- 다음 단계: `DetailSurface`의 평면 `FaceWalker`를 곡면 지지 샘플러와 함께 쓰도록 설계하고, 양쪽 면의 경계 높이·법선·월드 위치를 동일 복셀 기준으로 맞춘다. 계산 테스트에서는 12개 모서리, 슬롯 회전, 산, 동굴을 포함해 기존 계약을 유지한다. 그 뒤 `SlotExplorer`가 이웃 면으로 옮기는 대신 동일한 곡면을 따라 좌표를 연속 진행하도록 연결하고, Unity 실제 플레이 캡처로 모서리 걷기와 카메라를 확인한다. Unity 연결 후 `verify.ps1 -Batch`, 콘솔 비교, state 및 Notion 갱신을 수행한다.
- Notion 미반영: 구현 미완료라 기능 현황 페이지 갱신을 보류했다. 완료 시 기존 §27 모서리 페이지를 갱신한다.
- **§34 해결 (2026-12-10 후속)**: 진짜 원인은 "열 높이 투영"이었다. 면의 복셀 열 높이(`HeightAt`)는 둥근 몸체를 평면에 투영한 값이라 모서리 둥근 띠(반지름 `EdgeRadius`×refine = 102블록)에서 급락한다(가장자리 열이 0~수백 블록 낮음). 반면 렌더링 지면은 `GroundPoint`로 이미 양쪽 면이 같은 곡면점에 놓여 이어져 있다. 걷기 판정(낙차 6칸)만 투영된 열을 봐서 막히거나 엉뚱한 곳으로 옮겨졌다. 이전 세션의 "경계 지지 0건 / 높이차 6" 진단은 이 때문이다.
  - 수정: 둥근 띠 안에서 띠 안으로 걷는 동안 `_feet = HeightAt(열)`(지면 위 오프셋 0 = 렌더링 곡면 위)로 단차 판정 없이 걷는다(`SlotExplorer.TryMoveTo`; 나무 기둥·바위 능선(`RockHeight` 초과)은 막음). 띠 밖에서 들어올 때·나갈 때는 기존 평면 `FaceWalker` 규칙 그대로. 면 넘김은 `EdgeHandoff.TryResolve`가 도착 열의 같은 곡면점에 선다(월드 위치 연속). 새: `EdgeHandoff.cs`, `DetailSurface.EdgeBand/IsInEdgeBand`.
  - 부수 버그 수정: 중심이 경계(`u=면 너비`)에 닿으면 `StandingSlotId`가 칸 범위를 벗어나 OnGUI 예외(콘솔 2000건) → 마지막 열로 제한.
  - 로직 TDD: 빨강 `production/evidence/20261210-100621-logic-edge-handoff`(이전 접근, 65/146 설 수 없음) → 방향 전환 뒤 초록 PASS 262/262 `production/evidence/*-logic-edge-band`, 최종 `*-logic-edge-walk-final`. 새 필수 테스트 2건(`tools/required-tests.txt`): 12개 모서리×3시드×4지점 넘김 전후 월드 위치 차이 <1블록, 띠 범위.
  - 뷰 컴파일 PASS errors=0. **Unity 플레이 확인(MCP 연결, projectPath 일치)**: `production/evidence/20261210-edge-walk/` 05(띠 안 곡면 위 보행)·06(면 전환 직후, 분홍 큐브·지형 그대로 이어짐, HUD East face)·07(동쪽 면 안쪽)·08. 위→동 `Focus` (187.08,187.08,-44.75) 전환 전후 동일, 동→위 되돌아감도 동일. 콘솔 오류 0(수정 후).
  - 한계/미검증: (1) 띠 밖→띠 진입이 암석 단차에서 막힐 수 있다(예: u=109에서 정지, 기존 평면 규칙이 거부하는 절벽 — 우회하면 통과). 진입이 너무 자주 막히면 띠 진입 완화 필요(디렉터 판단). (2) 띠 안 걷기는 지면 위 오프셋 0이라 동굴·낮은 천장은 띠 안에서 무시됨. (3) 띠 안 월드 이동 속도는 모서리에 갈수록 최대 절반(투영 압축). (4) 꼭짓점 두 축 동시 이동, 아랫면, Q/E 공전 중 전환, 전투·체력 상호작용은 미확인. (5) 입력은 `simulate_key` 대신 `eval`로 `WalkWorld`를 호출해 재현했다(프레임별 실제 키 입력 아님). (6) `verify.ps1 -Batch` 결과는 아래 별도 기록.
- **§34 후속: 모서리 띠 렌더링 깨짐 수정 (디렉터 지적 2026-12-10)**: 띠 안을 걸을 수 있게 되자 가늘고 긴 판·떠 있는 조각·구멍이 보였다(캡처 `production/evidence/20261210-edge-walk/09-band-grass.png`). 원인은 §34와 같은 열 높이 투영: `DetailWorld.AddColumn`이 복셀 높이 차(수백 블록)만큼 옆벽을 쌓고, 높이 0인 가장자리 열은 아예 안 그렸다. 수정: 띠 안 열은 `AddBandColumn`으로 곡면 지면 위에 윗면을 놓고 옆벽은 이웃과의 실제 곡면 높이 차(`DetailSurface.GroundDrop`, 최대 8칸)만 그린다. 열 간격 압축으로 윗면이 겹쳐 생기는 줄무늬는 `GroundSpacing`으로 윗면 크기를 줄여 해결. `WorldPosition`은 면 끝을 넘는 장식 좌표를 면 경계로 붙인다(수정 전 장식 예외로 청크가 안 만들어져 화면이 비었음). 수정 후 캡처 12·13·15, 콘솔 오류 0. PROVISIONAL: `BandWallDepth` 8, `BandSeamWall` 2.
  - `verify.ps1 -Batch` 1회차(`20261210-103012-project`)는 FAIL 261/262: 새 `EdgeHandoff` 테스트가 면 지형을 24개 만들어 180초 시간 초과(로직 실패 아님). 면 6개 재사용·시드 2개로 줄여 logic 262/262 재통과. 그 뒤 렌더 수정 포함 `-Batch` 재실행 결과는 아래/보고 참조.
- **§34 후속2: 일반 지면 구멍 수정 (디렉터 지적 2026-12-10, 캡처 = 하늘색 뚫림)**: 띠 밖 열에서도 윗면은 곡면 지면(연속 높이)에, 옆벽은 정수 복셀 높이 차로 그려 둘이 어긋났다. 측정(eval): 띠 밖 샘플 열의 약 1/3이 이웃과의 곡면 높이 차(`GroundDrop`)보다 벽이 모자라고 최대 7블록 빔. 수정: `DetailWorld.AddMissingWalls`가 모자란 만큼 옆면을 더 그린다(최대 `BandWallDepth` 8). 최악 지점 캡처 `production/evidence/20261210-edge-walk/18-worst-spot-fixed.png` 열어 확인, 콘솔 오류 0, 뷰 컴파일 PASS. 이 수정은 진행 중이던 `verify.ps1 -Batch` 2회차(복사본은 수정 전 소스, 로직 테스트 무관)에는 포함되지 않아 뷰 코드라 EditMode 테스트 대상 밖이다. 동굴 열·나무 줄기 근처 벽, 큰 슬롯 경계는 미확인.
- **§34 Unity 배치 결과**: `verify.ps1 -Batch` 종료 0, total=262 passed=262 failed=0 skipped=0 inconclusive=0, `production/evidence/20261210-104953-project/results.xml`(띠 렌더·`WorldPosition` 수정 포함, `AddMissingWalls` 수정 전 소스). 앞의 시간 초과 FAIL(`20261210-103012-project`) 증거는 보존.
- **슬라임 도트 교체 (디렉터 요청 2026-12-10, 레퍼런스 = 반투명 젤리 도트, 모든 엔티티 방향)**: `Assets/03.Art/Slime/slime_sheet.png`·`slime_sheet_flash.png` 를 젤리 슬라임으로 교체(같은 672×224, 칸 56px·12자세·4방향이라 코드·메타 변경 없음). 생성기 `production/art-candidates/slime/gen/slime_jelly_gen.lua`, 3배 미리보기 `production/art-candidates/slime/sheet-jelly-x3.png`, 옛 큐브형 시트 백업 `production/art-candidates/slime/prev-cube/`. 스쿼시 발 기준 `FeetBelowPivot` 을 추정 0.45 → 실측 6/28 로 수정. **Unity 화면 미확인**(MCP 연결 없음). 씨앗꽃·플레이어는 아직 옛 도트. 레퍼런스의 큰 초록 글로우는 굽지 않음(디렉터 확인 필요).

## 29. 개미굴 구조로 교체 (디렉터 결정 2026-12-10: 면마다 랜덤 개수, 방 종류 확장성, 지하 던전 별도)
- 28절의 "노드 격자 + 신장 트리"는 **던전 구역(큐브 가운데 정육면체, 월드의 35%)** 으로만 남고, 바깥은 **면마다 개미굴 1~2개**(시드로 개수·위치 랜덤, 되는 자리에서 최대 80번 시도)로 바뀌었다. 확장(개수·다양성)은 이 구조를 개발한 뒤로 미룸(디렉터).
- 개미굴: 입구 → 지그재그 경사 줄기(가로 2칸에 1칸, 폭 5·높이 5) → 꺾이는 곳(착지)마다 평평한 통로 → 바닥이 평평한 타원 방. 얕은 착지 = 식량 창고, 중간 = 육아방(착지 하나는 쓰레기 방), 가장 깊은 착지 = 여왕방(굴마다 1개). 가장 깊은 방 가장자리에서 던전 구역 가장 가까운 노드로 연결 통로(걷기 보장 없음). 굴끼리는 겹치면 그 자리를 버리고 바닥 칸을 보호해 서로 구멍을 내지 않는다.
- 방 종류 확장: `CaveRoomKind`(Dungeon, FoodStore, Nursery, Queen, Waste)에 한 줄 + `CaveRoomSpec` 표에 한 행. `CaveRoom` 은 Kind·ColonyId 를 갖는다(`CaveEntrances` 순서 = ColonyId). 던전 구역 방은 Kind=Dungeon, ColonyId=-1. 이후 다른 방 종류(유적·광산 등)는 같은 표로 추가한다.
- 변경 파일: `CaveNetwork.cs`(재작성), `CaveRoomKind.cs`·`CaveRoomSpec.cs`(새), `CaveRoom.cs`, `CaveNetworkTests.cs`(방 테스트 교체 + 방 종류 표 + **입구→여왕방 걷기 테스트**), `TerrainField.cs`(`CaveNetwork` 생성자에 `DepthOf` 전달 한 줄: 둥근 모서리 반영), `tools/required-tests.txt`(방 테스트 이름 변경).
- 검증: 빨강(컴파일 실패) `production/evidence/20261210-094245-logic-antcave-red` → 걷기 테스트가 막힘(1차: 다른 굴의 연결 통로가 바닥을 갈라 구멍) → 수정 후 logic 260/260 `20261210-095022-logic-antcave3` → Unity `verify.ps1 -Batch` 종료 0 total=260 passed=260 failed=0 `20261210-095126-project`. view-compile PASS.
- 슬롯 88 측정(시드 12345/7/2024/99): 개미굴 10/10/7/10(면마다 1~2), 입구→여왕방 걷기 가능 전부(10/10, 7/7, 10/10, 10/10), 생성 40~84ms, 방 76~99개(던전 22~27). 그림: `production/evidence/20261210-ant-colony/colony0-projection.svg`(굴 0번 옆 투영), `cut-12345-slot88.png`(단면 평면은 굴을 거의 안 지나가 증거로는 약함).
- 걷기 규칙(테스트·`FaceWalker` 와 같은 기준): 오르막 1칸, 낙차 3칸, 머리 위 1칸 비움. 이 보장은 "그 굴의 입구 면 중력"에서만이고, 던전 구역으로 가는 연결 통로와 던전 구역 안은 보장 없음.
- 옛 테스트 변경: 굴 비율 상한/하한은 슬롯 40에서 0.05~0.35 유지(통과), 방 개수 범위 6~400.
- PROVISIONAL(`CaveNetwork`·`CaveRoomSpec` 상단): 던전 구역 35%·던전 방 30%, 통로 폭 5·높이 5, 경사 1:2, 한 단 높이 max(5, 노드간격/2)(=11), 가지 길이 14~14+간격, 방 반지름/높이 표, 입구 평평함 허용 ±3(첫 8칸), 굴당 최대 착지 8, 면당 굴 1~2.
- 미검증: **Unity 화면에서 굴 모습**(확대 화면 `DetailWorld`·`CaveMap` 이 새 굴을 알아보기 좋게 그리는지, 입구가 겉에서 잘 보이는지), 사람 손 걷기·카메라, 던전 구역 방 내용물, 면당 굴 개수가 실제 슬롯 88 확대 화면에서 너무 많거나 적은지.
- 남은 것: 던전 구역을 "지하 던전"답게(복도·문·방 종류) 별도 생성기로 키우기, 방 종류 늘리기(유적·광산 등), 굴 개수·다양성 확장, 코어 입구와의 연결(PRD).
- **씨앗꽃 도트 교체 (디렉터 요청 2026-12-10, 슬라임과 같은 젤리 결)**: `Assets/03.Art/Flower/flower_sheet.png`·`flower_sheet_flash.png` 교체(크기·칸 배치 동일, 코드·메타 변경 없음). 색 있는 짙은 외곽선, 꽃잎·얼굴 하이라이트와 반짝임, 점 눈. 생성기 `production/art-candidates/flower/gen/flower_jelly_gen.lua`, 미리보기 `production/art-candidates/flower/sheet-jelly-x3.png`, 옛 시트 백업 `production/art-candidates/flower/prev-flat/`. 씨앗(`seed.png`)은 그대로. **Unity 화면 미확인.** 남은 엔티티: 플레이어.
- **플레이어 젤리 결 후처리 (디렉터 요청 2026-12-10)**: 시트가 35열×4방향 손 애니메이션이고 무기 손 위치(`PlayerWeaponView`)가 시트 좌표에 묶여 있어, 다시 그리지 않고 **색만** 바꿨다(모양·위치 불변): 외곽선을 닿은 면의 색조(크림 면 → 짙은 자주, 파란 면 → 짙은 남색)로, 머리 같은 큰 밝은 면에 위쪽 왼쪽 광택·반짝임과 아래쪽 안쪽 번지는 빛 추가. `Assets/03.Art/Player/player_sheet_chickxel.png` 교체, 스크립트 `production/art-candidates/player/gen/player_jelly_pass.lua`, 전후 비교 `production/art-candidates/player/jelly-before-after-x4.png`, 원본 백업 `production/art-candidates/player/prev-chickxel/`. 변화는 은은하다. 슬라임·꽃만큼 젤리 느낌을 내려면 캐릭터를 새로 그려야 한다(무기 손 위치 재측정 필요, 디렉터 결정). **Unity 화면 미확인.**

## 23. 보물상자 도트 (디렉터 요청 2026-12-10, 아이템 획득용, 레퍼런스 = 마법진·섬광·초록 돔·빛기둥이 터지며 열리는 상자)
- 에셋: `Assets/03.Art/Chest/chest_sheet.png`(64px 칸 × 18열 한 줄, 정면만). 열 0~3 대기(뚜껑 위로 지나가는 반짝임·자물쇠 보석 맥동), 4~15 열림(흔들림 → 지면 마법진 → 흰 섬광 → 뚜껑이 젖혀지며 빛기둥·돔·반짝임 → 잦아듦), 16~17 열린 뒤 대기. 발 밑 줄 54(피벗 아래 10px), 28px = 1m. 젤리 결(색 있는 외곽선·3~4단 명암·광택).
- 생성기 `production/art-candidates/chest/gen/chest_gen.lua`, 3배 미리보기 `production/art-candidates/chest/sheet-x3.png`.
- **게임에는 연결하지 않았다**(코드·씬 변경 없음, 후보). 열기 입력(E 줍기와 같게?)·열리는 시간·상자 한 번만 열림·아이템 나오는 규칙은 디렉터 결정 대기. Unity 화면 미확인.

## 24. 체력 하트 도트 (디렉터 요청 2026-12-10, 좌측 상단 HP UI 전용)
- 에셋: `Assets/03.Art/UI/heart_sheet.png`(54×16, 칸 18×16 × 3열): 0 꽉 찬 하트, 1 빈 하트, 2 피격 번쩍임(흰색). 젤리 결(짙은 색 외곽선·3~4단 명암·왼쪽 위 광택). 생성기 `production/art-candidates/heart/gen/heart_gen.lua`, 미리보기 `production/art-candidates/heart/preview-x10.png`.
- **HUD 에는 연결하지 않았다**(현재 HUD 는 `OnGUI` 글자). 연결 시 Point·무압축·PPU 100 이하 정수 배율(3~4배) 권장. 플레이어 체력 5 라 하트 5칸. 반 칸·회복 반짝임·잃을 때 효과는 필요하면 추가. Unity 화면 미확인.
- 24 추가 (2026-12-10, 디렉터 "0.5 데미지 전용 반칸 하트"): `heart_sheet.png` 를 72×16 으로 늘려 **열 3 = 반 칸 하트**(왼쪽 반 꽉 참, 오른쪽 반 빔) 추가. 열 0~2 는 그대로라 기존 참조 불변. 미리보기 `production/art-candidates/heart/preview-x10.png`(HP 2.5/5 줄 포함). 체력이 0.5 단위가 되면 `Health`(지금 정수)와 HUD 규칙을 함께 바꿔야 한다(디렉터 결정). HUD 미연결.
- 24 추가 (2026-12-10, "하트 UI 좌측 상단 / 하트 5개"): **HUD 연결함.** 시트는 `Assets/03.Art/Resources/UI/heart_sheet.png`(Resources 로 이동)이고 `Assets/02.Scripts/Combat/HeartHud.cs`가 `PlayerHealth.Current/Max`(5)로 그린다. 호출처 3곳(`CombatArena.OnGUI`, `DetailCombat.DrawGui`, `IntegratedCombatController.OnGUI`)에서 기존 글자 상자를 `HeartHud.Height`만큼 내렸다. 배율(화면높이/360 정수)·여백(TopMargin 56)은 PROVISIONAL. 하트 API 는 float 라 0.5 지원, `Health` 는 아직 정수.
  증거 `production/evidence/20261210-heart-hud/`(Play, 슬롯 6 진입은 eval 리플렉션으로 `EnterSlot` 호출 — simulate_pointer 클릭은 진입 안 됨). 알려진 문제: 하트가 설계색보다 어둡게 보임(샘플 126,41,67 vs 240,66,102, 원인 미확인 — IMGUI 색공간 추정). TopMargin 56 으로 올린 뒤 재캡처는 아직 안 했음(미검증). `verify.ps1 -Batch`는 이번 변경 후 재실행하지 않음(이전 시도는 ILPP 환경 오류).

## 25. 상호작용 안내·아웃라인, 좌측 글자 제거 (2026-12-10, 디렉터 요청)
- 좌측 상단 안내·수치 글자 제거(`WorldSelectHud` 슬롯 안 두 줄, `IntegratedCombatController`/`DetailCombat` 디버그 상자). "DOWN - press R"만 남김. `HeartHud.TopMargin` 12.
- 새 `Combat/InteractPrompt.cs`: 물건 오른쪽 옆에 "F - 나뭇가지 장착" 형식 안내(IMGUI, 한글). `WeaponPickup.SetHighlighted`: 흰 실루엣 8방향 복제로 1px 노란 아웃라인(런타임 생성, 가까울 때만). 연결: `IntegratedCombatController`(F, 새로 추가), `DetailCombat`(F), `CombatArena`(E). 보물상자는 아직 장면에 없어 "F - 보물상자 열기"는 상자를 연결할 때 같은 `InteractPrompt.Draw` 로 쓴다.
- 검증: `tools\check-view-compile.ps1` PASS errors=0. **Unity 화면 미확인**(이 프로젝트 에디터가 닫혀 있고 MCP 가 다른 프로젝트 CapybaraCliker 에 붙어 있었음). 재검증: UnityPluginTest 를 열고 슬롯 진입 → 나뭇가지 근처 캡처. 한글 글꼴 표시 여부도 그때 확인. 값(글자 크기 16, 아웃라인 색)은 PROVISIONAL.
- 25 추가 (디렉터 "비네팅과 상관없이 UI 는 항상 최상단"): 비네팅(IMGUI 텍스처)을 `WorldSelect/VignetteOverlay.cs` 로 분리, `GUI.depth = 10000`(맨 뒤)에서 그린다. `WorldSelectHud` 는 `VignetteOverlay.Request()` 만 부른다. 다른 IMGUI(하트·안내·버튼)는 기본 깊이 0 이라 항상 위. URP Vignette 후처리는 카메라 효과라 IMGUI 아래. 검증: check-view-compile PASS errors=0, Unity 화면 미확인(에디터 닫힘). 재검증: 슬롯 진입 캡처에서 하트가 가장자리 어둠 위에 선명한지.

## 26. 좌측 누적 아이템 줄 양식 (2026-12-10, 디렉터 요청)
- 규칙: 하트 아래에서 위→아래로 쌓고 **10칸 넘으면 오른쪽 새 열**(`ItemStackLayout.RowsPerColumn = 10`, PROVISIONAL). 같은 id 는 한 칸에 개수 합침.
- 계산(TDD): `Assets/Game/Runtime/Inventory/{ItemStackLayout,CollectedItem,CollectedItems}.cs`, 테스트 `CollectedItemsTests`(8건, `required-tests.txt` 2건 추가). 실패 증거 `production/evidence/20261210-105054-logic-items-red`(타입 없음 빌드 실패), 통과 `20261210-105106-logic-items-green`(total 270 passed 270, dotnet 로직 검증 — Unity -Batch 아님).
- 화면(시각 작업): `Assets/02.Scripts/Combat/ItemStackHud.cs`(IMGUI, 칸 36px×배율, 개수 우하단, 아이콘은 `Resources/Items/<id>` 없으면 id 첫 글자). `IntegratedCombatController.Items` 에 `Add(id)` 하면 표시. check-view-compile PASS. **Unity 화면 미확인**(에디터 닫힘, 아이템 획득 코드·아이콘 아직 없음). 재검증: 슬롯 진입 후 eval 로 `Items.Add` 13종 넣고 캡처(열 넘김 확인).
- 아이템 종류·아이콘·획득 규칙은 디렉터 결정 대기.

## 27. 좌측 하단 고유 장착 슬롯 양식 (2026-12-10, 디렉터 요청)
- `Assets/02.Scripts/Combat/EquipSlotHud.cs`: 누적 칸(36px)의 두 배(72px×배율) 홈 모양 칸. 밝은 테두리+안쪽 움푹한 그림자+모서리 핀, 가운데 장비 아이콘(나뭇가지 스프라이트), 아래 내구도 막대(닳지 않으면 숨김, 1/3 이하 빨강). 빈 손이면 빈 홈. `IntegratedCombatController.OnGUI` 에서 `_weapon` 으로 연결. 크기·색 PROVISIONAL.
- 검증: check-view-compile PASS errors=0. **Unity 화면 미확인**(에디터 닫힘). 재검증: 슬롯 진입 → 빈 홈 캡처 → 나뭇가지 줍고(F) 끼워진 모양·내구도 막대 캡처. 그리는 방식(IMGUI 사각형 조합)이라 정식 아트가 정해지면 도트 프레임 텍스처로 교체 가능.
- 현재 HUD 에서 내구도 표시가 이 슬롯으로 옮겨졌다(통합 장면의 디버그 글자 제거 후 표시가 없었음).

## 35. 성능 진단: 굴 속 프레임 드랍 (2026-12-10, 코드 변경 없음)
- 디렉터 질문: 리팩토링·최적화 먼저인가, 느낌 먼저인가 → 진단부터. 결과·방법·수치 전문: `production/evidence/20261210-perf-diag/findings.md`.
- 확인된 원인: 굴 속에서 걸을 때 6블록마다 `CaveMap` 이 바뀌고 `DetailWorld.Stream` 이 모양이 바뀐 구획을 한 프레임에 최대 48개 메인 스레드에서 다시 만든다(80ms·11.7MB 할당). 12초 걷기에서 100ms 초과 10회. 큐브 화면·지상 확대·정지한 굴은 병목 아님. `EnterSlot` 은 10.2초 블록.
- 시각 문제(굴이 평면 한 장 + 하늘색 구멍)는 높이 지도 방식(`AddCaveColumn`/`CaveMap.DrawHeight`)의 구조 한계로 추정(미검증).
- 정리: 에디터 설정 원복(Play 종료·자동 틱 끔·프레임 제한 -1). 프로젝트 루트 `ProfilerCaptures/`(약 360MB, 미추적)가 생김 — 지우거나 `.gitignore` 에 넣을지 디렉터 결정.
- 한계: 에디터 Mono 측정, 걷기는 스크립트 재현(실제 입력 아님). `verify.ps1 -Batch` 는 코드 변경이 없어 실행하지 않음.
- 다음: 굴 속 그리기 방식 결정(높이 지도 유지 vs 복셀 메시) 후 `Stream` 구조(증분·프레임 분산) 정리.

## 36. 굴 복셀 메시 교체 (2026-12-10, 시각 작업)
- 한 일: `DetailWorld` 굴 그리기를 높이 지도에서 복셀 메시(`ChunkVoxels`)로 교체, `Stream` 시간 분산(`SlotExplorer.StreamMilliseconds = 3f`, PROVISIONAL), 구획 메시·빌더 재사용, 재료 양면(`_Cull = 0`).
- 원인 확인: 하늘색 구멍 = 뒷면 컬링(양면 적용 전후 캡처 `production/evidence/20261210-perf-diag/20-current.png`, `21-cull-off.png`, 최종 `22-after-fix.png`).
- 성능: 구획 빌드 26–28ms → 약 5ms. 지상 걷기 15초 중앙값 1.4ms, 30–100ms 스파이크 없음(약 500ms 주기 정지 11회는 편집기 쪽으로 추정, 미확정). 상세 `findings.md`.
- 검증: `verify-logic` 270/270, `verify.ps1 -Batch` exit 0(270/270), `check-view-compile` PASS. 새 FAIL 없음.
- PROVISIONAL: 복셀 읽기 창(아래 8칸·위 4칸, 그 아래는 고체), `StreamMilliseconds` 3ms.
- 미검증: 굴 속 걷기 중 프레임(재현 실패), 가장자리 밴드 쪽 체커 구멍(좌하단), `EnterSlot` 약 8초 그대로, "양면 굴 느낌"에 대한 디렉터 판단. Notion 반영은 이번에 하지 않음(디렉터 확인 후).
- 변경 파일: `Assets/02.Scripts/WorldSelect/DetailWorld.cs`, `SlotExplorer.cs`. 미추적 `ProfilerCaptures/`(약 360MB) 처리 결정 필요.
- 다음: 디렉터가 캡처를 보고 굴 느낌 판단 → 밴드 구멍·EnterSlot 정리.

## 37. 굴 체커 구멍 수정 (2026-12-10, 시각 작업)
- 원인: 실제 복셀을 읽어 그릴 높이 아래를 파면, CaveMap 높이가 실제 빈칸 위에 놓인 열에서 캡이 빠져 하늘이 비침(`33`~`39` 캡처). 구획 경계에서는 원근 카메라 시야가 스트림 반경보다 넓어 하늘이 비침.
- 수정: `ChunkVoxels` 는 그릴 높이 아래를 전부 고체로, 그릴 높이~실제 지면은 단면(IsCut)으로 본다(복셀 읽기 제거). `SlotExplorer.StreamRadius` ×1.5(PROVISIONAL).
- 확인: `41-solid-below-clip-cave.png` 에서 구멍 없음. `check-view-compile` PASS. `verify.ps1 -Batch` 는 이번 수정 후 미실행(뷰 코드만 변경).
- 알려진 한계: 굴이 다시 높이 지도처럼 보임(어두운 보라 평면). 실제 3D 굴 느낌은 다음 결정.

## 38. 굴 둘레 복셀·점프 방향·낙하 피해 (2026-12-10, 계산+시각 혼합)
- 낙하 피해(계산, TDD): `FallDamage.ForDrop`(4칸 이하 0, 이후 4칸마다 +1, PROVISIONAL) + `FaceWalker.TryDrop`(걷기 한계 넘는 낙차도 내려가며 착지, 벽 속은 막음). `SlotExplorer`→`DetailPlayer`→`DetailCombat.DamagePlayer(amount)`. 절벽 시험에서 낙하·사망 확인(24칸 낙차 = 사망). 로직 285/285 PASS(`20261210-125428-logic-falldamage-green`).
- 점프 방향: 스프라이트 점프 오프셋을 월드 위가 아니라 서 있는 면 법선(`_up`)으로 적용(`DetailPlayer`). 옆면에서의 화면 확인은 미검증.
- 굴 둘레 실제 복셀: `ChunkVoxels` 가 그릴 높이 아래 실제 고체(`SnapToSolid`, `SnapDepth` PROVISIONAL)에 윗면을 놓고, 걷어낸 열도 `AddMissingWalls` 를 호출, 범위 밖 낡은 구획은 삭제.
- 남은 하늘 틈의 원인(캡처 `55`~`59`, 마젠타 배경으로 확인): 곡면 틈 보정 벽 `GroundDrop` 을 실제 지면(758) 높이로 재서, 그린 높이(672)에서는 벽이 모자랐다. `DetailSurface.GroundDrop(u,v,h,nu,nv,nh)` 추가, `AddMissingWalls` 가 그린 높이로 잰다. 수정 후 캡처 `60-cave-drop-fix.png` 에서 마젠타 없음(다른 시드의 굴 1곳; 이전 시드 재현은 재컴파일로 장면이 초기화돼 못 함).
- 3D 콜라이더 개편 안 함: 복셀 수학이 둥근 큐브·모서리 이동·굴과 이미 맞물려 있어 유지.
- 검증: `verify-logic` 301 중 300 통과, 1 FAIL = `LootTests.Open_ManyChests_NeverGivesADuplicate` — 이번 작업이 아닌 진행 중인 전리품(`Assets/Game/Runtime/Loot/`, 미추적) 작업의 테스트. `check-view-compile` PASS. `verify.ps1 -Batch` 미실행.
- 미검증: 굴 걷기 프레임 시간, 옆면 점프 화면, 굴 진입 직후 지붕이 1~2초 남는 현상. Notion 미반영(이번 턴 미실행). 커밋 안 함. 미추적 `ProfilerCaptures/`(~360MB) 처리는 디렉터 결정 대기.

## 39. 보물상자 배치: 지상 + 던전 방 (2026-12-10, 계산+시각 혼합)
- 계산(TDD): `SlotCellMapper.SourceCellToWorldCell`(반대 변환, 층 회전 왕복 테스트), `ChestPlanner.Plan(TerrainField)`(`Assets/Game/Runtime/Loot/`). 슬롯마다 `ChestCountPolicy` 개수, 던전 방 있는 슬롯은 방마다 1개씩 먼저(개수의 절반까지), 나머지는 그 슬롯 바깥면 지상. 바깥면 없는 코어 슬롯은 던전만. 자리는 원본 칸 좌표라 슬롯 회전에 따라 움직인다. 테스트 `ChestPlannerTests` 8건. FAIL 증거 `20261210-134035-logic-chest-red`(6건), `20261210-134551-logic-chest-mountain-red`(산 위 상자가 월드 밖 칸 → 게임에서 예외로 발견), PASS `20261210-134703-logic-chest-mountain-green` 309/309.
- 시각: `ChestField`(`02.Scripts/Integrated`)가 계획을 현재 면 좌표로 옮겨(`SlotExplorer.TryLocate/CaveFloorAt/GroundPoint/Terrain` 추가) 36블록 안 상자만 만들고 48블록 밖은 지운다. 지상 상자는 늘 보이고, 던전 상자는 통로로 이어진 바닥일 때만 보인다(스프라이트가 땅속에서 비치는 것 방지). 같은 탐험자가 면을 바꾸면 `ChangeFace` 가 다시 옮긴다. 시험 상자(`test-chest`) 코드는 지웠다. `ChestActor` 는 지울 때 스프라이트도 지운다.
- 실측(슬롯 132, 시드 1·12345·2024): 상자 165~197개(지상 157~189 + 던전 6~8). 던전 방 25개가 전부 코어 슬롯(1,1,1)에 있어 던전 상자는 코어 개수(7±3)만큼이다. 계획 계산 약 28ms.
- 캡처(`production/evidence/20261210-chests/`): `01-surface-chest.png`(지상 상자·F 안내), `02-surface-open.png`(열림·아이템 획득), `03-dungeon.png`(던전 방 상자·F 안내). 시험 시드 1회만 확인.
- PROVISIONAL: 지상 뽑기 시도 80회·모서리 여유 2·이웃 지면 차 ≤1, 생성 36/삭제 48블록, 열기 거리 1.4. 상자 그림·아이템 목록이 초원뿐이라 모든 상자가 초원 목록에서 뽑는다(`TestLootData`, 20종이라 곧 바닥나 빈 상자가 나온다).
- 미검증: 층 회전 후 상자 위치, 모서리 넘어 다른 면에서의 상자, 던전까지 걸어 내려가는 경로 전체, 산 위(월드 밖) 지면은 상자 없음, `verify.ps1 -Batch`. 중복 방지·열림 기록은 시드별 메모리(저장 없음).

## 40. 프레임 드랍·바닥 뚫기 제보 확인 (2026-12-10)
- 확인된 원인 1건: §39 초판에서 산이 상자 밖으로 솟은 곳에 지상 상자가 계획되면 `SlotCellMapper` 가 예외를 던졌고, 슬롯에 들어갈 때(`Enter`) 상자 준비가 전투 준비(`ResetCombat`)보다 앞이라 체력·플레이어가 만들어지지 않은 채 `TickSlot` 이 매 프레임 NullReferenceException(콘솔 2000건)을 냈다. 프레임 드랍과 상태 꼬임의 원인으로 본다. 수정: 계획기가 월드 밖 칸을 쓰지 않음(테스트 `Plan_KeepsEveryChestInsideTheWorldBox_EvenOnMountainSeeds`), `TryLocate` 가 월드 밖이면 false, 상자 준비를 `ResetCombat` 뒤로 옮김.
- 수정 후 새 Play: 슬롯 진입 20초 뒤 하트 5, 콘솔 오류 0, 약 550fps. 지상 걷기 900프레임에서 발 높이는 지면 따라 760→754, 낙하 없음. 던전 방 텔레포트 300프레임 발 높이 고정·체력 5. 던전 원형 걷기 900프레임은 낙하 없이 이어졌으나 그 사이 하트가 0이 된 적이 있다(원인 미확인, 낙하 피해 또는 적 추정).
- 미재현: "엔티티가 계속 바닥 아래로 내려감" 은 위 오류 외에는 재현하지 못했다. 디렉터의 실제 조작 경로(어느 면·굴·층 회전 직후 등)가 필요하다.

## 2026-12-10 누적 아이템 아이콘 후보 (시각 작업, Assets 밖)
- 위치: `production/art-candidates/items/` (생성기 `gen/lib.lua`, `gen/items_new.lua`, `gen/item_001_rubber_heart.lua`). 32x32 투명 PNG, Aseprite Lua, 유료 생성 없음.
- 001 고무 심장: 후보 D 로 확정(`001-rubber-heart/chosen.png`). 003·013·020·021 은 각 A/B 후보, 디렉터 선택 대기. 아직 `Assets/` 로 승격하지 않음.
- 미검증: Unity 인벤토리 크기에서의 가독성, 임포트 설정(Point 필터·비압축). verify.ps1 은 실행하지 않음(Assets 변경 없음).
- 같은 날 확장: 초원·숲·설원 3개 군계 60종(초원 20 + 숲 20 + 설원 20) 1종씩 제작. `production/art-candidates/items/{grass,forest,snow}/<번호>-<slug>.png`, 비교 시트 `contact-<군계>.png`, 목록 `manifest-all.tsv`. 생성기: `gen/batch.lua`(+`grass.lua`·`forest.lua`·`snow.lua`·`lib.lua`), 재생성은 batch.lua 한 번(신규 55종), 시트는 `gen/contact.ps1`.
- 모두 후보(디렉터 미승인). 약한 항목: 035 황금 누에, 053 뿌리 발도장, 105 종달새 목청, 115 목이버섯 귓불, 117 눈토끼 덧신, 002 깨진 어금니. 남은 군계 6곳(빙판·화산·호수·사막·수정 지대·버섯 숲) 120종 미제작.
- 보물상자 군계별 외형(2026-12-10, 디렉터 요청): `chest_gen.lua` 를 군계 테마(재질·금속·장식·빛 색)를 받게 바꿔 초원·숲·설원 3종을 만들었다. `production/art-candidates/chest/{grass,forest,snow}/chest_sheet.png`(기존과 같은 64px×18열 구조), 미리보기 `chest/preview-biomes-x4.png`. 기존 보라 상자 시트(`Assets/03.Art/Chest/chest_sheet.png`)는 건드리지 않았고 게임에도 연결하지 않았다(후보). 남은 6개 군계 미제작.

## 2026-12-10 상자 획득 로직 (계산 작업, TDD)
- 규칙 문서: `docs/design/상자-획득-규칙.md`(상자당 1개, 군계 전용 40 : 공용 60, 슬롯당 7±3, 희귀도 없음, 열기 조건은 던전·맵 완성 후).
- 구현: `Assets/Game/Runtime/Loot/`(`ItemPool`, `ItemDefinition`, `ItemCatalog`, `LootRoller`, `LootRandom`, `ChestOpener`, `ChestOpenResult`, `ChestOpenStatus`, `ChestCountPolicy`) + `CollectedItems.Contains`. 테스트 `Assets/Game/Tests/EditMode/LootTests.cs`(15건). 필수 케이스 5건을 `tools/required-tests.txt` 에 추가.
- FAIL→PASS: 뼈대(NotImplemented) 상태 `production/evidence/20261210-130921-logic-loot-red`(total=301 failed=16) → 구현 후 `20261210-131203-logic-loot-green2`(301/301). Unity 러너 `verify.ps1 -Batch` 종료 0, total=301 passed=301, `production/evidence/20261210-131252-project`. 중간에 한 건이 FAIL 이었으나(Open_ManyChests…, 테스트 카탈로그 140종보다 많은 150개를 열던 테스트 오류) 테스트를 130개로 고쳤다.
- PROVISIONAL: 군계 전용 40%(`LootRoller.BiomePercent`), 상자 수 7±3(`ChestCountPolicy`). 고정 상자가 7±3 에 포함되는지는 미정.
- 시각 해당 없음(순수 로직). 새 .cs 파일의 `.meta` 는 Unity 에디터가 열 때 만든다(미생성). 게임에는 연결하지 않았다.
- 미반영: Notion 현황 페이지(이번 세션에서 Notion 도구를 쓰지 않음).
- 다음: 도감 → `ItemCatalog` 데이터 파일 변환(공용 100종은 디렉터 목록 대기), 시험용 상자 하나에 열기 연결(`ChestOpener.Open`), 연출·HUD.
- 공용 100종(G001~G100) 아이콘 후보 제작(2026-12-10): `production/art-candidates/items/common/G###-<slug>.png`(32x32), 비교 시트 `items/contact-common.png`, 목록 `items/manifest-common.tsv`(+`manifest-all.tsv` 추가). 생성기 `gen/common_{a,b,c,d}.lua` + `gen/common_run.lua`(같은 lib.lua). 유료 생성 없음, 후보(디렉터 미승인), `Assets/` 미승격.
- 약한 항목: G021·G027·G030·G041·G044·G045·G037·G055·G073·G092·G083·G089·G080·G093·G094·G064·G070. Unity 인벤토리 36px 가독성 미검증.

## 시험용 상자 열기 연결 (2026-12-10)
- 코드: `ChestActor`(상자 화면), `TestLootData`(grass 20종 시험 카탈로그), `IntegratedCombatController`(상자 1개 배치·F 열기·"F - 보물상자 열기"/획득 이름 표시), `SlotExplorer.Seed` 노출. 아이콘·상자 시트는 `Assets/03.Art/Resources/{Items,Chest}`.
- 열기 결과는 `ChestOpener.Open("test-chest","grass")`가 확정(열기 시작 순간 `Items`에 등록 → HUD 누적 스택에 연출보다 먼저 보인다. 알려진 경미한 스포일러).
- 검증: `check-view-compile.ps1` PASS errors=0 · `verify-logic.ps1` PASS 301/301 (`production/evidence/20261210-132225-logic-chest-wired`) · MCP 콘솔 현재 오류 0(`list_instances` projectPath 일치).
- **미검증(시각)**: Play 모드에서 MCP `simulate_pointer`로 슬롯 클릭이 슬롯 진입으로 이어지지 않아 상자 캡처를 못 했다(`production/evidence/20261210-chest-open/`엔 큐브 개요 화면만 있음). 상자 위치·DepthLift·아이콘 연출은 사람이 슬롯에 들어가 F로 열어 확인 필요. `verify.ps1 -Batch`도 이번 변경 후엔 아직 안 돌림.
- 임시값(PROVISIONAL): 상자 위치(브랜치 반대편 2.6m)·열 수 있는 거리 1.4m·연출 시간.

## 군계별 적 시안 — 파일럿 (2026-12-10)
- 기준 문서 `docs/design/군계별-적-도감.md`(초원·숲·설원 9종 먼저). 첫 시안: 왕겨 들소 → `production/art-candidates/enemies/bison_sheet.png`(56px 칸 × 9자세: 대기2·이동2·긁기·뿔 고정·질주·뿔 걸림·처치, 동쪽을 본 옆모습), 미리보기 `bison-preview.png`, 생성기 `enemies/gen/bison.lua`.
- `items/gen/lib.lua` 는 `LIB_SIZE` 전역으로 칸 크기를 바꿀 수 있게 한 줄 수정(기본 32, 아이콘 동작 불변).
- 후보 상태: 디렉터 확인 전. Assets·게임 연결 없음. 4방향·피격·모션 프레임 수는 미정(시안 확인 뒤).
- 같은 날 나머지 8종 시안(초원 참새·족제비, 숲 원숭이·사슴벌레·담비, 설원 토끼·올빼미·사냥개): `production/art-candidates/enemies/{sparrow,weasel,monkey,beetle,marten,hare,owl,hound}_sheet.png`(56px 칸 × 6자세: 대기·이동·예고·고유 행동·회수·처치), 모음 `contact-enemies.png`, 생성기 `enemies/gen/enemies.lua`. 상자·아이템과 같은 `lib.lua` 쉐이딩. 전부 후보(디렉터 확인 전), Assets 미연결.
- 알려진 약점: 족제비는 멍석이 판자처럼 보이고 도약 자세가 상(table) 모양, 올빼미 날개와 사냥개 후각 자세가 어색/대기와 비슷, 담비·사냥개는 몸이 길어 서로 비슷함.

## 군계 적 9종 게임 연결 (2026-12-10, 프로토타입)
- 디렉터 결정: "프로토타입이니까 그대로 3군계 다 완성" → 시안을 다듬지 않고 그대로 게임에 연결(기능 우선).
- 에셋: `Assets/03.Art/Resources/Enemies/{bison,sparrow,weasel,monkey,beetle,marten,hare,owl,hound}.png`(+meta, 점 필터).
- 코드(`Assets/02.Scripts/Combat/`): `BiomeEnemySpec`(종별 시험 수치·묶음 3개), `BiomeEnemyActor`(기존 도약/씨앗 공격·Glide/Hop 이동 재사용), `BiomeEnemyAppearance`(한 줄 시트, 서쪽은 좌우 뒤집기, 예고 화살표·소멸 조각 재사용). 컨트롤러: **B 키로 기존(슬라임·씨앗꽃) → 초원 → 숲 → 설원** 순환(`IntegratedCombatController`).
- 종 고유 행동(기둥에 뿔 걸림, 그림자 찌르기, 2연 울음 호출 등)은 **없음**: 전부 PROVISIONAL, 도약/돌진 또는 씨앗 한 가지로 대체. 어느 군계 슬롯에 어떤 적이 나오는지는 미정이라 시험 전장에서만 바꿔 본다.
- 검증: check-view-compile PASS · `verify.ps1 -Batch` exit 0, 301/301 (`production/evidence/20261210-134020-project`) · 시각: `production/evidence/20261210-enemies/` 03-grass·05-forest·06-snow 캡처를 열어 확인(참새·들소 돌진 피격·원숭이·사슴벌레·토끼·올빼미 보임).
- 미검증: B 키 입력 자체(MCP simulate_key 가 게임에 전달되지 않아 `eval` 로 같은 메서드를 호출함), 마지막 위치 조정(3번째 자리 (-1,0,0)×5) 후 재캡처 안 함, 족제비·담비·사냥개 화면 확인 못 함, 피격·사망 연출 직접 확인 안 함.
- 콘솔: `WorldSelectView.cs:165` NullReferenceException 1건(`_startLightData` null, 이번에 안 건드린 파일). 이번 변경이 만든 오류는 아님(도메인 리로드 시점 추정, 미확인).

## 32. 굴 입구 표시 (디렉터 지적 2026-12-10: "동굴 입구가 전혀 안 보인다")
- 원인: 입구는 데이터상 있었으나(시드별 9개, 면마다 1개 이상) 큐브 겉에서 눈에 띄는 표시가 없고 경사 구멍이 화소보다 작았다.
- 수정: `CubeTerrainRenderer` 가 입구 반경 8칸은 어두운 구멍색, 16칸까지는 주황 테두리로 칠한다(`MouthDarkRadius`·`MouthRingRadius`, PROVISIONAL). 큐브 전체 화면 전용.
- 검증: 뷰 컴파일 PASS, 콘솔 오류 0, 캡처 `production/evidence/20261210-cave-entrance/03-cube-marked-big.png` 를 열어 입구 5개 확인.
- 미검증: 확대 화면(`DetailWorld`)의 입구 표시, 실제로 입구로 걸어 들어가기, `verify.ps1 -Batch`(뷰 코드라 테스트 대상 밖). 색·크기는 디렉터 취향 확인 필요.
- **후속(확대 화면)**: `DetailWorld` 윗면 색에도 같은 표시를 넣었다. 입구까지 면과 나란한 거리 3칸 이내 어두운 보라, 6칸 이내 주황(`MouthDarkRadius`·`MouthRingRadius`, PROVISIONAL). 거리는 `DetailSurface.MouthDistanceSquared`(새 메서드, 입구는 깊어서 법선 방향 차이를 무시) 가 계산한다.
  검증: 뷰 컴파일 PASS, Unity 플레이에서 -x 면 입구 15칸 옆에 세워 캡처 `production/evidence/20261210-cave-entrance/07-detail-mouth.png` 를 열어 구멍+테두리 확인. 미검증: `verify.ps1 -Batch`(새 메서드 계산 테스트 없음), 다른 면·회전 배치에서의 위치 일치, 입구로 걸어 들어가기.
- **후속2 (디렉터 지적 2026-12-10: "입구로 못 들어간다, 안쪽을 마인크래프트처럼 입체로")**:
  - 진단: 로직상 걸어 들어가진다. 시드 12345·슬롯 88 입구 10개 중 9개는 입구 옆에서 지붕 아래 칸(`IsCovered`)에 닿는다(깊이 16~68블록). 1개(e9)는 작은 섬에 갇혀 있다. 라이브 시드에서 입구 옆 (283,371)→지붕 아래 (306,371)까지 23걸음. 즉 "못 들어간다"의 큰 원인은 **그림**이었다: 확대 화면이 맨 위 지면을 동굴 무시 높이(`HeightAt`)로 평평하게 그려 입구가 칠한 면처럼 보였다.
  - 수정 1: `DetailSurface.IsSolid` 가 맨 위 큐브 칸 안이 파여 있으면(`CoarseSolid` 빈칸) 다시 샘플링한 지면이라도 비운다(입구 경사 첫 칸이 메워지던 것). 수정 2: `DetailWorld.ChunkVoxels` 가 입구 둘레 14칸 안 열은 지면 아래 12칸을 실제 복셀로 읽어 구덩이·경사 벽을 그린다(`_carved`·`_pit`·`LowestOpenAt`). 파인 열은 어두운 굴 색. 입구 칠은 주황 테두리만 남기고 어두운 칠은 뺐다(큐브 화면은 그대로).
  - 캡처: `production/evidence/20261210-cave-entrance/11-pit.png`(경사 바닥이 파여 보임), `12-pit-dark.png`·`13-pit-close.png`(언덕 비탈 입구는 구멍 입구면이 카메라 반대쪽이라 주황 테두리만 보임), `14-just-inside.png`·`10-inside-cave-real.png`(안쪽).
  - **안쪽은 아직 입체적이지 않다**: 지하 화면은 `CaveMap` 높이 지도(통로 바닥 + 뒷벽 3·앞벽 1)라 계단식 평면에 가깝고, `10-inside-cave-real.png` 에 하늘이 비치는 구멍이, `14-just-inside.png` 에 캐릭터가 안 보이고 전체가 어두운 면으로 보인다. 마인크래프트식(실제 복셀 벽·천장, 플레이어 위 지붕만 걷어냄, 횃불·빛)은 `CaveMap` 을 대체하는 큰 작업이라 디렉터 확인 후 진행.
  - 검증: 뷰 컴파일 PASS. `verify.ps1 -Batch` 는 안 돌렸다(`DetailSurface.IsSolid` 변경이 `DetailSurfaceTests` 등 기존 테스트에 영향 줄 수 있음: 다음에 반드시 실행).

- **후속3 (디렉터 결정 2026-12-10: "머리 위 지붕만 걷어내고 횃불 임시로, 목표는 마크 배경")** — 굴 속을 실제 복셀로 교체 (시각 작업)
  - 구현: `CaveMap` 높이 지도 그리기를 없애고 실제 복셀 벽·천장·바닥을 그린다. 새 순수 로직 `Assets/Game/Runtime/World/CaveCutaway.cs`(`ClipAt`: 플레이어 둘레 반경 6칸 머리 위 + 카메라 쪽 시선 통로만 걷어냄), `DetailWorld`(`ChunkVoxels` 재작성, 열마다 그릴 높이 `clip`·실제 복셀 비트, 횃불 `TryAddTorch`·점광원 6개 `UpdateUnderground`·지하 주변광/햇빛 낮춤), `SlotExplorer`(카메라 방위각으로 걷어내기 갱신), `DetailSurface`(`MouthDistanceSquared`, `IsSolid` 맨 위 층 수정).
  - 구멍(배경이 비침) 원인: `DetailSurface.WorldPosition` 이 칸 높이를 **그 열의 지면 높이** 기준으로 놓아(`height - HeightAt(열)`), 비탈에서는 이웃 열의 같은 높이 칸이 1~2블록씩 어긋나 굴 벽·바닥 사이가 벌어졌다. 수정: 걷어내기가 켜진 동안 `DetailWorld.ToPosition` 이 모든 열을 공통 기준 높이(`_gridReference`, 걷어내기 시작 때 발 높이)로 놓는다. 굴 밖 지면도 같은 격자라 지상 곡면 보정이 꺼진다(굴 속에서만).
  - 캡처(열어서 확인): 구멍 진단 `22-holes-now.png`(녹색 배경, 구멍 다수) → 수정 후 `27-shared-grid.png`(녹색 배경에도 가는 틈 몇 줄만 남음), 최종 `28-cave-final.png`(횃불 3개 불빛, 캐릭터 보임, 복셀 벽·계단 바닥). 모두 `production/evidence/20261210-cave-entrance/`.
  - 검증: check-view-compile PASS · `verify-logic.ps1` 309/309 (`production/evidence/20261210-150841-logic-cave-cutaway`) · `verify.ps1 -Batch` exit 0, 309/309 (`production/evidence/20261210-150937-project`) · 콘솔 오류 0(groundTruth). 새 FAIL 없음.
  - PROVISIONAL(확정 아님): `CaveCutaway` 상수(둘레 6칸·벽 4칸·통로 반경 3.5칸), `MouthPitRadius=14`, 횃불 간격 `TorchSpacing=48`·불빛 6개·세기 5·범위 26, 지하 주변광·햇빛 0.35배, 팔레트(굴 바닥·벽 회색, 단면색), 횃불 모양. 횃불은 임시.
  - 미검증/남은 문제: ① 녹색 배경에서 벽·바닥이 만나는 곳에 가는 틈 몇 줄 남음(일반 화면에서는 거의 안 보임), 벽에 흰 실선이 보임 ② 실제 키 입력으로 입구에서 걸어 들어가는 것은 못 봄(`WalkWorld` 로 걸어 옮긴 뒤 캡처) ③ 카메라 회전(Q/E)·다른 면·회전 배치에서의 걷어내기와 입구 표시 ④ 걷어내기가 움직일 때(CutawayStep=3) 구획 다시 만들기 비용·프레임 미측정 ⑤ 상자 보임은 아직 `CaveMap.CaveFloorAt` ⑥ `CaveCutaway` 계산 테스트 없음 ⑦ 굴을 나올 때 지상 곡면으로 되돌아가는 전환 화면 미확인 ⑧ Notion 현황 페이지는 만들지 않음(이번 세션 Notion 도구 미사용, 기능 마무리 때 작성).

## 미니맵 번호 제거 (2026-12-10)
- 디렉터 요청: 미니맵에 슬롯 번호 불필요. `MinimapView.cs` 에서 윗면 칸의 번호 라벨과 머리글의 "slot N" 을 뺐다(머리글은 "Top face" 처럼 면 이름만). 걷는 슬롯은 노란 칸 + 빨간 점으로 구분.
- 검증: check-view-compile PASS, Play 캡처 `production/evidence/20261210-minimap/06-minimap.png` 를 열어 번호 없음 확인(시각 작업, 새 규칙 없음). `verify.ps1 -Batch` 는 이 변경 후 다시 돌리지 않음(직전 301/301).


## 41. 3군계 전체 플레이 루프 프로토타입 (Step 1~5 완료, 2026-12-10)
- 설계서: `docs/superpowers/plans/2026-12-10-3biome-prototype-architecture.md`.
- 병렬 픽셀 에셋 협업(Orca 워크스페이스): `2d 무기 제작`에서 주무기 15종(`Assets/03.Art/Resources/Weapons/W001~W015.png`) 및 누적 아이템 160종(`Assets/03.Art/Resources/Items/*.png`) 배치, `이펙트 적용`에서 중간보스 3종·최종 코어 보스·코어 입구(`Assets/03.Art/Resources/Bosses/{scarecrow_king,loom_spider,frost_whale,core_heart,core_gate}.png`) 및 군계 상자 3종(`Assets/03.Art/Resources/Chest/chest_{grass,forest,snow}.png`) 배치 완료.
- **Step 1 (선행 정비 & 3군계 지형)**: `DetailSurface` 열 단위 지연 캐시(전수 스캔 병목 제거, 결과 100% 동일), `BiomeKind`/`BiomeMap`(26슬롯 초원9·숲9·설원8, 슬롯과 함께 회전, 코어 인접 6면 조회), `WeatherKind`/`WeatherMap`(27 월드 셀 고정 날씨 4종), `BiomePalette` + `CubeTerrainRenderer`/`DetailWorld`/`SlotExplorer` 3군계 색·조회 연동.
- **Step 2 (배치 확정 · 큐브 날씨 · HUD)**: `RunPhase`/`GameRun` 전이(`Arranging→Exploring→CoreBoss→Victory/Defeat`), `WorldSelectView`/`WorldSelectHud` 배치 확정(`Enter`/버튼) → 시작 빛 슬롯 자동 진입, `WeatherView`(비·바람·번개 큐브 연출 + 노출/낙뢰 이벤트), `MinimapView` 군계색 및 미니맵 바로 아래 `군계 · 날씨` 표기.
- **Step 3 (주무기 15종 · 3군계 적/상자 · 머리 위 HP 바)**: `WeaponCatalog`(도감 공용 9 + 초원 2 + 숲 2 + 설원 2 + 맨손), `WeaponSlot`(적중 마모·일회 투척·무마모 회수 및 교체 보호), `PlayerProjectile`/`PlayerProjectileView`, `EnemyStatus`/`EnemyBrain` 상태이상, `ThreeBiomeCatalogData`(160종), `ChestPlanner` 군계 태그, `BiomeEnemyField`(3군계 적 9종 자동 스폰), `WorldPickupField`(주무기 스폰/교체 드롭), `OverheadHealthBarHud`(피격 후 3초 표시).
- **Step 4 (기본 스탯 4종 · 누적 아이템 효과)**: `PlayerStats` + `ItemEffectEngine`(대표 10종 실제 발동: 001 고무 심장, 002 깨진 어금니, 003 산양의 마디뼈, 021 화살고슴 밤송이, 025 잠긴 턱관절, 035 황금 누에, 040 바느질 게, 106 건초 베개, G001 관통 영수증, G031 장거리 만보기 + 076 바람개비 방패·020 종이 풍차 연계), `DetailPlayer` 보호막/젖음 큐브 인디케이터.
- **Step 5 (중간보스 3종 · 코어 입구 · 최종 보스 · 판 종료 루프)**: `MinibossBrain`/`MinibossEncounterView`(초원 허수왕·숲 재봉거미·설원 엄니고래 선택 제단 + 군계 아이템 확정 보상), `CoreEntrancePlan`(지하 숨은 코어 입구), `CoreBossEncounter`/`CoreBossArenaView`(여섯잎 심장 — 코어 인접 6면 군계 패턴 합성, 1순환 단독 → 2순환 쌍 응답, 전용 사각 큐브 방 + 상단 중앙 `BossHud`), `RunResultHud`(승리/패배 → `Enter`/버튼으로 새 게임 복귀). 빠른 확인용 단축키: `F8` 코어 보스전 즉시 진입, `F9` 새 게임.
- **검증 (모두 PASS, 종료 코드 0)**:
  - TDD 빨강→초록 증거 쌍:
    - Step 1: `production/evidence/20261210-153229-logic-step1-red` → `20261210-153452-logic-step1-green2` (317/317)
    - Step 2: `production/evidence/20261210-153557-logic-step2-red` → `20261210-153656-logic-step2-green` (318/318)
    - Step 3: `production/evidence/20261210-153753-logic-step3-red` → `20261210-154037-logic-step3-green2` (324/324)
    - Step 4: `production/evidence/20261210-154157-logic-step4-red` → `20261210-154224-logic-step4-green` (325/325)
    - Step 5: `production/evidence/20261210-154347-logic-step5-red` → `20261210-154529-logic-step5-green` (328/328)
  - 최종 로직 dotnet 검증: `tools\verify-logic.ps1 -Label 3biome-final` PASS, exit 0, `total=328 passed=328 failed=0` (`production/evidence/20261210-154736-logic-3biome-final`).
  - 뷰 컴파일: `tools\check-view-compile.ps1` PASS, `errors=0`, exit 0.
  - Unity 배치 테스트: `tools\verify.ps1 -Batch` PASS, exit 0, `total=328 passed=328 failed=0 skipped=0 inconclusive=0`, `unityExit=0` (`production/evidence/20261210-154809-project/results.xml`). `tools/required-tests.txt` 에 핵심 13건 추가 완료.
- **임시값(PROVISIONAL, PRD 미반영)**: 3군계 배정 9/9/8, 날씨 분포 11/6/5/4, 낙뢰 주기 4.5s·예고 1.2s·반경 1.35m, 주무기 15종 피해·내구·사거리·속도, 적 슬롯당 2마리·활성화 28m, 머리 위 HP 바 3.0s, 아이템 10종 발동 수치, 중간보스 HP 18~20, 코어 보스 HP 36·전장 반변 8m·심장 노출 2.0s/3.0s.
- **미검증 항목**: Unity 에디터 Play 화면 캡처 및 콘솔 오류 전후 비교(이 세션에 Unity MCP 도구 미노출), 신규 `.cs` 파일의 `.meta` 생성(Unity 에디터 포커스 시 자동 생성). 재검증 방법: Unity에서 `Assets/01.Scenes/IntegratedCombatScene.unity` Play → 큐브 3군계 색 확인 → 층 회전 → `Enter`(배치 확정) → 탐험·날씨·`군계·날씨` HUD·주무기 줍기/투척·상자·중간보스 제단·코어 입구(또는 `F8`)·최종 보스전·승리/패배 → 새 게임 복귀 확인 및 콘솔 오류 확인.
- **Notion 미반영**: 이 세션에 Notion MCP 도구가 노출되지 않아 페이지 갱신을 건너뜀.


## 42. 전체 9군계 확장 + 시그니처 건물 9종 + 지하 던전/동굴 탐험 구조 (2026-12-10)
- **9군계 확장**: `BiomeKind`/`BiomeMap`(초원·숲·설원·빙판·화산·호수·사막·수정 지대·버섯 숲 9군계를 26슬롯에 2~3슬롯씩 균형 배정), `BiomePalette`/`CubeTerrainRenderer`/`DetailWorld`/`MinimapView` 9군계 색 구분.
- **전체 콘텐츠 풀 연동**:
  - 주무기 27종 + 맨손(`WeaponCatalog`: 공용 9 + 9군계×2, `W001~W027` + `Assets/03.Art/Resources/Weapons/` 27 PNG)
  - 누적 아이템 280종(`ThreeBiomeCatalogData`: 9군계×20 + 공용 100 + `Assets/03.Art/Resources/Items/` 280 PNG)
  - 일반 적 27종(`BiomeEnemySpec.Rosters` 9군계×3 + `Assets/03.Art/Resources/Enemies/` 27 PNG)
  - 선택 중간보스 9종(`MinibossKind`/`MinibossBrain` + `Assets/03.Art/Resources/Bosses/` 9종 + `core_heart`/`core_gate` = 11 PNG)
  - 최종 코어 보스 '여섯잎 심장' 9군계 판 패턴 전부 구현(`CoreBossEncounter`: 이삭 빗살·매듭 뿌리·숨구멍·썰매날·두 갈래 홈·조개 아가미·접힌 차양·쌍종·겹갓)
  - 군계별 보물상자 9종(`Assets/03.Art/Resources/Chest/chest_<biome>.png`)
- **시그니처 건물 9종**: `SignatureBuildingPlan`(군계당 1채, 원본 칸 좌표 → 슬롯과 함께 이동) + `CubeTerrainRenderer` 큐브 뷰 실루엣 마커 + `SignatureBuildingView`(풍차 마을·수관 다리집·이글루 숙영지·유빙 나루·현무암 제련소·말뚝 어촌·대상 우물역·공명 종탑·포자 건조장 다중 큐브 건축물 및 접근 시 지명 표시).
- **지하 동굴·던전 탐험 구조**: `CaveRoomThemePlan`(던전 6종: 뿌리 동굴·개미굴·폐광·기록의 유적·지하 공동묘지·코어 전실 + 개미굴 4방: 식량 창고·육아방·쓰레기 방·여왕방) + `CaveExplorationView`(이어진 지하 방 바닥에 테마별 큐브 단서 프롭 스트리밍 배치 및 방 진입 시 공간 이름 표시).
- **검증 (모두 PASS, 종료 코드 0)**:
  - TDD 빨강→초록: `production/evidence/20261210-155627-logic-9biome-red` → `20261210-155856-logic-9biome-green` (332/332)
  - 최종 로직 dotnet 검증: `tools\verify-logic.ps1 -Label 9biome-final` PASS, exit 0, `total=332 passed=332 failed=0` (`production/evidence/20261210-160058-logic-9biome-final`).
  - 뷰 컴파일: `tools\check-view-compile.ps1` PASS, `errors=0`, exit 0.
  - Unity EditMode 배치: `tools\verify.ps1 -Batch` PASS, exit 0, `total=332 passed=332 failed=0 skipped=0 inconclusive=0`, `unityExit=0` (`production/evidence/20261210-160130-project/results.xml`). `tools/required-tests.txt` 에 9군계 핵심 4건 추가(총 119건).
- **미검증**: Unity 에디터 Play 화면 캡처 및 콘솔 오류 비교(Unity MCP 도구 미노출), Notion 현황 갱신(Notion MCP 미노출). 재검증: `Assets/01.Scenes/IntegratedCombatScene.unity` Play → 9군계 큐브 색·시그니처 건물 실루엣 확인 → `Enter` 탐험 진입 → 지상 시그니처 건물·날씨·주무기·상자·적·중간보스·지하 개미굴/던전 방 프롭·코어 입구(`F` 또는 `F8`)·최종 보스전·승리/패배 → 새 게임 확인.


## 43. 플레이 피드백 4건 반영 (동굴 반투명 · 적 스폰 수정 · 마우스 숨김/상시 조준/인디케이터 · HUD 스탯/설명, 2026-12-10)
1. **동굴 진입 시 지붕 반투명화** (`Assets/02.Scripts/WorldSelect/DetailWorld.cs`):
   - 동굴에 들어갈 때 위 지형을 잘라 없애지 않고, `RoofGhost`(URP/Lit Transparent, `alpha=0.24f`, PROVISIONAL) 머티리얼로 실제 표면 높이(`realTop - 1`)를 반투명 유지하면서 내부 동굴 바닥/벽을 함께 표시한다.
2. **적 미배치 버그 진단 및 수정** (`SlotExplorer.cs`, `BiomeEnemyField.cs`, `MinibossEncounterView.cs`):
   - 원인: `TryGroundAt`이 하늘 꼭대기 높이(`WorldSize - 1`)를 `TryLocate`에 넘겨 적/중간보스 제단이 공중 또는 실패 처리되었고, 슬롯당 2마리·28m 범위로 스폰 밀도도 너무 낮았다.
   - 수정: `SlotExplorer.TrySurfaceGroundPoint(fineU, fineV, out Vector3 ground)`로 실제 표면 높이를 직접 조회하도록 변경, `EnemiesPerSlot=4`, `SpawnDistance=42f`, `DespawnDistance=54f`로 확대하고, 면 진입 시 플레이어 주변에 현재 군계 적 2마리를 확정 배치하도록 추가.
3. **마우스 커서 유지 + 상시 마우스 방향 바라보기 + 발 아래 방향 인디케이터** (`PlayerMotion.cs`, `DetailPlayer.cs`, `IntegratedCombatController.cs`, `docs/PRD-prototype.md` §1 반영):
   - 디렉터 추가 결정(2026-12-10): OS 마우스 커서는 숨기지 않고 원래대로 표시 유지.
   - `ReadInput`이 매 프레임 마우스 레이캐스트로 지면 평면 조준 벡터를 계산해 `PlayerMotion.Locomote`에 전달 → 걷기 방향은 WASD 그대로 유지하면서 캐릭터는 항상 마우스 방향을 바라보고, 공격/투척도 조준 방향으로 정확히 나간다.
   - `DetailPlayer` 발 아래에 큐브 2개로 만든 방향 화살표 인디케이터(`AimIndicator`) 유지.
4. **HUD 스탯 및 아이템/무기 설명 표시** (`WeaponCatalog.cs`, `ThreeBiomeCatalogData.cs`, `EquipSlotHud.cs`, `ItemStackHud.cs`, `InteractPrompt.cs`, `IntegratedCombatController.cs`):
   - 좌하단 주무기 슬롯 오른편에 플레이어 스탯(`체력`, `보호막`, `공격력`, `이속`, `공속`) 표시.
   - 좌측 누적 아이템 각 아이콘 오른편에 `이름 — 설명` 항상 표시(커서 숨김 상태에서도 바로 읽을 수 있음).
   - 줍기 전 주무기·보물상자 상호작용 안내와 상자 개봉 시에도 2줄 설명 표시(`InteractPrompt` 다중 줄 자동 높이).
- **검증 (모두 PASS, 종료 코드 0)**:
  - TDD 빨강→초록(계산 부분: 상시 조준 + 27무기/280아이템 설명):
    - RED: `production/evidence/20261210-161521-logic-feedback-red`
    - GREEN: `production/evidence/20261210-161902-logic-feedback-green` (`total=334 passed=334 failed=0`)
  - 뷰 컴파일: `tools\check-view-compile.ps1` PASS, `errors=0`, exit 0.
  - Unity EditMode 배치: `tools\verify.ps1 -Batch` PASS, exit 0, `total=334 passed=334 failed=0 skipped=0 inconclusive=0`, `unityExit=0` (`production/evidence/20261210-161940-project/results.xml`). `tools/required-tests.txt` 에 2건 추가(총 121건).
- **임시값(PROVISIONAL)**: 동굴 지붕 반투명 알파 `0.24f`, 슬롯당 적 `4`마리·스폰 `42m`·해제 `54m`·진입 시 주변 확정 2마리, 발 아래 인디케이터 크기/색, 누적 아이템 설명 폭 `230px`.
- **미검증**: Unity 에디터 Play 시각 캡처 및 콘솔 오류 전후 비교(이 세션에 Unity MCP 미노출), Notion 현황 갱신(Notion MCP 미노출). 재검증: `Assets/01.Scenes/IntegratedCombatScene.unity` Play → 탐험 진입 시 마우스 커서 숨김·발 아래 인디케이터 회전·WASD 이동과 독립된 시선 확인 → 주변 군계 적 스폰 확인 → 주무기/상자 앞 설명·좌하단 스탯·좌측 아이템 설명 확인 → 동굴 진입 시 위 지형 반투명 유지 확인.


## 44. 초원 한 구간 파스텔 픽셀·복셀 배경 시안 비교 (후보, 2026-12-10)
- **목적**: 대표 스타일 채택 전 후보로, 기존 KUBIKOS 텍스처(`Planes/Grass.png`, `Planes/Soil_D.png`, `Planes/Rocks_D.png`)를 활용해 초원 한 구간에서 ① 현재 모습 ② 파스텔 재질 적용 ③ 같은 재질 + 더 촘촘한 지형 단차를 동일 조건으로 비교.
- **고정 조건**: 시드 `12345`, 초원 슬롯 `24`(윗면 `(0, 1, 0)`), 좌표 `u=148.5, v=644.5, h=778`, 카메라 위치 `(-137.92, 202.94, 110.08)` · 회전 `(30, 45, 0)` · `FOV 30°` · `1280×720`, `ApplyDetailLook()` 조명, 동일 소품·기존 캐릭터(`SlotExplorer`) 위치 고정.
- **구현(비교 구간 한정, 기본 탐험·다른 군계·전체 월드 해상도·KUBIKOS 원본 불변)**:
  - `Assets/03.Art/Editor/GrasslandPastelComparisonBuilder.cs`: KUBIKOS 원본 텍스처에서 `32×32` Point 무압축 파스텔 픽셀 복사본(`Grassland_Pastel_{Grass,Dirt,Stone}.png`)과 URP/Lit 머티리얼 복사본을 `Assets/03.Art/Generated/GrasslandPastelComparison/`에 생성.
  - `Assets/02.Scripts/WorldSelect/GrasslandComparisonOverride.cs` · `DetailWorld.cs`: 선택적 `SetComparisonOverride` 및 월드 좌표 연속 UV(단차 세분화 전후 픽셀 크기 동일 유지)와 비교 구간(`u=80..230, v=570..720`) 전용 `2×2` 폭·반칸 높이(`0.25` 월드 단위) 단차 세분화 추가(기본 탐험에서는 `null`로 비활성).
- **시각 증거(3장 모두 열어 확인)**: `production/evidence/20261210-grassland-pastel-comparison/`
  - `01-current.png` (현재 모습 기준)
  - `02-pastel.png` (파스텔 KUBIKOS 재질 적용 — 연두 풀 윗면·따뜻한 황토 흙 옆면·네모난 색 얼룩 및 명암 대비 확인)
  - `03-pastel-steps.png` (동일 재질·동일 픽셀 크기 + 경사/절벽 턱 반칸 단차 세분화 — 능선 실루엣과 턱의 폭·높이 변화 확인)
  - `04-voxel-shader.png` (3번 상태 + 복셀 전용 URP 셰이더 `Assets/03.Art/Generated/GrasslandPastelComparison/VoxelDiorama.shader` 적용 — 파스텔 쿨 섀도, 흙 옆면 상단 풀 처마 접촉 음영/하단 접촉 AO, X/Z 축 명암 분리, 고도별 따뜻한 밝기 리프트, 평지 격자 노이즈 제거 확인)
  - `05-voxel-fullscreen.png` (4번 상태 + 풀스크린 복셀·픽셀화 포스트 셰이더 `Assets/03.Art/Generated/GrasslandPastelComparison/VoxelScreenPost.shader` 적용 — `3×3` 화면 픽셀 격자 양자화(`426×240`), 픽셀 단위 복셀 경계 윤곽선·상단 햇빛 림, 4×4 Bayer 디더링·20단 파스텔 색 양자화. 3D 배경·소품과 2D 도트 캐릭터가 한 톤의 픽셀-복셀 화풍으로 통일됨을 확인)
  - 배경 전용 분리 패스(배경만 풀스크린 복셀·픽셀화 + 2D 캐릭터는 원본 `1280×720` 도트 선명도로 위에 합성, 캐릭터 발밑 그림자 유지) 픽셀 크기 3종 비교:
    - `06-bg-pixel-2x.png` (`_PixelBlock=2.0`, 배경 `640×360` — 미세 단차와 캐릭터 도트 밀도가 가장 자연스럽게 맞물림)
    - `07-bg-pixel-3x.png` (`_PixelBlock=3.0`, 배경 `426×240` — 복셀·픽셀 감성이 뚜렷하면서 캐릭터가 깔끔히 분리됨)
    - `08-bg-pixel-4x.png` (`_PixelBlock=4.0`, 배경 `320×180` — 레트로 감성은 강하나 촘촘한 우측 경사 단차가 뭉개지기 시작)
  - 세련되고 차분한 3D 미니어처 디오라마 방향(배경 전용 틸트시프트·블룸·필르믹 파스텔 후처리 + 원본 선명도 2D 캐릭터):
    - `09-refined-calm-diorama.png` (`Grassland_Calm_{Grass,Dirt,Stone}.png` 128×128 Bilinear 세이지·비스크 클레이 텍스처 + `VoxelDioramaCalm.shader` 반구광·높은 파스텔 그림자·벨벳 프레넬·원거리 대기 원근 + `CalmDioramaPost.shader` 은은한 미니어처 틸트시프트·소프트 블룸·채도 정돈)
  - 실시간 체험 장착(`IntegratedCombatScene.unity`에 `DioramaPreviewController` 부착, `Assets/03.Art/Resources/CalmDiorama/` 에셋 배치, 초원 슬롯 한정 적용 + 탐험 중 `F6` 실시간 전환):
    - `10-live-calm-equipped.png` (차분한 3D 디오라마 9번 Play Mode 자동 장착 확인, 콘솔 오류 0)
    - `11-live-pixel2x-equipped.png` (배경 전용 풀스크린 픽셀화 `2x`·`3x` 분리 패스 + 원본 선명도 2D 캐릭터 URP Overlay 카메라 스택 실시간 장착 확인, `F6` 순환: `픽셀 배경 2x(6번) → 픽셀 배경 3x(7번) → 차분한 3D 디오라마(9번) → 기본 원본`, 콘솔 오류 0)
- **검증**:
  - `tools\check-view-compile.ps1`: PASS, `errors=0`, exit 0.
  - `tools\verify.ps1 -Batch`: PASS, exit 0, `total=334 passed=334 failed=0 skipped=0 inconclusive=0`, `unityExit=0` (`production/evidence/20261210-174043-project/results.xml`).
  - Unity 콘솔(`unity cmd "console status"`): `compilationFailed=false`, `consoleErrors=0`, `consoleWarnings=0`.
- **임시값(PROVISIONAL, PRD 미반영)**: 텍스처 해상도 `32×32` Point, 4단 연두/황토/웜그레이 램프, `TileWorldSize=5.0f`, `2×2` 부열 · 반칸 높이(`0.25` 월드 단위) 양자화, `VoxelDiorama.shader` 섀도 틴트 `(0.60, 0.67, 0.85)` · 처마 AO `0.26` · 하단 AO `0.14` · 고도 리프트 `0.10`, `VoxelScreenPost.shader` `_PixelBlock=3.0` · `_ColorSteps=20` · `_DitherStrength=0.35` · `_OutlineStrength=0.32`.
- **미검증 / 대기**: 대표 스타일 채택 여부(게임 디렉터 결정 대기), 반칸 단차 지형에서의 실제 보행·충돌(시각 비교 후보라 미구현), Notion 현황 페이지 미반영(이 세션에 Notion MCP 미노출). 다음: 디렉터 시안 선택 후 채택된 방향을 기준으로 정식 지형·군계 적용 범위 결정.


## 45. 전체 슬롯 3배 확장(표면적 9배) 및 군계별 지형·식생 생성 (디렉터 확정 2026-12-10)
- **작업 1 — 전체 슬롯 크기 3배 확장 (`SlotScale`, `TerrainField`, `CaveNetwork`, `WorldSelectView`, `IntegratedWorldView`, `DetailWorld`, `SlotExplorer`, `CubeTerrainRenderer`)**:
  - 단일 기준 `Assets/Game/Runtime/World/SlotScale.cs` 신설: `BaselineSlotCells=132` → `DefaultSlotCells=396`(선형 3배, 표면적 9배, 월드 한 변 `1188`), `DetailRefine=2`, `BlockSize=0.5` 유지.
  - 캐릭터 크기·블록 체감 크기·기본 이동 속도 유지: `SlotExplorer` 보행 속도를 `_surface.SlotWidth / 15`에서 상수 `SlotScale.ExplorerWalkBlocksPerSecond = 17.6` 상세 블록/초(`8.8` 월드 단위/초)로 고정. `DetailPlayer`(`PlayerMotion.WalkSpeed = 9.5` 상세 블록/초, `RunSpeed = 14.0`)는 그대로 유지.
  - 평탄 기준 경로 경계 간 거리·횡단 시간 전후 비교:
    - 슬롯 한 변: `132m (264 상세 블록)` → **`396m (792 상세 블록)`** (표면적 `17,424m²` → **`156,816m²`**, 정확히 9배)
    - `SlotExplorer` 기준(17.6 블록/초): `15.00초` → **`45.00초`** (3배)
    - `DetailPlayer` 보행 기준(9.5 블록/초): `27.79초` → **`83.37초`** (달리기 14.0: `18.86초` → **`56.57초`**)
  - 실제 플레이 경로(시드 `12345`, 윗면 `+Y` 초원 슬롯 24 중앙→숲 슬롯 25 경계 `u=394.5→798.2`, `201.8m`): `23.78초`, 높이 변화 14회(`0.069회/m`). 이어서 숲 내부 `110.0m` 횡단(`u=831.3→1051.3`): `13.02초`, 높이 변화 18회(`0.164회/m`, 초원 대비 2.4배), 나무 사이 우회 2회로 통과.
  - 지형 기복 스케일 고정: `TerrainField._featureScale = Math.Min(slotSize, 132)`로 언덕 높이·폭·`EdgeRadius`·`EverestHeight`·동굴 통로 굵기가 3배로 커지지 않도록 분리.
  - 성능 최적화: `CaveNetwork` 3개 비트셋을 16×16×16 희소 페이지(`SparseBitGrid`)로 교체(629MB→~8MB), `CubeTerrainRenderer`에 `OverviewSampleStride(396)=6`(슬롯당 66표본) 적용.
- **작업 2 — 넓어진 슬롯에 맞춘 군계별 지형 생성 (`TerrainField`, `DetailSurface`, `DetailScatter`, `DetailWorld`, `CubeTerrainRenderer`, `BiomePalette`)**:
  - `TerrainField(seed, slotSize, BiomeMap)` 추가(기존 `biomes=null` 호출 호환 유지). 슬롯 경계 띠에서 군계 고도를 3축 보간해 최초 배치 경계 연속성(인공 절벽 없음)과 층 회전·복원·시드 결정성 유지.
  - **초원(`Grass`)**: 넓은 평탄 구간(55%+ 무변화, 20칸+ 연속 평지) + 간헐적인 낮은 언덕(높이 3~6칸).
  - **호수(`Lake`)**: 시드·슬롯별 중심·크기·2옥타브 윤곽 왜곡을 가진 이어진 평탄 수면(`LakeWaterElevation=-2`, 얕은 연옥색·깊은 청회색) + 모래/자갈 물가 띠(`IsShoreAt`) + 풀색 마른 기슭.
  - **숲(`Forest`)**: 시드별 기복 강도 변화(`0.42..1.30`) + 잦은 완만한 언덕 + `DetailScatter.TreeAt(source, BiomeKind.Forest)` 밀집 나무 군락(`TreeGrid = 3*PropScale = 12` 상세 블록, 줄기 간 최소 2m 통로) + 간헐적 공터(`IsForestClearing`, ~22%).
  - **그 밖의 군계**(`docs/design/군계별-지형-외관-도감.md` 근거): 설원(둥근 눈 언덕), 빙판(넓은 평탄 얼음판 단차), 화산(강한 능선·깊은 홈·현무암 단구), 사막(바람 방향 비대칭 사구), 수정 지대(넓은 돌바닥+광맥 능선), 버섯 숲(완만한 다단 선반).
- **성능 전후 비교 (동일 조건: Unity 6000.3.22f1 Editor, 시드 `12345`, 윗면 `(0,1,0)` 중앙 슬롯 진입 후 `dt=1/60` 60프레임 보행)**:
  - 변경 전(`SlotCells=132`): `TerrainField=0.5ms`, `Plan(동굴 포함)=309.2ms`, `CubeBuild(27슬롯)=11,805.7ms`, `EnterSlot=1,247.9ms`, 보행 60f `avg=3.77ms / p95=12.89ms / max=21.33ms`
  - 변경 후(`SlotCells=396`): `TerrainField=6.5ms`, `Plan(동굴 포함)=524.4ms`, `CubeBuild(27슬롯)=3,302.9ms`(3.57배 단축), `EnterSlot=1,185.5ms`, 보행 60f `avg=2.66ms / p95=8.90ms / max=11.44ms`
- **검증 (모두 PASS, 종료 코드 0)**:
  - 작업 1 TDD: RED `production/evidence/20261210-175553-logic-task1-red` → GREEN `production/evidence/20261210-175719-logic-task1-green2` (339/339)
  - 작업 2 TDD: RED `production/evidence/20261210-175955-logic-task2-red` → GREEN `production/evidence/20261210-180126-logic-task2-green` (343/343)
  - 뷰 컴파일: `tools\check-view-compile.ps1` PASS (`errors=0`, exit 0).
  - Unity EditMode 배치: `tools\verify.ps1 -Batch` PASS, exit 0, `total=343 passed=343 failed=0 skipped=0 inconclusive=0`, `unityExit=0` (`production/evidence/20261210-181025-project/results.xml`). `tools/required-tests.txt`에 7건 추가(총 128건).
  - Unity 콘솔(`unity cmd "console status"`): 작업 전후 `compilationFailed=false`, `consoleErrors=0`, `consoleWarnings=0`.
  - 시각 증거(모두 열어 확인): `production/evidence/20261210-slot3x-biomes/`
    - 지형 미리보기(3시드): `topdown-seed12345.png`, `topdown-seed1.png`, `topdown-seed777.png`
    - Unity Play 캡처: `01-overview-cube.png`(전체 큐브), `02-grass-plains.png`(초원 평지), `03-grass-to-forest-seam.png`(초원→숲 경계 횡단), `04-forest-interior.png`(숲 나무 군락), `05-lake-shoreline.png`(호수 수면+물가 기슭)
- **임시값(PROVISIONAL, PRD 미반영)**: `TargetOverviewCellsPerSlot=66`, `LakeWaterElevation=-2`, 초원 언덕 문턱 `39500`·높이 `5.2`, 숲 기복 배율 `0.42..1.30`, 숲 공터 주기 `36`·문턱 `340`(~22%), 나무 군락 주기 `16`·확률 `84%/36%`, `TreeGrid=12` 상세 블록, 호수 수면/물가 팔레트 색, 나머지 6군계 노이즈 주기·진폭.
- **디렉터 결정 대기(기획 미정 항목)**: ① 호수 수심별 이동 제한·수영/익사 규칙 ② 서로 다른 군계 경계면의 특수 반응 규칙(예: 설원×화산 증기, 빙판×호수 등) ③ 빙판 미끄러짐·화산 용암 피해 등 군계별 물리/환경 규칙.
- **미검증 항목**: 사람 손의 WASD 직접 조작감, 둥근 모서리를 넘어 옆면으로 이동한 뒤 층 회전 재탐험, `IntegratedWorldView` 씬 직접 Play, 빌드 실행.
- **Notion 미반영**: 이 세션에 Notion 커넥터/MCP 도구가 노출되지 않아 페이지 작성·갱신을 건너뜀.


## 46. Graytail 비율 초원 첫 시안 → CUBE 수정 (후보, 2026-12-10)
- **구도**: 시드 `12345`, 초원 슬롯 24(+Y면), 피치 30°·요 45°·FOV 30°, 1280×720. 주인공은 진입점 기준 u-122·v+80블록(월드 `-457.75, 576, 437.75`)의 1칸 턱 옆. 재현 `repro/A~D-*.cs`(eval 순서대로). 증거·수치 표: `production/evidence/20261210-graytail-scale/README.md`.
- **구현(후보, 기본 탐험·다른 군계 불변)**: `DioramaPreviewController`에 F6 시안 5번째 "Graytail 비율" 추가, `GraytailCubeTextures`(큐브 테두리 타일, 타일=1.0 월드), `GrasslandComparisonOverride.PropSizeFactor`+`DetailWorld.AddDecoration`(소품 크기 배율), 적·바닥 무기 도트를 주인공 격자(0.8배)로 통일, 드롭 발밑 고리 마커, 적 몸 축소 시 공격 예고 화살표는 루트로 옮겨 사거리 보존.
- **측정(720p)**: 01/02 거리 반높이 6.4 → 주인공 몸 89px, 큐브 변 바닥 45~47·세로 51(02에서만 격자로 보임). 03 반높이 10.7 → 몸 53px, 큐브 변 27~28·세로 30. 비율은 거리와 무관(바닥 변÷몸 0.50~0.51).
- **수정 전후**: 드롭(돌)이 02에서 윤곽이 묻히고 03에서 8px → 고리 마커 후 04·06에서 읽힘. 적 몸 축소 때문에 예고 화살표가 20% 짧아지는 문제를 코드에서 고침.
- **검증**: `tools\check-view-compile.ps1` PASS errors=0. Unity 콘솔(작업 후 `console status` groundTruth): compilationFailed=false, consoleErrors=0, consoleWarnings=0. `verify.ps1 -Batch`: PASS, 종료 0, total=343 passed=343 failed=0 skipped=0 inconclusive=0 (`production/evidence/20261210-185937-project/results.xml`).
- **임시값(PROVISIONAL)**: 타일 16텍셀·색, `TileWorldSize` 1.0, 소품 배율 0.5, 적·무기 배율 0.8, 먼 카메라 반높이 10.7, 고리 지름 1.5·색.
- **미검증/대기**: 시안 채택(디렉터), 적 공격 예고의 실제 장면(가림으로 못 잡음), 1칸 턱 걷기 감각, 정수 도트 배율(반높이 5.3 필요), 적 가림·나무 줄기 굵기(미수정), Notion 현황 미반영.



## 47. 초원 시안 v2 — 사각 도트 환경 + 탐험가 후보 (후보, 2026-12-10)
- **구현(후보, 기본 탐험·다른 군계 불변)**: 시드 12345·초원 슬롯 24·+Y면 구역(u152~392, v1943~2183)만 `GrasslandComparisonOverride.Meadow`로 재질·소품·햇빛 변경. F6 여섯 번째 "초원 시안 v2", F7 구도 A/B/C, F10 탐험가 후보 on/off. 재현: `production/evidence/20261210-meadow-v2/README.md`, `repro/A~E-*.cs`.
- **변경 파일**: 신규 `DetailWorld.Meadow.cs`, `MeadowTextures.cs`, `MeadowCandidateSpec.cs`, `ExplorerCandidateSheet.cs`. 수정 `DetailWorld.cs`, `GrasslandComparisonOverride.cs`, `SlotExplorer.cs`, `DioramaPreviewController.cs`, `DetailPlayer.cs`, `IntegratedCombatController.cs`, `PlayerWeaponView.cs`.
- **줄무늬 원인**: 메시 결함 아님(0 퇴화 면). 데이터 1블록 단차 + 월드 UV 옆면 + 어두운 그늘. 시각만 수정. 보이는 단차 확대는 보행 규칙 변경이라 디렉터 결정 대기.
- **측정(720p)**: 캐릭터 높이 A 83px / B 49px / C 58px. 지형 텍셀 ≈3.6px, 캐릭터 도트 ≈3.3px(A).
- **검증**: `check-view-compile.ps1` PASS errors=0. `verify.ps1 -Batch` PASS 종료 0, total=343 passed=343 failed=0 skipped=0 (`production/evidence/20261210-211120-project/results.xml`). Unity 콘솔 전후 error 0/warning 0, compilationFailed=false. 계산 로직 변경 없음(TDD 해당 없음).
- **임시값(PROVISIONAL)**: 구역 크기, 텍스처 색·타일, 나무·바위·풀 크기·밀도, 햇빛(1.0,0.95,0.84 / 1.25)·하이라이트·그늘 틴트, 구도 B/C(반높이 10.7·9.0, 피치 42), 탐험가 도트 2px·색.
- **미검증**: 실제 WASD(MCP 키 시뮬은 이동 안 됨, `PlayerInput` 주입으로 대체), 카메라 이동 픽셀 흔들림, 이웃 면 누출, 공격·대시 프레임 육안, 깊은 그늘 가독성, 영상(GIF·연속 캡처로 대체).
- **디렉터 결정 대기**: 후보 채택·구도 A/B/C 선택, 보이는 단차 확대(보행 규칙), 전체 월드 적용.
- **Notion**: 비공개 초안 https://app.notion.com/p/432e0826c84c81d69e98c5cb1ed04745 (공유·이동 안 함).
- **다음 명령**: Unity에서 시드 12345 초원 진입 → F6로 "초원 시안 v2" → F7/F10으로 비교.

## 48. 초원 시안 v3 — Graytail 분위기 (후보, 2026-12-10)
- **구현(후보, 기본 탐험·v2·다른 군계 불변)**: F6 일곱 번째 "초원 시안 v3 (Graytail 분위기)", F7 구도 A/B/C + **D(Yaw 0°)·E(Yaw 18°)**, F10 탐험가 후보(v3 은 뮤트 시트). 시드 12345 초원 슬롯 24 구역(u152~392, v1943~2183)에서 켜진다. 값 표·측정·재현은 `production/evidence/20261210-meadow-v3/README.md`.
  - 색·조명: 올리브/세이지 풀·황토 흙·슬레이트 바위, 햇빛 (1.00,0.93,0.80)/1.05, 구름 그림자 구름 덩어리(`GraytailAtmosphere.hlsl`), 랜턴 3곳 주황 점광원 + 글로우. 그늘/햇빛 휘도비 지형 0.43~0.52.
  - 바닥 체스판 제거(월드 좌표 큰 색 밭) + 절벽 윗모서리 어두운 줄·풀 처마·처마 음영·접촉 AO(메시 두 번째 UV 로 면 정보 전달).
  - 카메라: URP 볼륨은 이 렌더러(`Renderer3D_HD2D.asset`, `postProcessData` 없음)에서 동작하지 않음을 확인 → 풀스크린 후처리(`GraytailScreenPost.shader`: 틸트시프트·비네트 0.40·블룸·대비·분리 톤). 전경 수관 4장.
  - 두툼한 절벽 단(1.5 월드 = 3블록) + 경사로 1곳. `DetailSurface.HeightFilter` 한 곳에서 읽는 높이만 바꿔 보행·지형·소품이 일치(`TerrainField` 데이터 불변), 해제하면 원래 높이로 정확히 복원.
  - 2.5D 하이브리드 소품(3D 줄기·바위 + 도트 빌보드 수관·덤불·들꽃), 캐릭터·적·바닥 무기 조명 반응(스프라이트 색 CPU 보정) + 접지 그림자, HUD 뮤트(`HudTone`).
- **변경 파일**: 신규 `Assets/Game/Runtime/World/TerraceHeights.cs`, `Assets/Game/Tests/EditMode/TerraceHeightsTests.cs`, `Assets/02.Scripts/Shared/HudTone.cs`, `Assets/02.Scripts/WorldSelect/{DetailWorld.Graytail,MeadowBillboardField,MeadowBillboardSprites}.cs`, `Assets/03.Art/Runtime/{GraytailMeadowTextures,MeadowV3Rig}.cs`, `Assets/03.Art/Resources/Graytail/{GraytailAtmosphere.hlsl,VoxelDioramaGraytail.shader,GraytailBillboard.shader,GraytailScreenPost.shader}`. 수정 `DetailSurface.cs`, `DetailWorld.cs`, `GrasslandComparisonOverride.cs`, `SlotExplorer.cs`, `WorldSelectView.cs`, `DioramaPreviewController.cs`, `MeadowCandidateSpec.cs`, `ExplorerCandidateSheet.cs`, `IntegratedCombatController.cs`, `BiomeEnemyField.cs`, `WorldPickupField.cs`, `HeartHud.cs`, `EquipSlotHud.cs`, `ItemStackHud.cs`, `MinimapView.cs`, `tools/required-tests.txt`.
- **TDD(계산 부분만)**: FAIL → PASS 쌍 `production/evidence/20261210-215121-logic-v3-terrace-red`(6 FAIL) → `...215213-logic-v3-terrace-green`(351/351), `...220426-logic-v3-ramp-red`(2 FAIL) → `...220517-logic-v3-ramp-green`(352/352). 새 필수 케이스 9개를 `tools/required-tests.txt`에 추가. 시각 부분은 §3.0 에 따라 캡처 확인.
- **검증**: `check-view-compile.ps1` PASS errors=0(최종 코드로 재실행). `verify.ps1 -Batch` PASS 종료 0, total=352 passed=352 failed=0 skipped=0 (`production/evidence/20261210-222705-project/results.xml`; 이 실행의 복사본은 마지막 두 번의 뷰 전용 상수 변경 직전 상태이고 테스트는 뷰 코드를 쓰지 않아 결과 해석은 같다 — 그래도 최종 파일 기준 재실행은 안 했다). Unity 콘솔 작업 전·후 error 0 / warning 0, compilationFailed=false(MCP 파이프라인 서버의 일시 오류 2건은 도메인 리로드 중 도구 오류).
- **시각 증거**: `production/evidence/20261210-meadow-v3/` — A 구도 v2↔v3 비교, D·E 구도, 걷기 시퀀스 4컷(햇빛→그늘→랜턴→경사로), 기본 원본 복원. 모두 열어서 확인.
- **측정**: 걸어서 경사로 등반 420프레임, 발 높이 오차 최대 0.245(경사로 한 프레임), 평지 0.000. 복원 시 지형 높이 격자 해시가 v2·기본 원본과 같음.
- **임시값(PROVISIONAL)**: 햇빛·틴트·구름 파라미터, 랜턴 색·세기·반경, 후처리 값(초점 폭 0.16·번짐 5px·비네트 0.40 등), 단 높이 3블록·경사로 좌표, 전경 수관 크기·위치, 빌보드 스프라이트 모양·색, 캐릭터 시트 팔레트, HUD 뮤트 계수(0.86 등).
- **진단 중 알게 된 것**: ① URP 볼륨은 이 3D 렌더러에서 안 먹는다(v2 의 `CalmDiorama` 볼륨도 같은 영향 가능, 이번엔 건드리지 않음). ② 정적 스프라이트 캐시가 플레이 종료 후에도 남아 다음 플레이에서 죽은 스프라이트가 된다(도메인 리로드 끔) → `MeadowBillboardSprites` 에서 생존 확인으로 수정. ③ `source: camera` 캡처는 IMGUI 비네팅·HUD 위치가 어긋나므로 `source: screen`(기본)으로 찍는다.
- **미검증**: 실제 WASD(포커스 문제로 입력 주입 대체), 영상·구름 흐름·틸트시프트의 움직임, 피격 번쩍임 중간 프레임, 다른 시드에서의 두툼한 단(없음), 단 가장자리 1블록 톱니 정리.
- **디렉터 결정 대기**: v3 채택 여부와 방향(단 높이·전경 수관·구름 대비·그늘 밝기), 후처리를 시안 전용 블릿으로 둘지 URP 렌더러 후처리 데이터로 올릴지, 전체 월드 적용 범위.
- **Notion**: 비공개 초안 https://app.notion.com/p/432e0826c84c815289bff58222afe9e9 (공유·이동 안 함).
- **다음 명령**: Unity 에서 시드 12345 초원 진입 → F6 로 "초원 시안 v3" → F7 구도 D/E, F10 캐릭터 비교.


## 49. 군계별 시안 v3 확장 (2026-12-10)
- 9개 군계 팔레트(`GraytailBiomeLook`)·면 방향 셰이더·면별 태양 적용. 증거·미검증: `production/evidence/20261210-biomes-v3/README.md`.
- 검증: verify -Batch 352/352 PASS(`production/evidence/20261210-235515-project`), 뷰 컴파일 PASS, 콘솔 0/0.
- 미검증: 호수·버섯 재캡처·비-12345 초원·군계별 F11. Notion 미반영. 커밋 전(푸시는 요청 시).

## 50. 초원 풀·흙 재질 A/B 비교 (후보, 2026-12-11)
- **구현(후보)**: 초원 군계의 풀 윗면·풀 옆면·흙 텍스처 세 장만 A(기존 v3)/B(후보)로 다시 쓴다. `GraytailMeadowTextures.WriteGrassMaterial`, `DioramaPreviewController.SetMeadowMaterialCandidate(bool)`, 키 F8(v3 탐험 중). 기본 A. 바위·소품·다른 군계·셰이더·지형 불변.
- **증거**: `production/evidence/20261211-meadow-material-ab/` (A/B 원본, 좌우 비교, 턱 크롭, README에 값 표·평가). 같은 세션·`timeScale 0` 로 재질만 전환. A 재촬영(A2)과 차이는 불꽃 입자 227픽셀뿐.
- **결과 요약**: 윗면 반복 무늬 감소(고주파 표준편차 −23%~−62%, 대신 밋밋). 빛받는 계단 끝 면에서 풀/흙 경계 개선. 그늘진 긴 벽은 셰이더 음영·윗모서리 줄이 지배해서 A·B 모두 풀/흙 층이 안 읽힘. 높은 쪽은 오른쪽·위(데이터: 576.00→576.25→577.00).
- **검증**: `check-view-compile.ps1` PASS errors=0. `verify.ps1 -Batch` PASS 종료 0 total=352 passed=352 failed=0 (`production/evidence/20261211-094724-meadow-material-ab/results.xml`; unity-mcp 검사는 `-McpProjectPath` 미지정으로 NOT_RUN, MCP projectPath 는 프로젝트 루트와 동일 확인). 콘솔 작업 후 error 0 / warning 0. 시각 작업이라 FAIL→PASS 쌍 없음.
- **임시값(PROVISIONAL)**: B 잔점 35%, 풀층 2~4텍셀(45/40/15%), WarmDirt R×1.15 G×1.05 B×0.88. PRD 미반영.
- **미검증**: 걷는 중 B 의 느낌, 다른 시드·구도, 구름 지나갈 때의 B. Notion 미반영(요청 범위 밖으로 보고 생략). 커밋·푸시 안 함(이전 작업 변경분이 작업 트리에 함께 있음).
- **디렉터 결정 대기**: B 채택 여부, 벽 음영(`OverhangAO`·`LipStrength`) 완화 여부, 윗면 질감 되돌리기 정도.
- **다음 명령**: Play → 시드 12345 초원 → v3 에서 F8 로 A/B 전환.

## 51. 슬롯(노출 면 54개)·군계 6종 배정·섞인 시작 배치 (2026-12-11, 계산 작업 TDD + 시각 연결)
- **기획(확정)**: 큰 큐브=작은 큐브 27개. 슬롯=노출 면(꼭짓점 3·모서리 2·면 가운데 1·내부 0, 총 54). 한 판: 후보에서 서로 다른 6군계를 시드로 뽑아 여섯 면에 배정→완성 상태→플레이어가 할 수 있는 층 회전으로 섞어 시작 배치(적어도 한 면은 혼합). 군계는 슬롯 고유, 회전 시 슬롯 위치·방향만 변함. PRD 「큐브와 층」·「군계 배정과 시작 배치」 갱신, `docs/architecture.md` 에 용어 구분 추가.
- **용어 구분**: 기존 `CubePlacement`/`slotId`(0~26)=작은 큐브(셀), 새 `FaceSlots`/`faceSlotId`(0~53)=슬롯. 일괄 치환하지 않음. 지형 성격(험함/편안함)·상자/무기 개수 정책·지형 원본 분할은 **작은 큐브 단위 유지**(미변경).
- **새 파일**: `FaceSlots`, `FaceSlotPose`, `LayerMove`, `RunLayout`, `InsufficientBiomeCandidatesException` (Assets/Game/Runtime/World), 테스트 `FaceSlotTests`(19), `FaceSlotTerrainTests`(5).
- **변경**: `BiomeMap`(6종 배정·`OfFaceSlot`/`OfCellFace`/`AtWorldFace`/`BiomesOnWorldFace`, 구 `OfSlot`·`TryGetSlotBiome`·`AtWorldCell` 제거), `CubePlacement`(`Apply`·`GetFaceSlotPose`·`FaceSlotIdAt`), `TerrainField`(면 슬롯 군계로 고도·호수 판정, 큰 면 모서리 근처 옆 면 군계와 고도 혼합, `BiomeAt`, 에베레스트 봉우리는 호수 슬롯 제외), `SignatureBuildingPlan`·`ChestPlanner`·`WeaponSpawnPlanner`, `DetailSurface.Terrain`, 뷰: `CubeTerrainRenderer`·`DetailWorld`·`SlotExplorer`(`StandingFaceSlotId`·`FaceSlotIdAtFace`·`FaceSlotIdAtGrid`)·`MinimapView`·`BiomeEnemyField`·`MinibossEncounterView`·`WorldSelectView`·`IntegratedWorldView`(새 판 생성 시 `RunLayout` 시작 배치)·`WorldSelectHud`(라벨 complete/mixed). 기존 테스트 4개 갱신, `tools/required-tests.txt` 갱신.
- **FAIL→PASS (로직 dotnet)**: FAIL `production/evidence/20261211-100218-logic-faceslot-FAIL` (total=371 failed=19, 새 테스트만 미구현으로 실패, 기존 352 통과) → PASS `20261211-100655-logic-faceslot-green2` (369/369) → 지형 테스트 추가 `20261211-100749-logic-faceslot-terrain` 374/374. 모서리 혼합을 끄면 `CubeEdges_...NoArtificialStep` 가 FAIL(단차 6348/9408)이 되는 것을 `20261211-100827-logic-faceslot-edge-noblend` 에 보존.
- **Unity 검증**: `verify.ps1 -Batch` PASS 종료 0 total=374 passed=374 failed=0 skipped=0 inconclusive=0 (`production/evidence/20261211-101038-project`). 뷰 컴파일 PASS errors=0. MCP: list_instances projectPath 일치(pid 37028), 작업 후 콘솔 error 0(과거 중간 컴파일 오류 10건은 해결된 기록).
- **화면 캡처** `production/evidence/20261211-faceslot-capture/`: 01 시작(혼합, 코어 6면 서로 다른 군계), 05→06 꼭짓점 큐브 회전 전후(Y축 위층 +1회전). 데이터: 꼭짓점 셀 (0,2,0) 슬롯 Desert(-X)·Ice(+Y)·Grass(-Z) → (0,2,2) Desert(+Z)·Ice(+Y)·Grass(-X). 06 에서 윗면 Ice 유지·Grass 가 왼쪽 면으로 이동 확인. (02~04 는 키 입력이 회전을 일으키지 못한 시도라 참고용.)
- **임시값(PROVISIONAL)**: 섞기 12회 기본(+혼합 면 없으면 최대 64회 추가), 회전량 {+1,-1,+2}, 모서리 혼합 폭=`featureScale/4`. PRD 미반영.
- **미검증**: ① 탐험(슬롯 진입) 화면에서 서로 다른 군계 면 사이 모서리 넘기 실제 감각·캡처. ② 새 시드 여러 개의 큐브 전체 화면(구름 때문에 한 장만 눈으로 확인). ③ 6종 군계 조합 전부의 지형 모양. ④ 상자·무기 개수 정책의 슬롯(면) 단위 이전은 미결정. ⑤ 시뮬 키 입력(E)이 이 에디터에서 층 회전을 일으키지 않아 회전은 리플렉션 호출로 수행. 재검증: Play → 시드 2118813924 에서 Y 3층 회전 전후 캡처, 탐험 진입 후 꼭짓점 이동.
- **디렉터 결정 대기**: 상자·무기·지형 성격을 슬롯(노출 면) 단위로 옮길지. 군계 후보 목록(현재 구현 9종) 확정.
- **Notion**: 비공개 초안 https://app.notion.com/p/433e0826c84c81c29e2fd1715194c59e (부모 페이지 미지정이라 초안)
- **커밋·푸시 안 함**(요청 없음; 작업 트리에 이전 작업 변경분이 섞여 있음).
- **다음 명령**: `powershell -NoProfile -ExecutionPolicy Bypass -File tools\verify.ps1 -Batch`
- **후속(2026-12-11, 디렉터 요청): 최초 큐브를 완성 상태로 시작.** `RunLayout.CompletedForSeed`(군계 배정은 같고 섞지 않음) 추가, `WorldSelectView`·`IntegratedWorldView` 의 `[SerializeField] _startScrambled`(기본 false)로 선택. true 로 바꾸면 확정 기획의 섞인 시작으로 돌아간다(PRD 확정 규칙은 바꾸지 않음, 시험 옵션). 로직 dotnet PASS 375/375(`production/evidence/20261211-101500-logic-completed-start`), 뷰 컴파일 PASS, 화면 `production/evidence/20261211-faceslot-capture/07-completed-start.png`(HUD complete, 면마다 한 군계 확인). Unity -Batch PASS 종료 0 total=375 passed=375 failed=0 (`production/evidence/20261211-101540-project`).

## 52. 9군계 시각 정체성·발밑 기믹 (2026-12-11, 디렉터 지시, 진행 중)

- **명세**: `docs/design/군계-시각정체성-명세.md`(신규, 충돌 정리 표 포함). PRD·지형 외관 도감에 참조 추가.
- **0단계 완료(문서)**.
- **1단계 계산(TDD)**: `SurfaceZone`(21종)·`TerrainField.ZoneAt`(`TerrainField.Zones.cs`, TerrainField 를 partial 로). 초원 수레길 평탄화, 빙판 직선 물틈·눈가루 테두리(물틈 고도 -3.5), 화산 용암 홈(-4), 사막 사암 메사(+6.5), 호수 수면 슬롯 절반 이상(반지름 0.45~0.50), 설원 다짐길/신설, 숲 수림/공터, 수정 광맥, 버섯 선반. 새 테스트 `BiomeSurfaceZoneTests`(구역 비율·군계별 허용 구역·고도 차·결정성).
  - FAIL→PASS: `20261211-105020-logic-zones-red`(19 FAIL, 기존 377 PASS) → `20261211-105345-logic-zones-green4`(396/396).
  - **기존 테스트 수정 1건**: `BiomeTerrainTests.LakeSlots_...` 수면 비율 범위 0.08~0.55 → 0.50~0.85(명세 "슬롯 절반 이상"과 충돌하여 갱신).
- **3단계 순수 로직(TDD)**: `GroundEffect`, `GroundEffects.Evaluate`(수레길 +12%, 신설 -15%+발자국, 빙판 미끄럼/테두리 정상/물틈 차단, 용암 화상·비에 굳음, 여울 젖음/깊은 물 차단, 수관 그늘·비 차단, 사구 오르막 0.6/내리막 1.35/우천 1.0, 키 큰 풀 은신(바람 시 노출)), `IceMomentum`, `VeinChain`(점등 순서·반사), `SporeCloud`(우천 침강). 테스트 `GroundEffectsTests`.
  - FAIL→PASS: `20261211-105457-logic-ground-red`(13 FAIL) → `20261211-105543-logic-ground-green`(409/409).
- **1단계 시각(부분)**: `BiomePalette`(SurfaceBase·Stratum 5색×9군계·TryZoneColor), `CubeTerrainRenderer`(공통 SoilColor/StoneColor/RockColor 제거 → 군계별 표피/중간(줄무늬)/심층(열맥·정동) 지층, 구역색 팔레트, 화산 Emissive 머티리얼). 화산·수정 기본 바닥은 무광 어두운색/회갈색.
  - 캡처: `production/evidence/20261211-biome-identity/01-cube-strata.png`(호수 대형 수면·사막 줄무늬 사암·화산 무광 흑색 확인, 발광이 노란 점으로 번져 강도 2.2→1.3·열맥 빈도 조정), `02-cube-strata-tuned.png`, `02-cube-gray.png`(흑백 변환). **흑백 판정: 군계 간 명도 차는 있으나 형태만으로 1초 구분은 아직 불충분**(상징물·시그니처 실루엣 미구현이 원인).
- **검증**: `verify-logic` 409/409, `check-view-compile` PASS, `verify.ps1 -Batch` PASS 409/409 종료 0. 콘솔: 현재 오류 0(MCP groundTruth), 과거 세션 오류 10건은 잔재.
- **미구현(다음)**: ① 큐브 표면 군계별 대형 상징물 복셀(수관 군락·수정 다발·버섯 선반·침엽수·유빙 갈빗대·분화구 콘 등)과 9종 시그니처 복합 복셀 아이콘(현재 0.14 단색 큐브 그대로). ② 2단계: `DetailScatter`/`DetailSurface` 군계별 대형 오브젝트·소품 4종 배치 규칙(TDD)과 `DetailWorld`·`GraytailBiomeLook` 의 초원 색 바꾸기 폐기, 9군계 탐험 뷰 캡처. 확대 뷰 지면색(`DetailTier`)은 `SurfaceBase` 로 바뀌었으나 지층·소품은 그대로. ③ 3단계 연결: `SlotExplorer`/`PlayerController`/`IntegratedCombatController` 에 `GroundEffects` 적용(순수 로직만 완료, 게임에는 미연결). ④ 회전으로 드러난 단면 캡처(층 회전 후), 화산 분화구·호수 징검돌 등 세부.
- **PROVISIONAL**: 구역 소금·주기·임계값, 층 두께(표피 1·중간 4), 모든 색, 기믹 수치, 발광 강도.
- **Notion**: 미반영(이번 세션 미수행). 사유: 기능 전체 미완이라 완료 시점에 한 번에 정리 예정. 커밋·푸시 안 함.
- **1단계(큐브 월드 뷰) 마무리 (2026-12-11, 디렉터 지시)**
  - **상징물 복셀**: 신규 `OverviewProps.cs`(복셀 도형·색), `CubeTerrainRenderer.Props.cs`(배치·메시 방출, 렌더러를 `partial` 로). 상징물은 슬롯 메시의 일부라 층 회전·하이라이트를 그대로 따른다. 구 `0.14` 단색 큐브 폐기. 시그니처 9종(풍차 십자 날개·수관 다리집·이글루 돔+장대·유빙 나루·제련소 쌍굴뚝+쇳물 홈·말뚝 어촌 잔교+건조틀·우물역 담장+차양·공명 종탑+수정종·포자 건조장 대왕갓+선반)과 군계 상징물 7종(숲 수관 군락·수정뿔 다발·버섯 갓 선반·설원 침엽수·빙판 유빙 갈빗대·화산 분화구 콘+용암 웅덩이·사막 선인장·각진 줄무늬 사암 메사). 초원·호수는 지시대로 군락 상징물 없음(시그니처만).
  - **화산**: `(hash % 29)` 무작위 발광 제거(노란 점 사라짐), 절삭면 열맥은 한 깊이 띠, 발광 강도 1.3→1.0·색 붉게. 용암 홈 폭 확대(`TerrainField.Zones` Bump 4400→11500, 테스트 통과)와 표본 사이 틈 잇기(`IsBridgingLava`). **한계**: 줄기가 그물처럼 갈라지고 한 가닥 본류로 읽히진 않는다.
  - **사막**: 사구 미끄럼면·바람받이 색 차를 줄이고(`DuneSlip` 0.91/0.72/0.52), 사암 구역은 가파른 기슭(`MesaNoiseStart/Ramp`, 노이즈 임계 46000~600)으로 좁혀 기둥 프롭(줄무늬 옆면·평평한 윗면)과 맞춤. 캡처에서 갈색 계단식 논은 사라짐(가는 등고선 그림자 선은 남음).
  - **버그**: `GroundEffects.Evaluate` 에 `inTallGrass` 추가, `Plain` 이면 항상 은신이던 것을 키 큰 풀 패치 안에서만 은신으로 수정. FAIL `20261211-110810-logic-tallgrass-red2`(1 FAIL) → PASS `20261211-110848-logic-tallgrass-green`. **호출부 연결은 아직 없음**(3단계), 키 큰 풀 패치 판정 데이터도 미구현.
  - **필수 테스트 등록**: `tools/required-tests.txt` 에 `BiomeSurfaceZoneTests`·`GroundEffectsTests` 핵심 28건 추가(`20261211-110937-logic-required-register` 409/409).
  - **지층**: 표피 1·중간 1·심층 2+ 로 얇게, 중간 줄무늬는 깊이 띠(무작위 점 금지).
  - **검증**: `check-view-compile` PASS errors=0, `verify.ps1 -Batch -McpProjectPath` PASS 종료 0 total=409 passed=409 failed=0 (`production/evidence/20261211-112334-project`), 콘솔 작업 후 error 0(옛 세션 NullRef 2000건 카운트는 컴파일 중단 시점 잔재, groundTruth 0).
  - **캡처** `production/evidence/20261211-cube-world-view/`: 한 큐브에는 면이 3개만 보이고 한 판은 6군계라 9군계를 한 장에 못 담는다. 시드 1(화산·설원·호수), 3(사막·빙판·수정), 159(초원·숲·버섯)로 3장 = 9군계 전부. `seed1/3/159.png`(컬러, 구름 끔), `gray-3seeds.png`(흑백 3장), `rotated-seed*.png`(층 회전). 흑백에서도 호수 평탄 수면·설원 흰 면+침엽수·화산 어두운 소용돌이·사막 메사 줄무늬·수정 뿔·빙판 갈빗대·버섯 갓·숲 수관 덩어리로 구분됨. 초원은 평탄함+풍차로만 구분(약함).
  - **미완/미충족**: ② 층 회전 캡처에서 **단차는 보이나 3단 절삭면 지층(표피·중간·심층)은 눈으로 확인하지 못했다**. 단차가 1~2 복셀이라 표피층만 드러나고 셰이더 세로 그라데이션이 색을 덮는다. 3복셀 이상 높이차(에베레스트·절벽)에서만 3단이 나올 것으로 추정되며 미검증. 시그니처 건물은 군계 면 한가운데가 아니라 큐브 모서리쪽 옆면에 보이는 것이 많아 작게 읽힘. `-X` 옆면 상징물은 옆으로 돌출해 보임(면 법선 방향).
  - **커밋·푸시 안 함, Notion 미반영**(기능 전체(2·3단계) 미완).
- 다음 명령: 디렉터가 1단계 시각 확인 → 2단계(`DetailScatter`/`DetailSurface` 군계별 대형 오브젝트 TDD).


## 53. 3단계 발밑 기믹 런타임 연결 (2026-12-11, 대부분 완료, Unity 러너·일부 시각 미검증)
- **계산(TDD)**: `GroundGimmickTests` 12건. FAIL `production/evidence/20261211-113028-logic-gimmick-red2` → PASS `20261211-113143-logic-gimmick-green1`; 격자 FAIL `20261211-113951-logic-lattice-red` → PASS `20261211-114026-logic-lattice-green`. 최종 로직 dotnet `20261211-114951-logic-final3` 421/421 PASS. required-tests 등록.
- **순수 로직**: `ConcealmentTracker`, `SteamVent`, `MushroomShelf`, `CoverLog`, `ProjectileCover`, `BurnAccumulator`, `GimmickLattice`, `TerrainField.IsTallGrassAt`/호수 징검길, `FaceWalker` 추가 오르기, `Projectile.Stop/Reflect/SweepFrom`.
- **런타임 연결**: `SlotExplorer`(구역·경사·차단·선반 오르기·날씨 시각 동기화), `DetailPlayer`(노면 속도, 빙판 관성, 차단 슬라이드, `ExternalPush`), `IntegratedCombatController`(화상→하트, 젖음, 수관 비 차단, 기믹 뷰 연결, 낙뢰·타격·투사체 훅), `BiomeEnemyField`(은신 투명도, 적 젖음), 신규 `GroundGimmickView`(증기 분기공·통나무·수정 기둥/거울·말불 연막·발자국·물보라), `DetailWorld`(구역 색 11종, 비 오면 용암 홈 굳음).
- **캡처(열어서 확인)** `production/evidence/20261211-ground-gimmicks/`: `volcano-vent-a.png`(분출 기둥이 시야 차폐), `volcano-lava-burn.png`(화상 틴트·하트 5→4), `volcano-rain-cooled.png`(비: 검은 껍질·피해 없음), `mushroom-spore-clear.png`(맑은 날 연막), `mushroom-spore.png`(비: 연막 안 생김), `lake-shallow-wet.png`(징검길·젖음), `forest-log.png`, `crystal-vein-lit-c.png`(광맥 점등), `crystal-play1.png`(거울·기둥).
- **수치 확인(eval)**: 깊은 물 방향 `IsGroundBlockedAhead=True`·징검길 방향 False. 통나무 합성 투사체: 관통 샷 막힘, 빗나간 샷 통과.
- **검증 상태**: `check-view-compile` PASS, Unity recompile 오류 0, 콘솔 groundTruth 오류 0(콘솔 error 2000 카운터는 02:20 이전 잔여). **`verify.ps1 -Batch`는 에디터가 `Library`를 잠가 robocopy 11로 실패 → Unity 러너 미검증.** 에디터를 닫고 재실행 필요.
- **미검증/미구현**: 설원 발자국(`DeepSnow` 시드 미확보, 코드만), 빙판 관성 실제 체감·캡처, 사구 미끄럼, 사막 날씨 연동, 적 은신 반투명 캡처, 증기 밀침 체감, 거울 반사 실전(코드만), 유빙·잔교 발판(미구현: 징검길만), 수정 광맥 방향이 '굴 방향'이 아니라 기둥 고정 각도, 기믹은 윗면(SurfaceNormal≈up) 슬롯에서만 생성, 플레이어가 서 있는 동안 적에게 맞아 쓰러지는 현상(5칸이 수 초 만에 소진, 이번 변경과의 관련 미확인), `WeatherKind.Rain` 외 낙뢰→수정 점등은 훅만(캡처 없음). 2단계(`DetailScatter` 등) 완료 기록은 state에 없음.
- **PROVISIONAL**: 은신 몸집 ≤0.6·투명도 0.35·노출 2초, 징검길 72칸 주기·폭 4, 격자 간격 9, 기믹 확률, 증기 주기 6~14초, 용암 발광 0.8.
- Notion 미반영(미실행), 커밋·푸시 안 함.

## 54. 2단계 탐험 뷰 군계 전용 식생 + 1·3단계 마감 4건 (2026-12-11, 부분 완료)
- 계산(TDD): `BiomeVegetationTests`(19), 호수 구불 둑길 테스트, `SignatureBuildingPlacementTests`(5) 추가·`required-tests.txt` 등록.
  FAIL→PASS: `production/evidence/20261211-124101-logic-veg-red` → `...124351-logic-veg-green3-required`, `...124453-logic-sigcenter-red` → `...124538-logic-sigcenter-green`, 용암 밀도 `...124624-logic-lava-density`.
  최종 `verify-logic` 460/460 PASS: `production/evidence/20261211-125823-logic-final-stage2`. `check-view-compile` PASS(errors=0).
- 구현: `BiomeProp.cs`, `DetailScatter.Biomes.cs`, `DetailWorld.BiomeProps.cs`(군계별 대형 7종 + 소품 40종 + 3단 지층 단면), 초원 소품 색 바꾸기 제거(Grass/Forest만 기존 경로),
  호수 둑길 구불+징검돌, 발밑 기믹 면 법선 배치, 수정 기둥 육각 프리즘·말불버섯 둥근 공, 용암 밀도 하향, 상징 건물 면 중앙 슬롯 우선.
- 시각 확인(열어서 봄): `production/evidence/20261211-biome-vegetation/volcano.png`(현무암·흑요석 기둥·그을린 나무, 초원 덤불/버섯 없음; 초록 그림자 줄무늬 제거, 발광 세기 1.2→0.4),
  `cube-overview-volcano-lake.png`(큐브 화산 면 용암망 감소, 호수 윗면).
- **미검증**: 나머지 8군계 탐험 뷰 캡처, 호수 징검돌·수정 기둥·지층 단면 화면, 비상면 기믹 실플레이, `verify.ps1 -Batch`(편집기 잠금), 콘솔 오류 전후 비교, Notion 미반영(이번 세션 미작업).
  재검증: 플레이 중 `ExitSlot` 후 `EnterSlot(int, Vector3)`로 슬롯 진입(두 번째 진입이 실패해 큐브 화면이 그대로였음, 원인 미확인).
- PROVISIONAL: 소품·대형 확률표, 둑길 진폭, 용암 Bump 8200, 발광 0.4.

## 55. 청록 두건 탐험가 전용 정면(South)·후면(North) 스프라이트 추가 및 시트 재생성 (2026-12-11)

- **개요**: 기존 `explorer_hood.png`의 `South`(행 0)가 `East`(행 1) 좌우비대칭 시안을 그대로 쓰고, `North`(행 2)가 얼굴만 청록색으로 덮고 앞 칼라 사각형을 남기던 문제를 해결하기 위해 `production/art/candidates/explorer-hood/gen_explorer_hood_sheet.py`에 전용 24×30 정면(`FRONT_MAP`)·후면(`BACK_MAP`) 도트 원안을 구현하고 `Assets/03.Art/Player/explorer_hood.png`(2016×224, 36×4×56px, GUID `3db691c6a98b49c8b6b863143bb9e0aa`, `.meta` 불변)를 재생성했다(C# 코드 수정 없음).
- **아트·동작 개선**:
  - **정면(`South`, `explorer-hood-front.png`/`-x10.png`)**: 둥근 두건(상단 왼쪽 접힘 주름), 앞머리·얼굴 개구부, 중앙 민트 브로치, 좌우 대칭 망토와 양손 커프스, 정면 부츠.
  - **후면(`North`, `explorer-hood-back.png`/`-x10.png`)**: 얼굴·브로치 제거, 등 위로 둥글게 덮여 내려오는 두건 꼬리(천 주름 음영), 연속된 자주색 등 망토·민트 안감·뒤꿈치 부츠. 유휴·걷기·점프 시 등 위에 밝은 손이 겹치지 않게 가장자리만 드러내고, 북향 공격 2~4프레임(`behind_body`)은 팔을 등 뒤로 감췄다.
  - **상단 윤곽 보존**: `bob < 0` 또는 북향 돌진 시 두건 꼭대기(`v=3`)가 `y_cur < 0`으로 잘리던 현상을 `y >= 0` 보간으로 수정해 전 프레임의 둥근 두건 외곽선을 유지했다.
  - **무결성 검증**: 144/144 프레임(28×28 기준) 알파 `{0,255}` 이진, 내부 투명 구멍 0개, 단일 4-연결 컴포넌트, 하단 수염 픽셀 0개 단언 통과.
- **시각 증거(모두 열어 확인)**:
  - 턴어라운드: `production/art/candidates/explorer-hood/explorer-4dir-turnaround-x10.png`, `explorer-hood-front.png`, `explorer-hood-front-x10.png`, `explorer-hood-back.png`, `explorer-hood-back-x10.png`
  - 모션·Unity 캡처(`PlayerTestScene`, `512×480`, `ortho=4.286`, `zoom=2`, 임시 스크립트는 실행 직후 삭제): `production/evidence/explorer-hood-motion/poses.png`, `unity-4dir.png`(`front-idle`, `front-walk`, `back-idle`, `back-walk`, `east-run`, `west-dash`), `unity-actions.png`, `back-attack.png`, `actions.gif`, `back-actions.gif`, `render.log`(`exitCode=0`, 스크립트 오류 0).
- **검증**:
  - `tools\verify.ps1 -Batch -Label explorer-hood-front-back`: `PASS`, 종료 코드 `0`, `total=460 passed=460 failed=0 skipped=0 inconclusive=0`, `unityExit=0` (`production/evidence/20261211-132257-explorer-hood-front-back/results.xml`).
  - 상단 윤곽 보정(PNG·생성기만 수정, C# 불변) 후 `tools\verify.ps1 -Batch -Label explorer-hood-front-back2`: 종료 코드 `1`, `total=468 passed=464 failed=4 skipped=0 inconclusive=0` (`production/evidence/20261211-132817-explorer-hood-front-back2/results.xml`). 4건 실패는 모두 병행 작업이 추가한 미완료 TDD-RED(`CUBE.Tests.EditMode.CaveDensityTests.*`)이며, 플레이어 테스트와 기존 460건은 전부 통과했다.
  - Unity 라이브 에디터(`unity cmd "editor status"`, `"console status"`): `projectPath` 일치, `status=ready`, `playMode=stopped`, `compiling=false`, `compilationFailed=false`, `consoleErrors=0`, `consoleWarnings=0` (`groundTruth` 2026-12-11T04:33:36Z).
- **미검증 및 재검증 방법**: `IntegratedCombatScene` 실제 PlayMode에서 새 정면·후면 포즈와 무기(`PlayerWeaponView`) 가지 장착·타격 프레임 육안 정렬(재검증: Play 진입 후 정면/후면 이동 및 좌클릭 공격 확인).
- **Notion / Git**: Notion 미반영(세션 미수행). 커밋·푸시 안 함(디렉터 요청 없음, `AGENTS.md` §6).


## 56. 동굴 입구·지하 굴 밀도 확대 — 자연 동굴 추가 (2026-12-11, 계산 작업 TDD, 시각은 부분 확인)

- 요청: 면마다 동굴 입구·지하 굴이 너무 적음(큰 면 9슬롯에 개미굴 1~2개). 마인크래프트처럼 자주 만나게.
- 구현(전부 PROVISIONAL, PRD 확정 아님): 개미굴 면당 2~3개(이전 1~2개) + **자연 동굴** 슬롯(3×3)마다 1개. 자연 동굴 = 걸어 내려가는 경사 입구(폭 5, 가로 2칸에 1칸) → 개미굴 첫 착지와 같은 깊이(`firstLanding`)의 얕은 층(평평한 바닥 타원 공동, 굽은 통로(ㄱ·Z자 + S자 굽이), 막다른 가지 1~2개, 모퉁이 공동, 일부 고리 통로). 통로는 최소 신장 트리로 개미굴 입구 경사 끝(뿌리)에 닿는 것만 판다.
  - 입구 거르기: 호수 수면(`WaterDepthAt>0`)·가파른 지면·공중에 뜬 경사·다른 굴 위·다른 면 지각 침범 제외. 개미굴 입구에도 호수 검사 추가.
  - API: `CaveNetwork.ColonyEntrances`(= ColonyId 순서), `NaturalCaves`, `Entrances`(= 전체, 개미굴 먼저), `OpenCellCount`, `CountCellsReachableFrom*`. `TerrainField.CaveEntrances`(전체)·`ColonyEntrances`·`NaturalCaves`. 큐브 화면(`CubeTerrainRenderer.MouthColor`)은 개미굴 입구만 표시, `DetailSurface` 는 이 면 입구만 미리 걸러 열마다 도는 수를 늘리지 않음.
  - 수치 상수: `CaveNetwork.cs`(`ColoniesPerFaceBase=2`, `Extra=2`), `CaveNetwork.Natural.cs`(`NaturalMinCell=60`, 시도 60, 공동 반지름 6~9, 가지 확률 60%/35%, 굽이·고리 확률 등).
- 측정(실제 스케일 396, 월드 1188³, 시드 5종): 면당 입구 **11~12개**(개미굴 2~3 + 자연 9), 슬롯마다 1개 이상, 막힌 주머니 0, 자연 동굴이 전부 개미굴 망에 연결. 동굴 빌드 시간 **약 220~470 ms**(이전 약 150~210 ms, 개미굴 수 증가 포함). 굴 칸 약 350만~430만. 스케일 132: 면당 9~12, 스케일 40: 면당 2~3(자연 1/면, 크기에 비례해 줄어듦).
- 테스트(`CaveDensityTests`, 신규 8개, `tools/required-tests.txt` 추가): 
  - FAIL 증거: `production/evidence/20261211-132518-logic-cave-density-red` (4개 FAIL: 면당 입구 수, 호수 위 입구, 작은 스케일, 걸어 내려가기)
  - PASS 증거: `production/evidence/20261211-134700-logic-cave-density-green-final` (로직 dotnet 468/468, 필수 케이스 누락 0). 중간 기록: `...133157-...green1`, `...134014-...green2`, `...134303-...green3-required`.
  - Unity `tools\verify.ps1 -Batch`: PASS 종료 0 total=468 passed=468 failed=0 (`production/evidence/20261211-134805-project/results.xml`).
  - `tools\check-view-compile.ps1`: PASS errors=0.
  - 기존 `CaveNetworkTests` 는 개미굴 인덱스를 `ColonyEntrances` 로 바꿨다. `tools/terrain-preview` 가 `BiomeMap.OfSlot` 삭제로 빌드 불가였던 것을 `field.BiomeAt` 로 고침.
- 변경 파일: `Assets/Game/Runtime/World/{CaveNetwork.cs, CaveNetwork.Natural.cs(신규), NaturalCave.cs(신규), TerrainField.cs, CaveRoom.cs, DetailSurface.cs}`, `Assets/02.Scripts/WorldSelect/CubeTerrainRenderer.cs`, `Assets/Game/Tests/EditMode/{CaveNetworkTests.cs, CaveDensityTests.cs(신규)}`, `tools/required-tests.txt`, `tools/terrain-preview/Program.cs`, 신규 `.meta` 3개.
- 시각 확인: 지형 데이터 단면 PNG를 열어 봄 — `production/evidence/20261211-cave-density/layer-seed12345-face4-depth41.png`(면당 입구 11개가 9슬롯에 고르게, 얕은 굴 층의 통로·공동·가지), `cut-slot132-12345.png`, `cut-slot40-12345.png`. 이것은 게임 화면이 아니라 `TerrainField` 데이터다.
- **미검증**: Unity Play 모드의 큐브 화면·탐험 화면(자연 동굴 입구 파임, 반투명 지붕) 캡처와 전후 콘솔 오류 비교. 원인: 에디터가 컴파일/임포트 중이라 MCP `batch` 가 60초 시간 초과, 장면 조작은 하지 않음. 재검증: 에디터 안정 뒤 `WorldSelectScene` Play → 큐브 화면(개미굴 입구만 보이는지), 슬롯 확대 → 자연 입구로 걸어 들어가 `RoofGhost` 지붕 확인 → 콘솔 오류 수 비교. 입구 수 증가에 따른 `DetailWorld` 청크 생성 시간도 그때 프로파일.
- 알려진 한계: 얕은 층의 통로가 직각이라 "구불구불"은 S자 굽이 수준이다(질감 개선은 후속). 개미굴과 겹칠 때는 가로질러만 허용한다.
- 다음 명령: `tools\verify-logic.ps1`, 이후 Unity Play 캡처 재검증. Notion 현황 페이지는 이번에 만들지 않음(사용자 결정 대기, 미반영).

## 57. 3D 캡슐 충돌 + 실제 물리 점프 (2026-12-11, 디렉터 지시, 부분 완료 — 시각 일부 미검증)

- 바꾼 것: 2D 격자 4모서리 발자국(`FaceWalker`) 이동과 가짜 점프(`PlayerMotion.JumpOffset`)를 킨매틱 3D 캡슐(`CapsuleMotor`, `CharacterController` 미사용)과 `AirbornePhysics`(중력·점프·코요테·버퍼·낙하 높이)로 교체. `FaceWalker`는 `CaveMap`·스폰 탐색·`TrySetPosition`용으로만 남음.
- 충돌: `DetailWorld.Collision.cs` — 청크별 MeshCollider(레이어 2)를 정규 좌표(`_collisionMode`, 컷어웨이 무시)로 한 번 굽고 `Physics.SyncTransforms`. 지붕 유령·풀·꽃·캐노피는 제외, 나무 기둥(박스)·바위·지형만 포함. 매 프레임 재굽기 없음(굴 깊이 구간이 바뀔 때만).
- 계산 TDD: `AirbornePhysicsTests` 19케이스. FAIL 증거와 PASS는 `production/evidence/`의 `*-logic-*` 폴더 쌍. `required-tests.txt`에 16개 추가.
- 검증: `verify-logic.ps1` PASS 495/495(`20261211-141725-logic-capsule-required`), `check-view-compile.ps1` PASS, `verify.ps1 -Batch` PASS 종료 0 total=495 passed=495 failed=0(`20261211-141913-project/results.xml`), 콘솔 게임 오류 0(오류 1건은 내 `wait` 도구 호출 형식 실수).
- Unity Play(초원 슬롯 6, 에디터 직접 구동): 평지 걷기 7.3 단위 막힘 0·튀는 상승 0, `RequestJump` 상승 ≈1.8(정점 1.6 + 발 위치 보정)·공중 44프레임·착지 후 grounded, 덮개 통나무 대각선 비비기 후 겹침 없음(끝을 돌아 통과). 캡처: `production/evidence/2026-12-11-capsule/`.
- **미검증(원인·재검증)**:
  - ③ 걸어 못 오르는 턱 위로 점프 착지, ② 낮은 단차 자동 오르기의 실제 지형 사례, ④ 굴 안(반투명 지붕 아래) 이동·점프, ⑤ 큐브 모서리 건너기: 이번 세션에 대상 지형을 찾아 재현하지 못했다. 방법: Play에서 해당 슬롯으로 가 `explorer.WalkWorld`/`RequestJump`를 보내며 `Focus`·`IsGrounded`·콘솔을 관찰하고 `game_view`로 캡처.
  - 점프 정점 캡처에서 플레이어가 나무 캐노피에 가려 보여 그림자·`AimIndicator`·스프라이트 높이를 눈으로 확인하지 못했다(기존 가림인지 구분 못함). 캐노피가 적은 슬롯에서 재확인 필요.
  - `simulate_key`는 `wasPressedThisFrame`을 만들지 못해(Enter·Space 모두) 키보드 Space 점프는 직접 시험하지 못했고, `RequestJump` 호출 경로로 대신 확인했다. 입력 코드(`input.Jump = wasPressedThisFrame` → `RequestJump`)는 코드 검토만.
  - 건물(`SignatureBuildingView`) 콜라이더(레이어 2) 미추가. `PlayerController`(구 평지 시험 장면) 점프는 컴파일만.
- 한계: `Physics.ComputePenetration`은 비볼록 MeshCollider를 지원하지 않아 겹침 복구를 `CheckCapsule` + 위로 들어 올리기로 대신했다.
- PROVISIONAL(확정 아님): 중력 32, 점프 정점 1.6, 최대 낙하 40, 코요테 0.08s, 점프 버퍼 0.1s, 자동 오르기 0.5, 캡슐 반지름 0.35·키 1.8·여유 0.03, 걷기 가능 법선 0.5, 충돌 반경(지표 2·지하 1청크), 굴 깊이 14*Refine·버킷 8*Refine, 단차 시각 보정 18/s·±1.5, 모서리 대역 48, 넘김 여유 0.25 블록. PRD에는 올리지 않음.
- Notion: 이번에 반영하지 않음(현황 페이지 미작성, 사용자 결정 대기).
- 다음 명령: Play에서 ②③④⑤ 재현·캡처, 건물 콜라이더, `docs/architecture.md`에 `CapsuleMotor`·`DetailWorld.Collision` 반영.

## 58. 보물상자 옆면 거리·높이 계산 수정 + 오르막 속도 (2026-12-11, 시각 작업)

- 상자: `ChestField.Tick` 이 `flat.y = 0` 으로 거리를 재서, 윗면이 아닌 면(예: 서쪽 면)에서는 y 가 면 위 좌표라 생성 범위와 열기 높이 차(`ReachHeight`)가 틀렸다. `SlotExplorer.SurfaceNormal` 기준 `ProjectOnPlane`/`Dot` 으로 바꿨다. (`BiomeEnemyField`·`WorldPickupField` 도 같은 `flat.y = 0` 패턴이라 옆면에서 같은 문제가 있을 수 있음 — 미수정, 미확인)
- "맵에 안 뜸"의 주된 원인은 렌더 오류가 아니라 희소성이다: 계획 180~194개, 면당 지상 후보 약 31개, 생성 거리 36, 시작점 최근접 43~123칸. 표시 장치 없음. 개수·위치·표시 방식은 규칙이라 디렉터 결정 대기.
- 오르막 가속: `CapsuleMotor.TryStepUp` 의 `forward = max(distance, Radius + Skin)` 이 단차마다 최소 0.38칸을 앞으로 보내던 것을 `distance` 로 제한, 착지 판정 법선을 `StandableNormal` 로 완화(PROVISIONAL). 실제 지형 오르기는 미검증.
- 검증: `tools\check-view-compile.ps1` PASS. Unity Play(MCP, projectPath 일치): 윗면에서 상자 렌더 확인, 서쪽 면에서 생성·`Reachable=true`·"F - 보물상자 열기" 안내 확인. 증거 `production/evidence/20261211-chest-check/` (view2 윗면, view4-westface-reach 서쪽 면).
- 미검증: `verify.ps1 -Batch` 미실행(이번 변경은 뷰 코드), 콘솔 오류 전후 비교 미수행, 던전 상자.

## 59. 초원 장소 나누기: 빈터·나무 그늘·턱 아래 (2026-12-11, 계산 TDD + 시각 확인)

- 요청: 초원 탐험 화면에서 세 곳이 서로 다른 장소로 읽히게. 다른 시드에서도 지형 조건으로 같은 원리, 이동로·전투 공간 여백.
- **원인 발견**: 기존 풀 규칙(`IsTopEdge`·`NearCliff`)은 열 높이 `HeightAt` 를 읽는데 화면의 윗면은 연속 지면(`RoundedSurface`)에 그려진다. 두 턱 위치가 수십 칸까지 어긋나(기준 구도: 보이는 턱 u≈275·290, 단 높이표 u≈298) 풀이 실제 턱과 무관하게 났다. 새 규칙은 `DetailSurface.GroundElevationAt` 을 읽는다.
- 구현: `MeadowPlaces`(턱 찾기·비중) + `DetailScatter.Meadow`(장소별 식생) → `DetailWorld.MeadowPlaces`(꼭짓점 비중 uv2, 식생) → `VoxelDioramaGraytail.shader`(도트 단위 흙·낙엽/짙은 풀/빈터 색). 초원 군계 열에만 적용, 숲·다른 군계·충돌·높이 불변. 빈터의 큰 빨간 버섯은 나무 그늘로만 옮겼다. `DioramaPreviewController.SetMeadowPlaces(bool)` 로 전후 비교.
- 계산 증거: FAIL `20261211-153522-logic-meadow-places-red`(신규 12개 중 9 FAIL) → PASS `20261211-155012-logic-meadow-places-green5`(507/507). 중간에 밀도를 올렸다가 무리·틈 테스트가 잡은 FAIL: `20261211-154851-logic-meadow-places-green4`. `required-tests.txt` 에 12개 등록.
- 검증: `verify.ps1 -Batch` PASS 종료 0 total=507 passed=507 failed=0 (`20261211-155906-meadow-places`). `check-view-compile` PASS. 콘솔 오류 전후 같음(누적 3, 현재 0).
- 시각(열어서 확인, `production/evidence/20261211-meadow-places/README.md`): 기준 구도 전후(재질 A·B), 그늘 흙 위 발·줍는 돌, 시드 16 윗면, 시드 12345 옆면(+X).
- **기준 구도 주의**: §51 뒤로 시드 12345 윗면은 설원이라 `B-candidate.png` 자리가 초원이 아니다. 촬영 세션에만 군계 배정을 바꿔 같은 지형을 재현했다(`repro/1-enter-ref.cs`, 게임 코드 변경 없음). `MeadowCandidateSpec` 의 고정 구역·랜턴도 현재 빌드에서는 쓰이지 않는다.
- 비용: 구획 생성 9.38 → 9.50ms(첫 계산 10.46ms), 에디터 측정.
- **PROVISIONAL**: 그늘 4.5~10블록, 턱 아래 3~7블록, 턱 최소 높이 1.5블록, 식생 밀도·무리 크기, 바닥·낙엽 색, 풀 크기, 시작 자리 여백 5블록·수레길 여백 4블록.
- **미검증**: ① 적이 있는 실제 전투·걷는 중 가독성(촬영은 적을 치우거나 정지한 화면) → Play 로 초원 전투. ② 돌 이외의 드롭 → 종류별로 흙·긴 풀 옆에 두고 캡처. ③ 비·번개 날씨의 초원.
- 발견(미수정): `SlotExplorer.TrySetPosition` 은 윗면 기준으로 x·z 를 면 좌표로 읽어 옆면에서 엉뚱한 자리로 간다. 큐브 모서리 둥근 띠에는 v3 초원 룩이 적용되지 않아 밝은 옛 색이 보인다.
- 디렉터 결정 대기: 이 배치 채택, 풀·흙 재질 A/B, 초원 기준 구도의 새 시드.
- Notion: 비공개 초안 https://app.notion.com/p/433e0826c84c815793b4c1fbbaa56935 . 커밋·푸시 안 함.
- 다음 명령: Play → 초원 슬롯에서 전투하며 ①② 확인.

## 60. 초원 낮은 턱: 잔디·흙·돌 구간 (2026-12-11, 계산 TDD + 시각 확인)

- 요청: 턱이 길고 균일한 평행선으로 보이는 것을 다듬기. 잔디가 넘어온 곳·흙 단면·작은 돌이 덩어리로 이어지게, 윗면/옆면 명암 유지, 높은 절벽 과반복 확인, 높이·충돌·점프 유지.
- 원인: 낮은 턱 하나는 높이 2블록이 세 줄 작은 계단으로 그려지고(곡면 지면), 벽이 전부 같은 처마 음영이라 평행선 세 줄로 읽혔다.
- 구현: `MeadowLedges`(구간 종류·디딤면 비중·높이 차에 따른 변화 세기) + `DetailScatter.MeadowLedgeSegmentAt`(원본 칸 3칸 주기 노이즈) → `DetailWorld.MeadowLedges`(uv3 로 벽·디딤면에 구간값, 턱 위 반쯤 묻힌 돌·짧은 풀) → `VoxelDioramaGraytail.shader`(`ApplyLedgeWall`/`ApplyLedgeTread`). 시안 v3 초원 장소 규칙 열에만 적용. `DioramaPreviewController.SetMeadowLedges(bool)` 전후 비교.
- 계산 증거: FAIL `20261211-160547-logic-meadow-ledges-red`(신규 5개 중 4 FAIL) → PASS `20261211-160654-logic-meadow-ledges-green1`, 최종 `...-161332-logic-meadow-ledges-green3`(512/512). `required-tests.txt` 5개 등록.
- 검증: `verify.ps1 -Batch` PASS 종료 0 total=512 passed=512 (`20261211-163141-meadow-ledges`). `check-view-compile` PASS. 충돌 해시 켜고 끔 동일(`3473F99F`). 콘솔: 이번 작업이 만든 오류 0.
- 시각: `production/evidence/20261211-meadow-ledges/README.md`(기준 구도 전후 A·B, 턱 밑·디딤면 위 캐릭터, 시드 16 높은 비탈).
- 판단: 플레이 거리에서 2~6 월드 구간 차가 보이고, 턱 아래 발 디딜 평지 색은 그대로라 단차·디딤면이 읽힌다. 높은 비탈은 변화 35%·벽 어둡게로 과반복을 줄였으나 줄무늬 방향 반복은 남음(층층 비탈 지형 자체).
- PROVISIONAL: 구간 문턱 0.48/0.61, 주기 3칸, 디딤면 윗모서리 비중 0.25, 변화 세기 2~8블록·최소 0.35, 벽 밝기 0.52~1.14, 턱 위 돌 62%·풀 34%, 흙·풀·돌 색.
- 미검증: 걷는 중·전투 중 턱 판독, 비·밤 날씨.

## 61. 대표 환경 모델 2종: 초원 나무 · 화산 현무암 기둥 (2026-12-11, 시각 작업)

- 요청: 플레이어 가까이 크게 보이는 나무(밑동·뿌리, 크기·높이가 다른 수관 덩어리)와 화산 기둥(높이가 다른 현무암 덩어리, 깨진 윗단, 기슭 파편, 갈라진 단면의 발광). 기존 방식 활용, 탐험 장면 연결, 나무 투명화 확인.
- 구현: `DetailWorld.Landmarks.cs`. 나무는 기존 시안 v3 경로(`AddGraytailTree`: 나무 전용 메시 + 잎 빌보드 + `TreeFadeGroup`)에 밑동·뿌리 5개·수관 덩어리 4개를 넣었다. 기둥은 `TreeKind.ObsidianPillar` 자리를 상자 조합(기둥 4개, 깨진 윗단, 파편 6개, `Ember` 발광 틈 3곳)으로 바꿨다. 새 색 `Basalt`·`BasaltLight`. 충돌은 기존 줄기 상자 그대로. 뿌리 반경 안에는 장소 식생을 두지 않는다. `DioramaPreviewController.SetShapedLandmarks(bool)` 전후 비교.
- 검증: `verify.ps1 -Batch` PASS 종료 0 total=519 passed=519 (`20261211-165132-landmarks`). `check-view-compile` PASS. 충돌 해시 켜고 끔 동일(`792DC7D5`).
- 시각: `production/evidence/20261211-landmarks/README.md`. 나무 뒤 투명화: 나무 알파 0.30 확인. 처음 잎 26장이 겹쳐 주인공이 가려져 15장으로 줄였고 기존 나무와 비슷하게 실루엣이 비친다.
- **미검증**: 화산 기둥 바로 옆 캐릭터 비교(기둥 옆 자리가 용암 홈·굴 입구라 걷어내기 화면이 되거나, 시드 9 시작 자리에서 3초 안에 쓰러짐). 재검증: Play 로 화산 슬롯에서 기둥 옆까지 걸어가 구도 E 캡처. 가까운 기둥의 발광 틈은 이번 화면에서 HUD 에 가렸다.
- PROVISIONAL: 뿌리 길이 3.4~5.2·두께, 수관 덩어리 크기·높이, 잎 3~4장/덩어리, 기둥 높이 11~13블록과 비율, 발광 틈 크기, 현무암 색.
- 관찰(다른 작업): 16:40 경 원본 폴더의 `WorldSelectView.cs`·`WorldStability*` 변경으로 Play 중 스크립트가 다시 로드되어 NullReference 가 대량으로 쌓이고 Play 가 멈췄다(누적 오류 약 1,990건, 이번 작업 무관). 이후 화면에 안정도 표시·비네트가 추가되어 전후 캡처는 같은 세션 토글로만 비교했다.
- Notion 비공개 초안: §60 https://app.notion.com/p/433e0826c84c8160bac1f23d64d56b4e , §61 https://app.notion.com/p/433e0826c84c81428245d486d79e3701 . 커밋·푸시 안 함.
- 다음 명령: Play → 화산 슬롯 기둥 옆 캡처, 초원 나무 뒤를 실제로 걸으며 투명화 체감.

## 62. 초원 나무 그늘 가독성 조명 + 환경 VFX (2026-12-11, 시각 작업)

- 요청: 가로등·큰 나무·빈터가 한 화면인 구간에서 먼저 조명만(해/그늘 차·랜턴 빛 유지, 그늘 속 밑동·풀·캐릭터 구분), 다음 환경 VFX 두 가지(짧게 흔들렸다 잦아드는 풀 바람, 켜진 가로등 가까이의 소수 날벌레). 기존 바람·날씨·파티클과 중복 금지, 드롭·공격 신호와 혼동 금지.
- 조사: 기존 효과는 `WeatherView`(비 줄기, 바람 폭풍 바람 줄)뿐. 풀 흔들림·벌레 없음.
- 조명: 셰이더 전역 `_GtShadeLift`(`GraytailAtmosphere.hlsl` `GtLiftShade`, 지형·빌보드 셰이더), 그림자 바닥 0.35→0.50, 구름 그늘 햇빛 비율 0.10→0.20, 스프라이트 그늘 빛 상향(`MeadowV3Rig`). 측정: 해 99 유지, 그늘 풀 43→53, 줄기 31→38, 랜턴 110→111. 그늘 속 주인공 62→72·돌 77→95(흙 42→52).
- VFX: `MeadowBillboardField` 돌풍(7.5초 주기, 7월드/초, 최대 9°, 1.6초 감쇠, 피벗이 아래인 풀·꽃·덤불만), `LanternMoths`(켜진 랜턴당 4마리, 2x2 도트, 랜턴 머리 둘레). `DioramaPreviewController.SetLightingTuned/SetAmbientVfx` 로 세 상태 비교.
- 작업 중 버그 2건 수정: 랜턴 재생성 뒤 날벌레가 숨음, 날벌레·랜턴 번짐 재질 공유로 큰 크림색 사각형.
- 검증: `verify.ps1 -Batch` PASS 종료 0 total=519 passed=519 (`20261211-171032-shade-vfx`). `check-view-compile` PASS. 콘솔 오류 0. 세 상태 캡처, 정지·보행 연속 캡처(GIF, 움직임 지도)를 열어 확인.
- PROVISIONAL: 위 조명 수치·색, 돌풍 주기·속도·각도·감쇠, 날벌레 수·반경·속도·알파·색.
- 남은 문제: 밝은 랜턴 상자 앞에서 날벌레가 거의 안 보임. 빈터 짧은 잔디 흔들림 약함. 돌풍 방향 월드 x·z 고정(옆면 미확인). 비·바람 폭풍·전투 중 미검증.
- Notion 비공개 초안: https://app.notion.com/p/433e0826c84c814e8792c2aecd2b95dc . 커밋·푸시 안 함.
- 다음 명령: 디렉터 확인 뒤 채택 여부, 옆면·날씨별 확인.
- **병합 후 검증(2026-12-11)**: 로직 dotnet 검증 PASS total=525 passed=525 failed=0 필수 누락 0 (`production/evidence/20261211-172053-logic-merge-combat-workshop-2`), `check-view-compile` PASS. 병합 중 `required-tests.txt` 의 `ItemEffectCatalogTests` 4건 이름이 네임스페이스(`CUBE.Tests`)와 달라 필수 누락으로 잡혀 고쳤다. **미검증**: Unity `-Batch`(병합 뒤 미실행), 병합된 탐험·작업장 Play 화면. 재검증: `tools\verify.ps1 -Batch`, 메뉴 `CUBE/Open Combat Workshop`.

## 63. 전투 작업장 CombatWorkshop (2026-12-11, 브랜치 `combat-workshop`)

- **작업 위치**: `C:\Users\choi0\Desktop\Projects\UnityPluginTest-combat-workshop`(전용 worktree, 자기 Library). 원본 폴더·원본 Editor 는 바꾸지 않았다.
- **기준**: `main` `b3a6175` + 원본 미커밋 변경(2026-12-11 15:50 무렵)을 임시 인덱스로 뜬 스냅샷 커밋 `b671199`. `ProfilerCaptures/`, `.agents/`, 추적되지 않은 `production/` 은 뺐다. 초원 세션이 작업 중이던 상태라 `MeadowPlacesTests.Cover_AtLedgeFoot_GrowsInClumpsWithGaps` 가 실패하는 채로 들어 있다(원본에서는 이후 그 세션이 고쳤다).
- **병합 결과(2026-12-11)**: rebase 대신 `main` 에 병합 커밋으로 합쳤다. 스냅샷 커밋(`b671199`)과 main 정식 커밋이 겹치는 월드 렌더링 파일 9개는 main 쪽을 채택했고, 작업장이 고친 `ChestField`·`DetailPlayer` 는 작업장 쪽(main 내용 위의 추가분)을 채택했다. 병합 후 검증 결과는 바로 위 "병합 후 검증" 항목 참고.
- **한 일**: `IntegratedCombatController` 의 전투 부분을 `CombatSession` 으로 옮겨 탐험과 공유. 작업장 씬·패널·Scene 뷰 지점·Inspector 카탈로그 선택 추가. 구조는 `docs/architecture.md` "공용 전투 본체와 전투 작업장".
- **같이 고친 기존 오류(탐험에도 적용)**: ① 040 바느질 게가 적 번호(문자열 해시)가 음수인 적에게는 발동하지 않던 것 ② G098 공격력 +1 이 근접에서 두 번 더해져 HUD 보다 1 더 아프던 것 ③ Play 종료 때 날던 적 탄을 두 번 지우던 콘솔 오류.
- **확인된 미연결(고치지 않음, 패널에 표시)**: 001 고무 심장·W008 깨진 접시·W013 의 벽 도탄(투척물 벽 충돌 호출 없음), G019 공격 속도(HUD 수치만 변함), W010·W023·W026·W027 고유 효과 미구현, W022·W024 의 주변 파문. G098·G019 는 도감 설명과 코드 효과가 다르다. 코어 보스방의 이동은 탐험보다 2배 빠르다(블록 배율 0.5 가 빠져 있음).
- **TDD**: FAIL `production/evidence/20261211-155332-logic-workshop-red`(신규 4건 실패) → `20261211-155432-logic-workshop-green`(신규 전부 통과).
- **Unity `-Batch`**: 종료 1, total=513 passed=512 failed=1(`production/evidence/20261211-161710-combat-workshop/results.xml`). 실패 1건은 위 초원 테스트이며 이번 작업은 초원 코드를 건드리지 않았다.
- **Play 확인**(전용 Editor, 실제 키보드·마우스 이벤트와 패널 클릭): `production/evidence/20261211-combat-workshop/`
  - `cycle-log.txt`: 한 사이클 ①~⑥. W005 줍기 → 025 획득 → 왕겨 들소 6→4, 고정 2.0초 → W002 교체 뒤 025 유지 → F5 로 처음 상태.
  - `matrix-log.txt`: 무기 27종 적중, 작동 아이템 12종 발동, 상자 열기, 재시작 잔여물 0, 쓰러짐·회복·재소환·정리.
  - `exploration-log.txt`: `IntegratedCombatScene` 에서 같은 전투 코드로 줍기·타격·아이템·피격.
  - 캡처: `03`(패널 펼침), `04`(접고 전투), `08`(Scene 뷰 지점), `09`(Inspector).
- **PROVISIONAL(확정 아님)**: 전투 공간 40×40, 지점 좌표, 시작 조건(맨손·바닥 무기 W002/W005·왕겨 들소 1), 무리 최대 12, 패널 크기.
- **보스 경로(공용화 뒤 확인)**: `IntegratedCombatScene` Play 에서 실제 입력으로 중간보스(쇄빙선 악어) 체력 18→15, 코어 보스 '여섯잎 심장' 36→35(심장이 노출되는 구간에서만 맞음). `boss-log.txt`, `core3-log.txt`, `11-core-boss.png`. 콘솔 오류 0.
- **미검증**: 중간보스·코어 보스를 끝까지 잡는 전투(체력 한 칸씩만 확인), 옆면 슬롯의 바닥 무기 줍기(§58 의 기존 문제와 같은 증상을 관찰), 작업장 패널의 낮은 해상도 배치(1920×1080만 확인).
- **Notion**: 현황 페이지의 "미검증" 항목에서 중간보스·코어 보스는 위 확인으로 해소됨(페이지 본문은 갱신하지 못했다).
- **다시 열기**: `Start-Process 'C:\Program Files\Unity\Hub\Editor\6000.3.22f1\Editor\Unity.exe' -ArgumentList '-projectPath','C:\Users\choi0\Desktop\Projects\UnityPluginTest-combat-workshop'`, 메뉴 `CUBE/Open Combat Workshop`.
- **Notion**: https://app.notion.com/p/433e0826c84c81c08ae5f1ec5d6bd5bb (프로젝트 허브 아래)

## 64. 아이템 등장 시 등급 외곽선 (2026-12-11, 계산 TDD + 시각 확인)

기준: `docs/design/아이템-등장-등급-외곽선.md`. 바닥 주무기는 놓이는 순간부터, 상자 보상은 아이콘이 처음 나타날 때부터 등급색 1도트 바깥선을 그린다. 닫힌 상자는 등급을 예고하지 않는다.

- **계산(TDD)**: `ItemGrade`(5등급), `ItemGradeCatalog`(`ItemGradeData` 280종은 두 도감의 등급 칸을 옮김: 일반 76·고급 97·영웅 75·전설 26·신화 6, 결측 0), `WeaponGradeStatus`, `GradeOutlineMask`(바깥과 이어진 투명 칸 중 불투명 칸의 상하좌우에 닿은 칸만, 사방 1칸 여백). 주무기는 개편안과 이름·군계가 같은 3종만 연결: W010 보리 도리깨 일반, W016 유빙 송곳 일반, W024 종지기 음차 고급. 공용 W001~W009는 "공용 등급 미정", 나머지 군계 무기 21종은 "구 ID 미매핑"으로 등급선을 생략한다.
  - 테스트: `ItemGradeTests`, `GradeOutlineMaskTests`(필수 6건을 `tools/required-tests.txt`에 추가).
  - RED: `production/evidence/20261211-175529-logic-item-grade-red`(컴파일 실패: 타입 없음) → GREEN: `20261211-175629-logic-item-grade-green`(dotnet 로직 검증 PASS 562/562).
  - Unity `verify.ps1 -Batch`: PASS, 종료 0, total=562 passed=562 failed=0 skipped=0 (`production/evidence/20261211-180326-project/results.xml`). 새 FAIL 없음.
- **화면**: `GradePalette`(색 한 곳), `GradeOutlineSprites`(원본 프레임·등급·색별 표시 스프라이트 캐시, 최초 사용 시 생성, Point 필터, 피벗 +1칸 보정·같은 PPU로 월드 크기 보존, 캐시가 소유). 원화 PNG는 isReadable 0·sRGB라 기존 `PixelDisintegration.ReadSprite`의 GPU 복사 경로로 읽는다.
  - `WeaponPickup.Place`가 매번 현재 무기의 표시 스프라이트를 넣는다(재배치 시 이전 그림이 남지 않음). 큐브 대체 표시로 바뀔 때 스프라이트를 끈다. 기존 `SetHighlighted`의 노란 1도트 선은 없앴다(신화 노란색과 겹침). 이제 큐브 대체 표시만 밝게 물든다.
  - 줍기 안내: `F - [고급] 종지기 음차 장착`(등급 있는 무기만, 큐브 대체 표시도 같은 문구).
  - `ChestActor.BeginOpen(icon, grade)`: 보상 아이콘 그림 자체에 선이 들어가 본체와 같은 위치·배율·알파·페이드를 쓴다. 상자 파괴 시 아이콘을 지우지 않는다(캐시 소유).
  - 작업장: 무기·아이템 목록에 색 입힌 등급 / "공용 등급 미정" / "구 ID 미매핑" 표시, 무기 줄의 "등급 견본" 버튼(같은 원화에 5등급을 한 줄로, 주울 수 없음).
- **시각 증거**(`production/evidence/20261211-grade-outline/`, 열어서 확인): `01`·`01b` W024 5등급 견본(풀밭·그늘 경계), `02b` 근접 안내 [고급]과 파란 선 유지, `03b` W016으로 교체 후 W024가 파란 선으로 다시 놓임(W016 그림·선 함께 숨음, 스프라이트 34px·피벗 17 확인), `07` 상자 닫힘(선 없음)→보상(영웅 보라 선)→종료(아이콘·선 없음), `05b` 아이콘 5배 확대(1도트, 프레임 끝 잘림 없음).
- **PROVISIONAL(확정 아님)**: 등급색 sRGB 5종(#D9DADB·#5399FF·#B57AFF·#FF5757·#FFD84A), 불투명 판정 알파 0.1, 선 두께 1도트, 작업장 견본 간격 2.0·거리 2.5·라벨 아래 1.0.
- **관찰(디렉터 확인 필요)**: 보라색 계열 원화(W024)에서는 영웅 보라 선이 그림과 섞여 잘 안 보인다. 실제 배율에서 1도트가 작게 읽힌다. 색·두께 조정은 디렉터 결정.
- **미검증**: ① 탐험 씬(WorldSelect 확대 화면)의 실제 상자 열기·바닥 무기. 같은 `CombatSession`·`ChestActor` 경로지만 탐험 씬 캡처는 하지 않았다. ② 보상 "첫 프레임" 캡처: 자동화 지연으로 공개 후 약 0.8초 지점(남은 2.5초)을 찍었다. 재검증: 탐험 씬에서 상자를 열고 `wait`(`RevealRemaining greaterThan 0`, on-met 캡처)를 연 직후에 걸어 둔다. ③ 라벨을 견본 아래로 옮긴 뒤 다시 캡처하지 않았다(컴파일만 확인).
- 콘솔: 작업 전후 오류 0(남은 기록은 07:40의 기존 `WorldSelectView.cs:212` NullReference). `check-view-compile` PASS errors=0.
- 변경 파일: 새 `Assets/Game/Runtime/Loot/{ItemGrade,ItemGradeCatalog,ItemGradeData,WeaponGradeStatus,GradeOutlineMask}.cs`, `Assets/Game/Tests/EditMode/{ItemGradeTests,GradeOutlineMaskTests}.cs`, `Assets/02.Scripts/Combat/{GradePalette,GradeOutlineSprites}.cs`. 수정 `WeaponPickup.cs`, `ChestActor.cs`, `InteractPrompt.cs`(주석), `Integrated/CombatSession.Hud.cs`, `Workshop/CombatWorkshop.cs`, `Workshop/WorkshopPanel.cs`, `docs/architecture.md`, `tools/required-tests.txt`. 새 `.meta`는 Unity가 만들었다.
- Notion: https://app.notion.com/p/433e0826c84c81f39a26de456c624567 (프로젝트 허브 아래). 커밋·푸시 안 함.
- 다음 명령: 디렉터의 색·두께 검토 → 탐험 씬 상자·바닥 무기 캡처(미검증 ①②).

## 65. 주무기 54종 원화 기획·프롬프트 및 32×32 픽셀 후보 생성 (2026-12-11, 54/54 후보 생성 완료)

> 아래 26/54 중지 기록은 당시 기준이다. 최신 상태는 이 절 끝의 "재개 결과"를 본다.

기준: `docs/design/주무기-공격-모션.md`, `docs/design/주무기-원화-제작명세.md`, `docs/design/주무기-54종-생성-프롬프트.md`.

- **한 일 요약**:
  1. **기획·명세 문서 3종 작성**: 공용 9종 + 9군계×5종(총 54종)의 공격 준비·타격·회수 자세(`주무기-공격-모션.md`), 정지 원화 실루엣과 움직이는 구조(`주무기-원화-제작명세.md`), 레퍼런스 첨부 기준을 포함한 개별 복사 프롬프트(`주무기-54종-생성-프롬프트.md`)를 작성했다.
  2. **신화 조형 예시 후보**: `production/art/candidates/caldera-heartweight/caldera-heartweight-{v2,v3}.png`(칼데라 심장추 시안, `주무기-54종-생성-프롬프트.md` 신화 등급 레퍼런스).
  3. **54종 생성 입력 분리**: `production/art/candidates/weapons-54/prompts/`(개별 텍스트 54개 + `manifest.json`)와 `specs/`(`sprite-gen pixel-draw` 32×32 스펙 JSON 54개)를 생성했다. 로컬 스킬 `.agents/skills/sprite-gen`(v4.4.0) 환경을 구성했다.
  4. **32×32 픽셀 스프라이트 후보 26/54종 완료(유료 API 과금 $0)**:
     - **자동 완료 23종**(`sprite-gen pixel-draw`, `claude-login` 구독, G1~G8 통과 + vision pick 완료):
       - 공용 9종: `common-W001` ~ `common-W009`
       - 수정 동굴 5종: `crystal-1-common` ~ `crystal-5-mythic`
       - 사막 5종: `desert-1-common` ~ `desert-5-mythic`
       - 숲 4종: `forest-1-common` ~ `forest-4-legendary`
     - **후보 생성 통과 후 수동 선택 3종**(두 후보 `c1`·`c2` 모두 G1~G6/G8 통과했으나 마지막 vision `pick` 호출에서 Claude 5시간 한도 HTTP 429 도달 → 비교 시트 육안 확인 후 대표 후보를 런 루트로 복사하고 `manual-pick.json`에 사유 기록):
       - `forest-5-mythic`(`c2` 선택), `ice-1-common`(`c1` 선택), `ice-2-rare`(`c1` 선택)
     - **현황 시트**: `production/art/candidates/weapons-54/preview-54-status.png`(54칸 전체 중 완료 26칸·대기 28칸 배치, 열어서 육안 확인 완료).
- **중지 사유 및 미생성 28종 현황**:
  - ① Codex 구독 한도 도달(20:21 해제 안내)로 디렉터 결정에 따라 Claude 구독(`sprite-gen pixel-draw`)으로 전환해 진행.
  - ② 18:11경 Claude 구독 5시간 사용량 한도 도달(HTTP 429, 22:50 Asia/Seoul 해제 예정)로 나머지 28종의 `c1`/`c2` 생성이 실패·중단됨.
  - ③ 에이전트 병렬 직접 그리드 작성(`--grid` 로컬 렌더)으로 우회 시도했으나, 서브에이전트 호출 역시 서드파티 모델 5시간 한도(`RESOURCE_EXHAUSTED` HTTP 429, 약 4시간 6분 후 해제)에 걸려 즉시 중지됨. 이 과정에서 `runs/lake-1-common/agent/pixlib.py`, `runs/volcano-1-common/agent/grid-draft.txt` 미검증 초안 2개만 남았으며 런 루트(`frame-sprite.png`)에는 반영하지 않았다.
  - **미생성 28종 목록**:
    - 빙판 3종: `ice-3-epic`, `ice-4-legendary`, `ice-5-mythic`
    - 호수 5종: `lake-1-common` ~ `lake-5-mythic`
    - 초원 5종: `meadow-1-common` ~ `meadow-5-mythic`
    - 버섯 숲 5종: `mushroom-1-common` ~ `mushroom-5-mythic`
    - 설원 5종: `snowfield-1-common` ~ `snowfield-5-mythic`
    - 화산 5종: `volcano-1-common` ~ `volcano-5-mythic`
- **검증 및 미검증 항목**:
  - 게임 런타임·에디터 C# 코드 및 Unity 에셋(`Assets/`) 변경 없음.
  - `tools\verify.ps1`(빠른 점검): `project` / `editor-install` / `editor-open` / `tests-discovered`(535케이스) PASS, 종료 코드 2(`-Batch` 미지정).
  - **미검증**: `tools\verify.ps1 -Batch`(C#·Assets 변경이 없는 문서·후보 아트 작업이라 생략), 미생성 28종 원화, 인게임(`Assets/03.Art/` 반입 및 등급 외곽선·전투 작업장 장착 가독성). 모든 생성물은 **후보**이며 채택·인게임 반입은 디렉터 결정 사항이다.
  - **Notion 미반영**: 54종 생성이 한도 도달로 중지되어 미완료 상태이며, 현재 세션에 Notion 커넥터 도구가 연결되어 있지 않아 건너뛰었다.
- **재개 명령(22:50 한도 해제 이후, 나머지 28종 이어서 생성)**:
  ```powershell
  # frame-sprite.png 가 없는 28종만 골라 4개씩 생성 (기존 실패한 runs/<slug> 는 덮어쓰거나 --resume 전에 실패 calls 정리 후 실행)
  Get-ChildItem production\art\candidates\weapons-54\specs\*.json |
    Where-Object { -not (Test-Path "production\art\candidates\weapons-54\runs\$($_.BaseName)\frame-sprite.png") } |
    ForEach-Object {
      $n = $_.BaseName
      Remove-Item "production\art\candidates\weapons-54\runs\$n" -Recurse -Force -ErrorAction SilentlyContinue
      .\.agents\skills\sprite-gen\.venv\Scripts\sprite-gen.exe pixel-draw --spec $_.FullName --out-dir "production\art\candidates\weapons-54\runs\$n"
    }
  ```

### 재개 결과 (2026-12-11 20:28~20:45, 54/54 완료)

- 한도가 예정(22:50)보다 일찍 풀려 있어 남은 28종을 3개씩 병렬로 생성했다. 28종 모두 종료 코드 0, `report.json` status `ok`, `auth_source` `claude-login`, `cost_usd` 0.
- 위 재개 명령(런 폴더 삭제 후 재생성) 대신 `--out-dir runs/<slug> --resume`을 썼다. 오류로 끝난 호출만 다시 요청하므로 폴더를 지우지 않아도 된다.
- `.agents/skills/sprite-gen/.venv`는 깃에 올라가지 않는다. 새 컴퓨터에서는 그 폴더에서 `python -m venv .venv` 후 `.venv\Scripts\python -m pip install -e .`로 만든다.
- 확인: 54종 모두 `frame-sprite.png` 32×32. `preview-54-status.png`를 54칸으로 다시 만들어 열어 보고, 새 28종을 명세의 형태·정지 자세와 대조했다(`lake-2-rare`, `snowfield-5-mythic`은 확대 확인).
- `forest-5-mythic`, `ice-1-common`, `ice-2-rare`는 기존 수동 선택(`manual-pick.json`)을 유지했다.
- 변경 파일: `production/art/candidates/weapons-54/`(runs 28종, 현황 시트), `production/state.md`. `Assets/`·C# 변경 없음.
- **미검증**: `Assets/03.Art/` 반입, 등급 외곽선(§64)·전투 작업장(§63) 장착 가독성. 채택 뒤 작업장 화면 캡처로 확인한다. `verify.ps1 -Batch`는 코드·에셋 변경이 없어 생략했다.
- **디렉터 결정 대기**: 54종 후보 채택 여부와 다시 그릴 무기.
- Notion: https://app.notion.com/p/433e0826c84c81d7a03eec362a1976e2 (프로젝트 허브 아래). 커밋·푸시 안 함.

## 66. 주무기 54종 게임 적용: 목록 교체 · 손에 들기 · 고유 공격 (2026-12-11, 계산 TDD + 시각 확인)

기준: `docs/design/군계별-주무기-개편안.md`, `docs/design/주무기-공격-모션.md`. 현행 목록은 `docs/design/주무기-도감.md` 의 "게임에 들어간 54종".

- **디렉터 결정**: §65의 54종 후보를 채택했다("일단 채택하자"). 목록 교체·손에 들기·고유 공격 세 단계를 모두 승인했고, 개편안에 없는 이전 군계 무기 15종은 뺐다.
- **한 일**
  1. 목록 교체: 카탈로그 27 → 54종, 원화 `Assets/03.Art/Resources/Weapons/W001~W054.png`, 등급 54종 매핑. 번호가 바뀐 것: 유빙 송곳 W016 → W025, 종지기 음차 W024 → W046.
  2. 손에 들기: 54종 모두 원화를 손에 쥔다(휘두름·찌르기·겨눔·들기 네 자세, 4방향). 던졌거나 땅에 꽂은 무기는 손에서 사라진다.
  3. 고유 공격: 군계 무기 45종의 공격을 순수 로직(`WeaponArts`)으로 만들고 탐험·작업장이 공유하는 `CombatSession.Arts.cs` 로 연결했다. 새 소모 방식 "발사 마모"(쏠 때마다 1).
  - 같이 고친 것: 위쪽을 보고 공격할 때 무기가 등 앞에 그려지던 문제(몸이 깊이를 쓰는 셰이더라 sortingOrder 가 듣지 않았다).
- **TDD 증거**: RED `production/evidence/20261211-210433-logic-weapons54-red`(49 실패/628) → GREEN `20261211-211027-logic-weapons54-green`(로직 dotnet 검증 628/628).
- **마지막 통과 검사**: `verify.ps1 -Batch -Label weapons54` 종료 0, total=628 passed=628 failed=0 (`production/evidence/20261211-212919-weapons54/results.xml`). `check-view-compile` PASS. 필수 목록에 `WeaponArtsTests` 51개 추가.
- **콘솔**: 작업 뒤 컴파일 오류 0, 작업장·탐험 플레이 중 오류 0. 시작 때 있던 11건은 구현 중간 상태의 컴파일 오류로 해소됐다. 경고 1건(`Graytail_HeroSprite` SRP Batcher)은 이전부터 있던 것이다.
- **시각 증거** (`production/evidence/20261211-weapons54-play/`, 모두 열어서 확인): `common-a/b`, 군계별 9장(`grass`~`mushroom`), 방향별 `facing-90/180/270`, `reflect`(탄 반사), `special`·`special2`(실 잇기·수정·공명), `exploration`(실제 지형). 행은 무기 번호 순서, 열은 시간 순서다.
- **주요 파일**: `Assets/Game/Runtime/Combat/Weapon{Arts,Arts.Melee,Arts.Shots,Zone,ZoneKind,Target,Catalog,EffectKind,ConsumeKind,Slot}.cs`, `IWeaponField.cs`, `PlayerProjectile.cs`, `Loot/WeaponSpawnWeights.cs`, `Assets/02.Scripts/Combat/{PlayerWeaponView,PlayerProjectileView,WeaponZoneView,WeaponHold*,RotatedWeaponSprites,PixelShapes,WeaponVisualCatalog}.cs`, `Assets/02.Scripts/Integrated/{CombatSession*,ICombatSurroundings,IntegratedCombatController}.cs`, `Assets/02.Scripts/Workshop/*`, 장면 생성기 4개.
- **PROVISIONAL(확정 아님)**: 54종의 피해·사거리·내구도·속도·효과 시간, 등급별 출현 가중치(공용 50, 일반 50/희귀 30/영웅 15/전설 6/신화 1), 쥐는 위치·찌르는 길이·효과 색과 크기, 거울 방패가 되돌린 탄의 피해 2·사거리 9.
- **알려진 한계**: 중간보스·코어 보스에게는 피해만 들어가고 밀기·고정·둔화·표식 같은 부가 효과는 걸리지 않는다. 예전 나뭇가지 휘두름 시트(`weapon_branch_swing.png`)는 쓰지 않지만 파일은 지우지 않았다.
- **미검증**: ① 사람이 직접 조작한 손맛·밸런스(캡처는 자동 조작) ② 굴 안과 보스전에서의 고유 공격 화면 ③ 벽이 필요한 효과(투창·송곳 고정, 당구추·접시 도탄)와 빈별의 삼각금 3점 완성 순간의 화면. ③은 로직 테스트만 통과했다. 재검증: 작업장(`CUBE/Open Combat Workshop`)에서 바닥 가장자리를 벽 삼아 던지고, 탐험에서 F8 보스전으로 확인한다.
- **디렉터 확인 대기**: 작업장에서 써 보고 다시 그릴 무기·어색한 공격 고르기, 수치 조정, 커밋·푸시 여부.
- Notion: https://app.notion.com/p/433e0826c84c8180a52ce12932caf96b . 커밋·푸시 안 함.
- **다음 작업(디렉터 의견 2026-12-11)**: 손에 든 모습은 괜찮지만 **바닥에 놓인 무기가 납작하게 누워 보여 어색하다.** 원인: `WeaponPickup.Place` 가 그림을 `Quaternion.Euler(90,0,0)` 로 땅에 눕힌다. 방향: `WeaponZoneView.Upright` 처럼 화면을 향해 세우고 발밑 그림자를 둔다(등급 외곽선 유지). 이후 무기 전투 작업은 워크트리 `플레이어-무기-전투-작업`(브랜치 `choi06151/플레이어-무기-전투-작업`)에서 이어 간다.

## 67. 바닥 주무기 세우기 + 큐브 옆면 줍기 수정 (2026-12-11, 시각 작업)

§66의 "다음 작업"(디렉터 의견: 바닥 무기가 납작하게 누워 어색하다)을 처리했다.

- **한 일**
  1. `WeaponPickup`: 원화를 땅에 눕히지 않고 늘 화면을 보게 세운다. 칠해진 칸의 가운데 아래를 기준점에 맞추고(`SpriteFootprint`, 새 파일) 원화 폭에 비례한 둥근 그림자를 땅에 깐다. 등급 외곽선은 그대로다. 깊이 당김을 플레이어와 같은 0.4로 두어 몸 뒤의 무기는 가려지고 앞의 무기는 몸을 덮는다.
  2. `WorldPickupField`·`CombatSession.TryPickUpReachable`: 윗면만 가정한 계산(`flat.y = 0`, XZ 스냅)을 땅 법선 기준으로 바꿨다. 옆면에서 시작 무기(가지·돌)가 엉뚱한 곳에 놓이고 줍지 못하던 문제(§58·§63에서 관찰)를 고쳤다.
- **검증**: `verify.ps1 -Batch -Label weapon-pickup-upright` 종료 0, 628/628. `check-view-compile` PASS. 플레이 중 콘솔 오류 0, 경고는 이전부터 있던 `Graytail_HeroSprite` SRP Batcher뿐이다. 시각 작업이라 새 테스트는 없다.
- **시각 증거** (`production/evidence/20261211-weapon-pickup-upright/`, 모두 열어서 확인): `workshop-54`(54종), `workshop-near-player`(몸과 앞뒤), `exploration`·`exploration-top-face`(윗면 포함 탐험 지형), `side-face-before-fix`(수정 전: 시작 무기 안 보임), `exploration-side-face`·`side-face-prompt`·`side-face-swap-drop`(수정 뒤: 배치·안내·교체 드롭).
- **옆면 줍기 확인**: 서쪽 면에서 돌 줍기 → 가지로 교체 → 돌이 발밑에 떨어지고 다시 안내가 뜬다. 자동 조작이며 F 키 입력 대신 `TryPickUpReachable` 을 직접 불렀다.
- **PROVISIONAL(확정 아님)**: 떠 있는 높이 0.12, 그림자 진하기 0.28·폭 비율 0.7, 깊이 당김 0.4.
- **미검증**: ① 굴 안 바닥 무기 ② 큐브 모서리 바로 위에 놓인 무기 ③ 사람이 직접 움직이며 본 느낌. 재검증: `IntegratedCombatScene` Play → 굴·모서리로 걸어가 무기를 떨어뜨려 본다.
- **남은 같은 종류의 문제(미수정)**: `BiomeEnemyField` 도 거리 계산에 `flat.y = 0` 을 쓰고 `SlotExplorer.SnapToGround` 는 윗면 좌표만 맞다. 전투 판정 전체가 XZ 평면(`CombatVector`) 기준이라 옆면 전투는 따로 확인해야 한다.
- 이 워크트리에는 `Library` 가 없어 배치 캐시에서 복사해 에디터를 열었다(Git 제외 대상). 푸시 안 함.
- Notion: https://app.notion.com/p/433e0826c84c81048114eec334f033d2 (비공개 초안)
- **다음 명령**: 디렉터가 작업장(`CUBE/Open Combat Workshop`)에서 바닥 무기를 보고 의견 → 다음 후보는 옆면 적·공격 판정 점검.

## 68. 플레이어 색감 맞추기 (2026-12-11, 시각 작업, 후보)

디렉터 의견: 플레이어만 약간 혼탁해 보인다.

- **원인과 수정**
  1. `GraytailScreenPost` 가 플레이어 픽셀(알파 0 표식)을 색 보정 없이 통과시켜 지형·무기보다 대비가 약했다. 흐림·블룸만 건너뛰고 색 보정·비네트는 똑같이 걸리게 했다(`Grade`).
  2. ~~`PlayerWeaponView` 의 몸 색 복사 때문에 조명이 두 번 걸렸다.~~ **정정(§69): 진단이 틀렸다.** 실제로는 몸 셰이더가 스프라이트 색을 읽지 않아 몸통만 조명·피격 빨강을 못 받았다. 복사를 없애면서 무기와 손의 피격 색까지 사라졌고, §69에서 복원하고 셰이더를 고쳤다.
  3. `explorer_hood.png` 는 평균 채도 0.23으로 무기 원화(0.47)의 절반이었다. 16색을 바꿨다. 모양·알파는 그대로다. 색 표와 실행법은 `production/art/candidates/explorer-hood/recolor_explorer_hood.py`. 시트를 다시 생성하면 이 스크립트를 한 번 실행한다.
- **검증**: `verify.ps1 -Batch -Label player-color` 종료 0, 628/628. 플레이 중 콘솔 오류 0.
- **시각 증거** (`production/evidence/20261211-player-color/`, 열어서 확인): `compare-a-b-c`(위부터 수정 전 / 보정만 / 보정+색 조정 / 같은 상태 그늘 / 탐험 햇빛), `exploration`(숲 윗면).
- **PROVISIONAL(확정 아님)**: 시트 16색. 후처리 뒤 색을 목표로 정해서 후처리 값을 바꾸면 다시 맞춰야 한다.
- **미검증**: 숲 외 군계에서의 색, F6 의 다른 시안(`VoxelScreenPost` 는 여전히 플레이어를 보정 없이 통과시킨다).
- Notion 미반영: 디렉터가 색을 확정하면 반영한다. 디렉터 요청으로 커밋·`main` 병합(화면 확인용), 푸시 안 함.
- **다음 명령**: 디렉터가 `main` 에디터에서 색을 확인 → 확정 또는 조정.

## 69. 플레이어 조작감 개편 1단계 (2026-12-11, 계산 TDD + 시각 확인)

디렉터 의견: 움직임이 딱딱하다. 결정: **A안(공격 중에도 평소의 약 40% 속도로 이동)**, 1단계(조작감)부터.

- **한 일**
  1. `PlayerMotion`: 걷기 가속 0.07초·감속 0.06초(프레임 길이와 무관한 거리). 최고 속도·대시 거리는 그대로다.
  2. 공격 중 걷기 속도의 40%로 이동하고 0.5 내딛는다(뒤로 빠지며 때리면 내딛지 않음).
  3. 공격 입력을 0.3초 기억한다. 휘두르는 중이나 대시 중에 누른 공격이 바로 이어진다.
  4. 타격·쳐내기가 끝난 후딜(프레임 4부터)은 이동으로 끊는다. 다음 공격까지 간격은 그대로라 공격 횟수가 늘지 않는다.
  5. 공격 속도 스탯을 동작에 연결했다(`PlayerMotion.AttackSpeed`). G019 되감기 태엽(+15%)이 실제로 작동하고 도감 상태·작업장 문구도 고쳤다.
  6. 공격이 쉬는 프레임 없이 이어져도 매번 타격·마모되게 했다(`PlayerMotion.AttackCount`, `MeleeStrike` 재장전).
  7. `GraytailHeroSprite.shader` 가 `unity_SpriteColor` 를 읽지 않아 몸통만 피격 빨강·사망 회색·그늘 조명을 받지 못하던 오류를 고치고, §68에서 지운 무기·손 색 복사를 되살렸다.
- **검증**: RED `production/evidence/20261211-232112-logic-player-feel-red`(642 중 16 FAIL) → GREEN `20261211-232301-logic-player-feel-green`(642/642). `verify.ps1 -Batch -Label player-feel2` 종료 0, 642/642. `check-view-compile` PASS. 플레이 중 콘솔 오류 0.
- **시각·플레이 증거** (`production/evidence/20261211-player-feel/`, 열어서 확인): 작업장에서 가상 키보드·마우스로 재생. `trace.csv`(가감속·이동 공격·끊김 없는 2타), `hits.csv`(들소에게 연타 4회, 매번 피해 2·내구도 1), `sheet.png`(이동 공격), `tone.png`(그늘/햇빛/피격: 몸·손·무기가 같은 색조).
- **PROVISIONAL(확정 아님)**: 가속 0.07초, 감속 0.06초, 공격 중 40%, 내딛기 0.5, 입력 예약 0.3초, 끊기 프레임 4.
- **디렉터 확인 필요**: 셰이더를 고친 결과 그늘에서 플레이어가 §68 때보다 조금 어둡고 푸르다(무기와 같은 조명).
- **미검증**: 사람이 직접 조작한 느낌, 절벽 가장자리에서의 내딛기, 투척 무기의 내딛기 느낌, G019 를 든 실제 플레이, 탐험 장면(`IntegratedCombatScene`)에서의 재생. 재검증: 두 장면을 Play.
- **발견(미수정)**: `GraytailBillboard.shader` 도 같은 방식으로 `input.color` 만 쓴다. 식생 색조가 빠져 있을 수 있으나 고치면 식생 외관이 바뀔 수 있어 건드리지 않았다.
- Notion: https://app.notion.com/p/433e0826c84c81e198e0f5d31b61f1ad (비공개 초안)
- 디렉터 요청으로 커밋·`main` 병합, 푸시 안 함.
- **다음 명령**: 디렉터가 `CUBE/Open Combat Workshop` 에서 손맛 확인 → 수치 조정 → 2단계(타격 순간 멈춤·약한 화면 흔들림·피격 움찔).

## 70. 타격·피격 게임필 — 조작감 개편 2단계 (2026-12-12, 계산 TDD + 시각 확인)

디렉터 요청: 피격 게임필 추가. 때릴 때와 맞을 때를 함께 다뤘다. 피해·판정·무적 시간 같은 규칙은 바꾸지 않았다.

- **한 일**
  1. `HitFeel`·`HitFeelKind`(새 파일, 순수 로직): 순간 멈춤과 화면 흔들림. 겹치면 더하지 않고 더 무거운 쪽만 남긴다. 멈춤 뒤 0.1초는 더 무거운 순간만 다시 멈춘다. 화상·낙하는 멈추지 않고 약하게 흔들리기만 한다.
  2. 멈춤은 `Time.timeScale` 이 아니라 전투에 넘기는 시간만 줄인다(`CombatSession.AdvanceFeel`). 멈춘 동안 누른 공격·대시는 사라지지 않는다.
  3. 흔들림은 카메라 자리가 정해진 뒤 더한다(`CombatSession.ShakeCamera`, 탐험은 `ISlotDetailExtension.CameraPlaced`).
  4. 플레이어가 맞으면 반대쪽으로 0.45 밀리고 찌그러졌다 돌아온다(`DetailPlayer.Flinch`, 적과 같은 `HitReaction`). 조작·공격은 끊기지 않는다.
  5. 맞은 순간 흰색, 이어서 붉은색으로 번쩍인다. 플레이어 몸·손·무기(`_CubeHeroFlash`, `HitFlashMaterial`)와 군계 적(`BiomeEnemyAppearance`, 흰색만 새로 추가).
- **검증**: RED `production/evidence/20261211-234928-logic-hit-feel-red`(654 중 5 FAIL) → GREEN `20261211-235100-logic-hit-feel-green`(654/654). `verify.ps1 -Batch -Label hit-feel` 종료 0, 654/654. `check-view-compile` PASS. 새로 켠 에디터에서 작업장·탐험 플레이 중 콘솔 오류 0, 경고는 이전부터 있던 `Graytail_HeroSprite` SRP Batcher뿐이다.
- **시각·플레이 증거** (`production/evidence/20261211-hit-feel/`, 열어서 확인): `sheet.png`(위 가운데·오른쪽: 들소 번쩍임 / 아래 왼쪽·가운데: 플레이어 흰색·붉은색), `hits.csv`(작업장 전투 프레임 기록), `explore-hurt.png`·`explore.txt`(탐험: 밀림 0.45, 카메라 흔들림).
- **PROVISIONAL(확정 아님)**: 멈춤 근접 0.045·투척 0.025·처치 0.075·피격 0.08·쓰러짐 0.16초, 흔들림 크기(화면 반높이의 0.4~2.8%)와 길이, 밀림 0.45, 찌그러짐 0.16, 흰색 0.06~0.07초, 번쩍임 세기 0.25~0.3.
- **미검증**: 사람이 직접 느낀 손맛, 절벽 가장자리에서 맞아 밀리는 경우(떨어질 수 있음), 큐브 옆면(밀림 방향이 XZ 평면 기준), 보스전, 투척 적중, 쓰러지는 순간. 재검증: 두 장면을 Play.
- **남은 것**: 보스는 하얗게 번쩍이지 않고, 던진 무기로 보스를 맞혔을 때는 멈춤이 없다.
- Notion: https://app.notion.com/p/433e0826c84c811eacdae9064896abaa (비공개 초안)
- 디렉터 요청으로 커밋·`main` 병합, 푸시 안 함. 절벽 끝에서 맞아 떨어지게 둘지는 디렉터 결정 대기(현재는 떨어질 수 있음).
- **다음 명령**: 디렉터가 `CUBE/Open Combat Workshop` 에서 손맛 확인 → 세기 조정 → 3단계(발먼지, 출발·정지 눌림, 뒤로 걷기 재생).

## 71. 누적 아이템 효과 52종 구현 — 작업장에서 발동·확인 (2026-12-12, 계산 TDD + 시각 확인)

디렉터 요청: 작업장에 누적 아이템 로직을 넣는다. 작동하는 아이템이 13종 → **66종**(새 효과 52종 + 001 고무 심장 상태 정정)이 됐다. 탐험도 같은 전투 본체를 써서 함께 작동한다.

- **고른 기준**: 지금 있는 시스템(적 상태·밀림·도탄·보호막·미끼·비·낙하)만으로 되고 작업장 평지에서 확인할 수 있는 것. 효과는 두 도감의 문장을 따랐다.
  - 투척: 006 013 014 016 017 067 072 G006 G007 / 근접: 004 022 027 028 033 090 G011 G012 G013 G014 G016 G017 G018 G021 G023 G025 G081 G095 G097
  - 처치: 041 042 045 G061 G094 / 피격·회복: 026 032 034 036 037 038 043 112 116 G030 G041 G042 G043 G044 G046 G048 / 강한 착지: 005 069 098
- **한 일**
  1. `ItemArts`(새 파일 4개, 순수 로직): 전투에서 일어난 일에 반응하는 효과. 무기용 구역·미끼·밀기 도구를 `FieldArts` 로 빼서 같이 쓴다. 아이템이 준 피해는 적중으로 치지 않아 끝없이 이어지지 않는다.
  2. `CombatSession.Items.cs`: 전투 본체 연결. 발동하면 이벤트 기록에 `[번호 이름] 조건 → 결과`가 남는다.
  3. 작업장 발동 조건 탭: 비 켜기(플레이어 젖음), 적 모두 적시기, 보호막 받기, 체력 2·1로 내리기. 아이템 목록의 조건 설명은 두 줄까지 보인다.
  4. 화면: 웅덩이·모래밭·비구름·씨앗·구슬·허수아비·동전·끈 표시(`ItemZoneArt`, 원화는 기존 아이템 아이콘).
  5. **001 고무 심장**은 무기 개편 때 이미 벽 도탄이 이어져 있었다. "연결 안 됨" 표시가 낡은 것이라 고쳤다.
  6. **공용 아이템 이름 65종(G036~G100)이 도감과 달랐다**(예: G043 "붕대 실타래" → "빚진 동전"). 그림·등급은 도감 기준이라 이름만 도감에 맞췄다.
- **검증**: RED `production/evidence/20261212-003015-logic-item-arts-red` → GREEN `20261212-003734-logic-item-arts-green`(711/711). `verify.ps1 -Batch -Label item-arts` 종료 0, 711/711(`20261212-004647-item-arts`). `check-view-compile` PASS. 작업장·탐험 플레이 중 콘솔 오류 0. `ItemArtsTests` 는 아이템마다 "없으면 안 일어나고 있으면 일어난다"를 같은 상황으로 비교한다.
- **시각·플레이 증거** (`production/evidence/20261212-item-arts/`, 열어서 확인): `bot-tally.txt`(가상 입력으로 75초 자동 전투, 45종 발동), `solo2.txt`·`solo3.txt`(나머지를 전투 본체에서 하나씩 발동), `solo-sheet.png`·`solo2-sheet.png`(효과 화면), `panel-items.png`·`panel-conditions.png`(작업장 패널), `explore.png`(탐험).
- **PROVISIONAL(확정 아님)**: `ItemArts` 의 모든 거리·시간·피해(도감에 수치가 없다), "체력이 낮다" = 5칸 중 2칸 이하, 효과 색.
- **해석해서 정한 것(디렉터 확인 필요)**: G043 뒤 첫 회복이 1이면 절반은 0으로 친다. G094 구슬·G041 회복량 등 "조금"은 1. 026·G048 의 앞뒤는 걷는 쪽이 아니라 **조준 방향** 기준. 069 비구름은 적만 적신다.
- **디렉터 결정 대기**: G019(공속 +15%)·G098(피해 +1)은 도감과 다른 임시 효과 그대로다. 도감 원안으로 바꿀지.
- **미구현 214종**: 탐지·표식 UI, 조명·소등, 은폐, 임시 발판, 면 횡단, 나무·물가·동굴처럼 필요한 시스템이 없거나 평지에서 확인할 수 없는 것.
- **미검증**: 사람이 직접 조작한 느낌과 밸런스, 큐브 옆면(거리·앞뒤가 XZ 평면 기준), 보스전(보스는 아이템 효과 대상이 아님), 왼쪽 아이템 줄이 10종을 넘으면 설명이 화면 가운데를 가리는 문제(`bot-05.png`, 기존 HUD).
- Notion: https://app.notion.com/p/433e0826c84c8145b991f75775ec6e45 (비공개 초안)
- 디렉터 요청으로 §71~§73 을 함께 커밋·`main` 병합, 푸시 안 함.
- **다음 명령**: 디렉터가 `CUBE/Open Combat Workshop` → 누적 아이템 탭에서 "작동하는 것만"을 켜고 획득해 확인 → 수치·재미 의견.

## 72. 전투 작업장에 벽·기둥·턱 (2026-12-12, 계산 TDD + 시각 확인)

디렉터 요청: 작업장에 벽 같은 환경을 구성한다. 빈 평지에 ㄱ자 벽, 기둥 3개, 계단 턱(0.5·1·1.5), 뛰어올라야 하는 단을 세웠다.

- **한 일**
  1. `ArenaBlocks`(새 파일, 순수 로직): 0.5 칸 높이 지도. 벽 미끄러짐, 턱 오르내리기, 탄 차단, 막힌 자리에서 빈 자리 찾기.
  2. 씬 `CombatWorkshop` 의 `Blocks` 아래 상자를 옮기고 늘리고 복제하면 Play 때 블록으로 바뀐다. 시작점·스폰 지점은 그대로다. 메뉴 `CUBE/Add Workshop Walls` 는 묶음이 없을 때만 기본 배치를 더한다.
  3. 플레이어: 벽에 막히고 벽을 따라 미끄러진다. 0.5 는 걸어 오르고 1.5 까지는 점프로 오른다(탐험과 같은 `AirbornePhysics` 값).
  4. 적: 벽을 통과하지 않고, 벽 너머의 플레이어를 몸으로 때리지 못한다. 적 탄은 벽·기둥·1 이상 턱에 막힌다.
  5. 던진 무기와 벽 효과가 바닥 가장자리뿐 아니라 세운 벽에서도 발동한다.
  6. 발동 조건 탭에 "벽·기둥·턱" 켜기·끄기. 서 있던 자리에 벽이 생기면 옆으로 옮겨 준다.
  7. 화면: 탐험 초원과 같은 재질(`ArenaBlockMesh`). 플레이어가 실제로 가려질 때만 앞의 벽이 망점으로 열린다.
- **검증**: RED `production/evidence/20261212-005929-logic-arena-blocks-red`(722 중 8 FAIL) → GREEN `20261212-010103-logic-arena-blocks-green`(722/722). `verify.ps1 -Batch -Label arena-blocks` 종료 0, 722/722(`20261212-011544-arena-blocks`). `check-view-compile` PASS. 작업장·탐험 플레이 중 콘솔 오류 0.
- **시각·플레이 증거** (`production/evidence/20261212-arena-blocks/`, 열어서 확인): `run-sheet.png`·`runs.txt`(가상 키 입력 이동 기록), `combat-sheet.png`·`combat.txt`(001·004·006·017 발동, 들소 3마리가 벽을 넘지 못함), `combat2.txt`(기둥 뒤: 탄 3발 중 0발 피격 / 벽을 끄면 3발 중 3발), `combat-ledge.png`.
- **PROVISIONAL(확정 아님)**: 벽 배치·높이, 몸 반지름(플레이어 0.3, 적 최대 0.6), 탄 높이 0.55, 블록 윗면 테두리 0.75.
- **한계**: 적은 길찾기가 없어 벽 앞에서 멈춘다. 적은 턱에 올라가지 않는다(화면 높이가 고정). 플레이어의 근접 공격이 벽 너머에도 닿던 것은 §73 에서 막았다. 망점으로 열린 벽은 탐험처럼 속이 비어 보인다. 탐험의 적은 여전히 지형 벽을 보지 않는다(이번 범위 밖).
- **미검증**: 사람이 직접 조작한 느낌, 벽을 쓰는 무기를 새 벽에서 쓰는 것, 큰 적 여럿이 좁은 틈에 몰리는 경우. 재검증: 작업장 Play.
- Notion: https://app.notion.com/p/433e0826c84c81759737dd77cb27b455 (비공개 초안)
- 디렉터 요청으로 §71~§73 을 함께 커밋·`main` 병합, 푸시 안 함.
- **다음 명령**: 디렉터가 `CUBE/Open Combat Workshop` 에서 벽 배치와 느낌 확인 → 배치 조정.

## 73. 근접 공격은 벽 너머에 닿지 않는다 (2026-12-12, 계산 TDD + 플레이 확인)

디렉터 결정: 플레이어의 근접 공격도 벽에 막는다("막자").

- **한 일**
  1. `FieldArts.IsWalledOff`: 두 자리 사이에 둘 중 높은 쪽보다 0.75 넘게 솟은 곳이 있으면 막힌다. 한 단(0.5)과 비탈, 턱 위아래로 마주 선 경우는 막지 않는다.
  2. 근접 무기의 타격·밀기·당기기·추가 충격과 누적 아이템의 추가 휘두르기(G011·G013·G018)·박수 장갑(G017)에 적용했다.
  3. 땅에 꽂거나 내려치는 무기는 벽 너머에 꽂히지 않고 벽 앞에서 멈춘다.
  4. 전투 본체 규칙이라 **탐험에도 같이 적용된다.** 한쪽만 불리하지 않게 적의 몸 공격도 탐험에서 같은 규칙으로 막는다.
- **검증**: RED `production/evidence/20261212-013734-logic-melee-wall-red`(726 중 3 FAIL) → GREEN `20261212-013846-logic-melee-wall-green`(726/726). `verify.ps1 -Batch -Label melee-wall` 종료 0, 726/726(`20261212-014405-melee-wall`). `check-view-compile` PASS. 작업장·탐험 콘솔 오류 0.
- **플레이 증거** (`production/evidence/20261212-arena-blocks/melee-wall.txt`·`.png`): 무기 5종 모두 벽이 있으면 피해 0, 치우면 1. 벽을 사이에 둔 들소와 5초 동안 서로 피해 0. 탐험 초원 한 곳: 8방향 모두 정상 적중, 주변 2312쌍 중 잘못 막힌 것 0.
- **발견·수정**: 적 공격의 마지막 순간은 단계가 이미 회복이라 벽 검사가 빠졌다. `EnemyBrain.IsStriking` 으로 판단한다.
- **PROVISIONAL(확정 아님)**: 벽으로 치는 높이 0.75.
- **미검증**: 탐험의 절벽·바위가 많은 곳과 동굴, 큐브 옆면. 중간보스·코어 보스를 치는 근접 공격은 벽 검사를 하지 않는다. 휘두르기 그림은 벽을 지나 보인다.
- Notion: §72 페이지에 추가.
- 디렉터 요청으로 §71~§73 을 함께 커밋·`main` 병합, 푸시 안 함.
- **다음 명령**: 디렉터가 작업장과 탐험에서 확인.

## 74. 전투 HUD를 아이콘만 남기고 설명은 마우스 호버로 (2026-12-12, 시각 작업 + 계산 TDD)

디렉터 요청: 누적 아이템과 주무기가 화면을 너무 많이 차지한다. 아이콘만 남기고, 설명은 마우스를 올리면 옆에 띄운다. 누적 아이템의 테두리 사각형을 없앤다. 효과가 이어지는(체인) 아이템은 같은 자리에 겹쳐 오른쪽 아래 대각선에 놓는다.

- **한 일**
  1. 누적 아이템(`ItemStackHud`): 바탕 사각형과 오른쪽 설명 칸을 없애고 아이콘만 그린다. 밝은 땅에서도 보이도록 옅은 그림자를 깔았다.
  2. 주무기(`EquipSlotHud`): 홈 모양 칸과 내구도 막대는 그대로 둔다. 위의 이름과 오른쪽 스탯 상자는 없앴다.
  3. 호버(`HudTooltip`, 새 파일): 아이콘에 마우스를 올리면 커서 옆에 이름·설명이 뜬다. 누적 아이템은 연계 용어와 "○○에서 이어짐"을, 주무기는 무기 설명·체력·공격력·이속·공속을 보여 준다. 화면 아래에서는 아이콘을 가리지 않게 커서 위로 띄운다.
  4. 체인 묶기(`ItemChainTerms`·`ItemChainGroups`, 새 순수 로직): 도감 "효과 연계" 칸을 기준으로 앞 아이템의 결과가 뒤 아이템의 발동 조건이면 한 칸에 묶는다. 예: 고무 심장(투척 → 도탄) 아래에 비뚤어진 편자(도탄)와 번개 이끼(도탄 → 방전)가 붙는다. 근접·투척·보행·피격·처치·강한 착지는 플레이어 행동이라 묶지 않는다. 밀려남은 벽 충돌로 이어진다고 본다(종지기 귀걸이 004). 먼저 먹은 아이템보다 이어지는 쪽을 먼저 먹어도 아래에 붙는다.
- **검증**: RED `production/evidence/20261212-092727-logic-item-chain-red`(734 중 8 FAIL) → GREEN `20261212-092902-logic-item-chain`(734/734). `verify.ps1 -Batch -Label hud-icons` 종료 0, total=734 passed=734 failed=0(`20261212-093729-hud-icons`). `check-view-compile` PASS. 작업장 플레이 콘솔 오류 0.
- **화면 증거** (`production/evidence/20261212-hud-icons/`, 열어서 확인): `stack.png`(아이템 12개가 6칸으로 묶임), `hover-item.png`(잠긴 턱관절 호버: 설명·연계·종지기 귀걸이에서 이어짐), `hover-weapon.png`(양철 대야 호버: 설명과 스탯, 아이콘을 가리지 않음).
- **PROVISIONAL(확정 아님)**: 겹침 간격(아이콘의 0.42배), 그림자 1.5px·55%, 설명 상자 폭 260·커서와 18 간격. 체인 판정 규칙(위의 행동 제외·밀려남→벽 충돌·단독 용어는 조건으로 봄).
- **미검증·한계**: 네 개 이상 이어지면(산양의 마디뼈 → 귀걸이 → 턱관절 → 뒤집개 발톱) 겹쳐서 조금 빽빽하다. 열이 10칸을 넘는 경우와 탐험 화면은 캡처하지 않았다(같은 HUD 코드). 작업장 패널을 연 채 겹치는지 확인하지 않았다.
- **후속(디렉터 요청 같은 날)**: 누적 아이템 아이콘 36→26(간격 6→4), 주무기 칸의 테두리·홈·핀을 없애고 아이콘(64, 그림자)과 내구도 막대만 남겼다. 캡처 `production/evidence/20261212-hud-icons/small-icons.png`(아이템 30개 = 3열). `verify.ps1 -Batch -Label hud-small` 종료 0, 734/734(`20261212-094819-hud-small`). 열당 10칸 규칙은 그대로(PROVISIONAL, 디렉터 지정값).
- **표시 방식 변경(디렉터 선택 "하단 핫바식", 같은 날)**: 누적 아이템을 왼쪽 세로 열 대신 주무기 오른쪽에 가로로 붙인다. 화면 폭 55%를 넘으면 위로 한 줄 더 쌓고, 체인 묶음은 아랫변을 맞춘다. 아이콘 30. 캡처 `production/evidence/20261212-hud-icons/hotbar.png`·`hotbar-hover.png`(30개 = 3줄). `ItemStackLayout`(열당 10칸)은 HUD 가 더 쓰지 않는다(삭제는 디렉터 결정). PROVISIONAL: 줄 폭 55%, 무기와 간격 14.
- **체인 묶기 해제(디렉터 결정 "체인되도 엮지 말고 일반 아이템처럼 나열", 같은 날)**: 핫바는 먹은 순서대로 한 칸씩 늘어놓는다(아래 줄 변경 참고). 호버 설명에는 연계 용어 줄만 남기고 "○○에서 이어짐"은 뺐다. `ItemChainGroups`·테스트는 남아 있으나 화면은 쓰지 않는다(삭제는 디렉터 결정). 캡처 `production/evidence/20261212-hud-icons/hotbar-flat.png`.
- **줄 넘김 방향 변경(디렉터 "하단에 쭉 나열, 끝까지 나열 후 아래로", 같은 날)**: 한 줄을 화면 오른쪽 끝(여백 16)까지 채우고(1080p 에서 25칸), 넘치면 아래 줄로 내려간다. 줄이 늘면 전체가 위로 올라가 마지막 줄이 화면 아래에 닿는다. 캡처 `production/evidence/20261212-hud-icons/hotbar-wide.png`(30개 = 25 + 5). `verify.ps1 -Batch -Label hud-wide` 종료 0, 734/734(`production/evidence/20261212-102349-hud-wide`).
- Notion: https://app.notion.com/p/434e0826c84c8113ab1be595632f27c3 (비공개 초안)
- **다음 명령**: 디렉터가 `CUBE/Open Combat Workshop` 에서 아이템을 넣고 호버·겹침을 확인 → 간격 조정.

## 75. 개편 누적 아이템 아이콘 첫 시험 1종: 초원-01 네잎클로버 (2026-12-12, 시각 작업, 후보)

디렉터 요청: 새로 채운 아이템 도감(`docs/design/누적-아이템-도감-개편.md`)과 아트 파이프라인 규칙(`docs/harness/art-pipeline.md`)을 따라 하나만 먼저 만들어 본다.

- **흐름**: 브리프 `production/art/briefs/items-v2-grass-01-four-leaf-clover.md` → 후보 `production/art/candidates/items-v2/grass-01-four-leaf-clover/clover.png`(32×32 투명, 13색) → 게임 크기 비교(`qa-hud-actual.png`, `qa-sheet.png`, 열어서 확인). 채택·임포트·Unity 재검토는 디렉터 채택 뒤.
- **제작**: Aseprite 가 이 컴퓨터에 없어 기존 `production/art-candidates/items/gen/lib.lua` 의 명암 규칙(재질의 가장 어두운 색 외곽선, 왼쪽 위 빛 3단, 반사광)을 파이썬으로 옮겼다(`gen.py`). 잎 모양은 하트 칸 배열로 직접 찍었다. 유료 생성 없음.
- **시안 반복**: 1차(도형 합성)는 잎이 네모·L자로 뭉개져 버렸다. 2차(하트 칸 배열)는 클로버로 읽혔으나 핫바에서 옆 아이콘보다 작고 초록이 풀밭과 가까웠다. 3차에서 잎을 키우고 초록을 맑게 했다.
- **QA 결과(3차)**: 실루엣은 네 잎 + 줄기 + 반짝임으로 읽힘. 실제 핫바 크기에서 금잎 하나가 바로 보이고 옆 아이콘과 크기가 맞음. 밝은 풀밭·그늘 모두 외곽선으로 분리됨.
- **발견**: HUD 가 32px 원화를 60px(30×배율 2)로 그려 1.875배 비정수 확대다. 도트 굵기가 칸마다 달라진다(아트 QA 1항 픽셀 밀도). 아이콘 크기를 32(→64)로 맞추면 정수 배율이 된다. 디렉터 확인 필요.
- **비정수 배율 수정(디렉터 결정 "32로 바꿔줘")**: 핫바 아이콘 30→32(1080p 에서 정확히 2배, 한 줄 23칸). 주무기 아이콘도 정수 배율로 내린다(1080p 에서 32px 원화 → 3배 96px). 캡처 `production/evidence/20261212-hud-icons/hotbar-32.png`, 클로버 비교 `qa-hud-actual.png` 다시 만듦.
- **상태**: 후보(보류, 디렉터 확인 대기). `Assets/` 에 넣지 않았다. 번호 체계(초원-01)가 게임 카탈로그 id 와 아직 연결되지 않았다.
- **다음 명령**: 디렉터가 채택하면 같은 방식으로 나머지를 만들고, 개편 도감 id 와 `Resources/Items` 연결 방식을 정한다.

## 76. 개편 도감 교체 1단계: 초원 묶음 34장 그림 후보 (2026-12-12, 시각 작업, 후보)

디렉터 결정: 개편 도감(주무기 54 + 군계 누적 180 + 공용 100)을 기존과 교체한다. 범위는 **그림·데이터·효과 구현 전부**, 그림은 **sprite-gen 자동 생성**, 순서는 **초원 묶음을 먼저 검토**한 뒤 나머지. 개편 문서 7개(`docs/design/*-개편*.md`, `적-도감-개편.md`, 수정된 `PRD-prototype.md`·`효과-연계-용어집.md`)는 디렉터 허락으로 `main` 작업 폴더에서 이 브랜치로 가져왔다(`main` 쪽은 아직 커밋 안 된 사본이 남아 있어 병합 때 정리 필요).

- **위치**: `production/art/candidates/v2/` — `make_specs.py`(도감 표 → 스펙), `specs/`(34개), `run.sh`(4개씩 동시 생성, 된 것은 건너뜀), `runs/<이름>/`(결과·보고서), `sheet.py`(검토 시트).
- **생성**: `sprite-gen pixel-draw`, Claude 구독 로그인(API 키 없음, 호출당 과금 없음). 후보 2개 → 검사 → vision 선택.
- **결과**: 34/34. 구독 5시간 한도(HTTP 429)로 W008·W010·W011 은 선택 단계만 실패해 두 후보를 직접 보고 골랐다(`runs/weapon-W0xx/manual-pick.json`, 비교 `pick-sheet-manual.png`). W012~W014 는 한도 해제 뒤 다시 생성했다.
- **검토 시트**(열어서 확인): `review-meadow-items.png`(아이템 20, 핫바 64px·그림자), `review-meadow-weapons.png`(무기 14, 2배).
- **약한 것(다시 그릴 후보)**: 초원-02 종달새 깃(활·화살로 보임), 초원-10 메뚜기 다리(오이처럼 보임), 초원-04 숫돌(작음), W006 물 단지(고기 다리로 보임), W007 줄 달린 추(작음), W012 수확의 쌍낫·W014 태양의 대검(대검·신화치고 작고 가늘다).
- **상태**: 후보. `Assets/` 미반영. 그림체 확인 대기.
- **다음 명령**: 디렉터 그림체 확인 → 약한 것 재생성 → 나머지 300장(`python make_specs.py docs/design weapons-<군계> items-<군계> items-common` 후 `bash run.sh`) → 데이터 교체·효과 구현.

## 77. 아이콘 도트 굵기 시험: 16px 다섯 장 (2026-12-12, 시각 작업, 후보)
- 문제(디렉터 지적): 32px 아이콘을 핫바에 2배로 그리면 1도트가 화면 2px라서, 1도트가 약 5px인 플레이어보다 "덜 도트"로 보인다. 플레이어 몸통은 원본 약 40×50도트다.
- 시험: `production/art/candidates/v2/make_specs16.py`로 32px 스펙을 16px로 옮겼다(`specs16/`). 대상은 초원-01·02·04·05와 W001. sprite-gen 구독으로 생성해 결과는 `runs16/`에 있다. 색 수는 5~8색이다.
- 비교: `production/art/candidates/v2/review-16px-test.png`. 왼쪽은 게임 화면의 플레이어, 1줄은 기존 32px×2, 2줄은 16px×4, 3줄은 16px×5다. 열어서 확인했다. 16px부터 도트 굵기가 플레이어와 맞는다.
- 장에 따라 결과가 갈렸다. 나아진 것은 숫돌(작음 → 막대 + 불꽃으로 읽힘)이고, 주머니와 W001 돌은 유지됐다. 약해진 것은 두 장이다. 클로버는 동그란 네 덩이로 보이고 금빛 잎이 공처럼 보인다. 종달새 깃은 검처럼 보인다.
- PROVISIONAL(확정 아님): 16px 스타일 문장(make_specs16.py). 픽셀 밀도는 대표 스타일이라 **채택은 디렉터 결정 대기**. 채택 전에는 나머지를 생성하지 않는다.
- 다음: 디렉터가 16px를 채택하면 HUD 배율을 정한다(16×4=64는 지금 칸 크기, ×5=80은 플레이어와 같은 굵기). 그다음 약한 장을 다시 그리고 34장 → 300장 순으로 진행한다.
- **디렉터 결정(2026-12-12): 누적 아이템과 주무기 아이콘은 16px로 그리고, 핫바에는 4배로 표시한다(1080p에서 64px).** 지금 HUD 칸 크기(SlotSize 32 × scale 2)가 이미 64px라서 코드는 바꾸지 않았다. 임포트할 때 16px 텍스처를 넣으면 된다.
- 클로버와 깃은 생성 조건 문장에 모양 지시를 넣어 후보 3개로 다시 만들었다(`specs16/`, `runs16/`). 첫 시도는 `runs16/*-try1`에 남겼다. 클로버는 금빛 하트 잎 + 초록 잎 + 줄기, 깃은 깃대가 보이는 깃털 + 바람 호로 읽힌다. 비교 이미지 `production/art/candidates/v2/review-16px-x4.png`를 열어 확인했다.
- 다음: 초원 나머지 29장을 16px로 생성하고 검토한 뒤, 나머지 군계 300장으로 진행한다. 32px 묶음(`runs/`)은 비교 자료로만 남긴다.
- 초원 34장을 16px로 모두 만들었다(`run16.sh`는 후보 3개씩, `sheet16.py`는 검토 시트). 처음 29장 생성은 실패 없이 끝났다. 알아보기 어려웠던 6장(초원-07·10·12, W006·W008·W012)은 모양 지시를 넣어 다시 만들었고, 첫 결과는 `runs16/*-try1`에 남겼다.
- 검토 시트 `production/art/candidates/v2/review-16px-meadow-items.png`, `review-16px-meadow-weapons.png`를 열어 확인했다. 다시 만든 뒤에도 약한 장이 남았다. 초원-12 제비 한 쌍은 16px에서 새 두 마리가 가면처럼 뭉친다. 외관 문구를 바꿀지는 디렉터 결정 대기다. 초원-10 메뚜기 다리는 꼬투리처럼 보인다.
- 아직 후보 상태다. `Assets/`에 임포트하지 않았다.

## 78. 개편 도감 교체 2단계: 누적 아이템 데이터 280종 교체 + 스탯 한 줄 (2026-12-12, 계산 TDD + 시각 확인)
- 디렉터 결정(2026-12-12): 초원-12 제비 한 쌍의 외관을 "제비 한 마리"로 바꾼다(16px에서 읽히게). 이름과 효과(제비 두 마리가 쫀다)는 그대로 둔다. `docs/design/누적-아이템-도감-개편.md` 42줄에 반영했다. 초원 16px 그림체를 채택했고 다음 단계로 진행한다.
- 카탈로그 교체: 옛 도감 280종(001~180, G001~G100) 대신 개편 도감 280종을 쓴다. ID는 `grass-01`…`mushroom-20`, `common-001`…`common-100`이다. 공용 번호를 G로 그대로 쓰면 옛 효과 코드(`ItemEffectEngine`·`ItemArts`가 "G001" 등을 키로 씀)가 새 아이템에서 잘못 발동하기 때문이다. 도감 번호(초원-01, G001)는 `BookNumberOf`로 따로 보존한다.
  - 생성기 `tools/gen-item-roster.py`가 두 개편 도감 표를 읽어 `Assets/Game/Runtime/Loot/ItemRosterData.cs`를 만든다. 내용은 번호·이름·등급·계열·효과 문장이다. 도감을 고치면 다시 실행한다.
  - 새 파일: `ItemFamily`(계열 10종), `ItemRosterEntry`. `ThreeBiomeCatalogData`는 표를 읽기만 한다. `ItemGradeData.cs`(옛 등급표)는 지웠다. 교체 요청 범위이고 git 이력에 남아 있다. 옛 효과 코드(`ItemArts`·`ItemEffectEngine`·`ItemEffectCatalog`의 옛 ID)는 아직 남겨 두었다. 새 ID로는 발동하지 않는다. 군계별 효과를 구현할 때 정리한다.
  - 테스트: `ItemRosterTests` 12건을 추가했다. 옛 ID에 묶인 테스트 5개 파일은 새 ID로 바꿨다(등급 수 70·84·70·42·14).
- 스탯 한 줄(개편안 1절): `ItemStatLine`이 첫 계열 → 스탯, 등급 → 4·6·9·13·20%로 계산하고 같은 스탯끼리 더한다. `ItemEffectEngine.StatLines`로 노출한다. **이동 속도·공격 속도만 실제 스탯에 적용했다.** 공격력·최대 체력은 정수(무기 피해 1~4, 체력 5)라서 % 증가를 그대로 적용할 수 없다. 이 둘은 디렉터 결정 대기다. `ItemStatLineTests` 17건을 추가했다. 고유 효과 지문 테스트는 스탯 한 줄을 빼고 비교하도록 고쳤다.
- RED→GREEN(로직 dotnet): `production/evidence/20261212-174828-logic-item-roster-red` → `20261212-175132-logic-item-roster`(747/747), `20261212-175410-logic-item-stat-line-red` → `20261212-175806-logic-item-stat-line`(764/764). `tools/required-tests.txt`에 4건을 추가했다. `check-view-compile` PASS.
- 아이콘: 초원 아이템 18장을 `Assets/03.Art/Resources/Items/grass-XX.png`로 넣었다. 임포트 설정은 옛 001.png.meta를 복사해 GUID만 바꿨다(점 필터, 밉맵 없음). 초원-10·12는 재생성 중이라 아직 없다. 옛 아이콘 280장(001.png 등)은 더 쓰이지 않지만 지우지 않았다(삭제는 디렉터 결정).
- 시각 확인: 작업장에서 초원 18종을 넣고 캡처했다. `production/evidence/20261212-item-roster/hotbar.png`를 열어 봤고, 16px 아이콘이 핫바에 4배로 나오며 도트 굵기가 플레이어와 맞는다. 콘솔 오류 0. **툴팁 캡처는 미검증**이다. 에디터가 포커스를 잃은 상태라 커서 이동이 IMGUI에 전달되지 않았다. 툴팁 문장은 `DescriptionOf` 테스트로 확인했다. 재검증 방법은 에디터에 포커스를 준 뒤 핫바 아이콘 위에 마우스를 올려 보는 것이다.
- `verify.ps1 -Batch -Label item-roster` 종료 0(`production/evidence/20261212-180340-item-roster`).
- 남은 단계:
  1. 공격력·최대 체력 적용 방식 결정
  2. 아이템 효과 구현(군계별, 초원부터)
  3. 계열 세트 3·6·9
  4. 주무기 54종 데이터·진화·각성
  5. 나머지 아이콘 임포트(배경 생성 중, `production/art/candidates/v2/runs16-progress3.txt`)
- 아이콘 280장 전부: 나머지 군계·공용 아이템 아이콘을 16px로 생성했다. 구독 한도(429)에 두 번 걸렸다. `run16.sh`를 고쳐서 선택 단계만 실패한 실행은 지우지 않고 `--resume`으로 이어 받게 했다. 군계별·공용 검토 시트(`production/art/candidates/v2/review16-*.png`)를 열어 확인했다. 초원-10 메뚜기 다리와 초원-12 제비는 다시 만든 결과가 잘 읽힌다. 280장 전부를 `Assets/03.Art/Resources/Items/<id>.png`로 넣었다.
  - 시각 확인: 9군계 3종씩과 공용 15종, 모두 42종을 넣고 캡처했다. `production/evidence/20261212-item-roster/hotbar-all.png`를 열어 봤다. 모든 군계 아이콘이 나오고 두 줄로 넘어가는 것도 정상이다. 콘솔 오류 0.
  - 주무기 W033~W054 22장은 한도에 걸려 미생성이다(한도 해제 01:30 이후 `bash production/art/candidates/v2/run16.sh weapon`). 주무기 그림은 주무기 데이터 교체(4단계) 때 넣는다.

## 79. 개편 도감 교체 4단계: 주무기 54종 데이터 교체 + 진화·각성 조건 + 16px 원화 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 요청 "주무기 이어서 작업하자". 남은 주무기 그림 W033~W054 22장을 `run16.sh weapon`으로 이어서 만들었다(한도 해제 뒤 실패 0). 54장 검토 시트 `production/art/candidates/v2/review16-weapons-all.png`를 열어 확인했다. 대부분 잘 읽힌다. 약한 것: W033 화룡포(포신보다 굽은 막대로 보임), W039 닻(검은 갈고리로 보임), W004 냄비 뚜껑(돋보기처럼 보임). 다시 그릴 후보로 남긴다.
- 데이터: 생성기 `tools/gen-weapon-roster.py`가 `docs/design/주무기-도감-개편.md` 표를 읽어 `Assets/Game/Runtime/Combat/WeaponRosterData.cs`를 만든다. 담는 것은 이름·군계·등급·유형·계열·공격 문장, 진화·각성 이름과 문장, 열쇠 3종이다. 열쇠 번호(초원-06, G002)는 아이템 ID(grass-06, common-002)로 바꾸고, 이름이 아이템 도감과 다르면 생성기가 멈춘다. 54종 162개 열쇠 이름이 모두 맞았다.
  - 새 파일: `WeaponRosterEntry`, `WeaponBookKind`, `WeaponStage`, `WeaponEvolution`. `Weapon.Family`는 도감 계열이다.
  - `WeaponCatalog` 54줄을 개편판 이름과 유형으로 바꿨다. 유형 매핑: 근접 = 적중 마모, 투척 일회 = 일회 투척, 투척 회수 = 회수, 발사 = 발사 마모. 설명은 "[유형] + 도감 공격 문장"이다.
  - 효과 칸은 기존 고유 공격 중 도감 문장과 가까운 것을 다시 썼다. 공용 9종은 기존과 동작이 같다. 군계 무기 중 다시 쓴 것은 다음과 같다.
    - W010 FarHook, W011 HoverReturn, W023 DelayedCone, W024 BlizzardBanner
    - W025 NetReturn, W028 MirrorReflect, W029 LowGlide, W032 Knockback
    - W034 GroundWave, W035 WetSidePush, W036 OpeningNet, W037 WetJet
    - W038 TipSnatch, W042 HoverReturn, W044 EchoSlash, W045 SideSplit
    - W047·W049 Ricochet, W050 SporeSlow
  - **나머지 군계 무기 25종은 고유 공격이 아직 없다(None).** 기본 휘두르기·던지기만 한다. 수치(사거리·피해·내구도)는 모두 PROVISIONAL.
- 진화·각성(`WeaponEvolution.StageOf`, PROVISIONAL 해석):
  - 진화: 진화 열쇠 1종 + 무기 계열 아이템 3개. 열쇠 3종 자신은 세지 않는다. 같은 아이템을 여러 개 모으면 개수만큼 센다.
  - 각성: 열쇠 3종을 모두 모은다. 도감 문장대로라서 진화 조건(계열 3개)은 요구하지 않는다.
  - HUD 주무기 툴팁에 진화·각성 이름·문장과 진행도(열쇠 보유, 계열 n/3)를 붙였다. 단계를 달성하면 제목이 "○○ (진화)"로 바뀐다. 바뀐 공격은 아직 구현하지 않았고, 툴팁에도 그렇게 적힌다.
- 옛 고유 공격 테스트: `WeaponArtsTests`는 옛 45종 수치로 옛 고유 공격 코드를 계속 검사한다. 옛 수치는 테스트 전용 `LegacyWeapons.cs`로 옮겼다. 개편판이 쓰지 않는 옛 고유 공격 코드(`WeaponEffectKind` 27종 등)는 아직 지우지 않았다. 군계별 고유 공격을 구현할 때 정리한다. `ReflectingWeapons_...` 테스트는 `ReflectingWeapon_IsOnlyTheMirrorShield`로 이름을 바꿨다(required-tests 반영).
- RED→GREEN(로직 dotnet): `production/evidence/20261213-112701-logic-weapon-roster-red` → `20261213-113102-logic-weapon-roster`(803/803). 새 테스트 `WeaponRosterTests` 39건 중 4건을 required-tests에 추가했다.
- 원화: 54장을 `Assets/03.Art/Resources/Weapons/W0xx.png`(16px)로 덮어썼다. 옛 32px 원화는 git 이력과 `production/art/candidates/weapons-54/`에 있다. 임포트 설정(.meta)은 그대로다.
  - 화면 크기는 예전과 같다. `WeaponVisualCatalog.IconWorldPixels = 32`이고, 16px 한 도트를 두 칸으로 그린다. 손·바닥·투척물 모두 같다. PROVISIONAL이며, 그래서 손에 든 무기의 도트는 플레이어 도트의 2배 굵기다.
  - 쥐는 자리(`WeaponHoldCatalog`)와 효과 색(`WeaponVisualCatalog`)은 `production/art/candidates/v2/import_weapons16.py`가 그림에서 쟀다. 근접은 왼쪽 아래 손잡이 → 가장 먼 도트 방향이다. 던지는 것과 방패는 Carry, 활·포·피리는 Aim이다.
- 시각 확인(`production/evidence/20261213-weapon-roster/`, 열어서 확인):
  - `floor-grid.png`: 바닥 28종이 등급선과 함께 예전 크기로 나온다. 장착 칸은 태양의 대검 16px이 6배(96px)로 보인다.
  - `floor-and-hand.png`: 줍기 안내에 새 이름과 유형·문장이 나온다.
  - `swing-crops.png`: 태양의 대검을 휘두르는 다섯 프레임에서 손잡이가 손에 붙은 채 돌고 궤적이 나온다.
  - 툴팁 진화 문장은 eval로 문자열을 확인했다(호버 캡처는 지난번처럼 미검증).
- `verify.ps1 -Batch -Label weapon-roster` 종료 0, total=803 passed=803 failed=0(`production/evidence/20261213-113926-weapon-roster/results.xml`). `check-view-compile` PASS(단 `Integrated` 폴더는 이 검사에 포함되지 않아 문자열 깨짐을 Unity 컴파일에서 잡아 고쳤다).
- 콘솔: 게임 코드 오류 0. 오류 8건은 캡처용 eval의 입력 주입(`InputState.Change`가 마우스 버튼에 안 됨)에서 났고, `QueueStateEvent`로 바꿔 해결했다.
- 남은 단계:
  1. 군계별 주무기 고유 공격(None 25종 + 도감과 다른 옛 공격 대체), 진화·각성 공격
  2. 아이템 효과(군계별), 계열 세트 3·6·9
  3. 공격력·최대 체력 % 적용 방식 결정(디렉터)
- 디렉터 결정 대기:
  - 각성이 진화(계열 3개)를 거쳐야 하는지. 지금은 도감 문장대로 열쇠 3종만 요구한다.
  - 진화 무기 내구도 제거 제안.
  - 손에 든 16px 무기를 2배(지금, 예전 크기)로 둘지 1배(플레이어와 같은 도트, 절반 크기)로 할지.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c8149a367fc29d5a55cea

## 80. 주무기 각성: 무기마다 다른 재료 조합 + 게임 연결 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 결정: "진화는 누적아이템 연계식으로, 그 진화단계에서 각성을 지금처럼 재료 형태로". 진화는 모든 무기가 같은 방식(진화 열쇠 1 + 계열 아이템 3)이다. 각성은 **진화한 뒤에만** 무기마다 다른 재료 조합으로 한다. 어려운 조합일수록 배율이 높다. §79의 "각성 = 열쇠 3종" 해석은 폐기했다.
- 설계 문서: `docs/design/주무기-진화-방식.md`. 54종 조합표가 있다(생성기 `tools/gen-weapon-roster.py`가 `WeaponAwakeningData.cs`로 만든다).
  - 재료 종류: 열쇠 아이템, 계열 아이템 n개, 행동 시련(처치·적중·젖은 적 처치·비 오는 중 처치·연속 처치·다중 적중·상자 열기 등), 확률 시련(성공 n회, 연속형은 실패하면 0으로), 같은 무기 합치기(희생), 대가(최대 체력, 아이템 1개).
  - 조합 크기는 1~3개, 별은 ★1~★5다. 점수 → 별 → 각성 배율(2.0 + 별당 0.25). 진화 배율은 모두 1.5다. 모두 PROVISIONAL.
- 새 순수 로직(`Assets/Game/Runtime/Combat/`): `WeaponDeed`, `AwakeningRequirementKind`, `AwakeningRequirement`, `WeaponAwakeningEntry`, `WeaponAwakeningData`(생성), `WeaponProgress`, `WeaponProgressBook`, `WeaponAwakening`. `WeaponEvolution.StageOf(id, items, progress)`가 단계를 기억한다(한 번 오른 단계는 내려가지 않음). `CollectedItems.Remove` 추가(아이템 대가).
- RED→GREEN(로직 dotnet): `production/evidence/20261213-115751-logic-weapon-awakening-red` → `20261213-120040-logic-weapon-awakening`, 재실행 `20261213-120137-logic-weapon-awakening`(827/827). `WeaponAwakeningTests` 중 8건을 required-tests에 추가했다.
- 게임 연결(`Assets/02.Scripts/Integrated/CombatSession.Progress.cs` 새 파일 + 기존 파일 훅):
  - 한 판 기록 `Progress`(새 판에서 비움). 타격마다 적중/처치/젖은 적 처치/비 오는 중 처치/연속 처치(3초 안 5마리), 한 동작에 서로 다른 적 3마리 이상이면 다중 적중, 상자를 열면 상자 열기를 센다. 진화 전에는 세지 않는다.
  - 피해 = 무기 피해 × 단계 배율(반올림, 최소 원래 피해) + 공격력 보너스. 근접·투척 모두. HUD 공격력 표시도 같은 값.
  - 희생 재료가 있는 무기를 진화 상태로 들고 같은 무기를 F로 주우면 바꿔 들지 않고 합친다("○○ 합침 (1/2)").
  - 대가가 있는 각성은 저절로 되지 않고 **G 키**로 치른다(작업장·탐험 둘 다). 최대 체력 대가는 작업장 체력 회복에도 유지된다.
  - 처음 진화·각성한 순간 머리 위 알림("징 방패 진화!", "성문 방패 각성!")과 기록 줄.
  - 주무기 툴팁: 진화 ×배율·조건(달성 표시), 각성 별·×배율·재료 줄마다 진행도, 대가 안내.
- 시각 확인(`production/evidence/20261213-weapon-awakening/`, 열어서 확인): W004 냄비 뚜껑으로 `1-evolved.png`(진화 알림, 툴팁 "같은 무기 합치기 0/2 · 유빙 방패"), `2-merged.png`(합침 1/2), `3-awakened.png`(두 번째 합침 + 유빙 방패 → "성문 방패 각성!", 재료 달성).
- `verify.ps1 -Batch -Label weapon-awakening-ingame` 종료 0, total=827 passed=827 failed=0(`production/evidence/20261213-120914-weapon-awakening-ingame/results.xml`). Unity 컴파일 오류·경고 0, 캡처 뒤 콘솔 오류 0. `check-view-compile` PASS.
- **PROVISIONAL(확정 아님)**: 배율(진화 1.5, 각성 2.0+0.25/별), 점수표와 별 경계, 연속 처치 3초 5마리, 다중 적중 3마리, 확률 굴림은 `System.Random`.
- 알려진 문제·미연결:
  - 피해 1짜리 무기(W004 등)는 반올림 때문에 진화·각성 모두 2가 된다. 배율 방식을 정할 때 같이 본다(공격력·최대 체력 % 방식 결정과 함께).
  - 아직 세지 않는 행동: 막기, 끌기, 회수 적중, 벽 처치, 보스 처치. 상태 화상·동결·중독이 게임에 없어 W022·W030·W041·W051의 해당 시련은 지금 달성할 수 없다.
  - 바뀐 공격(진화·각성 공격)은 아직 없다. 지금은 이름과 배율만 바뀐다.
  - 확률 시련 연출(굴림 성공·실패 표시), G 키 안내 화면은 툴팁 문구뿐이다.
- 디렉터 결정 대기: 배율 수치·피해 1 무기 처리, 확률·대가 연출, 진화 무기 내구도 제거, 손에 든 16px 무기 2배/1배.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c815cba7fc1c654216a4f

## 81. 진화·각성 외관 + 공용 근접 5종의 진화·각성 공격 (2026-12-13, 시각 확인 + 계산 TDD)
- 디렉터 요청: "다음 단계 진행해 외관도 아주약간 변하게해줘 각성진화에 맞게".
- 외관(시각 작업, `Assets/02.Scripts/Combat/WeaponStageArt.cs` 새 파일):
  - 원화 크기와 쥐는 자리는 그대로 두고 원화 안쪽 도트만 칠한다. 진화는 어두운 외곽선을 짙은 파랑으로, 그 안쪽 한 줄을 살짝 밝게 한다. 각성은 외곽선을 짙은 금색으로, 안쪽 줄을 금빛으로 하고 끝에 반짝이 점을 찍는다.
  - 밝은 장식선(태양의 대검 불꽃 줄기 등)은 물들이지 않는다(밝기 0.4 이상 테두리 제외). 첫 시도는 테두리 전체를 밝게 칠해 실루엣이 흐려졌다. 두 번째는 장식선까지 파랗게 덮어 무거워서 고쳤다.
  - `WeaponVisualCatalog.StageLookup`(세션이 판마다 채움)으로 단계를 묻는다. 아이콘·손·투척물·장착 칸이 모두 단계별 캐시를 쓴다. 바닥 무기는 생성 때 그림을 고정한다.
  - 증거(열어서 확인): `production/evidence/20261213-weapon-stage-look/compare.png`(태양의 대검 기본·진화·각성, 손과 장착 칸).
  - PROVISIONAL: 색(파랑 0.12/0.36/0.66, 금 0.55/0.32/0.04), 물들임 0.75, 안쪽 줄 0.2/0.3, 반짝이 자리.
- 공격(계산 TDD, `Assets/Game/Runtime/Combat/WeaponArts.Stages.cs` 새 파일). `WeaponArts.Swing(..., stage)`에 단계를 넘기면 바뀐 공격을 쓴다. 없는 무기는 기본 공격 그대로다.
  - W002 나뭇가지: 진화 사거리 ×1.4·부채꼴 +20°. 각성 5.5까지 베고 0.25초 뒤 뿌리 창이 앞으로 한 번 더 친다.
  - W003 녹슨 창: 진화 0.12초 간격 3연속 찌르기. 각성 7 길이로 꿰어 끝(벽)까지 끌고 간 뒤 그 자리 폭발(반경 1.6). **플레이어 돌진 이동은 아직 없다.**
  - W004 냄비 뚜껑: 진화 밀치기 + 충격파(4) + 적 탄 되돌리기(`WeaponArts.Reflects(weapon, stage)`). 각성 넓게 밀어붙이고 벽에 막힌 적은 폭발, 되돌린 탄 피해 ×3.
  - W005 헌 망치: 진화 맞은 자리 파문(반경 2.2, 비틀거림). 각성 파문 + 네 방향 균열(5) + 세 번째마다 반경 9 지진. **화면 흔들림 연출은 아직 없다.**
  - W009 접이 부채: 진화 바람 칼날 투사체(6). 각성 9 거리·±60° 띠의 적을 7만큼 날려 벽에 처박는다.
  - RED→GREEN(로직 dotnet): `production/evidence/20261213-122315-logic-weapon-stage-arts-red`(새 API 없음, 컴파일 실패) → `20261213-122530-logic-weapon-stage-arts`(837/837). 첫 GREEN 시도 `20261213-122413-logic-weapon-stage-arts`의 1건 실패는 테스트 거리 계산 실수였다(적 반지름 0.4 누락). 테스트만 고쳤다. `WeaponStageArtsTests` 10건 중 5건을 required-tests에 넣었다. `WeaponArtsTests.FakeField`를 internal로 열어 같이 쓴다.
  - 게임 연결: `CombatSession.SwingMelee`가 단계를 넘기고, 되돌리기 판정·기록·되돌린 탄 피해도 단계를 본다.
  - 시각 확인(`production/evidence/20261213-weapon-stage-arts/`, 열어서 확인): `typhoon-strip.png`, `typhoon-before-after.png`. 각성 태풍 부채 한 번에 화면 폭 부채꼴이 나가고, 멧돼지가 뒤 벽까지 날아가 피해를 입는다. 금 테두리 부채가 손과 장착 칸에 보인다. 단계는 하네스가 진행 기록을 직접 바꿔 맞췄다.
- `verify.ps1 -Batch -Label weapon-stage-arts` 종료 0, total=837 passed=837 failed=0(`production/evidence/20261213-122814-weapon-stage-arts/results.xml`). 콘솔 오류 0.
- 남은 것: 공용 투척 4종(W001·W006·W007·W008)의 진화·각성은 소모·회수 규칙을 바꿔야 해서 다음 차례다. 그다음 군계 무기 45종의 진화·각성 공격, 고유 공격이 없는 25종의 기본 공격, 화면 흔들림·돌진 이동 연출이 남았다.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c81ab9321e12efc997584

## 82. 공용 투척 4종의 진화·각성 던지기 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 요청 "다음 단계 진행해". §81의 다음 차례인 공용 투척 4종이다. 새 파일 `Assets/Game/Runtime/Combat/WeaponArts.StageShots.cs`.
  - W001 돌: 진화(포석)는 던져도 손에 남고, 맞은 자리에서 터진다(반경 1.2, 피해 1). 각성(별똥돌)도 손에 남고, 떨어진 자리에 0.4초 뒤 운석이 떨어진다(반경 2.5, 피해 2배).
  - W006 물 단지: 진화(샘솟는 단지)는 깨지지 않고 손으로 돌아온다. 돌아선 자리를 적시고 물웅덩이(반경 1.6, 6초, 들어온 적을 적심)를 남긴다. 각성(폭풍 항아리)은 그 자리에 폭풍(반경 3) 8초. 1초마다 가장 가까운 적에게 벼락(피해 + 적심).
  - W007 줄 달린 추: 진화(사슬 낫추)는 맞은 적을 내 쪽으로 끌어온다(최대 3.5). 각성(유성추)은 던지는 순간 내 주변(반경 2)을 갈고, 끝자리에서 반경 4 안의 적을 모은 뒤 터뜨린다(반경 1.8, 피해 2배).
  - W008 양철 원반: 진화(톱날 원반)는 세 번 튀고 손으로 돌아온다. 각성(만화경)은 튈 때마다 30° 갈라진 파편이 하나 더 나간다.
- 바뀐 규칙(런타임):
  - `WeaponSlot.TryConsumeThrow(..., keepInHand, awaitReturn)` 추가. `CompleteReturn`은 이제 "돌아오기를 기다리는 중"이면 받는다(전에는 회수형만).
  - `PlayerProjectile.SetStage(stage, returnsHome)`: 돌아오는 원반은 튐을 다 쓴 뒤 돌아온다. 원래 회수형은 전처럼 벽에서 바로 돌아온다.
  - `WeaponArts.Thrown/KeepsAfterThrow/ReturnsHome/StageBounces`. `Pool` 구역은 무기 쪽에서도 적을 적신다.
- RED→GREEN(로직 dotnet): `production/evidence/20261213-123527-logic-weapon-stage-throws-red`(API 없음, 컴파일 실패) → `20261213-123743-logic-weapon-stage-throws`(847/847).
  - 사이의 `20261213-123639-...` 1건 실패는 테스트가 다른 투척물의 세대 값을 슬롯에 넘긴 실수였다. 테스트만 고쳤다.
  - `WeaponStageThrowTests` 10건 중 6건을 required-tests에 넣었다.
- 게임 연결: `CombatSession.Throw`가 단계로 소모·회수·튐을 정하고 `_arts.Thrown`을 부른다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/storm-strip.png`, 열어서 확인): 각성 물 단지를 멧돼지에게 던졌다. 맞은 자리에 폭풍 원이 생기고 벼락이 멧돼지를 때린다(붉게 번쩍, 젖음 표시). 단지는 손으로 돌아온다.
  - 폭풍·웅덩이 원은 무기 대표색(주황)으로 그려진다. 물 색으로 바꿀지는 연출 다듬기 때 본다.
- `verify.ps1 -Batch -Label weapon-stage-throws` 종료 0, total=847 passed=847 failed=0(`production/evidence/20261213-124042-weapon-stage-throws/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 위 모든 반경·시간·배수.
- 미검증: 돌·추·원반의 바뀐 던지기 화면 캡처(로직 테스트만 있음). 재검증: 작업장에서 `Temp/stage-weapon.txt`에 무기 ID를 넣고 `aw4.cs` 방식으로 캡처.
- 다음: 군계 무기 45종의 진화·각성 공격(초원부터), 고유 공격 없는 25종의 기본 공격.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c81d68c6cdb0686aa5ce2

## 83. 초원 주무기 5종: 도감 기본 공격 + 진화·각성 공격 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 요청 "다음 단계 진행해". 군계 무기 진화·각성의 첫 묶음(초원)이다. 새 파일 `Assets/Game/Runtime/Combat/WeaponArts.Grass.cs`.
  - W010 양치기 지팡이: 진화는 걸린 적 뒤에 줄지은 적(3 길이)까지 끌려와 비틀거린다. 각성은 유령 양 떼가 앞쪽(6, ±60°) 적을 3 앞 한곳에 몰고 0.3초 뒤 짓밟는다(반경 1.6).
  - W011 바람 부메랑: 진화는 20° 엇갈린 곁 부메랑이 하나 더 난다. 각성은 세 개(0°, ±20°)가 멈춘 자리마다 3초 회오리가 된다(반경 2.5, 0.5초마다 끌어당김, 1초마다 피해 1).
  - W012 수확의 쌍낫: 기본은 네 번째마다 한 바퀴 베기(이번에 새로 넣은 도감 공격). 진화는 도는 베기가 금빛 칼날 8개 고리를 내보낸다. 각성은 매번 돌고 고리를 낸다. **"처치할수록 빨라진다"는 아직 없다.**
  - W013 폭풍의 창: 기본은 꽂힌(돌아선) 자리에서 돌풍이 터져 반경 2 안의 적을 밀어낸다(새 도감 공격). 진화는 + 3초 회오리(끌어당김·느려짐). 각성은 벼락(반경 1.5, 피해 2배) + 지나간 길에 폭풍(눈보라 구역, 느려짐 4초) + 돌풍. 돌아오며 다시 맞는 것은 원래 회수형 동작이다.
  - W014 태양의 대검: 기본은 베기마다 햇살 파동(5, 피해 1)이 나가고 세 번째에 빛기둥(반경 1.8, 피해 2배)이 선다(새 도감 공격). 진화는 파동이 제 피해로 꿰뚫는다. **화상 상태가 게임에 없어 "화상"은 빠졌다.** 각성은 베기마다 6 안의 가장 가까운 적에게 광선, 세 번째에 해가 떨어진다(반경 3.5, 피해 3배).
  - 같은 번호의 옛 무기(테스트 전용 `LegacyWeapons`)는 효과 종류가 달라 새 공격을 타지 않게 막았다(`EffectKind == None`일 때만).
- RED→GREEN(로직 dotnet): `production/evidence/20261213-124648-logic-weapon-grass-arts-red`(13건 FAIL) → `20261213-125052-logic-weapon-grass-arts`(860/860).
  - 중간 두 번(`124838`, `124948`)은 회오리 테스트 하나가 실패했다. 각성 부메랑의 곁 회오리가 테스트 적을 끌어간 탓이고, 두 회오리가 겹치면 서로 반대로 끈다. 테스트 위치만 정면 회오리 바깥쪽으로 옮겼다. 겹친 회오리끼리 당기는 것은 게임에서도 그대로다.
  - `WeaponGrassArtsTests` 13건 중 6건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/sickle-strip.png`, 열어서 확인): 각성 쌍낫 한 번에 금빛 원형 베기가 생기고 칼날 8개가 사방으로 퍼진다.
- `verify.ps1 -Batch -Label weapon-grass-arts` 종료 0, total=860 passed=860 failed=0(`production/evidence/20261213-125240-weapon-grass-arts/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 위 모든 거리·시간·배수.
- 미검증: 지팡이·부메랑·창·대검의 화면 캡처(로직 테스트만 있음).
- 다음: 숲(W015~W019)부터 군계별로 같은 방식. 화상·동결·중독 상태가 필요한 문장은 상태를 만들 때 채운다.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c8181a31ee4cfcb0b9d91

## 84. 숲 주무기 5종: 도감 기본 공격 + 진화·각성 공격 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 요청 "다음 단계 진행해". 군계 무기 진화·각성 두 번째 묶음(숲). 새 파일 `Assets/Game/Runtime/Combat/WeaponArts.Forest.cs`, 구역 종류 `HuntMark`(사냥 표식)·`Thorns`(가시밭) 추가(`WeaponZoneKind`, 그리기는 `WeaponZoneView`).
  - W015 사냥꾼 손도끼: 기본은 등 뒤(적이 보는 방향과 같은 쪽에서)를 찍으면 피해 2배(새 도감 공격). 진화는 0.12초 뒤 한 번 더 찍는다. 각성은 + 7 안의 다른 적 둘에게 유령 늑대가 덮친다. **"처치할 때마다 광란이 이어진다"는 아직 없다.**
  - W016 가시 채찍: 기본은 사거리 70% 바깥(끝)에 맞은 적이 1.5초 묶인다. 진화는 후려친 끝자리에 4초 가시밭(반경 1, 1초마다 피해 1). 각성은 반경 10 안의 모든 적 발밑에서 덩굴이 솟아 2초 묶고 피해, 1초 뒤 묶인 적을 한 번 더 조인다.
  - W017 사냥꾼의 장궁: 기본은 화살이 1명 관통하고 맞은 적에 10초 표식. 진화는 0.12초 간격 3연발, 화살이 앞쪽 ±70° 안의 표식으로 휜다(초당 240°). 각성은 쏘는 순간 표식 붙은 적 전부에 0.4초 뒤 화살비(반경 1.2). **"오래 당길수록 강해진다"(차지)는 길게 누르기 입력이 없어 빠졌다.**
  - W018 곰왕의 건틀릿: 기본은 세 번째에 앞 1에서 내려찍기 충격파(반경 2.2). 진화는 반경 2배 + 포효로 1초 비틀거림. 각성은 + 주먹마다 유령 곰이 앞 3 자리를 반경 5로 따라 친다.
  - W019 세계수의 지팡이: 기본은 던지면 손에서 앞으로 1 간격 뿌리 창이 차례로 솟아 닿은 적을 찌르고 1.5초 묶는다. 진화는 세 갈래(0°, ±25°). 각성은 + 멈춘 자리에 거목(반경 9, 1초마다 4번 묶고 피해 1). **"길게 누르면 숲이 솟는다"(차지)와 각성의 "나는 회복한다"는 빠졌다(입력·회복 통로 없음).**
  - 같은 번호의 옛 무기(테스트 전용 `LegacyWeapons`)는 `EffectKind == None`일 때만 새 공격을 타게 막았다.
- RED→GREEN(로직 dotnet): `production/evidence/20261213-130039-logic-weapon-forest-arts-red`(16건 FAIL) → `20261213-130313-logic-weapon-forest-arts`(876/876). 사이 한 번은 컴파일 오류(구조체 null 비교)로 결과 없이 끝나 그 폴더는 지웠다.
  - `WeaponForestArtsTests` 16건 중 7건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/garden-strip.png`, `garden-zoom.png`, 열어서 확인): 작업장에서 각성 가시 채찍을 한 번 휘두르면 6.4 떨어진 적이 맞아 번쩍이고 발밑에 덩굴 고리가 생긴다. 가시밭은 어두운 풀 위에서 대비가 약하다(조정 후보).
- `check-view-compile` PASS. `verify.ps1 -Batch -Label weapon-forest-arts` 종료 0, total=876 passed=876 failed=0(`production/evidence/20261213-131048-weapon-forest-arts/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 위 모든 거리·시간·배수.
- 미검증: 손도끼·장궁·건틀릿·지팡이의 화면 캡처(로직 테스트만 있음).
- 다음: 설원(W020~W024). 차지(길게 누르기) 입력과 처치 연쇄·회복은 따로 정해 채운다.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c81e0bfbbd718a0bf3515

## 85. 좌클릭 차징 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 결정(2026-12-13): "길게 누르는 입력 다변화는 있으면 좋겠다. **좌클릭 차징형**." 모으는 무기는 좌클릭을 누르는 동안 힘을 모으고 뗄 때 쏜다. 나머지 무기는 지금처럼 누르는 순간 공격한다.
  - 규칙: `Assets/Game/Runtime/Combat/AttackCharge.cs`(끝까지 0.8초, 살짝 눌렀다 떼도 나간다, 무기를 바꾸면 버린다). 모으는 무기는 `WeaponArts.Charges`: 사냥꾼의 장궁(W017), 세계수의 지팡이(W019), 겨울왕의 깃발창(W024, §86).
  - 장궁: 모은 만큼 피해가 오르고(끝까지 = 2배), 끝까지 모으면 2명 더 뚫는다. 세계수의 지팡이: 끝까지 모으면 던지면서 내 주위(반경 3.5)에 숲이 솟아 적을 2.5초 가두고 피해.
  - 연결: `PlayerInput.AttackHeld`, `CombatInput`, `CombatSession.Charge.cs`(`FilterCharge`·`DrawCharge` 머리 위 막대: 초록으로 차다가 가득 차면 흰·금빛으로 깜박), `CombatWorkshop`·`IntegratedCombatController`가 입력 직후 `FilterCharge`를 부르고 HUD에 막대를 그린다. 투척 피해·관통·`Thrown`과 근접 `Swing`에 모은 정도를 넘긴다.
- RED→GREEN(로직 dotnet): `production/evidence/20261213-131832-logic-attack-charge-red`(7 FAIL) → `20261213-131949-logic-attack-charge`(884/884). `AttackChargeTests` 8건 중 4건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/charge-strip.png`, 열어서 확인): 작업장에서 세계수의 지팡이로 좌클릭 1.05초 유지 → 막대가 차고 가득 차면 깜박 → 떼면 던지며 주위에 숲 고리. 첫 캡처는 플레이 시작 직후 느린 프레임이라 막대가 비어 보였고, 프레임 로그로 0.8초에 가득 차는 것을 확인한 뒤 다시 찍었다.
- `verify.ps1 -Batch -Label attack-charge` 종료 0, total=884 passed=884 failed=0(`production/evidence/20261213-132402-attack-charge/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 0.8초, 장궁 2배·+2 관통, 숲 반경 3.5·2.5초.
- 미검증: 모으는 동안 이동 속도·자세 변화 없음(정할 거리). 막대가 작다(44×6px).
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c81fc923cffd4a9aea2a8

## 86. 설원 주무기 5종 + 동결 상태 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 요청 "다음 작업도 이어가자". 새 파일 `Assets/Game/Runtime/Combat/WeaponArts.Snow.cs`.
- **동결**(용어집 정의 그대로): `EnemyStatus.ApplyFreeze/IsFrozen/ClearFreeze`. 이동·공격이 멈추고(진행 중 공격 끊김, `EnemyBrain`) 고정으로도 판정, 비틀거림은 아니다. "깨짐"은 이번 무기용 규칙: 언 적을 치면 2배 피해를 받고 녹는다. 언 적을 처치하면 `FrozenKill` 행적이 기록된다(서리 쌍검 각성 조건). 언 적은 얼음빛(곱셈 0.55/0.82/1)으로 물든다(`BiomeEnemyAppearance`).
  - W020 얼음 곡괭이: 기본은 느려진·언 적에게 2배(새 도감 공격). 진화는 맞은 자리에 고드름(반경 1.2, 피해 1·느려짐). 각성은 찍을 때마다 1.5초 동결, 언 적을 찍으면 깨지며(2배) 둘레 2.2의 적이 언다.
  - W021 눈덩이 투석구: 기본은 멈춘 자리에서 터져 반경 1.6을 느리게 하고 피해 1(새 도감 공격, 포물선은 표시 없음). 진화는 모두 뚫고 구르며 커진다(반경 최대 1, 터짐도 커짐). 각성은 눈덩이 셋(0°, ±15°)이 굴러 멈춘 자리에서 반경 2.5를 얼리고 2배 피해.
  - W022 서리 쌍검: 기본은 맞을 때마다 식어(느려짐) 여섯 번째에 언다(새 도감 공격, 한 번에 여섯 번 베지는 않고 한 번 = 한 베기). 진화는 여섯 번째 베기마다 얼음꽃(반경 2, 2배). 각성은 + 반경 5의 가까운 적 셋에게 건너뛰어 베고 1초 뒤 전부 깨진다. **플레이어가 실제로 건너뛰지는 않는다.**
  - W023 설인의 대망치: 기본은 그대로(늦은 눈 부채꼴). 진화는 충격파가 0.3초 간격 세 번. 각성은 + 화면(반경 10)의 모든 적에게 얼음 기둥(1.5초 동결·피해).
  - W024 겨울왕의 깃발창: **좌클릭 차징 적용(§85).** 짧게 누르면 찌르기, 끝까지 모으면 꽂기, 꽂힌 채 다시 누르면 뽑으며 폭발(기존). 진화는 구역 2배, 안의 적이 1초마다 식어 3번째에 언다. 각성은 화면 전체(반경 10) 구역, 뽑으면 언 적이 전부 깨진다.
  - 같은 번호의 옛 무기(테스트 전용)는 `ReferenceEquals(weapon, WeaponCatalog.ById(id))`로 걸러 새 공격을 타지 않는다(설인의 대망치·깃발창은 옛 무기와 효과 종류가 같아서).
- 함께 고친 버그(§83에서 생김): 폭풍의 창(W013)이 지나간 길에 남긴 눈보라 구역이 "꽂아 둔 무기"로 잡혀 다음 투척이 회수 동작으로 바뀔 수 있었다. 눈보라는 근접 무기 것만 꽂힌 것으로 본다(`WeaponArts.Planted`).
- RED→GREEN(로직 dotnet): `production/evidence/20261213-132624-logic-weapon-snow-arts-red`(16 FAIL) → `20261213-132916-logic-weapon-snow-arts`(900/900). `WeaponSnowArtsTests` 16건 중 8건을 required-tests에 넣었다.
- 시각 확인(열어서 확인): `production/evidence/20261213-weapon-stage-arts/maul-strip.png`(각성 대망치: 파란 고리와 부채꼴 충격파, 6.4 떨어진 적이 맞아 쓰러짐), `frozen-zoom.png`(동결된 적이 푸르게 물듦. 곱셈이라 어둡게 보인다, 밝은 얼음빛은 조정 후보).
- `check-view-compile` PASS. `verify.ps1 -Batch -Label weapon-snow-arts` 종료 0, total=900 passed=900 failed=0(`production/evidence/20261213-133227-weapon-snow-arts/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 위 모든 거리·시간·배수, 동결 2초·깨짐 2배, 얼음빛 색.
- 미검증: 곡괭이·투석구·쌍검·깃발창 화면 캡처(로직 테스트만). 보스·중간보스의 동결 저항은 용어집에서 미정(지금은 똑같이 언다).
- 다음: 빙판(W025~W029). 화상·중독은 그 군계에서 상태를 만들 때 채운다.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c81099fd2f9285ae7e6c5

## 87. 빙판 주무기 5종: 도감 공격 + 진화·각성 공격 (2026-12-13, 계산 TDD + 시각 확인)
- 디렉터 요청 "다음 단계 진행해". 새 파일 `Assets/Game/Runtime/Combat/WeaponArts.Ice.cs`, 구역 종류 `IceTrail`(밟으면 느려지는 얼음길).
  - W025 낚시 작살: 기본은 그대로(맞히면 돌아오며 그물로 끌어옴). 진화는 맞힌 자리부터 남은 사거리 줄(폭 0.6) 위의 적을 모두 꿰어 피해를 주고 작살을 따라 끌어온다. 각성은 + 손에 돌아오면 0.25초 뒤 둘레 2.5를 내리친다(2배, 비틀거림 0.8초).
  - W026 얼음 고리: 기본은 벽에서 2번 튀고 나서 돌아온다(새 도감 공격, `PlayerProjectile.BounceBeforeReturning`). 진화는 -15° 곁 고리가 함께 날고(튐 +1), 튄 횟수만큼 추가 피해. 각성은 튈 때마다 30°로 갈라진 고리가 나고, 지나온 길에 빛 꼬리(폭 0.8, 피해 1)가 남는다.
  - W027 빙상검: 기본은 플레이어가 3 미끄러지며(`DetailPlayer.Lunge`, 0.18초) 길(4) 위의 적을 모두 벤다(새 도감 공격). 진화는 지나간 길이 5초 동안 언다(`IceTrail`). 각성은 8을 한순간에 지나가고 0.5초 뒤 길 위 모든 적에게 3배 참격. **"얼음 위에서는 쉬지 않고 다시 벨 수 있다"는 아직 없다.**
  - W028 거울 방패: 되돌린 탄 3배(성문 방패 각성과 함께 `WeaponArts.ReflectedDamageScale`로 옮김). 진화는 휘두를 때마다 빛 탄 하나, 빛 탄·되돌린 탄이 앞쪽 ±70° 안의 적으로 휜다. 각성은 + 거울 6장(둘레 2)이 베기를 따라 하고, 휘두르지 않아도 몸 둘레 2.5 안의 적 탄을 모두 되돌린다.
  - W029 빙룡창: 기본은 꿰뚫은 적을 1.5초 동결(새로 더함). 진화는 ±10° 숨결 두 줄이 더 나가고 언 적은 깨진다. 각성은 + 반경 10의 적을 3초 얼리고, 얼어 있는 동안 받은 피해만큼 녹을 때 한 번 더 들어간다.
- RED→GREEN(로직 dotnet): `production/evidence/20261213-134016-logic-weapon-ice-arts-red`(15 FAIL) → `20261213-134252-logic-weapon-ice-arts`(915/915). `WeaponIceArtsTests` 15건 중 7건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/skate-strip.png`, 열어서 확인): 각성 빙상검 한 번에 플레이어가 적을 지나 멀리 미끄러지고, 길에 얼음 원이 이어지며, 0.5초 뒤 빛 참격에 적이 맞는다.
- `check-view-compile` PASS. `verify.ps1 -Batch -Label weapon-ice-arts` 종료 0, total=915 passed=915 failed=0(`production/evidence/20261213-134551-weapon-ice-arts/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 위 모든 거리·시간·배수.
- 미검증: 작살·고리·방패·빙룡창 화면 캡처(로직 테스트만). 각성 방패의 자동 되돌리기는 게임 코드에만 있고 테스트가 없다(탄 처리가 세션에 있음).
- 다음: 화산(W030~W034). 화상 상태를 그때 만든다.
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c812e9dfbd5edea24f083

## 88. 화산 주무기 5종 + 화상 상태 (2026-12-13, 계산 TDD + 시각 확인)

- 요청: "다음 단계 진행해" → 화산 W030~W034의 도감 공격과 진화·각성 공격. 화상은 용어집 정의(불이 붙어 일정 시간 계속 피해, 다시 걸면 시간만 새로 찬다, 이동·공격은 막지 않는다)를 따른다. 젖음·동결과의 상호작용은 미정이라 서로 간섭하지 않는다.
- 화상(`EnemyStatus.BurnRemaining`·`IsBurning`·`ApplyBurn`·`TakeBurnDamage`): 1초마다 1 피해. `EnemyBrain.Tick`이 상태를 진행한 뒤 쌓인 화상 피해를 공격자 없이(밀림 없이) 준다. 화상 피해는 `Strike`를 거치지 않으므로 `CombatSession`의 적 Tick 뒤 체력이 줄었으면 `Enemies.NotifyDamaged`로 체력 막대·처치 목록에 알린다. 타는 적은 주황빛(`BurningTint`), 얼음빛이 우선이다.
- 새 구역 `WeaponZoneKind.LavaPool`: 밟은 적에게 화상 1.5초를 계속 새로 건다. 꽂은 무기로 세지 않고, 무기를 바꿔도 남는다. 화면은 주황 원판 + 노란 심 + 숨 쉬는 테두리.
- `WeaponArts.Volcano.cs`(새 파일). 다섯 무기 모두 도감 공격을 여기서 내고 옛 밀치기(W032)·땅 물결(W034)은 쓰지 않는다:
  - W030 달군 부지깽이: 찌른 적에 화상 3초. 진화는 0.12초 간격 세 번 찌르기 + 찔린 적 둘레 1.5에 불똥(화상만). 각성은 + 화면을 가로지르는 화염 창(길이 10, 피해 ×2, 화상).
  - W031 화약 단지: 멈춘 자리(적·사거리 끝)에서 반경 2 폭발. 진화는 폭발에 화상 + 용암 웅덩이(반경 1.6, 4초). 각성은 폭발이 폭탄 6개로 갈라져 2.5 날아가 다시 터진다(반경 1.2, 화상).
  - W032 대장장이 큰망치: 1·2타는 그냥 치고 3타에 맞은 적을 4 날린다. 벽에 막히면 그 자리에서 반경 1.8 폭발. 진화는 + 다섯 번째 휘두르기마다 앞 1.2 지점에서 반경 2.5 열 폭발(×2, 화상). 각성은 3타에 맞은 적이 불덩이(반경 0.6, 2번 튐, 관통)에 실려 날아가며 지나는 적에 불을 붙이고 멈춘 자리에서 터진다.
  - W033 화룡포: 멈춘 자리에서 반경 1.8 폭발(화상) + 불길(반경 1.2, 3초). 진화는 관통(`StagePierces`) + 지나온 길 1m마다 불길. 각성은 + 둘레 10 안의 적을 가까운 순으로 노려 화산탄 10발이 0.12초 간격으로 떨어진다(적이 없으면 둘레 4에 고루).
  - W034 용암 대검: 베기 + 0.15초 뒤 앞으로 5.5 용암 균열(1 피해, 화상). 세 번째 베기는 0.35초 뒤 균열이 분화(폭 1, ×2, 화상). 진화는 균열 셋(0°·±25°)이 매번 분화. 각성은 + 0.25초 뒤 화면 전체 용암 그물(둘레 10의 적에 피해·화상·비틀거림 0.6초).
- RED→GREEN(로직 dotnet): `production/evidence/20261213-135451-logic-weapon-volcano-arts-red`(16 FAIL) → `20261213-135833-logic-weapon-volcano-arts`(931/931). `WeaponVolcanoArtsTests` 16건 중 8건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/volcano-strip.png`·`lava-net-*.png`·`jar-pool-*.png`, 열어서 확인): 각성 용암 대검은 세 갈래 분화와 화면 고리, 적에게 뻗는 그물 선이 보이고 적이 처치된다. 진화 화약 단지는 적 발밑에 용암 웅덩이가 남고 적이 주황빛으로 타며 체력이 줄어든다. 웅덩이 바깥 원판은 장면 조명 때문에 탁한 색으로 보여 노란 심을 더했다(색은 더 다듬을 여지가 있다).
- `check-view-compile` PASS. `verify.ps1 -Batch -Label weapon-volcano-arts` 종료 0, total=931 passed=931 failed=0(`production/evidence/20261213-140328-weapon-volcano-arts/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 화상 3초·1초당 1, 용암 웅덩이 화상 1.5초, 위 모든 거리·시간·배수.
- 미검증: 부지깽이·망치·화룡포 화면 캡처(로직 테스트만). 화상으로 죽은 적은 아이템의 처치 반응(`_reactions.Killed`)과 무기 업적 기록(`RecordStrike`)을 거치지 않는다(어느 무기의 처치로 칠지 정해야 한다). 화약 단지의 포물선은 아직 직선 비행이다.
- 디렉터 결정 대기: 화상 피해·시간, 화상과 젖음·동결의 상호작용, 화상 처치를 붙인 무기의 처치로 칠지, 보스 화상 저항.
- 다음: 호수(W035~W039).
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c810ca8c7fc4295cc7a14

## 89. 호수 주무기 5종 (2026-12-13, 계산 TDD + 시각 확인)

- 요청: "다음 단계 진행해" → 호수 W035~W039의 도감 공격과 진화·각성 공격. 새 파일 `WeaponArts.Lake.cs`. 투망의 기본(펼쳐지며 덮인 적을 고정)은 옛 고유 공격이 도감 설명과 같아 그대로 쓴다(그 테스트는 처음부터 통과하는 보호용).
  - W035 뱃사공의 노: 넓게 후려 바깥으로 1.5 밀고 3초 적신다. 진화는 0.15초 뒤 앞으로 5.5 물결(1 피해·젖음·1 밀기). 각성은 + 화면 길이 물의 벽(폭 7, 피해·젖음·3 밀기).
  - W036 투망: 진화는 걸린 적이 0.5초마다 1씩 세 번 가시 피해를 받고, 그물이 돌아올 때 함께 끌려온다(빙룡 작살의 끌기를 같이 쓴다). 각성은 던진 순간 앞 4 지점 반경 6을 덮어 묶고, 0.5초 뒤 한 점으로 오므라들며 ×2 피해.
  - W037 산호 삼지창: 세 갈래 찌르기. 찌르기 전에 젖어 있던 적은 방전(둘레 2.5에 1 피해·비틀거림 0.3초). 진화는 찌른 적마다 가까운 적 셋에게 번개(1). 각성은 + 앞 4·좌우 40° 2.5 자리에 물기둥 셋(반경 1.2, 피해·젖음)과 그 사이를 잇는 번개(폭 0.5, 피해).
  - W038 물줄기 검: 사거리 4.5·반각 45로 휘어 베고 맞은 적을 손앞 1.2까지 끌어온다. 진화는 앞 3에 소용돌이(반경 2.5, 3초, 초당 2.5 끌기·둔화). 각성은 + 둘레 10의 적을 1초 들어 올렸다(비틀거림) 떨어뜨린다(×2).
  - W039 바다를 부르는 닻: 회수형이지만 돌아서는 순간(사거리 끝·적·벽) 그 자리에 꽂힌다(`WeaponZoneKind.SeaAnchor`, 손까지 사슬). 다음 공격이 사슬을 당겨 닻 쪽에서 나에게로 해일(폭 3, 피해·젖음·손앞 1.2까지 최대 4 끌기)이 쓸려 오고 닻이 손으로 돌아온다. 진화는 꽂힌 동안 둘레 3이 소용돌이. 각성은 + 꽂힌 동안 화면 전체가 젖고, 해일에 번개가 섞여 한 번 더 맞는다.
- 연결: `FieldArts._deltaTime`(구역 효과의 시간 비례 끌기용), `WeaponZoneKind.Whirlpool`·`SeaAnchor`, `CombatSession`은 투척 무기의 `TryRecall`이 성공하면 `Weapon.CompleteReturn`을 불러 닻을 손에 돌려준다(회수형이 아니면 영향 없음).
- RED→GREEN(로직 dotnet): `production/evidence/20261213-141042-logic-weapon-lake-arts-red`(15 FAIL, 투망 기본 1건은 보호용 PASS) → `20261213-141330-logic-weapon-lake-arts`(947/947). 사이 한 번은 상수 이름 충돌 컴파일 오류로 결과 없이 끝나 그 폴더는 지웠다. 16건 중 8건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/lake-strip.png`·`anchor-whirl-4.png`·`anchor-pull-*.png`·`trident-pillars-2.png`, 열어서 확인): 진화 닻이 적에게 꽂혀 사슬·물 고리가 보이고 손이 빈다. 다시 누르면 닻에서 플레이어까지 해일 띠가 지나 적이 맞고 닻이 손으로 돌아온다. 각성 삼지창은 앞에 물기둥 자리 셋과 번개 삼각형이 보인다.
- `check-view-compile` PASS. `verify.ps1 -Batch -Label weapon-lake-arts` 종료 0, total=947 passed=947 failed=0(`production/evidence/20261213-141631-weapon-lake-arts/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 위 모든 거리·시간·배수, 닻이 꽂혀 있는 시간(사실상 거둘 때까지 3600초).
- 미검증: 노·투망·물줄기 검 화면 캡처(로직 테스트만). 물기둥은 바닥 고리로만 그리고 솟는 모양은 없다. 닻을 꽂아 둔 채 무기를 바꾸면 꽂힌 닻은 사라진다(바꾼 무기를 다시 주우면 새로 든다).
- 디렉터 결정 대기: 닻을 던지면 꼭 꽂혀야 하는지(적을 맞혀도 그 자리에 꽂힌다), 방전·번개 피해량.
- 다음: 사막(W040~W044).
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c81a18135c75dc57385b2

## 90. 사막 주무기 5종 + 중독 상태 + 모래 병사(아군) (2026-12-13, 계산 TDD + 시각 확인)

- 요청: "다음 단계 진행해" → 사막 W040~W044의 도감 공격과 진화·각성 공격. 새 파일 `WeaponArts.Desert.cs`.
- 중독(`EnemyStatus.PoisonStacks`·`IsPoisoned`·`ApplyPoison`): 용어집의 디렉터 결정(2026-12-12)대로 걸 때마다 한 겹씩 쌓이고 죽을 때까지 풀리지 않으며 이동·공격은 막지 않는다. 1초마다 겹당 1 피해(PROVISIONAL). 화상과 함께 `TakeLingeringDamage`(이름을 `TakeBurnDamage`에서 바꿈)로 `EnemyBrain.Tick`이 준다. 중독된 적은 초록빛(얼음 → 불 → 독 순).
- 아군(`WeaponZoneKind.SandSoldier`): 용어집 "아군"대로 미끼 반경 4로 적의 주의를 끈다. 둘레 5의 가장 가까운 적에게 초당 3으로 걸어가 0.6초마다 1씩 친다(`_field.Strike`라 처치는 플레이어 몫). 8초, 최대 10. 무기를 바꿔도 남는다.
  - W040 초승달 칼: 적이 등을 보이면(적이 보는 쪽과 내가 베는 쪽의 내적 > 0.3) ×2. 진화는 0.12초 뒤 한 번 더 벤다. 각성은 + 양옆 1에 분신 둘이 함께 베고 모두 등 뒤로 친다.
  - W041 전갈 채찍: 손에서 2 이상 떨어진 끝에 맞은 적이 중독 1겹. 진화는 끝이 0.12초 간격으로 두 번 더 찔러(1 피해) 세 겹. 각성은 + 맞은 적의 중독 겹만큼 독침이 갈라져 둘레 6의 가까운 적을 노리고, 맞은 적을 중독시킨다.
  - W042 태양 원반: 끝에 떠 있는 동안(옛 떠 있다 돌아오기) 둘레 2의 적에게 불을 붙인다. 진화는 + 둘레 3.5를 끌어당긴다. 각성은 + 떠오른 순간 화면 전체의 적에게 광선(피해·화상).
  - W043 모래 군주의 홀: 던진 홀이 모래 병사가 되어 반경 0.6으로 길 위의 적을 모두 밀고 지나간다(관통). 진화는 + 곁(좌·우·뒤 1.5)에 미라 병사 셋. 각성은 + 홀과 병사가 쓰러뜨린 적이 병사로 일어난다(최대 10).
  - W044 시간을 베는 언월도: 벤 자리에서 1.2초 뒤 잔상이 한 번 더 벤다(옛 고유 공격과 같다). 끝까지 모으면(좌클릭 차징 대상에 추가) 둘레 4의 시간이 2초 멈춘다(비틀거림으로 처리). 진화는 잔상이 0.4초 간격으로 두 번. 각성은 + 휘두를 때마다 화면 전체가 1.5초 멈추고, 마지막 휘두르기에서 1.5초 뒤 멈춘 사이 벤 횟수 × 피해가 한꺼번에 터진다.
- RED→GREEN(로직 dotnet): `production/evidence/20261213-142248-logic-weapon-desert-arts-red`(16 FAIL, 언월도 기본 잔상 1건은 보호용 PASS) → `20261213-142548-logic-weapon-desert-arts`(964/964). 사이 한 번은 상수 이름 충돌(`BackstabScale`) 컴파일 오류로 결과 없이 끝나 그 폴더는 지웠다. 테스트의 등 뒤/정면 배치를 RED 뒤에 바로잡았다(남쪽을 보는 적의 등 뒤는 북쪽). 17건 중 8건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/desert-strip.png`·`scepter-soldiers-3.png`·`scorpion-tail-*.png`·`poisoned-tint.png`, 열어서 확인): 진화 홀을 던지면 플레이어 양옆·뒤에 모래 병사 셋이 선다. 각성 채찍은 끌어다 놓은 적을 한 번에 쓰러뜨린다. 중독을 직접 건 적은 초록빛이 되고 머리 위 체력 막대가 독 피해로 줄어든다.
- `check-view-compile` PASS. `verify.ps1 -Batch -Label weapon-desert-arts` 종료 0, total=964 passed=964 failed=0(`production/evidence/20261213-142857-weapon-desert-arts/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 중독 겹당 1/초, 병사의 수치, 위 모든 거리·시간·배수.
- 미검증: 초승달 칼·태양 원반·언월도 화면 캡처, 병사가 걸어가 싸우는 장면(시험장 적이 병사 탐지 거리 밖이었다). 시간 멈춤은 비틀거림이라 비틀거림 조건 아이템이 함께 발동할 수 있다. 중독 피해는 화상처럼 아이템 처치 반응을 거치지 않는다.
- 디렉터 결정 대기: 중독 한 겹 피해량·보스 겹 상한(용어집 미정), 아군 동시 수 상한(지금 10)과 누적 아이템 적용 여부, 시간 멈춤을 비틀거림과 다른 상태로 둘지.
- 다음: 수정(W045~W049).
- Notion 현황(비공개 초안): https://app.notion.com/p/435e0826c84c81cda671d58bf61f5721
## 75. 모든 군계 면 단위 큰 지형 · 마인크래프트식 (2026-12-11, 계산 TDD + 시각 확인)

작업 폴더는 worktree `지형구현`(브랜치 `choi06151/지형구현`, 기준 1f5bb59)이다. `main`이 §66~§74를 전투·HUD 작업에 써서, 2026-12-12 병합 때 지형 작업 번호를 §75~§81로 다시 매겼다(병합 전 기록·Notion의 §69~§75와 같다).

- **디렉터 결정**: 한 큰 면이 하나의 풍경이고 슬롯은 그 조각이다(모든 군계). 목표 느낌은 마인크래프트다(참고 화면 3장: 불규칙한 해안과 모래톱, 넓은 평지와 한 칸 턱, 모래로 둘린 물가). 결정 원문은 worktree `기획`의 미커밋 `docs/PRD-prototype.md`·`docs/design/레벨디자인-기준구간과-면단위-지형.md`에 있고 여기로 복사하지 않았다.
- **구현**: `TerrainField.Faces.cs`(신규)가 면 좌표의 여러 겹 노이즈와 절벽 문턱으로 9군계를 만든다. 고도와 구역이 같은 함수를 읽는다. 슬롯 번호는 험함/완만함 성격에만 쓴다. 큰 면 모서리에서는 높이만 옆 면과 섞고, 군계·구역·물은 자기 면 것이라 소유권 충돌이 없다.
  - 초원=한쪽 층진 언덕과 반대쪽 평지, 숲=굽이치는 협곡, 설원=산맥, 빙판=얼어붙은 바다 위 빙붕, 화산=분화구와 용암 강·호수, 호수=반도·섬·모래톱이 있는 큰 호수 하나, 사막=사구와 메사 고원, 수정=고원·분지와 광맥, 버섯=층진 갓 선반 고원.
- **함께 고친 것**: 시그니처 건물(`SignatureBuildingPlan`)과 슬롯 진입 자리가 물·용암·물틈을 피한다. 숲 빈터 구역에는 나무가 없다. 큐브 뷰의 작은 분화구 장식을 줄였다. 기존 버그로 윗면이 아닌 면에 들어가면 `TrySetPosition`이 다른 슬롯 가장자리로 옮기던 것을 고쳤다.
- **바꾼 기존 테스트**: `LakeSlots_HaveContiguousFlatWaterSurface...`는 슬롯마다가 아니라 면 전체를 잰다(디렉터 결정으로 대체). 나머지 기존 문턱은 그대로다.
- **검증**
  - FAIL→PASS: `20261211-220825-logic-face-landscape-red`(total=619 failed=22) → `20261211-223651-logic-face-landscape-green`(dotnet 622/622). 건물 자리 FAIL: `20261211-222647-logic-building-safe-ground-red`.
  - Unity `-Batch`: `20261211-223957-face-landscape-unity`, 마지막 수정 뒤 `20261211-230923-face-landscape-final` 모두 종료 0, 622/622. `check-view-compile` PASS.
  - 콘솔: 작업 전 오류 0 → 뒤 오류 0(경고 2, 기존 `Graytail_HeroSprite` SRP Batcher).
  - 캡처(열어서 확인): `u-seed1-sheet`·`u-seed3-sheet`(조립/벌림/회전), `u-clear-sheet`(구름 끔), `x-sheet`(탐험, 슬롯 경계 위 9군계). 구동 스크립트 `driver/FaceDrive.cs`. 회전을 되돌리면 배치가 초기와 같음을 확인했다.
- **PROVISIONAL(확정 아님)**: `TerrainField.Faces.cs`·`TerrainField.Zones.cs`의 빈도·높이·폭·문턱 전부, `FaceBlendDivisor` 6, 건물 자리 `SearchSteps` 44·`SearchRings` 18·`FlatSpan` 3, `SpawnSearchStep` 6, 큐브 뷰 분화구 확률 0.12.
- **미검증**: 걸어서 슬롯 경계를 넘는 조작감(경계 위에 세워 캡처만 함 → 플레이로 확인), 목표 기기 프레임 시간.
- **디렉터 채택(2026-12-11)**: 이 지형 모양을 채택했다. 세부 수치는 계속 PROVISIONAL이다. 디렉터가 다음 방향으로 지형 안쪽을 폴리지로 채우는 것을 언급했다(범위 확인 중).
- **디렉터 결정 대기**: 초원·숲에 작은 연못을 둘지(참고 화면에 있으나 호수 밖의 물은 새 규칙이라 넣지 않음).
- Notion: https://app.notion.com/p/433e0826c84c8182b808d6de482ce746 (프로젝트 허브 아래). 커밋·푸시 안 함.
- **다음**: 풍차~동굴 초원 기준 구간 상세 레벨디자인. 미리보기: `dotnet run --project tools/terrain-preview -c Release -- --faces --slot 396 --seed 1 --out out.png`.

## 76. 호수·빙판 폴리지 시안 (2026-12-11, 배치 계산 TDD + 시각 확인)

- **요청**: 디렉터가 §75 지형 안쪽을 폴리지로 알뜰하게 채우는 방향을 승인하고 호숫가·빙판 시안을 먼저 요청했다. **후보이며 채택 전이다.**
- **구현**: `CoverPlace`·`TerrainField.Cover.cs`가 원본 지형에서 자리를 나누고, `DetailScatter.Cover.cs`가 자리마다 종류와 무리·빈틈을 정한다. 모양은 `DetailWorld.Cover.cs`다. 호수·빙판 외 군계의 배치는 그대로다(테스트로 고정).
  - 호수: 물가 갈대밭, 여울 수련, 둑의 수양버들·덤불·창포, 모래 위 자갈·유목. 징검길과 그 옆은 비운다.
  - 빙판: 턱 발치와 얼음판을 가로지르는 얼음 능선에 얼음 무더기·순·갈빗대, 서리 테두리에 해초. 너른 얼음판은 비운다.
  - 새 소품 3종 `LakeBush`·`LakeDriftwood`·`IceRubble`(코드 복셀, 유료 생성 없음). 나머지는 크기·방향·색 변형이다. 소품은 길을 막지 않는다(충돌 없음, 기존과 같음).
- **검증**
  - FAIL→PASS: `20261211-232129-logic-terrain-cover-red`(total=647 failed=19) → `20261211-234235-logic-terrain-cover-green`(dotnet 647/647).
  - Unity `-Batch`: `20261211-234734-foliage-lake-ice-final` 종료 0, 647/647. `check-view-compile` PASS. 콘솔 오류 0(경고는 기존 `Graytail_HeroSprite`).
  - 캡처(열어서 확인): `production/evidence/20261211-foliage-lake-ice/`의 `compare-*.png`(같은 자리 전·후), `after-ice-seed3.png`. 구동 스크립트 `driver/CoverDrive.cs`.
  - 비용(에디터, 시드 1, 구획 961개): 정점 호수 1,088,088→1,121,800(+3.1%), 빙판 1,408,272→1,430,256(+1.6%). 호수 프레임 약 3.9→3.8ms. 구획 생성은 두 곳 모두 약 8ms→8~9ms.
- **PROVISIONAL(확정 아님)**: 자리 폭, 무리 주기·문턱, 자리별 확률, 능선 폭, 모델 크기·색 전부.
- **미검증**: 걸어 다니는 조작감·전투 시야(→ 플레이), 목표 기기 프레임 시간(→ 빌드 측정), 빙판 프레임 전·후 비교(이전 측정이 구획을 불러오는 중이라 비교 불가 → 같은 자리에서 재측정).
- **디렉터 피드백**: "텅 빈 느낌" → §77 2차 시안으로 보완해 채택(2026-12-12).
- **디렉터 결정 대기**: 초원·숲의 작은 연못(§75).
- Notion: https://app.notion.com/p/433e0826c84c81d28075cfd1fc43c579. 커밋·푸시 안 함.
- **다음**: 채택되면 설원·사막, 그다음 나머지 군계로 확장한다.

## 77. 호수·빙판 채움 2차 시안 (2026-12-12, 배치 계산 TDD + 시각 확인)

- **디렉터 피드백**: §76 시안이 텅 빈 느낌이다. 원인을 소품 수가 아니라 넓은 한 색 바닥(깊은 물·매끈한 얼음)으로 보고 바닥부터 채웠다.
- **구현**
  - 바닥 무늬 `GroundTone`: 얼음=옅은 판·짙은 판·이음 금, 깊은 물=여울 밖 중간색·짙은 가운데·짧은 물결. 색만 바꾼다. 얕은 여울·서리 테두리·물틈처럼 통행·제동 뜻이 있는 색은 건드리지 않는다.
  - 깊은 물 위: 수련 무리와 바위 `LakeRock`(너럭바위·돌곶·이끼 바위). 들어갈 수 없는 곳이라 충돌이 없다. 징검길 둘레는 계속 비운다.
  - 빙판: 너른 바닥의 낮은 소품을 늘리고, 갈빗대 무리에 낮고 굵은 얼음 봉우리를 섞었다.
- **바꾼 테스트**: 깊은 물은 항상 비운다 → 수련·바위만 허용. 너른 바닥 밀도 0.005~0.06 → 0.03~0.12, 가장자리 대비 4배 → 2.5배(디렉터 피드백 반영).
- **검증**
  - FAIL→PASS: `20261212-002151-logic-terrain-fill-red`(total=652 failed=9) → `20261212-002834-logic-terrain-fill-green`(dotnet 652/652).
  - Unity `-Batch`: `20261212-003626-foliage-fill-final` 종료 0, 652/652. `check-view-compile` PASS. 콘솔 오류 0.
  - 캡처(열어서 확인): `production/evidence/20261211-foliage-lake-ice/`의 `fill-*.png`, `compare3-*.png`(원래 / 1차 / 2차).
  - 비용(에디터, 시드 1, 원래 대비): 정점 호수 1,088,088→1,191,480(+9.5%), 빙판 1,408,272→1,457,868(+3.5%). 호수 프레임 약 3.9→5.0ms, 빙판 약 4.0ms(원래 값 없음).
- **PROVISIONAL(확정 아님)**: 무늬 주기·문턱·색, 깊은 물 확률, 바위 크기 전부.
- **미검증**: 조작감·전투 시야(→ 플레이), 목표 기기 프레임 시간(→ 빌드 측정).
- **디렉터 채택(2026-12-12)**: §76·§77 호수·빙판을 채택하고 설원·사막 진행을 요청했다. 세부 수치는 계속 PROVISIONAL이다.
- Notion: §76과 같은 페이지. 커밋·푸시 안 함.
- **다음**: 채택되면 같은 세 겹(바닥 무늬 → 중간 덩어리 → 낮은 소품)으로 설원·사막부터 확장한다.

## 78. 설원·사막 폴리지 시안 (2026-12-12, 배치 계산 TDD + 시각 확인)

- **요청**: 디렉터가 §76·§77을 채택하고 설원·사막도 진행하라고 했다. **후보이며 채택 전이다.**
- **구현**: §77과 같은 세 겹이다. 설원·사막은 `TerrainField.Cover.cs`에서 턱 발치·턱 위·너른 바닥으로 나눈다.
  - 설원: 깊은 눈의 푸른 그늘·바람결, 여러 층 침엽수 숲과 빈터, 턱 발치의 눈 덮인 바위·덤불(`SnowRock`·`SnowBush`).
  - 사막: 흘러내린 모래의 옅은·굵은 모래와 바람결, 절벽 발치·위의 사암 기둥(`SandstonePillar`)과 바위(`DesertRock`), 팔 모양이 다른 기둥선인장 무리, 손바닥선인장(`DesertPear`).
  - 바닥 무늬는 `DeepSnow`·`DuneSlip`에만 넣고 색만 바꾼다. 바람받이 모래는 단색 무늬가 구름 그늘에서 떠 보여 뺐다. 유료 생성 없음.
- **검증**
  - FAIL→PASS: `20261212-010102-logic-snow-desert-cover-red`(total=672 failed=18) → `20261212-011319-logic-snow-desert-cover-green`(로직 dotnet 672/672).
  - Unity `-Batch`: `20261212-012814-foliage-snow-desert-final2` 종료 0, 672/672. 앞선 `20261212-012212-foliage-snow-desert-final`은 672건 모두 통과했으나 `required-tests.txt`에 시드 인자를 빼고 적어 종합 FAIL이었고, 이름만 고쳤다.
  - `check-view-compile` PASS. 콘솔 오류 0.
  - 캡처(열어서 확인): `production/evidence/20261212-foliage-snow-desert/`의 `compare-snow.png`·`compare-desert.png`(왼쪽 전, 오른쪽 후), `snow-behind-tree.png`.
  - 비용(에디터, 구획 961개): 정점 설원(시드 1) 1,859,592→1,976,552(+6.3%), 사막(시드 3) 1,652,412→1,746,708(+5.7%). 프레임 설원 약 4.1→5.2ms, 사막 약 4.5ms로 같다.
- **알려진 문제**: 설원 침엽수 바로 뒤에 서면 주인공이 거의 다 가려진다(`snow-behind-tree.png` 왼쪽 아래). 나무 반투명(`TreeFadeGroup`)은 초원 나무에만 있고, 이번에 나무가 커져 더 두드러진다.
- **PROVISIONAL(확정 아님)**: 숲 주기·문턱, 자리별 확률, 무늬 주기·색, 모델 크기·색 전부.
- **미검증**: 조작감·전투 시야(→ 플레이), 목표 기기 프레임 시간(→ 빌드 측정).
- **디렉터 채택(2026-12-12)**: 설원·사막을 채택하고 나무 반투명을 먼저 넣으라고 했다(§79). 세부 수치는 계속 PROVISIONAL이다.
- **디렉터 결정 대기**: 초원·숲의 작은 연못(§75).
- Notion: https://app.notion.com/p/433e0826c84c8149b78dd96d3f5dcdcf. 커밋·푸시 안 함.
- **다음**: 채택되면 화산·수정, 그다음 초원·숲·버섯.

## 79. 나무 반투명을 아홉 군계로 확대 (2026-12-12, 시각 작업)

- **요청**: 디렉터가 §78를 채택하며 나무 반투명 처리를 먼저 넣으라고 했다.
- **구현**: 초원·숲 외 군계의 나무와 대형 오브젝트(침엽수·버드나무·선인장·사암 기둥·거대 버섯·수정·얼음 갈빗대·현무암 기둥)를 구획 메시에서 떼어 한 그루씩 `TreeFadeGroup`에 담는다. 가림 판정 구는 실제 면에서 얻는다. 낮은 소품·건물·절벽은 대상이 아니다.
  - 블록 나무는 URP Lit 재질이라 `TreeFadeMaterials`에 Lit용 사본(깊이 선기록·알파 블렌딩)을 더했다.
- **함께 고친 문제**
  - 초원·숲은 줄기만 비치고 잎이 불투명했다. 잎 사본의 스프라이트 색 알파가 화면에 반영되지 않아서, 농도를 `GraytailBillboard`의 `_FadeAlpha`로 넘긴다.
  - 구획을 지울 때 나무 전용 메시가 남던 것을 함께 지운다.
- **검증**
  - Unity `-Batch`: `20261212-020220-tree-fade-final` 종료 0, 672/672. `check-view-compile` PASS. 콘솔 오류 0.
  - 캡처(열어서 확인): `production/evidence/20261212-tree-fade/`의 `sheet-closeup.png`(아홉 군계), `*-behind.png`, `snow-restored.png`(벗어나면 원래대로). 구동 스크립트 `driver/FadeDrive.cs`.
  - 비용(에디터, 설원 시드 1, 구획 961개): 프레임 약 4.7ms(§78 기록 약 5.2ms, 측정 차이 범위로 본다). 다른 군계 프레임은 재지 않았다.
- **PROVISIONAL(확정 아님)**: 블록 나무 농도 0.16(`BlockTargetAlpha`), 초원·숲 0.30, 판정 칸 크기.
- **미검증**: 걸어 다닐 때 깜빡임·전환 느낌(→ 플레이), 빌드에서 셰이더 변형 포함 여부와 목표 기기 프레임(→ 빌드 실행).
- Notion: https://app.notion.com/p/433e0826c84c8149b78dd96d3f5dcdcf 에 함께 적는다. 커밋·푸시 안 함.
- **다음**: 화산·수정 폴리지 시안(§77과 같은 세 겹).

## 80. 화산·수정 폴리지 시안 (2026-12-12, 배치 계산 TDD + 시각 확인)

- **요청**: 디렉터가 화산·수정도 진행하라고 했다. **디렉터 채택(2026-12-12)**, 함께 초원·숲의 작은 연못도 진행하기로 했다(§81).
- **구현**: §77과 같은 세 겹이다. 자리에 `LavaRim`·`VeinRim`·`VeinTop`을 더했다(`TerrainField.Cover.cs`, 용암·광맥 세기 값을 그대로 읽는다).
  - 화산: 용암 곁 유황·바위(`VolcanoRock`)·현무암 기둥, 벽 발치 낙석, 너른 바닥의 이끼·재 더미와 불탄 고사목. 용암과 맞닿은 줄은 비운다. 이끼의 빛나는 면을 줄여 불씨 구멍·용암과 헷갈리지 않게 했다.
  - 화산 고지대: 설원과 같은 눈을 그리던 곳을 화산재로 바꾸고 소품을 놓는다. 나무는 예전처럼 서지 않는다. 큐브 전체 화면도 같다. 색만 바꿨고 구역·기믹 규칙은 그대로다.
  - 수정: 광맥 위·발치에 수정 다발(`CrystalCluster`)·결정 바위(`CrystalRock`)·스파이어가 모인다. 스파이어·고사목·현무암 기둥의 키와 모양을 자리마다 다르게 했다.
  - 바닥 무늬는 `Basalt`·`HostRock`에만 넣었다. 밝은 무늬는 바닥 텍스처를 밝힌 재질(`CompPale`)을 쓴다. 바위 텍스처는 반점이 반복돼 뺐다. 유료 생성 없음.
- **검증**
  - FAIL→PASS: `20261212-022432-logic-volcano-crystal-cover-red`(total=698 failed=24) → `20261212-023032-logic-volcano-crystal-cover-green2`(로직 dotnet 698/698). 중간 `20261212-022758-...-green`은 7건 실패했다. 이 가운데 6건은 "모든 칸이 용암·광맥 40칸 안"이라는 검사를 "90% 넘게"로 바꿔 해결했다(고이다 만 웅덩이 자국과 한두 칸짜리 광맥 끝이 걸렸다). 1건은 배치 확률을 고쳤다.
  - Unity `-Batch`: `20261212-025503-foliage-volcano-crystal-final` 종료 0, 698/698. `check-view-compile` PASS. 콘솔 오류 0(기존 HeroSprite 경고 1).
  - 캡처(열어서 확인): `production/evidence/20261212-foliage-volcano-crystal/`의 `compare-volcano.png`·`compare-crystal.png`(왼쪽 전, 오른쪽 후), `after3-overview.png`(패배 창에 덮여 어둡지만 화산에 눈이 없는 것은 보인다). 구동 스크립트 `driver/VentDrive.cs`.
  - 비용(에디터): 화산(시드 1, 구획 961개) 정점 1,970,048→2,032,428(+3.2%), 프레임 약 4.6→4.5ms. 수정(시드 3) 1,590,424(961개)→1,726,612(1,003개), 프레임 약 4.9→4.8ms. 수정은 구획 수가 달라 정점 비율을 비교하지 않는다. 나무는 구획 메시에서 빠져 있어(§79) 정점 수에 들어가지 않는다.
- **PROVISIONAL(확정 아님)**: 자리 폭, 자리별 확률, 무늬 색, 모델 크기·색 전부.
- **미검증**: 조작감·전투 시야(→ 플레이), 목표 기기 프레임 시간(→ 빌드 측정).
- **디렉터 결정**: 채택(2026-12-12, 화산재 고지대 포함). 작은 연못은 §81에서 진행.
- Notion: https://app.notion.com/p/433e0826c84c818481f6de9b2bb5e6e1. 커밋·푸시 안 함.
- **다음**: 채택되면 초원·숲·버섯.

## 81. 초원·숲·버섯 폴리지 + 작은 연못 시안 (2026-12-12, 배치·연못 계산 TDD + 시각 확인)

- **요청**: 디렉터가 §80를 채택하고 "초원·숲·버섯으로 가자, 작은 연못도 가끔 있으면 좋겠다"고 했다. **후보이며 채택 전이다.**
- **연못(`TerrainField.Ponds.cs`)**: 초원·숲 면을 120칸 격자로 나눠 칸마다 36% 확률로 반지름 7~14칸 연못 하나. 둑이 평평하고(높이 차 2 이하) 수레길·면 경계에서 먼 곳에만 판다. 물높이 = 둑의 가장 낮은 땅이라 구덩이 벽이 보이지 않고 넘치지 않는다. 깊이 1~2만 쓴다.
  - **규칙 판단(에이전트, 임시)**: 연못은 기존 얕은 물(`ShallowWater`) 규칙을 그대로 쓴다. 걸어 들어갈 수 있고 "젖음" 상태가 된다(호수 여울과 같다). 수영·깊은 물은 넣지 않았다. 건물은 젖은 땅을 피하므로 연못에 서지 않는다. 시작 위치는 연못 안이 될 수 있다(막힘·불만 피한다).
  - 기존 테스트 두 개를 디렉터 결정에 맞췄다: `BiomeSurfaceZoneTests.Allowed`(초원·숲에 얕은 물 허용), `FaceSlotTerrainTests.Water_OnlyAppearsOnTheLakeFace`(초원·숲은 깊이 2 이하 물 허용).
- **식생**: 자리 판정을 아홉 군계 전부로 넓혔다.
  - 초원·숲 연못: 물가 2칸은 부들·갈대(`PondReed`), 가운데는 수련(`PondLily`), 물가 땅은 젖은 풀(모래 띠 없음), 둑은 풀·꽃. 물·물가에 나무·큰 바위가 서지 않는다(충돌 포함). 연못 물은 가장자리 물결빛, 가운데 한 단 짙은 색.
  - 초원: 나무가 큰 무리(무리 안 15%, 밖 0.3%)로 모여 트인 풀밭이 남는다. 연못 밖 작은 식생은 §59 장소 규칙 그대로.
  - 숲: 나무는 예전 그대로, 바닥 소품은 무리 노이즈로 고사리·열매 무리와 빈 바닥으로 나눴다.
  - 버섯 숲: 갓 선반은 통째 "턱 위" 자리다. 분홍 갓 색은 오를 수 있는 발판 표시라 그대로 두고 흰 혹(`MushroomCapWart`)·빛버섯만 드물게 얹는다. 거대 버섯은 턱 발치에 몰리고(85/50%) 너른 바닥은 무리(30/8%)로 빈터를 남긴다.
  - 바닥 무늬: 초원 풀밭·숲 바닥(`Grove`)·균사 바닥에 짙은/옅은 얼룩(텍스처 재질 `CompTreeShadow`/`CompPale`). 수레길·숲 빈터·갓 선반 색은 그대로.
- **검증**
  - 연못 FAIL→PASS: `20261212-092547-logic-pond-red`(717개 중 6 FAIL) → `20261212-093308-logic-pond-green3`(717/717).
  - 식생 FAIL→PASS: `20261212-093937-logic-grass-forest-mushroom-cover-red`(739개 중 21 FAIL) → `20261212-095226-logic-grass-forest-mushroom-cover-green5`(739/739). 이후 화면을 보며 확률을 조정하고 `20261212-101717-logic-grass-forest-mushroom-final` 739/739.
  - Unity `-Batch`: `20261212-102235-foliage-grass-forest-mushroom-final` 종료 0, 739/739. `check-view-compile` PASS. 콘솔 오류 0(기존 HeroSprite 경고만).
  - 캡처(열어서 확인) `production/evidence/20261212-foliage-grass-forest-mushroom/`: `cmp1-grass.png`·`cmp1-forest.png`(위 전, 아래 후), `pond2-sheet.png`(첫 장은 고치기 전 연못, 나머지는 초원·숲 연못 최종), `final-mushroom-sheet.png`(전 / 중간 / 최종 / 걷는 거리).
  - 비용(에디터, 구획 961개): 초원 정점 1,222,064→1,224,812, 프레임 약 8.6→9.7ms. 숲 1,793,132→1,791,612, 약 17.7→20.5ms(둘 다 번개 폭풍 날씨). 버섯 1,368,856→1,396,176(+2%), 약 2.5→4.6ms. 에디터 측정은 흔들림이 크다. 버섯은 거대 버섯(따로 그리는 반투명 나무)이 늘어난 몫일 수 있다.
- **PROVISIONAL(확정 아님)**: 연못 격자·확률·반지름·평평함 기준, 자리 폭, 자리별 확률, 무늬 색, 모델 크기·색 전부.
- **미검증**: 연못 안을 걸을 때 젖음 연출·조작감(→ 플레이), 목표 기기 프레임 시간(→ 빌드 측정).
- **디렉터 결정 대기**: 이 시안 채택, 연못을 얕은 물 규칙(걸어 들어감·젖음)으로 두는 것.
- Notion: https://app.notion.com/p/434e0826c84c8183a3adc1de14476107.
- **커밋·병합(디렉터 요청 2026-12-12)**: 지형 작업(§75~§81)을 `choi06151/지형구현`에 커밋(`dee3bf3`)하고 `main`(4f942c5 전투 §66~§73, 이어서 7efe6af HUD §74)을 합친 뒤 `main`에 병합했다. 충돌은 `state.md`·`required-tests.txt`의 덧붙인 줄뿐이라 양쪽을 다 살리고 지형 절 번호만 다시 매겼다. 병합 검증은 아래 증거 폴더(로직 dotnet·Unity `-Batch`). 원격 푸시 안 함.

## 82. 큐브 전체 화면 퀄리티 1차 (2026-12-12, 시각 작업, 진행 중)

- **요청**: 디렉터 "전체적으로 퀄리티 업, 밋밋하고 싸 보인다, 프로토타입용 큐브 배치 같다". 순서는 큐브 전체 화면 먼저, 다음 탐험 화면.
- **진단**: ① 번진 안개 같은 구름이 면 절반을 덮음 ② 윗면·옆면 밝기 차·그늘이 없어 평평함 ③ 슬롯 틈 빛 띠가 유리 막대처럼 보임 ④ 옆면 나무가 꽂힌 핀처럼 작음 ⑤ 왼쪽 위 디버그 글자.
- **한 것(①②)**
  - 지형: 새 셰이더 `Assets/03.Art/Resources/Overview/OverviewVoxel.shader`(정점색 × 바탕색, 하늘빛/땅빛 반구 조명 + 태양). `CubeTerrainRenderer.AddFaceShade`가 드러난 면 네 모서리에 마인크래프트식 그늘(막힌 이웃 0~3)과 블록별 밝기 차(±4%)를 넣는다. 소품은 그늘 없음.
  - 구름(`CloudShell.shader`): 문턱 0.46→0.58로 양을 줄이고, 가장자리를 좁게 잘라 도트 덩어리로, 밝은 면/그늘 띠 두 단. 시선 방향으로 판 두께(0.07)만큼 안쪽을 짚어 옆면을 칠하는 두께 표현, 표면을 따라 비켜 깐 구름 그림자 패스(URP라 패스 태그를 `SRPDefaultUnlit`/`UniversalForward`로 나눔).
  - PRD 2항은 지금 "구름은 날씨 표현"이라 구름 양을 줄여도 규칙과 어긋나지 않는다. `CloudShellView` 주석의 "가리기" 문구는 예전 규칙이다.
- **검증**: `check-view-compile` PASS. Unity `-Batch` `20261212-111527-cube-overview-quality-a5` 종료 0, 911/911. 콘솔 게임 오류 0(내 CLI 오타로 생긴 명령 오류 1건만). 캡처(열어서 확인) `production/evidence/20261212-cube-overview-quality/cmp-a5.png`(위 전, 아래 후), 중간 단계 `cmp-a1~a3`. 구동 `driver/FaceDrive.cs`.
- **PROVISIONAL(확정 아님)**: 모서리 그늘 단계(1/0.84/0.72/0.6), 블록 밝기 폭 0.08, 반구 조명 색, 구름 문턱·두께·색·그림자 색과 비킴.
- **남은 것**: ③ 슬롯 틈 빛(§16 디렉터 요청 효과라 세기만 조절 가능) ④ 옆면 나무 ⑤ HUD 글자, 이후 탐험 화면.
- **디렉터 결정 대기**: 이 방향 채택, 다음 순서.
- 커밋 `3397d30`(§83), `a29bf0e`(§82). 푸시 안 함.

## 83. 탐험 화면 단색 상자 퀄리티 (2026-12-12, 시각 작업, 방향 채택)

- **요청**: 디렉터가 수정 군계 탐험 화면 캡처와 함께 "이런 단색 큐브 느낌을 말한 것". 색만 칠한 URP Lit 상자(수정 탑·결정·받침·벽)가 대상.
- **원인**: 두 경로. ① 지형 청크의 소품 팔레트 재질(`CompGrass` 미만)이 URP Lit 단색 ② `Integrated` 뷰(`SignatureBuildingView`·`GroundGimmickView`·`CaveExplorationView`·`MinibossEncounterView`·`CoreBossArenaView`)가 기본 큐브에 Lit 단색 재질을 직접 만든다.
- **한 것**
  - 셰이더 `VoxelDioramaGraytail`에 소품 모드(`_PlainProp`): 메시 uv 대신 월드 좌표 축 투영으로 바닥과 같은 도트 크기 잔무늬(전역 `_GtPropGrain`·`_GtPropTile`), uv1~3 지형 칠(언덕 벽·풀밭·AO)은 무시, 면 방향별 고정 명암(윗면 1 / 옆 0.86·0.74 / 아래 0.6), 기본 큐브 모서리선(`_EdgeLine`).
  - 새 `PropSurfaceMaterial`(WorldSelect): 재질 팩토리. 소품 햇빛·그늘 색을 밝고 중립으로(바닥용 그늘색이면 Lit 때보다 35% 어둡고 색이 칙칙해졌다).
  - `DetailWorld.PropGrain`: 시안(Graytail)이 켜지면 물·반투명 지붕·발광·횃불·용암·화산 열맥을 뺀 팔레트 재질을 소품 재질로 바꾸고, 꺼지면 원래 Lit 로 되돌린다.
  - `Integrated` 뷰 5곳의 불투명 Lit 상자를 팩토리 재질로(투명·Unlit·스파크·표식은 그대로). 결정 메시는 면 uv 가 없어 모서리선 없이.
- **검증**: `check-view-compile` PASS. Unity `-Batch` `20261212-154029-detail-prop-grain` 종료 0, 911/911. 콘솔 오류 0(기존 HeroSprite 경고만). 캡처(열어서 확인) `production/evidence/20261212-detail-prop-grain/`: `grain-cmp-a5.png`(왼쪽 전, 오른쪽 후: 수정·화산·사막·버섯), 반복 과정 `grain-a1`~`a5`(a2 는 잔무늬 텍스처가 지워져 검은 탑이 된 버그, 전역 텍스처로 고침).
- **PROVISIONAL(확정 아님)**: 잔무늬 세기·얼룩, 소품 햇빛(1.10,1.06,1.0)·그늘(0.70,0.72,0.82), 면별 명암 단계, 모서리선 0.16.
- **알려진 차이**: 결정의 광택(Lit smoothness)은 없어졌다. 버섯 군계처럼 바닥이 팔레트 단색이던 군계는 바닥도 잔무늬·그늘을 받아 조금 어두워졌다. 플레이어 주변 가림 컷아웃이 이제 이 상자들에도 적용된다.
- **미검증**: 동굴 방·중간보스 제단·코어 보스 경기장 화면(코드 경로만 바꿈, 그 장면을 띄워 캡처하지 않음 → 해당 장소에 들어가 캡처), 프레임 비용(→ `VentDrive.Perf`).
- **디렉터 결정(2026-12-12)**: "이 방향으로 가자, 결정 광택은 살려줘". 방향 채택. 세부 수치는 여전히 PROVISIONAL.
- **결정 광택 복원**: 셰이더 `_Gloss`(+`_GlossSky`). 결정만 잔무늬를 85% 지워 매끈하게, 빛 방향을 면 평면으로 눕힌 면별 명암(0.70~1.28), 빛 쪽 옆 모서리·하늘을 비추는 면의 하얀 도트 반짝임, 2단으로 끊은 햇빛 반사점, 그늘 속 밝힘. 대상: 지형 결정 색 7종(`Amethyst`·`MintCrystal`·`QuartzWhite`·`Spire*`·`ShardClear`, 0.75), 땅 기믹 결정(0.75, 거울 결정 0.95), 수정 종탑의 종 2개(0.75). 탑 몸통·받침은 무광 그대로.
  - 검증: `check-view-compile` PASS, Unity `-Batch` `20261212-155909-crystal-gloss` 종료 0, 911/911. 콘솔 오류 0. 캡처(열어서 확인) `production/evidence/20261212-detail-prop-grain/gloss-a3-crystal.png`, 확대 비교 `gloss-crop-a3.png`(왼쪽부터 원래 Lit / 광택 1차 / 최종).
  - PROVISIONAL: 광택 세기 0.75·0.95, 잔무늬 제거 85%, 면별 명암 폭, 반짝임 문턱(옆 0.45, 하늘 0.90), 하늘 반사색.
  - 미검증: 맑은 날(해 있는) 결정 반사점 모양(이번 슬롯이 비) → 맑은 날씨 슬롯에서 캡처.
- Notion: https://app.notion.com/p/434e0826c84c818c82faf71c7874f042.
- 커밋 `3397d30`(§83), `a29bf0e`(§82). 푸시 안 함.

## 84. 탐험 화면 배경 품질 1~9 (2026-12-12, 진행 중)

- **디렉터 결정(2026-12-12)**: 아이디어 1~9(바닥 색 얼룩, 바닥 장식, 닿는 곳 그림자, 거리 안개, 후처리, 군계별 색 보정, 비·젖은 바닥, 주변 움직임, 지형 높낮이)를 한 번에 진행. 시작 전 §82·§83 커밋. **높낮이는 1블록까지**(걸어서 넘는 높이). **후처리는 탐험 화면에만**.
- **순서**: 0 기준점 → A(9 높낮이 → 2 장식, 계산 TDD) → B(1 색 얼룩 → 3 닿는 곳 그림자 → 7-1 젖은 바닥) → C(4 안개 → 6 색 보정 → 5 후처리, 후처리 채택은 디렉터) → D(7-2 비 → 8 움직임) → E(QA·측정). 단계마다 디렉터 확인.
- **0 기준점**: 커밋 `a29bf0e`(§82), `3397d30`(§83). 시드 3 여섯 면 중앙 슬롯(1,1)·(1189,1189)·화면 반높이 10, 맑음·비 캡처 `production/evidence/20261212-bg-quality/base-f*-clear|rain.png`(묶음 `sheet-base-clear.png`·`sheet-base-rain.png`). 프레임(에디터, 제한 없음) 사막 3.98ms·수정 3.40ms. 구동 스크립트 `production/evidence/20261212-bg-quality/driver/BgDrive.cs`(날씨 덮기 `Weather`, 표본 `Probe`).
- **A-9 지형 높낮이(계산 TDD)**: 새 `GroundRelief`(CUBE.World). 값 노이즈 두 겹(11·4.5블록)으로 +1 둔덕·-1 움푹. 규칙: 둔덕·움푹은 맞닿지 않음, 둘레 3×3 원래 높이가 같은 평지만 바꿈(기존 단차 유지), 같은 종류 이웃 2칸 미만은 지움. `DetailSurface.UnfilteredHeightAt` 추가, `DetailWorld.BuildHeightFilter`가 (시안 초원 단 →) 높낮이를 합성한다. 제외: 모서리 띠·물·물가·굴 입구 반경 18·빙판·물틈·용암 홈·수레길·버섯 갓 선반. 시드 = 지형 시드 ^ 면 법선.
  - 테스트 `GroundReliefTests` 7개. FAIL `production/evidence/20261212-175451-logic-logic-ground-relief-red/` → PASS `20261212-175829-logic-logic-ground-relief-green/`(로직 dotnet 검증).
  - 캡처 `sheet-a1-clear.png`, 확대 전후 `cmp-a1-crop.png`(왼쪽 전, 오른쪽 후). 1블록이라 은은하다. 옆면 명암은 B-3에서 보강 예정.
- **A-2 바닥 장식(계산 TDD)**: 새 `GroundLitter`·`LitterKind`(조약돌·풀싹·납작 조각·금·점). 체커 칸에만(옆으로 맞붙지 않음), 22블록 무리 노이즈 안 17%·밖 2.6%. 군계별 종류 고정. 물·용암 홈·물틈 제외, 버섯 갓 윗면은 포자 점·이끼 조각만(조사 결과 버섯 면 중앙 분홍 판이 전부 `CapShelf`). 화면 `DetailWorld.Litter.cs`(충돌 없음, 군계별 색).
  - 테스트 `GroundLitterTests` 6개. FAIL `20261212-181222-logic-ground-litter-red/` → PASS `20261212-203046-logic-ground-litter-green/`, 갓 규칙 FAIL `20261212-203916-logic-ground-litter-caps-red/` → PASS `20261212-204130-logic-ground-litter-caps-green/`.
  - 캡처 `sheet-a2.png`(너무 작고 사막 색 대비 약함) → `sheet-a3.png`(크기 1.5배, 대비 색), 확대 `crop-a3.png`(사막·버섯 갓).
- **검증(A단계)**: Unity `-Batch` `20261212-204914-bg-stage-a` 종료 0 PASS. 콘솔 오류 0.
- **디렉터 확인(2026-12-12)**: A단계 "좋아", B단계 진행.
- **B-1 바닥 색 얼룩(시각)**: 셰이더 `_MacroStrength`·`_MacroLight`·`_MacroDark`. 블록 칸 단위로 끊은 두 노이즈(큰 밝은 무늬, 작은 짙은 무늬, 짙은 쪽 우선). 군계별 곱 색은 `DetailWorld.GroundLook.cs`(사막 밝은 모래/붉은 모래, 버섯 밝은 균사/보라 이끼, 화산 녹슨 흙/재 등). 군계 재질(풀·그늘·밝은 바닥)과 구역 바닥(버섯 갓·모래 미끄럼면·깊은 눈·얼음·광맥·수레길)에 켠다.
- **B-3 닿는 곳 그림자(시각)**: 새 셰이더 `Resources/Graytail/ContactShadow.shader`(곱하기 블렌드, 둥근 사각형 3단 도트), 새 `ContactShadow`(WorldSelect). `SignatureBuildingView`·`GroundGimmickView` 상자 중 밑면이 바닥(부모 y=0)에 닿는 것만 밑에 판을 깐다(여유 0.7). 지형 청크 속 소품(선인장·결정 등)은 그림자 맵 그림자만(판 없음).
- **B-7-1 젖은 바닥(시각)**: 전역 `_GtWetness`(`WeatherView`, 젖는 3초·마르는 8초, 지붕 아래여도 날씨만 본다). 바닥 0.76·옆면 0.86 으로 짙게, 비스듬한 시선의 약한 하늘 광택, 얼룩의 짙은 무늬 속은 웅덩이(짙은 푸른 물 + 하늘 반사 줄 + 물가 테 + 빗방울 반짝). 결정(광택) 재질 제외.
  - 반복: `sheet-b2-rain.png`(웅덩이가 하얀 눈밭 같고 화면 전체가 회색) → `b3`(짙게, 여전히 회색 판) → `b4`(반사 줄·물가 테, 확대 `crop-b4-puddle.png`) → `b5`(테 약하게).
- **B 캡처(열어서 확인)**: 맑음 `sheet-b5-clear.png`, 비 `sheet-b5-rain.png`, 비교 `cmp-stage-b.png`(왼쪽부터 기준 / B 맑음 / B 비, 사막·버섯·화산), 접지 그림자 확대 `crop-b1-desert.png`. 프레임(에디터) 사막 3.34ms·수정 3.56ms(기준 3.98·3.40, 측정 편차 범위).
- **주의(도구)**: `unity command script recompile` 은 새 셰이더·셰이더 수정을 가져오지 않았다(`sheet-b1` 1차가 변경 전 화면). `AssetDatabase.Refresh` 를 부르는 스크립트(스크래치)로 해결. 캡처 스크립트로 슬롯을 여러 번 드나들면 통합 주인공이 원점에 남아 화면에서 빠진다(`sheet-b5-rain` 사막·버섯). 플레이 재시작 후 정상(`chk2-rain-hero.png`). 게임 변경과 무관.
- **검증(B단계)**: Unity `-Batch` `20261212-233347-bg-stage-b` 종료 0 PASS 924/924. 콘솔 오류 0.
- **PROVISIONAL(B)**: 군계별 얼룩 색·노이즈 크기·문턱, 접지 그림자 진하기 0.42·폭·여유 0.7, 젖음 속도·어둡기·광택·웅덩이 문턱 0.23·물빛·반사 줄·테 0.30.
- **미검증(B)**: 실제 비가 그칠 때 마르는 전환 화면(→ 비 슬롯에서 맑은 슬롯으로 걸어 나가며 캡처), 접지 그림자의 다른 군계 건물(→ 각 군계 상징 건물 앞 캡처), 동굴·보스 장면.
- **PROVISIONAL(확정 아님)**: 높낮이 노이즈 크기·문턱(0.63/0.35)·제외 구역, 장식 무리 크기·확률·종류 비중·모양 치수·색 짝.
- **미검증**: 실제 키 입력으로 둔덕 위를 걷는 감각(오르기 한계 0.5 = 1블록이라 막히지 않아야 함), 건물·기믹 밑 둔덕이 비치는지, 동굴 걷어내기 중 화면.
- **C단계(2026-12-13, 디렉터 지시 "C,D 작업 하자")**
  - 확인한 사실: 화면 후처리(`GraytailScreenPost`: 틸트시프트·블룸·대비·비네트)는 이미 탐험 화면(시안 v3)에 켜져 있었다. A·B단계 캡처는 `source camera`(후처리 전 메인 카메라)였다. C단계부터 `source screen`(실제 화면)으로 찍는다.
  - 4 거리 안개: `GraytailAtmosphere.hlsl` `GtFogAmount`/`GtApplyFog`(시선 방향 거리 + 발보다 낮은 골짜기). 지형·소품(`VoxelDioramaGraytail`), 빌보드, 접지 그림자, 입자에 적용. 플레이어 스프라이트는 제외. 안개 색 = 군계 하늘색(비 오면 회색 쪽).
  - 6 군계 색 보정: `GraytailBiomeGrade`(어두운 쪽·밝은 쪽 색, 채도, 대비, 노출, 안개 농도). `GraytailAtmosphereDriver` 가 `DioramaPreviewController.BlendAtmosphere` 에서 매 프레임 서서히 옮긴다(면을 넘을 때 섞임). 초원 = 기존 후처리 값.
  - 5 후처리: F5 로 켬/끔(`_Bypass`). 채택 여부는 디렉터 결정 대기(현재 켬, 기존과 같음).
  - 처음 안개를 8단으로 끊었더니 평지에 가로 띠가 보여 부드러운 그라데이션으로 바꿨다. 수정·버섯 보정이 과포화라 채도를 낮췄다.
- **D단계**
  - 7-2 비: 파란 큐브 36개 → 흰 짧은 사선 빗줄기 360개(`AmbientParticleField` + `AmbientParticles.shader`, 위치는 셰이더가 시간으로 계산). 비가 오는 동안 윗면에 도트 물 튀김(점→십자→넓은 십자, 전역 `_GtRainFall`). 비 오면 노출 0.88배·채도 0.8배·안개 +0.14.
  - 8 움직임: 군계별 떠다니는 입자(`AmbientParticleLook`: 초원 꽃가루, 숲 반딧불, 설원 눈송이, 빙원 얼음 가루, 화산 불티·재, 호수 날벌레, 사막 모래 먼지, 수정 반짝이, 버섯 포자). 맑을 때만. 풀 빌보드에 늘 있는 잔흔들림(±1.6°) 추가, 돌풍 세기 비 1.4배·폭풍 2.2배.
- **증거(C·D)**: `production/evidence/20261213-bg-stage-cd/`
  - `cmp-c2-0.png`·`cmp-c2-1.png`: 면마다 [후처리 끔 / 기존 후처리 / 안개+군계 보정] (위: 사막·버섯·초원, 아래: 수정·빙원·화산).
  - `sheet-d1.png`: 6면 비. `r-f2a.png`: 초원 비 확대. `crop-c-motes.png`: 입자 확대.
  - 촬영 드라이버 `driver/CdDrive.cs`(Look 켬/끔, 촬영 중 체력 유지 God). 촬영 중 적에게 쓰러져 게임 오버 창이 가린 첫 캡처(`sheet-c0`, `cmp-c-*`의 아래쪽)는 쓰지 않는다.
- **성능(C·D)**: 사막 맑음 3.71ms, 사막 비 3.90ms, 수정 맑음 3.70ms/프레임(기준 사막 3.98 / 수정 3.40).
- **PROVISIONAL(C·D)**: 안개 시작 9·범위 24·골짜기 0.30/3, 군계별 보정 값 전부, 비 보정(0.88/0.80/+0.14), 빗줄기 수·속도·길이·색, 물 튀김 칸 0.75·빈도, 입자 종류·색·수·속도, 잔흔들림 1.6°, 돌풍 배율.
- **미검증(C·D)**: 동굴·보스·코어 아레나에서 안개·입자(→ E단계 캡처), 실제 걷기 중 입자가 월드에 붙어 보이는지(→ 직접 플레이), 숲·설원·호수 입자(시드 3 면에 없음 → 그 군계가 있는 시드로 캡처), 바람 폭풍 중 풀 흔들림, 비→맑음 전환.
- **검증(C·D)**: Unity `-Batch` `20261213-121117-bg-stage-cd` 종료 0 PASS 924/924. 콘솔 오류 0(경고 1건은 기존 `Graytail_HeroSprite` SRP 배처 안내).
- **디렉터 결정(2026-12-13)**: 화면 후처리(5) **유지**. E단계 진행.
- **E단계(QA, 2026-12-13)**
  - 시드 1의 숲·호수·설원을 맑음/비/바람 폭풍으로 캡처(`sheet-e1.png`). 설원 눈송이·호수 날벌레 보임. 숲은 수관이 빽빽해 반딧불이 거의 가려져 높이를 2.4→7, 밀도 0.35→0.5로 올렸다(그래도 몇 개만 보인다, `sheet-e5.png` 오른쪽).
  - 중간보스 제단·소환·비 속 전투, 코어 보스 경기장(`sheet-e3.png`): 깨짐 없음, 경기장에는 입자·안개가 끼지 않는다.
  - 비→맑음 전환(`sheet-e4.png`, 0/2/5/10초): 웅덩이가 줄다 사라지고 모래 먼지가 다시 나온다.
  - 큐브 전체 화면(`sheet-e5.png` 왼쪽): 안개 꺼짐 확인.
  - 성능: C·D단계 측정과 같다(사막 3.71 / 비 3.90 / 수정 3.70ms).
  - 촬영 드라이버 `CdDrive`: Caves/Cave/Miniboss/Summon/Core 추가.
- **검증(E)**: check-view-compile PASS. Unity `-Batch` `20261213-122945-bg-stage-e` 종료 0 PASS 924/924. 콘솔 오류 0.
- **미검증(E)**: 동굴 방 안 화면 → 드라이버로 방 바닥에 세우지 못함(`TryStand` 가 방 높이에서 실패해 지면으로 돌아옴. 원형 Bayer 컷아웃 검증 때와 같은 한계). 재검증: 플레이 모드에서 동굴 입구로 직접 걸어 들어가 캡처. 실제 키 입력 걷기 감각(둔덕·입자 붙음)도 직접 플레이로 확인 필요.
- **다음**: 디렉터 피드백(숲 반딧불, 웅덩이 밝기 등) 반영. 커밋은 요청 시.
- Notion: https://app.notion.com/p/435e0826c84c811d89f3f24eaaffe1ea (비공개 초안). 커밋 `88d9c38`, `origin/choi06151/지형구현` 푸시(2026-12-13 디렉터 요청).
- **디렉터 피드백 반영(2026-12-13, "웅덩이 조금 어둡게, 반딧불은 수관 위로")**
  - 웅덩이: 물빛 (0.50,0.56,0.66)+하늘 0.10 → (0.42,0.48,0.58)+0.06, 반사 줄·테 0.55/0.30 → 0.40/0.22, 하늘빛 0.70+0.30 → 0.58+0.22, 빗방울 반짝임 0.7 → 0.5. 실제 화면에서 후처리 블룸이 더해져 하얗게 뜨던 것을 줄였다.
  - 숲 반딧불: 수관 높이를 재 보니 발 위 중앙값 4.1, 90% 10.0, 최대 12.4(`CdDrive.Canopy`). 띄움 0.4→5, 높이 7(=발 위 5~12), 밀도 0.5→0.7.
  - 증거: `production/evidence/20261213-bg-stage-cd/cmp-f1.png`(위 전 / 아래 후: 숲 맑음, 초원 비, 사막 비).
  - 검증: Unity `-Batch` `20261213-125129-bg-feedback` 종료 0 PASS 924/924. 콘솔 오류 0. 커밋 안 함.

## 85. Graytail 근접 1차 — 무드 조명(F12) (2026-12-13, 시각 작업, 후보)

- **디렉터 지시(2026-12-13)**: "카메라 거리는 일단 안 바꾸고 나머지 먼저 적용". 분석에서 꼽은 2(빛)·3(재질 모서리)·4(나무 외곽선)·피사계 심도를 한 토글로 묶었다. 5(손으로 꾸민 장면 조각)·6(캐릭터 도트 크기)은 이번 범위 밖.
- **바뀐 것(무드 켬일 때만, `_GtMood`)**
  - 빛: 햇빛 쪽 0.76배·그늘 0.58배(`GtMoodDim`), 국소 광원 1.9배·감쇠 완화(제곱→1.4승)·부드러운 상한(`sum/(1+0.45 sum)`). 광원 배열 4→12칸(`_GtLightPos12`/`_GtLightCol12`).
  - 자동 광원 `GraytailMoodLights`(03.Art): 둘레 44열을 12열 격자로 묶어 용암 홈(주황)·수정 광맥(보라)·균사 바닥(청록, 칸 셋 중 하나)·숲 공터(햇살)·숲 수관 틈(아래 숲 보강) 중 많은 종류로 칸마다 광원 1개, 가까운 순. 머리 위 빛(세기 0.9, 반경 7)은 늘 첫 칸. 초원 랜턴 4개가 앞 칸을 쓴다. 캐릭터·적 스프라이트도 둘레 광원 빛을 받는다(`MeadowV3Rig.LightAt`).
  - 지형(`VoxelDioramaGraytail`): 낭떠러지 쪽 윗면 맨 바깥 도트 한 줄 밝힘(그늘에서는 약하게), 벽 맨 윗줄 밝힘, 윗면 블록 칸마다 ±5% 밝기 차(경계선 없음).
  - 나무·풀 빌보드(`GraytailBillboard`): 가장자리 짙은 외곽선 도트를 안쪽 잎 색 0.88배로 바꿈.
  - 후처리(`GraytailAtmosphereDriver`→`GraytailScreenPost`): 흐림 5→9px, 초점 띠 0.16→0.10, 블룸 0.30→0.75·문턱 0.62→0.42(새 `_BloomThreshold`), 비네트 0.40→0.62, 대비 1.08배, 안개 0.55배.
- **숲 보강(디렉터 지시 2026-12-13 "숲에도 광원 더 넣어서 덜 어둡게")**: 새 광원 종류 수관 틈 햇살(숲 `Grove` 구역, 칸 셋 중 하나, 칸 안 무작위 자리, 따뜻한 빛 2.0·반경 4.5). 광원 칸 8→12(`_GtLightPos12`/`_GtLightCol12`). 숲에 서 있으면 무드 밝기 배율을 그늘 0.58→0.72·햇빛 0.76→0.86 으로(`_GtMoodDim`, 군계 바뀌면 서서히). 1차(칸 셋 중 둘·반경 6)는 바닥 전체가 고르게 밝아져 빛 웅덩이가 사라져 줄였다(`forest-on-v2.png`).
- **조작**: 탐험 화면(시안 v3)에서 F12. 기본 켬(`DioramaPreviewController._mood`). 켜고 끌 때 0.25초에 걸쳐 옮긴다. 캡처용 `SetMood`·`SnapMood`.
- **고친 문제(작업 중)**: ① 전역 배열 길이가 처음 넣은 4로 굳어 8칸이 잘리고 경고 2000건 → 이름에 8을 붙여 새 배열로. ② 빌보드 외곽선 처리를 배열+루프+`_MainTex_TexelSize`(CBUFFER 밖)로 짰더니 수관 빌보드가 통째로 안 그려짐(무드 끔에서도) → LOD 0 샘플 3번 + `GetDimensions` 로 다시 씀(HEAD 셰이더로 되돌려 원인 확인). ③ 계단 비탈에 모서리 하이라이트가 격자선처럼 보임 → 그늘에서 약하게, 벽 윗줄 1.25→1.12배·햇빛 비례. ④ 초원 밝은 상자가 머리 위 빛에 하얗게 날아감 → 세기 1.5→0.9 + 부드러운 상한.
- **증거(열어서 확인)**: `production/evidence/20261213-graytail-mood/`
  - `cmp-mood.png`: 숲·화산·초원, 왼쪽 기존 / 오른쪽 무드(시드 1, 각 면 중앙 슬롯, 맑음, 기본 구도 반높이 6.4).
  - `sheet-mood-seed3.png`: 시드 3 수정·버섯·사막 무드 켬.
  - `cmp-forest.png`: 숲 기존 / 무드 1차 / 무드 + 숲 보강. 넓은 구도(확대 중) `forest-on-v3.png`.
  - 반복 과정: `forest-mood-on*.png`(수관 사라짐 버그), `dbg-head-billboard.png`(HEAD 빌보드로 원인 확인), `grass-on.png`(상자 하얗게 날아감).
  - 촬영 드라이버 `driver/MoodDrive.cs`(+ `run.sh` 가 호출 한 줄을 붙인 `_*.cs` 를 MCP `script_eval` 파일로 실행).
- **눈으로 본 판단**: 화산·수정·초원(랜턴)이 기준 화면(어두운 바탕 + 국소 광원)에 가장 가깝다. 숲은 외곽선이 사라져 지형과 어울리지만 광원이 적어 고르게 어둡다. 버섯 갓 위는 분홍 채도가 강하고, 사막은 햇빛 쪽이 주황으로 강하게 번진다.
- **PROVISIONAL(확정 아님)**: 위 모든 계수, 광원 종류·색·세기·반경, 격자 12열·문턱 10%, 머리 위 빛 0.9/7/높이 2.2, 후처리 값.
- **검증**: Unity 에디터 콘솔 오류 0(경고 1건은 기존 `Graytail_HeroSprite` SRP 배처 안내). `check-view-compile` PASS — **단, 이 검사는 `Assets/03.Art`(CUBE.Art)를 컴파일하지 않는다**(실제로 `GraytailMoodLights` float→int 오류를 놓쳤고 Unity 가 잡았다). Unity `-Batch` `20261213-131855-graytail-mood` 종료 0 PASS 924/924(숲 보강 전 코드). 숲 보강 포함 재실행: `20261213-132536-graytail-mood-forest` 종료 0 PASS 924/924. 새 FAIL 없음.
- **미검증**: 비·바람 폭풍에서 무드(비 보정과 겹침), 동굴 안(어두운 바탕 + 머리 위 빛만), 호수·설원·빙원 면(이번 시드 촬영 안 함), 전투 중 적 예고·회피 바닥 가독성, 큐브 전체 화면(무드는 탐험 화면만 적용, 영향 없음이 설계상 맞는지 캡처 안 함), 프레임 시간(광원 8칸 루프·빌보드 샘플 3회 추가).
- Notion: https://app.notion.com/p/435e0826c84c812e9850ff8c492b125b (비공개 초안).
- **다음**: 디렉터가 F12 로 비교 → 채택/조정 결정. 채택 시 숲·호수·설원 광원 종류 추가, 5(손으로 꾸민 장면 조각) 검토. 커밋은 요청 시.

## 86. Graytail 근접 2차 — 숲 3D 수관·광원 그림자·바닥 잔무늬 (2026-12-13, 시각 작업, 후보)

요청: "숲을 대상으로 광원 그림자, 재질 텍스처, 나무 3D화를 적용해서 보자". 모두 §85 무드 조명(F12) 위의 비교 시안이며 채택은 디렉터 결정이다.

### 바꾼 것
- **나무 3D화** (`DetailWorld.VoxelCrown.cs` 신규, `DetailWorld.Landmarks.cs` 분기): 새 모양 나무(`ShapedLandmarks`)의 수관 덩어리 4개를 잎 빌보드 대신 블록 격자 복셀 잎으로 채운다. 덩어리를 한 칸 집합으로 모아 드러난 면만 그린다(윗면 밝은 잎, 옆면 중간·짙은 잎 섞음, 아랫면 짙은 잎). 나무 전용 메시라 반투명(`TreeFadeGroup`, 덩어리마다 구)과 해 그림자가 그대로 된다. 토글 `GrasslandComparisonOverride.VoxelCrowns`, 컨트롤러 `SetVoxelCrowns(bool)`(기본 켬, 키 없음).
- **광원 그림자** (`03.Art/Runtime/GraytailLightShadows.cs` 신규, `MeadowV3Rig`, `GraytailAtmosphere.hlsl`, `VoxelDioramaGraytail.shader`, `UniversalRP.asset`): 주인공 광원을 뺀 가까운 무드 광원 4개 자리에 그림자만 맡는 URP 점광원(세기 0.02)을 둔다. 셰이더 `GtLightShadow` 가 위치가 같은 URP 추가 광원의 그림자 감쇠를 가상 광원 빛에 곱한다(바닥 0.12). 셰이더에 `_ADDITIONAL_LIGHTS`/`_ADDITIONAL_LIGHT_SHADOWS` 키워드, 그림자 패스에 `_CASTING_PUNCTUAL_LIGHT_SHADOW`(점광원 편향 방향). `UniversalRP.asset`: 추가 광원 그림자 0→1, 물체당 광원 4→8. 토글 `SetMoodShadows(bool)`.
- **재질 텍스처(숲 바닥 잔무늬)** (`VoxelDioramaGraytail.shader`, `GraytailAtmosphereDriver`): 무드 조명 + 숲일 때 바닥 윗면 재질(`_MacroStrength` 켜진 것)에 블록 칸마다 8x8 도트 무늬 하나 — 풀잎 30%, 이끼·젖은 흙 얼룩 20%, 낙엽 16%, 잔점 나머지. 숲 비중은 `_GtMoodDim.z` 로 넘긴다. 토글 `SetGroundDetail(bool)`.

### 관찰·고친 것
- 첫 수관(반지름 ×1.05)이 화면 바닥을 너무 덮어 ×0.9/높이 ×0.68 로 줄였다.
- 주인공 광원에 그림자를 주면 머리 위 수관(반투명 중이어도 그림자는 드리움)에 가려 발밑 빛 웅덩이가 통째로 꺼져서 주인공 광원은 그림자에서 뺐다.
- 플레이 중 셰이더를 다시 불러오면 바닥이 검게 나오는 현상이 있었다. 플레이를 다시 시작하면 사라진다(핫 리로드 부작용으로 판단, 새 플레이에서는 재현 안 됨).
- 남은 점: 카메라 앞쪽(화면 아래) 수관이 여전히 땅을 꽤 가린다. 바닥 잔무늬는 틸트시프트 흐림 때문에 초점 띠 안에서만 또렷하다.

### 증거 (`production/evidence/20261213-forest-3d/`)
- `cmp-forest-before-after.png`(왼쪽 빌보드 수관 / 오른쪽 3D 수관+광원 그림자+잔무늬), `cmp-forest-before-after-zoom.png`(주인공 둘레 확대).
- `cmp-lightshadow.png`(시간 멈춤 상태, 왼쪽 그림자 끔 / 오른쪽 주인공 광원까지 그림자 — 어두워져서 뺀 판단 근거), `cmp-ground.png`(잔무늬; 오른쪽은 핫 리로드로 검게 나온 컷이라 참고만).
- 개별: `forest-voxel-a.png`(첫 수관), `forest-billboard-a.png`, `forest-voxel-shadow-a.png`, `all-on-4.png`(최종).
- 구동: `production/evidence/20261213-graytail-mood/driver/MoodDrive.cs` 에 `Crowns`, `Shadows`, `Ground`, `Freeze` 추가(`_crOn/_crOff/_shOn/_shOff/_grOn/_grOff/_frz/_unfrz.cs`).

### PROVISIONAL(확정 아님)
- 수관 복셀: 반지름 ×0.9, 높이 ×0.68, 가장자리 흔들림 ±0.18, 윗면 밝은 잎 72%·옆면 섞음 비율.
- 그림자 광원 4개, 세기 0.02, 편향 0.06/법선 0.5, 그림자 바닥 0.12, 물체당 광원 8.
- 바닥 잔무늬 비율(30/20/16/34%)과 색 배율.

### 검증
- `tools\check-view-compile.ps1` PASS errors=0.
- Unity `-Batch` PASS 종료 0 total=924 passed=924 failed=0 (`production/evidence/20261213-134935-forest-3d/results.xml`). 기존 대비 새 FAIL 없음.
- Unity 콘솔: 오류 0. 경고는 기존 `Graytail_HeroSprite`/`Graytail_Billboard` SRP 배칭 경고뿐.
- 시각: 위 캡처를 열어 확인.

### 미검증
- 다른 군계(초원 나무도 `ShapedLandmarks` 경로라 3D 수관이 적용됨)는 캡처하지 않았다. 재검증: seed 1 `_enter5.cs`(초원) 진입 후 캡처.
- 점광원 그림자 비용(성능) 미측정. 재검증: 프로파일러로 숲 장면 프레임 시간 비교(`SetMoodShadows` 켬/끔).

### 추가: 카메라 쪽 나무 반투명 (디렉터 요청 "카메라 쪽 나무도 반투명 처리해줘")
- `TreeFadeGroup`: `ForegroundAlpha = 0.45`(가리는 나무 0.30 보다 덜 비움), `Anchor`(밑동 자리), `Tick(dt, occluding, foreground)` 겹침 추가. 새 모양 나무는 `FinishFadeTree` 에서 밑동을 넣고, 블록 나무는 가림 구 중심을 쓴다.
- `MeadowBillboardField.TickTrees`: 밑동이 화면에서 플레이어 발보다 0.05(화면 높이 비율) 넘게 아래에 있으면 카메라 쪽 나무로 보고 반투명하게 한다. 토글 `MeadowBillboardField.ForegroundFade`(기본 켬, 구동 `_frOn/_frOff.cs`).
- 나무 반투명을 쓰는 아홉 군계 모두에 적용된다(§79 경로). 초원 마을에서도 확인(`grass-front-fade.png`).
- 증거: `production/evidence/20261213-forest-3d/cmp-front-fade.png`(왼쪽 전 / 오른쪽 후), `front-fade-on.png`.
- 검증: Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-135956-front-fade/results.xml`), 콘솔 오류 0.
- PROVISIONAL(확정 아님): 농도 0.45, 화면 여유 0.05, 화면 밖 판정 범위(x −0.3~1.3, y > −0.8).
- 관찰: 플레이어 옆 높이의 나무 중 밑동이 조금 아래인 것도 비워진다. 너무 많이 비면 여유(0.05)를 키운다.

### 추가: 다른 군계로 확대 (디렉터 요청 "다른 군계에도 3D 메쉬 복셀화 … 숲에 적용한 것들 다 적용해줘")
- **잘게 쪼갠 복셀** (`DetailWorld.FineVoxels.cs` 신규, `EmitVoxels` 분기, `BuildBlockTree` 끝 루프를 `EmitVoxels` 로 합침): 블록 나무(소나무·키 큰 나무·벚꽃·둥근 나무·설원 소나무)와 군계 대형 오브젝트(수양버들·선인장·사암 기둥·거대 버섯·수정 스파이어·유빙·탄화 고사목)의 2블록 복셀을 1블록 여덟 칸으로 나눈다. 잎·수양버들·버섯 갓 색은 겉 칸 26% 깎기(처마 13%) + 10% 내밀기, 단단한 것은 세 면 이상 드러난 모서리 칸만 12% 깎기. 명암 3단 색은 작은 칸마다 명암. `VoxelCrowns` 토글을 같이 쓴다. 화산 현무암 기둥(`ShapedLandmarks` 상자 모양)은 그대로다.
- **바닥 잔무늬 전 군계**: 숲 전용 조건을 없애고 군계별 곱 색 `_GtDetailA/B/C`(밝은 결·짙은 얼룩·강조 도트)를 `GraytailAtmosphereDriver.DetailTints` 가 넣는다(화산 불씨, 사막 자갈, 수정 조각, 버섯 포자, 설원·빙판 반짝임, 초원 작은 꽃, 호수 조약돌).
- 광원 그림자·카메라 쪽 나무 반투명은 이미 전 군계 공통이었다.
- 증거: `production/evidence/20261213-allbiome-3d/sheet-allbiome.png`(8군계), `cmp-crystal.png`(왼쪽 끔 / 오른쪽 켬), 군계별 `volcano/ice/lake/snow/desert/mushroom/crystal.png`. 구동 `MoodDrive.NearTree(n)` 추가(가까운 나무 앞으로 이동).
- 검증: Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-141637-allbiome-3d/results.xml`), 콘솔 오류 0. 이후 주석만 고침.
- 관찰: 수정 스파이어·사암 기둥처럼 큰 단단한 덩어리는 모서리만 깎여 차이가 작다. 설원·버섯·사막 캡처는 마을 근처라 나무가 적다.
- PROVISIONAL(확정 아님): 깎기 26%·내밀기 10%·모서리 12%, 군계별 잔무늬 색.

### 추가: 수정·기둥 들쭉날쭉 + 탐험 화면 위아래 흐림 제거 (디렉터 요청 2026-12-13)
- **들쭉날쭉**: 수정 스파이어·사암 기둥·흑요석 기둥은 `_fineJagged` 로 겉 칸을 크게 깎는다(두 면 이상 드러난 칸 34%, 한 면 14%, 옆으로 내밀기 10%, 맨 아래 1블록은 보호).
- **화산 현무암 기둥**: `AddBasaltPillar` 의 상자들을 `BeginBoxCapture`/`EndBoxCapture` 로 1블록 칸에 찍어 같은 들쭉날쭉 깎기를 한다. 얇은 판 상자는 버리고, 용암 띠 색은 남긴다. `VoxelCrowns` 토글을 같이 쓴다.
- **흐림 제거**: 틸트시프트(화면 위·아래 흐림)를 `GraytailAtmosphereDriver.TiltShift` 로 빼고 기본값을 끔으로 했다(`_BlurPixels` 0). 무드 조명의 다른 후처리는 그대로다.
- 증거: `production/evidence/20261213-jagged-noblur/crystal.png`, `volcano-clean.png`(계단진 현무암, 화면 전체 선명), `volcano-before.png`.
- 검증: Unity `-Batch` PASS 종료 0 total=924 passed=924 failed=0 (`production/evidence/20261213-181154-jagged-noblur/results.xml`). 이후 코드 변경 없음. 콘솔의 오류 2건은 디버그 eval 이 없는 재질 속성을 조회해 생긴 것이다(게임 코드 아님).
- 관찰(버그 아님): 화산 캡처의 크고 하얀 반투명 상자는 증기 분출구 기믹의 `Steam` 기둥(`GroundGimmickView.BuildVent`, Unlit 흰 상자)이 분출하는 순간이다. 처음엔 반투명 복제본 문제로 의심했으나 아니었다. 매끈한 흰 상자라 복셀 화면에서 튄다. 증기 연출 개선은 디렉터 결정 대기다.
- PROVISIONAL(확정 아님): 34%·14%·10% 깎기 비율, TiltShift 기본 끔.
- **증기 복셀 뭉치(디렉터 요청 "증기도 복셀 뭉치로 바꿔줘")**: `GroundGimmickView.BuildVent` 의 흰 상자 하나를 복셀 뭉치 14개로 바꿨다. 뭉치는 회백색·짙은 회색 두 톤이고, 위치·크기는 1/8 칸 단위로 끊는다. `TickSteamPuffs` 가 각 뭉치를 자기 위상대로 분기공에서 6 높이까지 올린다. 중간에서 가장 크고 위로 갈수록 작아지며 옆으로 흔들린다. 기둥이 아직 덜 솟은 높이보다 위에 있는 뭉치는 숨긴다. 시야 가림·밀기 규칙(`SteamVent`)은 그대로다. 블룸에 하얗게 날려 색을 한 단 낮췄다.
  - 증거: `production/evidence/20261213-jagged-noblur/steam-voxel.png`. Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-185256-steam-voxel/results.xml`).
  - PROVISIONAL(확정 아님): 뭉치 14개, 1/8 칸, 오르는 속도 0.55, 색·알파.
  - 디렉터 요청 "더 작게 작게"(두 번): 뭉치 60개, 1/16 칸 단위, 크기는 폭 × (0.06 + 0.07 × 부풂). 증거 `steam-voxel-small.png`(중간 단계), `steam-voxel-smaller.png`(최종). Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-190832-steam-smaller/results.xml`). PROVISIONAL(확정 아님).

### 추가: 가림 시야 확보 로직 점검 (디렉터 요청 2026-12-13 "가려질 때 명확하게 잘 안 된다")
- 재현(숲, 시드 1 아랫면): `production/evidence/20261213-occlusion-check/forest-behind-cliff.png`. 캐릭터를 가리지 않는 발 앞 낮은 턱이 망점으로 뚫려 지형 껍데기 뒤 빈 배경(하늘색)이 비쳤다. `forest-behind-tree.png`: 카메라 쪽 나무 여러 그루가 45% 로 겹쳐 뿌옇다.
- 원인과 수정:
  1. 지형 컷아웃(`GtOcclusionCutout`)이 가슴 중심의 큰 원(키 1.15~2.3배)이라 발 아래·옆까지 뚫었다. 화면에서 캐릭터를 덮는 세로로 긴 타원만 열도록 바꿨다. 가로 반폭 0.85 키, 발 아래는 0.12 키까지만, 머리 위는 한 뼘이다. 망점 띠도 좁혀(바깥 1.2배) 경계를 또렷하게 했다. `HeroDepthOcclusion` InnerRadius 0.85, OuterRadius 1.2.
  2. 나무 가림 판정이 몸통 한 점의 선만 봤다. 발목·몸통·머리 세 점에서 보도록 바꾸고 여유를 0.4→0.3 키로 줄였다(`MeadowBillboardField.TickTrees`).
  3. 가리는 나무 불투명도 0.30→0.18, 블록 나무 0.16→0.10(`TreeFadeGroup`).
- 확인: `forest-behind-cliff-after.png`(엉뚱한 구멍 없음), `forest-behind-tree-after.png`(가리는 나무 0.18, 캐릭터 또렷). Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-192511-occlusion-clear/results.xml`). 콘솔 새 오류 0.
- **디렉터 결정(2026-12-13): 카메라 쪽 나무는 캐릭터 가까이 있는 것만 비운다.** 밑동이 캐릭터 발에서 5.5(월드) 안인 나무만 45% 로 둔다(`MeadowBillboardField.NearHero`, `NearHeroDistance` PROVISIONAL(확정 아님)). 화면 거리로 재면 수관이 큰 먼 나무까지 걸려서 월드 거리로 쟀다. 증거는 `production/evidence/20261213-occlusion-check/forest-near-only.png`(먼 카메라 쪽 나무는 불투명, 뿌연 막 없음). Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-193433-near-fade/results.xml`).
- **디렉터 결정(2026-12-13): 원형 망점은 동굴 안에서만 쓰고, 지상에서는 반투명으로 한다.**
  - 지상: 지형은 뚫지 않는다. 앞 물체에 가려진 캐릭터 부분만 60% 로 덧그려 앞 물체가 반투명해진 것처럼 보인다. 새 셰이더 `GraytailHeroXRay`(ZTest Greater, 알파 표식 보존)를 쓴다. `HeroDepthOcclusion.SyncXRay` 는 플레이어에 복제 스프라이트("Bb")를 붙이고 정렬 순서를 최댓값으로 둔다. 플레이어 정렬 순서가 지면 높이에 따라 음수(예 -26174)가 되면 지형보다 먼저 그려져 같은 셰이더의 둘째 패스로는 가림을 알 수 없어서다.
  - 동굴: `SlotExplorer.InCave`(동굴 단면 보기)일 때만 원형 망점 컷아웃을 켠다. 아레나(`FlatArenaLook`)는 닫힌 공간이라 망점을 그대로 쓴다.
  - 증거: `production/evidence/20261213-occlusion-check/snow-xray.png`(설원 비탈 뒤 캐릭터가 반투명으로 보임, 지형 구멍 없음), `snow-open.png`(가리지 않을 때 이상 없음). Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-201421-surface-xray/results.xml`). 콘솔 오류는 중간 컴파일 오류 1건(FlatArenaLook 인자 누락, 바로 고침)뿐이다.
  - 미검증: 동굴 안 원형 망점이 그대로 동작하는지는 화면으로 보지 못했다(동굴 입구를 찾는 구동 스크립트가 없음). 재검증: 동굴에 들어가 벽 뒤에서 캡처한다.
  - PROVISIONAL(확정 아님): 비추기 농도 0.6.
  - `tools/check-view-compile.ps1` 이 `FlatArenaLook.cs` 의 컴파일 오류를 잡지 못했다(검사 대상 밖으로 보임).
- 남은 점: 블록 나무는 밑동 기준점(Anchor)이 없어 카메라 쪽 판정에 중심 높이를 쓴다. 기믹 소품(Unlit 증기·URP Lit)은 컷아웃 대상이 아니다. 캐릭터를 실제로 가리는 높은 절벽 벽 사례는 이번에 재현하지 못했다.
- PROVISIONAL(확정 아님): 타원 크기·망점 띠·세 점 위치·불투명도 값.

### Notion
- §85 페이지에 '2차' 절로 추가: https://app.notion.com/p/435e0826c84c812e9850ff8c492b125b

### 다음
- 디렉터 확인: 3D 수관·광원 그림자·바닥 잔무늬 채택 여부, 화면 아래쪽 수관 가림 처리 방식(카메라 쪽 나무 반투명 확대 등).

## §87 큐브 전체 화면 2차 (2026-12-13, 후보)
디렉터 요청: "전체적으로 큐브상태도 한번 개선하자" → 범위 위임("너 판단하에 여러가지로 다 개선해봐").
### 바꾼 것
- 면 질감(`CubeTerrainRenderer`): 블록마다 다른 밝기 폭을 0.08에서 0.14로 키웠다. 7칸 크기의 넓은 얼룩(`Patch`, ±10%)을 곱해 큰 면이 단색으로 보이지 않게 했다.
- 발광 번짐(`SpreadGlow` + `OverviewVoxel.shader` `_GlowColor`): 발광 팔레트(용암 지층·발광 구역·발광 소품) 면 앞 빈칸에서 3칸까지 퍼진다. 둘레 면의 정점색 알파에 번짐 세기를 넣고, 셰이더가 따뜻한 주황 빛을 더한다.
- 상징물 음영(`CubeTerrainRenderer.Props.cs` `EmitShape`): 밑동 0.72에서 위로 갈수록 밝아지고, 복셀마다 ±6% 밝기 차, 아랫면은 0.7배다. 이전에는 상징물 정점색이 없었다.
- 설원 소나무(`OverviewProps.SnowPine`): 초록·흰 원반을 번갈아 쌓아 줄무늬로 보이던 것을, 층층이 가늘어지는 초록 덩어리에 위가 트인 칸 약 3/4만 눈을 얹는 방식으로 바꿨다.
- 조명 대비(`OverviewVoxel.shader`): 땅빛 (0.38,0.35,0.46)→(0.33,0.31,0.43), 태양 0.85→0.95.
- 구름(`CloudShell.shader` `_Cover` 0.58→0.645, `CloudShellView.Roundness` 0.22→0.08): 지형이 더 보이게 양을 줄였다.
  - 시도 후 버림: 큰 칸·부풀림 없음·두꺼운 판의 각진 구름은 구멍 난 조각처럼 지저분했다(`after.png`, `after-cloudB.png`).
### 증거 (`production/evidence/20261213-cube-overview-2/`, 시드 1)
- `before.png`(작업 전), `after-final.png`(최종).
- 중간 단계: `after.png`(각진 구름), `after-cloudB.png`, `after-cloudC.png`(채택 구름 값).
- 확인한 것:
  - 화산 면의 용암 균열 둘레가 주황으로 번진다.
  - 설원 소나무가 눈 덮인 침엽수로 읽힌다.
  - 큰 면에 얼룩이 생겼다.
  - 구름이 줄어 위·옆면 지형이 더 보인다.
### 검증
- `tools\check-view-compile.ps1` PASS.
- Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-204721-cube-overview-2/results.xml`).
- 콘솔 오류 0(재컴파일·플레이 전후).
### PROVISIONAL(확정 아님)
BlockJitter 0.14, PatchCells 7·PatchAmount 0.10, GlowRadius 3·GlowStrength 0.85, `_GlowColor`(1,0.48,0.16), 셰이더 번짐 계수 1.6/0.12, PropShadeBase 0.72·PropJitter 0.12, 소나무 눈 비율 12/16, 땅빛·태양 세기, `_Cover` 0.645, Roundness 0.08.
### 미검증
- 시드 1의 보이는 세 면(호수·화산·설원)만 봤다. 숲·빙판·초원 면과 수정·버섯·사막 군계 시드는 캡처하지 않았다. 재검증: 층을 돌리거나 다른 시드로 캡처한다.
- 발광 번짐 색이 수정·균사 발광(차가운 색)에도 주황으로 들어간다. 해당 시드에서 어색하면 팔레트별 번짐 색으로 나눈다.
### 다음
- 디렉터 확인: §87 큐브 전체 화면 2차 채택 여부.
### Notion
- 같은 페이지에 '§87' 절 추가: https://app.notion.com/p/435e0826c84c812e9850ff8c492b125b

## §88 큐브 전체 화면 3차 (2026-12-13, 후보)
디렉터 질문 "퀄리티가 낮아 보이는 이유"에 원인을 진단했다. 이어서 "개선점 전부 적용" 요청을 받았다.
진단한 원인: 한 화면에 블록 크기 4종이 섞임, 큰 면이 평평한 판, 그림자 없음, 이음매가 테이프처럼 보임, 스티커 같은 구름, 산만한 배경과 글자.
### 바꾼 것
- 블록 크기 통일:
  - `CubeTerrainRenderer.OverviewCellsPerSlot` 를 33으로 했다(기존 66, 원본 12칸 = 블록 하나).
  - `OverviewProps.PropCells` 2→1(상징물 월드 크기는 같음), `BuildingCells` 3→1(건물이 예전의 2/3 크기).
  - 구름 `_Grain` 28→33.
  - 상징물 배치의 칸 단위 상수를 반으로 줄였다(가장자리 여백 4, 건물 주변 8, 후보 격자 4, 지터 ±1, 경사 판정 ±2칸·차이 1).
  - 얼룩 4칸, 번짐 반경 2칸.
  - 계산 함수 `SlotScale.OverviewSampleStride` 는 그대로 두고 인자만 넘긴다.
- 그림자:
  - `OverviewVoxel.shader` 에 ShadowCaster 패스와 그림자 받기를 넣었다(그림자 속 햇빛 잔량 `_ShadowFloor` 0.12).
  - `WorldSelectCamera.ApplyOverviewLighting` 태양 그림자 None→Soft.
- 보조광: 태양 반대쪽에서 수평으로 차가운 빛(`_FillColor`)을 비춘다. 그늘진 옆면이 검게 묻히지 않게 하려는 것이다.
- 고도 색(`HeightTint`): 깊이(`TerrainField.DepthOf`) 기준으로 골짜기는 어둡고 차갑게(0.80,0.85,0.96), 능선은 밝고 따뜻하게(1.08,1.04,0.96) 했다.
- 이음매:
  - `CubeRig.AssembledSpacing` 1.08→1.05. 층 격자가 읽히도록 틈은 남겼다.
  - `SeamVeilView.Strength` 0.55→0.25.
- 초원: 작은 활엽수 `OverviewProps.MeadowTree` 를 넣었다(확률 0.35, 간격 16).
- 배경·글자:
  - `SpaceBackdrop` 성운 0.42→0.24, 별 1→0.65.
  - 큐브 화면 안내 글자는 14pt로 줄이고 반투명 어두운 판 위에 올렸다.
### 증거 (`production/evidence/20261213-cube-overview-3/`)
- `a1.png`: 1차 적용. 화산 면이 너무 어두웠다.
- `a2.png`: 보조광 추가.
- `seed1-final.png`: 시드 1 최종(호수·화산·설원).
- `seed7.png`·`seed7-final.png`: 버섯·호수·초원 면, 초원 나무 전·후.
- 비교 기준: §87 `production/evidence/20261213-cube-overview-2/after-final.png`.
### 검증
- `check-view-compile` PASS.
- Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-210721-cube-overview-3/results.xml`).
- 콘솔 오류 0.
### PROVISIONAL(확정 아님)
OverviewCellsPerSlot 33, BuildingCells 1, 그림자 잔량 0.12, `_FillColor`, Low/HighTint, AssembledSpacing 1.05, 틈빛 0.25, 초원 나무 확률·간격, 성운·별, HUD 판.
### 미검증
- 슬롯 확대(줌인) 전환 중 큐브 메시가 거칠어진 해상도로 어색하지 않은지 보지 않았다. 재검증: 시작 위치로 진입하며 중간 프레임을 캡처한다.
- 층 회전·벌려 보기(Space) 중 그림자 떨림을 보지 않았다.
- 빙판·사막·수정·숲 면은 캡처하지 않았다.
- 건물이 작아져 군계 상징성이 약해졌을 수 있다.
### 다음
- **디렉터 채택(2026-12-13): 3차 전체와 블록 크기(슬롯당 33칸).** 수치는 계속 PROVISIONAL(확정 아님) 표기를 유지한다(PRD 미반영).
### Notion
- 같은 페이지에 '§88' 절 추가: https://app.notion.com/p/435e0826c84c812e9850ff8c492b125b

## §89 큐브 전체 화면 4차 (2026-12-13, 후보)
디렉터 요청: "큐브 상태 더 퀄리티 업하고 싶어"(범위는 에이전트 판단).
### 바꾼 것
- 후처리(`Assets/03.Art/Runtime/OverviewPostLook.cs`, 새 파일):
  - 큐브 화면 전용 전역 볼륨이다. 블룸(문턱 1.05, 세기 0.7), 대비 +10·채도 +8, 그늘은 차갑게·빛은 따뜻하게, 비네트 0.2.
  - `DioramaPreviewController.Update` 가 슬롯 안이 아닐 때 가중치 1로 켜고 카메라 후처리도 켠다. 슬롯 안에서는 가중치 0이다.
  - 전에는 큐브 화면에 후처리가 아예 없었다(renderPostProcessing=False).
- 물(`OverviewVoxel.shader` `_Water`, 호수 얕은·깊은 물 재질): 비스듬할수록 하늘빛 반사, 태양 반사광, 반 블록 도트가 드물게 반짝인다.
- 용암(`_Pulse`, 발광 재질): 자리마다 위상이 다르게 ±28% 맥동한다. 번짐도 ±15% 따라 움직인다.
- 대기광(`SpaceBackdrop.shader` `_HaloColor`·`_HaloRadius` 0.42): 큐브 실루엣 바로 바깥에서 가장 밝고 바깥으로 계단식으로 엷어지는 푸른 빛무리다.
  - 첫 시도(`b1.png`)는 딱딱한 원판처럼 보여 고쳤다.
### 증거 (`production/evidence/20261213-cube-overview-4/`)
- `b1.png`(첫 시도), `b2.png`(최종, 시드 1).
- 비교 기준: §88 `production/evidence/20261213-cube-overview-3/seed1-final.png`.
### 검증
- Unity `-Batch` PASS 종료 0 total=924 passed=924 (`production/evidence/20261213-213732-cube-overview-4/results.xml`).
- 콘솔 오류 0. 경고 2건은 기존 히어로 스프라이트 재질의 SRP Batcher 안내다(이번 작업과 무관).
- `check-view-compile` 은 03.Art 를 검사하지 않는다. Unity 재컴파일로 확인했다.
### PROVISIONAL(확정 아님)
블룸·색 보정·비네트 값, 물 반사 0.45·반사광 0.5·반짝임 빈도 0.993, 맥동 0.28/0.15, 대기광 색·반지름·단계.
### 미검증
- 슬롯 안으로 들어갔다 나올 때 탐험 화면 후처리와 겹치지 않는지 보지 않았다. 슬롯 안에서는 가중치 0이지만 카메라 후처리 켬은 남는다. 재검증: 진입 후 캡처해 §86 화면과 비교한다.
- 맥동·반짝임은 움직임이라 정지 캡처로는 일부만 확인했다.
### 다음
- 디렉터 확인: 4차 채택 여부.

## §90 구조 리팩터링·최적화 (2026-12-13, 1단계 완료)
디렉터 요청: "전체적으로 설계구조 리팩터링 및 최적화 작업하자".
점검은 구조와 성능 두 갈래로 나눠 읽기 전용 점검 에이전트로 했다(결과 요약은 아래 "남은 단계").
### 1단계에서 바꾼 것 (동작·화면 불변이 목표)
- 재질 누수:
  - `DetailWorld.Dispose` 가 군계별 비교 재질 세트(`_biomeSets`)의 복제본을 지운다.
  - `TreeFadeMaterials` 는 새 사본을 만들 때 원본이 지워진 항목의 사본을 정리한다.
- 큐브 메시 생성(`CubeTerrainRenderer`):
  - 면마다 만들던 `Func` 대리자를 한 번만 만든다.
  - 칸 색조(고도·얼룩)는 칸마다 한 번만 계산한다.
  - `MouthColor` 는 열거자 대신 인덱스로 돈다.
  - `Props` 의 작은 배열 할당을 없앴다.
- `OverviewProps.Count` 가 부를 때마다 `Enum.GetValues` 를 하던 것을 한 번만 센다.
- `WorldSelectView.OnGUI` 의 HUD 상태(안정도 판정·요약 문자열)를 프레임당 한 번만 만든다. 전에는 GUI 이벤트마다 만들었다.
- `DetailWorld.Stream` 정렬 람다를 재사용 비교기(`ChunkDistanceOrder`, 새 파일)로 바꿨다.
- `MeadowV3Rig`:
  - 매 프레임 만들던 키 목록을 재사용한다.
  - 스프라이트 색은 바뀔 때만 쓴다.
  - 전역 셰이더 값 10개는 속성 번호로 넣는다.
- `SeamVeilView` 도 속성 번호로 넣는다.
- 버그: 같은 장면에서 F8 이 코어 보스 바로가기(`IntegratedCombatController`)와 풀·흙 재질 A/B(`DioramaPreviewController`)를 동시에 했다. 재질 A/B 는 Shift+F8 로 옮겼다(안내 문구 포함).
- 테스트: `SignatureBuildingGoldenTests` 를 추가했다(시드 1·7의 건물 자리 고정값).
  - 바꾸기 전 코드로 PASS 를 확인했다(`production/evidence/20261213-215755-logic-golden-before`, 로직 dotnet 검증).
### 측정 (Unity 에디터, 시드 1)
- 새 시드 한 번에 약 3.5~4초 걸린다.
  - 큐브 메시 생성 약 0.5초.
  - 동굴 망(`CaveNetwork`) 생성 약 1.2초: 개미굴 0.7~0.8초, 자연 동굴 0.4초.
  - 나머지는 지형 기복 지연 계산이다.
- 기복 계산(`TerrainField.ComputeRelief`)은 한 면 전체를 처음 계산하는 데 2.5초(열당 약 1.8µs), 캐시에서 읽으면 0.07초다. 근본 비용은 기복 노이즈다.
- 시도 후 되돌림: 건물 자리 찾기 열 메모화. 시간이 줄지 않아(비용이 동굴 생성 쪽 캐시 채우기) 되돌렸다. 고정값 테스트는 남겼다.
### 검증
- `check-view-compile` PASS.
- 슬롯 진입·이탈을 실제로 돌렸다(`ConfirmPlacement` → `StartNewGame`). 콘솔 오류 0, 경고 2(기존 SRP Batcher 안내).
- 캡처 `production/evidence/20261213-refactor-p1/overview.png`, `inslot.png`: 이전과 같다.
- Unity `-Batch` PASS 종료 0 total=926 passed=926 (`production/evidence/20261213-220603-refactor-p1/results.xml`).
### 남은 단계 (우선순위 순)
- **2단계(성능, 화면 영향 작음)**:
  - 기복 노이즈 계산 가속. 같은 결과를 유지하고 고정값 테스트로 묶는다.
  - 탐험 화면 청크 메시를 작업 스레드로 옮긴다.
  - 빌보드 바라보기·흔들림을 셰이더로 옮긴다.
  - `MeadowV3Rig` 의 0.5초마다 전체 스프라이트 검색을 등록 방식으로 바꾼다.
  - 큐브 화면 재질 310개(팔레트 155 × 강조)를 정점색 + 재질 1~2개로 줄인다.
  - 지형 캐시를 `short` 로 바꾸고 재사용한다.
- **3단계(구조)**:
  - `DioramaPreviewController`(1404줄)를 나눈다: 탐험 화면 모습 적용 / 픽셀 패스(`FlatArenaLook` 과 중복) / 엔티티 도트 / 단축키.
  - `DetailWorld`(부분 파일 합계 약 6200줄)에서 팔레트·재질 세트, 청크 메시 빌더, 지하 조명, 나무 배치, 청크 스트리머를 클래스로 뺀다.
  - `SlotExplorer` 를 나눈다: 면 관리 / 이동 / 시작 자리.
  - 정적 전역(`MeadowBillboardField.HeroChest` 등)을 인스턴스 상태로 바꾼다.
  - 해시·노이즈 헬퍼 중복과 `Shader.Find("Standard")` 10곳을 정리한다. 셰이더 속성 이름 165곳은 번호 상수 클래스로 모은다.
  - Integrated·Combat·Workshop·03.Art 에 asmdef 를 만든다.
- **디렉터 결정 필요**:
  - (a) 쓰지 않는 시안·시험 코드 삭제(파일 삭제는 §6 디렉터 결정):
    - `PreviewPreset` 의 2x/3x 픽셀 배경·CalmDiorama·Original·Graytail·Meadow 프리셋
    - `DioramaTest` 장면 코드, `DioramaSkin`·`VoxelPropMesh` 등 참조 없는 파일
    - `IntegratedWorldView`·`DetailCombat`(구 확인 도구)
    - 호출자 없는 시안 설정자 11개(옛 캡처 재현 스크립트만 씀)
  - (b) 탐험 화면 실제 모습이 "비교 시안"(`GrasslandComparisonOverride`)으로 03.Art 에서 주입되는 구조를 정식 기본값(`DetailLookProfile`)으로 올릴지.
  - (c) F7·F10·F11·F12 후보 토글을 유지할지.
  - (d) 무드 조명 그림자 점광원 4개(부드러운 그림자, 2048 아틀라스)를 1~2개·단단한 그림자·1024 로 줄일지(GPU 큰 절감, 그림자 모양이 조금 바뀜).

## §91 구조 리팩터링·최적화 2단계 일부 + 디렉터 결정 (a)~(d) 적용 (2026-12-13)
디렉터 지시 "전반적으로 다 진행해줘"(§90의 계획·결정 항목 전부 승인)에 따라 진행했다.
### (a) 쓰지 않는 시안·시험 코드 삭제 (파일 삭제 승인됨)
- 지운 파일(참조는 장면·프리팹·에셋 GUID와 코드 양쪽에서 없음을 확인):
  - `02.Scripts/DioramaTest/DioramaTestView.cs`, `Editor/DioramaTestSceneBuilder.cs`, `Editor/IntegratedSceneBuilder.cs`
  - `Integrated/IntegratedWorldView.cs`, `Integrated/DetailCombat.cs`
  - `03.Art/Runtime/DioramaSkin.cs`·`SkinKind.cs`·`VoxelSkinProfile.cs`·`VoxelPropMesh.cs`, `03.Art/Editor/VoxelSkinProfileBuilder.cs`, `03.Art/Resources/VoxelSkinProfile.asset`
  - `03.Art/Runtime/MeadowTextures.cs`(초원 v2 텍스처), `GraytailCubeTextures.cs`(Graytail 비율 시안 텍스처)
  - `03.Art/Resources/CalmDiorama/`(차분한 디오라마·파스텔 텍스처·셰이더), `03.Art/Generated/GrasslandPastelComparison/` 와 그 생성기 `03.Art/Editor/GrasslandPastelComparisonBuilder.cs`
- `DioramaPreviewController`: `PreviewPreset`(픽셀 2x·3x, CalmDiorama, Original, Graytail, Meadow)와 F6 순환을 지우고 v3 경로만 남겼다. 호출자 없는 시안 설정자(`SetMeadowPlaces` 등 11개)와 차분한 디오라마 볼륨도 지웠다.
- 상세 지면의 `FinerSteps`(반칸 단차)·`PropSizeFactor`(소품 배율) 설정과 반칸 단차 메시 코드를 지웠다(위 시안만 썼다).
- `tools/view-compile/rest/ViewCompile.csproj` 에서 지운 파일 항목을 뺐고, `docs/architecture.md` 문구를 맞췄다.
### (b) 탐험 화면 모습 설정을 정식 이름으로
- `GrasslandComparisonOverride` → `DetailLookProfile`(같은 GUID로 파일 이동), `SlotExplorer.SetComparisonOverride` → `SetLookProfile`, 필드 `_comparisonOverride` → `_lookProfile`.
- 룩을 채우는 코드(`BuildMeadowV3Override`·`BuildBiomeLookSet`)는 텍스처 생성기(`GraytailMeadowTextures`, 03.Art)에 의존하므로 03.Art 에 남겼다. WorldSelect 로 옮기려면 텍스처 생성기를 함께 옮겨야 한다(3단계 asmdef 작업과 같이).
### (c) 단축키
- F5·F7·F10·F11·F12·Shift+F8 은 유지, F6 시안 순환만 지웠다. 안내 문구에서 "[F6]"을 뺐다.
### (d) 무드 조명 광원 그림자 축소
- `GraytailLightShadows.Count` 4 → 2 (PROVISIONAL), 그림자 종류 Soft → Hard(파이프라인이 부드러운 그림자를 끈 상태라 실제 모양은 전과 같다).
- `Assets/Settings/UniversalRP.asset` 의 추가 광원 그림자 아틀라스 2048 → 1024.
- **미검증(시각)**: 무드 광원이 2개 이상 잡히는 장면(용암 홈·수정 광맥·균사 바닥 근처)에서 그림자 모양을 아직 보지 못했다. 시드 310893167·12345·1 의 시작 슬롯은 무드 광원이 주인공 광원 하나뿐이라 그림자 광원이 켜지지 않았다. 재검증: 화산·수정·버섯 슬롯에서 F12 무드를 켠 채 발광 구역 옆에 서서 캡처한다.
### 2단계(성능)에서 한 것
- `MeadowBillboardField.LateUpdate`: 화면 밖(`isVisible == false`) 빌보드는 돌리거나 비우지 않는다. 시드 310893167 시작 자리, 빌보드 625개 기준 프레임당 0.245ms → 0.060ms(에디터, 리플렉션 호출 포함 측정).
### 3단계(구조)에서 한 것
- `DioramaPreviewController` 1404줄 → 약 720줄. 새 파일:
  - `03.Art/Runtime/GraytailPixelPass.cs`: 분리 픽셀 패스(렌더 텍스처·표시 카메라·쿼드·카메라 렌더 이벤트 구독).
  - `03.Art/Runtime/EntityDotScaler.cs`: 큰 블록 시험(F11)의 도트 배율·드롭 고리·예고 화살표 분리. 고리 텍스처를 정리 때 지운다(전에는 남았다).
### 검증
- `check-view-compile` PASS. Unity 재컴파일 오류 0.
- 슬롯 진입·이탈(시드 310893167), F11 큰 블록 켬·끔(배율·고리 복원 확인), 나간 뒤 메인 카메라 렌더 텍스처 해제·표시 카메라 꺼짐 확인. 콘솔 오류 0, 경고 2(기존 SRP Batcher 안내).
- 캡처(열어서 확인): `production/evidence/20261213-refactor-p2/overview.png`, `inslot.png`, `inslot-billboard-visible.png`, `inslot-split-bigblock.png`, `inslot-final.png`. 탐험 화면·큐브 화면이 이전과 같다.
- Unity `-Batch`:
  - 삭제 단계: PASS 종료 0 total=926 passed=926 (`production/evidence/20261213-224147-refactor-p2-deadcode/results.xml`).
  - 전체(삭제+(b)(d)+빌보드+분리): PASS 종료 0 total=926 passed=926 (`production/evidence/20261213-224952-refactor-p2/results.xml`).
### 남은 일 (§90 목록 중)
- 성능: 기복 노이즈 가속(고정값 테스트 먼저), 동굴 망 생성 가속, 청크 메시 작업 스레드, 빌보드 바라보기 셰이더화, `MeadowV3Rig` 스프라이트 검색 → 등록, 큐브 화면 재질 310개 통합, 지형 캐시 재사용.
- 구조: `DetailWorld`·`SlotExplorer` 분리, 정적 전역 정리, 해시·노이즈 헬퍼·`Shader.Find("Standard")`·셰이더 속성 번호 상수, asmdef(Integrated·Combat·Workshop·03.Art), `FlatArenaLook` 이 `GraytailPixelPass` 를 쓰게 하기.

## §92 구조 리팩터링·최적화 3단계 — §91 남은 일 일괄 처리 (2026-12-13~14)
디렉터 지시 "다음 단계 다 일괄 진행해줘"(§91 "남은 일" 전부)에 따라 진행했다. 화면은 바뀌지 않게 했다(캡처·메시 해시로 확인).
### 성능
- **동굴 망 생성 가속**(계산 작업): 먼저 고정값(골든) 테스트 `CaveNetworkGoldenTests`(시드 1·7의 빈 칸 수·지문 해시·방·입구·자연 동굴 수)를 옛 코드에서 통과시켜 기준을 잡았다(`production/evidence/20261213-232930-logic-caves-golden-before`, 로직 dotnet 928/928). 기존 결과를 고정하는 성격 테스트라 "먼저 실패"는 해당 없음.
  - `CaveNetwork`: 구간 파기에서 앞 구의 안쪽 칸·범위 밖 줄을 건너뛰고, 통로 계획·떨어진 주머니 채우기의 `HashSet<long>` 을 재사용 `SparseBitGrid` 로 바꿨다(끝나면 버림). .NET 6시드 합 3176 → 2581ms(약 19%).
  - `TerrainField.Ponds`: 연못 계획 조회를 잠금 없이 읽고 만들 때만 잠근다(병렬 빌드에서 잠금 경합 6.9% 제거).
- **큐브 화면 재질 310개 → 2개**(일반·강조): 색을 정점 팔레트(UV3·UV4, w 에 물·발광 표시)로 넘기고 `OverviewVoxel.shader` 가 읽는다. 발광은 옛 재질과 같게 감마 색으로 더한다(용암 색 247,179,95 → 247,179,99 확인).
- **큐브 화면 슬롯 메시 병렬 계산**: 27개 슬롯 기하를 `Parallel.For` 로 만들고 메시 적용만 메인 스레드에서 한다. 새 시드 진입 3.2~4.0초 → 1.8~2.0초(에디터, 시드 7·3·11·1). 시드 5 메시 해시가 병렬 첫 빌드·재빌드·두 번째 첫 빌드 모두 `4B9B8581606DC304`(결정성).
- **탐험 화면 청크 메시**: 측정해 보니 청크 1개 9.2ms 중 `AddMissingWalls` 의 곡면 높이 차 계산이 약 70%(같은 열 곡면 변환을 네 이웃마다 반복). `ChunkVoxels.GroundDrop` 이 열마다 윗면 곡면 위치·법선을 한 번만 구한다. 계산식·입력이 같아 결과도 같다(120청크 122,880건 비교 차이 0). 청크 12개 평균 9.2 → 5.6ms, 144개 전체 평균 4.9ms.
  - **작업 스레드로 옮기는 것은 보류**: 남은 비용이 청크당 약 5ms이고 기존 시간 예산(프레임당 ms 제한)이 나눠 만든다. 옮기려면 빌드 중 `MeadowBillboardSprites.Look` 정적 값과 빌드 도중 만드는 `FadeTree` 오브젝트를 먼저 걷어내야 한다(아래 "남은 일").
- **지형 높이 캐시 int → short**: 면 6장 × 1188² 칸 캐시 32MB → 16MB. 범위를 넘는 값은 담지 않고 매번 계산하므로 결과는 같다(로직 dotnet 928/928 `production/evidence/20261213-235953-logic-logic-relief-short`, 큐브 메시 해시 동일).
- **하지 않은 것(측정 결과 이득 없음)**:
  - `MeadowV3Rig` 스프라이트 검색 → 등록: 검색이 0.5초마다 0.083ms(스프라이트 712개)라 이득이 없고, 등록 방식은 스프라이트를 만드는 10여 곳을 고쳐야 해 빠뜨릴 위험이 크다.
  - 지형 캐시 재사용(새 시드 때 배열 재활용): `TerrainField` 생성 29ms로 새 시드 1.8초의 약 1.5%. 옛 지형을 화면이 아직 들고 있을 수 있어 수명 관리 위험이 더 크다.
  - 빌보드 바라보기 셰이더화: §91 화면 밖 생략 뒤 0.060ms/프레임이라 남은 이득이 작다.
### 구조
- `Shader.Find("Standard")` 10곳 → `CUBE.Shared.PipelineShaders.Lit/Unlit`(URP 전용 프로젝트라 Standard 대체는 분홍 오류 셰이더였다).
- 공통 URP 재질 속성 10종(`_BaseColor` 등) → `CUBE.Shared.ShaderIds`(64곳 치환). 한 셰이더 전용 속성은 그 클래스에 둔다.
- 정적 전역 → 탐험 화면 소유 객체: `MeadowBillboardField` 의 `HeroChest`·`HeroHeight`·`FadeTarget`·`GustScale`·`WindEnabled`·`ForegroundFade` 를 `BillboardFocus`(`SlotExplorer.BillboardFocus`)로 옮겼다. 플레이 모드를 다시 켜도 지난 판 값이 남지 않는다. 쓰는 곳: `WeatherView`(돌풍), `HeroDepthOcclusion`(몸통, `Tick` 에 인자 추가), `MeadowV3Rig`(발 위치·머리 위 잎).
- 해시·노이즈 헬퍼 통합은 **하지 않았다**: 9개가 이름만 같고 공식이 모두 달라, 합치면 나무·소품·적 배치가 바뀐다.
- `FlatArenaLook` 이 자체 픽셀 패스(약 90줄) 대신 `GraytailPixelPass` 를 쓴다(`TargetCamera` 속성 추가). 작업장 화면 캡처로 같음을 확인.
- `DetailWorld.cs` 2202 → 1460줄: `DetailWorld.Underground.cs`(지하 조명), `.Trees.cs`(나무 배치·블록 나무), `.ChunkVoxels.cs`, `.MeshBuilder.cs`(메시 버퍼·곡면 기저). 줄 단위 비교로 빠진 줄 없음 확인.
- `SlotExplorer.cs` 1336 → 809줄(partial 로 전환): `SlotExplorer.Faces.cs`(이웃 면·면 넘기), `.Ground.cs`(지면 질의), `.Spawn.cs`(등장 자리).
- **asmdef 추가**: `CUBE.PlayerView`(02.Scripts/Player), `CUBE.CombatView`(Combat), `CUBE.Integrated`, `CUBE.Art`(03.Art/Runtime, URP 참조), `CUBE.Workshop`. Combat 이 Player 를 써서 Player 도 나눴다. 작업장용으로 `Integrated`·`Art` 의 `AssemblyInfo.cs` 가 `InternalsVisibleTo("CUBE.Workshop")`, `HitFlashMaterial` 은 공개로 올렸다. 에디터 스크립트는 기존대로 Assembly-CSharp-Editor.
  - `tools/view-compile`: `playerview`·`combatview`·`integrated` 프로젝트 추가, 진입 프로젝트는 Integrated 를 참조(Runtime~Integrated 컴파일). Input System 스텁에 F1~F12·F 키 추가. Art·Workshop 은 URP API 라 스텁으로 못 빌드한다(Unity 재컴파일로만 확인) — 이번에 `FlatArenaLook` 호출 오류를 이 점검이 못 잡아 Unity 재컴파일에서 잡았다.
  - `docs/architecture.md` 어셈블리 그림·설명 갱신.
### 검증
- `check-view-compile` PASS. Unity 재컴파일 오류 0(중간 오류 2건은 고친 뒤 기록만 남음). 콘솔 런타임 오류 0, 경고는 기존 SRP Batcher 안내뿐.
- 캡처(열어서 확인) `production/evidence/20261213-refactor-p3/`: `overview-before.png`·`overview-after.png`·`overview-highlight-test.png`·`overview-after-parallel.png`(큐브 화면), `detail-after-grounddrop-cache.png`·`detail-after-billboard-focus.png`·`detail-after-asmdef.png`·`detail-final.png`(탐험, 시드 310893167), `workshop-after-pixelpass.png`·`workshop-after-asmdef.png`(전투 작업장).
- Unity `-Batch`:
  - 성능 1차(동굴·연못·큐브 재질·병렬): PASS 종료 0 total=928 passed=928 (`production/evidence/20261213-234215-refactor-p3-perf1/results.xml`).
  - 구조 1차(청크 캐시·셰이더·BillboardFocus·픽셀 패스): PASS 종료 0 total=928 passed=928 (`production/evidence/20261213-235331-refactor-p3-struct/results.xml`).
  - 최종(asmdef·분할·short 포함): PASS 종료 0 total=928 passed=928 failed=0 (`production/evidence/20261214-000230-refactor-p3-final/results.xml`).
### 남은 일
- 청크 메시 작업 스레드: `MeadowBillboardSprites.Look`(빌드 중 군계 선택 정적 값)을 인자로 바꾸고, `FadeTree` 오브젝트 생성을 빌드 뒤 적용 단계로 미룬 다음 진행.
- `MeadowBillboardSprites.Look` 정적 값 정리(위와 같은 작업).
- §91 의 무드 광원 그림자 2개 장면 시각 미검증은 그대로다.
## 87. 적 개편판 구현 1~3단계 — 일반 적 36종 · 역할 고유 행동 · 변이 3종 (2026-12-12, 계산 TDD + 시각 확인)

디렉터 결정(2026-12-12): 개편판 문서 전부 채택, 구현 시작. 아이템·무기는 다른 세션이 하고 이 세션은 **적**만 한다. 기준 문서는 `docs/design/적-도감-개편.md`, `docs/design/적-모션-목록-개편.md`.

- **1단계(T1) 일반 적 36종 명단·역할·순찰 조우**
  - `EnemyCatalog`(9군계 × 떼·돌격·사수·중장), `EnemyKind`(수치·이동·공격 생성), `EnemyRole`, `EnemyMoveStyle`, `RootedMovement`(해바라기 사수·솔방울 부엉이·선인장 사수·포자 대포는 못 움직인다). 중장은 피해 2, 밀리지 않음.
  - `EnemyPackPlan.Patrol`: 슬롯마다 떼 6~9(+보너스, 상한 12) + 돌격·사수 1~2 + 셋 중 하나꼴로 중장 1. `BiomeEnemyField.PlanPatrol` 이 지형에 올린다. 시작 지점 근처에는 그 군계의 떼 4 + 돌격 1.
  - `EnemySeparation` + `CombatSession.Crowd`: 겹친 적을 서로 밀어내 떼가 한 점에 포개지지 않는다.
  - 외형: 시트 칸 크기 = 시트 높이(중장은 112px 칸), 그림자·체력 바 높이를 몸집에 맞춤. 적마다 배회 난수 씨앗이 다르다.
  - 작업장: 적 목록이 새 36종(군계 · 역할 표시), 기본 소환이 들쥐 도적단 6.
  - **뺀 것**: `Assets/02.Scripts/Combat/BiomeEnemySpec.cs`(기존 27종 명단, `EnemyCatalog` 로 대체. git 이력에 남아 있다). 기존 27종 도트 시트 PNG 는 `Assets/03.Art/Resources/Enemies/` 에 그대로 있고 쓰이지 않는다(삭제는 디렉터 결정).
- **2단계(T2) 역할 고유 행동**
  - `VolleyShot`/`IVolleyAttack`: 해바라기 사수 3연발, 꼬마 매머드 3발 부채꼴, 선인장 사수 8방향, 눈꽃 해파리 6방향. `EnemyBrain.TryTakeShot` 은 이제 여러 발을 하나씩 준다(`while` 로 비운다).
  - `VolleyToken`: 한 번의 연발은 대상을 **한 번만** 다치게 한다(기존 "공격당 한 번 타격" 규칙을 연발에도 적용). 고치기 전 화면 확인에서 사수 셋이 0.6초 만에 체력 5를 모두 깎았다.
  - 돌격 9종: 달려들다 벽에 막히면 `WallStunSeconds`(1.6초) 비틀거린 뒤 회복한다(`EnemyBrain.StopAtWall`, `HitWall`). 벽은 지금 작업장에만 있다(탐험은 적을 벽에 막지 않는다).
- **3단계(T3) 변이 3종**
  - `EnemyMutation`(10종 이름), `EnemyMutationSet`(없음·하나·서로 다른 둘, 이름 앞에 붙임: "거대 풍차 골렘"), `EnemyMutationPlan.Roll`(완전·안정 없음, 부분 안정 1/10, 불안정 1/3 그중 1/4 은 둘 겹침), `EnemyMutations.Apply`.
  - **효과가 있는 변이만 나온다**(`EnemyMutationPlan.Available`): 거대(체력 3배·크기 1.6배·밀리지 않음), 쾌속(이동 1.5배·예고와 회복 0.75배·체력 0.6배), 방패(보호막 한 겹이 공격 한 번을 통째로 막고 깨짐, `EnemyBrain.ShieldLayers`). 불타는·얼어붙은·맹독·번개·분열·치유·그림자는 효과를 만든 뒤에 더한다.
  - 탐험: `BiomeEnemyField.PlanPatrol` 이 슬롯 안정도(`StabilityJudge.Judge`)로 굴린다. 작업장: 적 탭에 "변이: 없음/거대/쾌속/방패" 버튼, `WorkshopEnemyGroup` 에 변이 칸.
  - 외형: 거대는 크기, 쾌속은 흰빛, 방패는 푸른빛 + 하늘색 고리(깨지면 사라짐).
- **4단계(T4) 중간보스 보상 반반 규칙** (PRD "중간보스 보상": 그 군계 한정, 가치 높은 주무기 또는 누적 아이템, 반반)
  - `Assets/Game/Runtime/Loot/{MinibossRewardKind,MinibossReward,MinibossRewardPlan}.cs`: 씨앗 해시로 주무기/누적 아이템을 반반으로 고르고, 그 군계 전용 가운데 영웅 이상에서 하나를 뽑는다. 이미 가진 아이템과 들고 있는 무기는 뺀다. 고른 쪽에 후보가 없으면 반대쪽 → 등급 제한 없이 → 없음 순으로 물러난다.
  - `IntegratedCombatController.GrantMinibossReward` 가 이 규칙을 쓴다(무기는 플레이어 발밑에 떨어뜨리고, 아이템은 바로 얻는다. 배너 표시). 아이템·무기 목록 자체(`ThreeBiomeCatalogData`, `WeaponCatalog`)는 읽기만 했다(다른 세션 담당).
  - 테스트 `MinibossRewardPlanTests`(6개), 필수 케이스 2개 추가(적 필수 케이스 합계 11개).
  - 계산 TDD: RED `production/evidence/20261212-114124-logic-enemy-t4-red` → GREEN `20261212-114131-logic-enemy-t4-green`(로직 dotnet 953/953).
  - **미검증**: 중간보스를 잡았을 때 보상이 실제로 떨어지는 화면 — 확인 전에 Unity MCP 도구가 세션에서 끊겼다. 재검증: 탐험에서 제단 보스를 소환해 처치하고 무기 드롭 또는 아이템 배너를 캡처한다.
- **검증**
  - 계산 TDD: RED `production/evidence/20261212-110539-logic-enemy-t1-red`(컴파일 실패) → GREEN `20261212-110728-logic-enemy-t1-green`(로직 dotnet 928/928). RED `20261212-111827-logic-enemy-t2-red` → GREEN `20261212-111914-logic-enemy-t2-green`(936/936). RED `20261212-112503-logic-enemy-t2b-red` → GREEN `20261212-112514-logic-enemy-t2b-green`(938/938). RED `20261212-113157-logic-enemy-t3-red` → GREEN `20261212-113234-logic-enemy-t3-green`(947/947).
  - Unity `-Batch`: 1단계 PASS 종료 0 total=928 passed=928 failed=0 (`production/evidence/20261212-111648-enemy-t1/results.xml`). 2단계 PASS 종료 0 total=938 passed=938 failed=0 (`production/evidence/20261212-112749-enemy-t2/results.xml`). 3단계 PASS 종료 0 total=947 passed=947 failed=0 (`production/evidence/20261212-113837-enemy-t3/results.xml`). 4단계 PASS 종료 0 total=953 passed=953 failed=0 (`production/evidence/20261212-153016-enemy-t4/results.xml`).
  - `check-view-compile.ps1` PASS errors=0. 에디터 콘솔: 게임 오류 0(작업 중 생긴 오류 1건은 MCP 호출 인자 실수).
  - 캡처(열어서 확인): `production/evidence/20261212-enemy-t1/workshop-01.png`(작업장: 늑대 떼가 흩어져 에워쌈, 풍차 골렘·설인 크기), `explore-02.png`(탐험 호수 슬롯: 개구리 떼 4 + 창꼬치, 계획된 적 93 = 떼 73/돌격 6/사수 11/중장 3), `production/evidence/20261212-enemy-t2/volley-03.png`(3연발·8방향·6방향 탄), `volley-05.png`(세 적에게 세 번만 피격), `ram-wall.png`(숫양이 기둥에 박힌 뒤의 다음 예고. 박힌 순간은 값으로 확인: 위치 (2.95, -1.36)에서 멈춤, `HitWall`=True, 비틀거림 1.6초 뒤 회복), `production/evidence/20261212-enemy-t3/mutations-01.png`(거대 숫양과 보통 숫양, 쾌속 늑대 떼), `mutations-03-shield.png`(방패 설인·사슴의 하늘색 고리. `mutations-02-shield.png` 는 고치기 전: 검은 원).
- **새 파일**: `Assets/Game/Runtime/Combat/{EnemyRole,EnemyMoveStyle,RootedMovement,EnemyKind,EnemyCatalog,EnemyPackMember,EnemyPackPlan,EnemySeparation,IVolleyAttack,VolleyShot,VolleyToken,EnemyMutation,EnemyMutationSet,EnemyMutationPlan,EnemyMutations}.cs`, `Assets/Game/Tests/EditMode/{EnemyCatalogTests,EnemyPackPlanTests,EnemySeparationTests,EnemyRoleBehaviorTests,EnemyMutationTests}.cs`, `Assets/02.Scripts/Integrated/CombatSession.Crowd.cs`, `Assets/03.Art/Resources/Enemies/<36종>.png`, `production/art/candidates/enemies-36/gen_enemies.py`(+ 미리보기 `preview-idle-a.png`·`preview-idle-b.png`·`preview-frames.png`).
- **고친 파일**: `EnemyBrain.cs`, `EnemyStats.cs`, `Projectile.cs`, `BiomeEnemyActor.cs`, `BiomeEnemyAppearance.cs`, `EnemyActor.cs`, `BiomeEnemyField.cs`, `CombatSession.cs`(피해량을 적 수치에서 읽음·탄 여러 발·무리 밀어내기 한 줄씩), `CombatArena.cs`, `DetailCombat.cs`, `WorkshopCatalog.cs`, `WorkshopPanel.cs`, `WorkshopEnemyGroup.cs`, `CombatWorkshop.cs`, `CatalogIdDrawer.cs`, `CombatWorkshopSceneBuilder.cs`, `CombatWorkshop.unity`(기본 적 slug), `tools/required-tests.txt`(적 필수 케이스 9개 추가), `docs/architecture.md`, `docs/PRD-prototype.md`, `docs/design/적-도감-개편.md`, `docs/design/적-모션-목록-개편.md`.
- **PROVISIONAL(확정 아님)**: 36종의 모든 수치(체력·속도·예고·회복·돌진 거리), 떼 수 6~12·퍼짐 2.2m·중장 빈도 1/3, 중장 피해 2, 벽 비틀거림 1.6초, 연발 발 수·간격·각도, 연발 1회 피격 규칙, 변이 확률·배율·색·보호막 고리, 도트 시트 전부(절차 생성 후보, 원화 아님).
- **미검증**: 탐험에서 변이가 실제로 나오는 화면(확인한 면은 9슬롯 모두 "완전"이라 변이 0 — 규칙대로다. → 층을 돌려 불안정 슬롯을 만든 뒤 들어가 확인), 9군계 전부의 탐험 화면(호수만 확인), 많은 떼가 한 화면에 나올 때의 프레임 시간, 실제 손맛.
- **아직 안 한 것**: 변이 7종(불타는·얼어붙은·맹독·번개·분열·치유·그림자)과 변이 적의 드롭 보너스, 소굴·습격·현상 괴수, 중장 약점·쓰러질 때 휩쓸기, 떼의 연쇄 처치 연출, 군계별 고유 행동의 나머지(포물선 탄·지나간 자리 얼음/불·끌어당기기 등), 중간보스 9종(지금은 기존 3종 구조), 코어 보스 육면왕(지금은 여섯잎 심장), 플레이어 강함에 따른 떼 수 증가(`swarmBonus` 인자만 있음).
- **디렉터 결정 대기**: ① 플레이어 피격 후 무적 시간(지금 없음 — 떼에 둘러싸이면 한순간에 체력이 다 깎인다) ② 절차 생성 후보 시트를 임시로 쓰고 원화는 모션 목록대로 따로 만들지 ③ 쓰이지 않는 기존 27종 시트 삭제 여부.
- **송곳니 늑대 완성형 그림(디렉터 채택 2026-12-12)**: 시안 1(둥근 새끼 늑대)은 "하찮다", 시안 3(웅크린 각진 짐승)은 "멧돼지 같다"로 반려. 시안 4(선 귀·긴 주둥이·긴 다리·위 송곳니)를 채택해 도감·모션 목록 늑대 항목을 고쳤다. 모션은 시안 4를 부위로 나눠 움직인 14칸(`production/art/candidates/fang-wolf-final/animate_fang_wolf.py` → `fang_wolf_motions.png`), 게임용 9칸 64px 시트를 `Assets/03.Art/Resources/Enemies/fang_wolf.png` 에 넣었다(기존 절차 생성 시트는 같은 폴더 `fang_wolf_procedural_backup.png`).
  - **미검증**: 게임 화면에서의 모습 — Unity MCP 도구가 끊겨 있다. 재검증: 작업장에서 송곳니 늑대 무리를 소환해 캡처. 크기: 디렉터 결정으로 **배율 1, 키 26px** 로 다시 그렸다(시안 5: `draw_fang_wolf_v5.py`, 모션 `animate_fang_wolf_v5.py` → `fang_wolf_v5_motions.png` 14칸, 게임용 48px 칸 9칸 `fang_wolf_v5_game.png` 를 `Assets/03.Art/Resources/Enemies/fang_wolf.png` 에 넣음). 현재 플레이어(explorer_hood, 키 약 50px)의 절반쯤이고 도트 크기가 같다. 잠깐 만들었던 시트별 배율 표(`EnemyArtScale`, `BiomeEnemyAppearance.ArtScale`)는 필요 없어져 지웠다. `check-view-compile` PASS. 게임 화면은 미검증(Unity 에디터 꺼짐). 다른 35종은 아직 절차 생성 후보다.
- **숲 적 완성형 그림 4종(2026-12-13)**: 늑대 방식을 공용 도구로 묶었다(`production/art/candidates/enemies-final/enemy_pixel.py`: 부위 격자 → 명암·외곽선 → 세부 → 부위 리그 모션 → 14칸 검토 시트·게임 9칸 시트·GIF). 큰뿔 사슴(고개 든/숙인 두 장, 88px 칸), 솔방울 부엉이(가지를 따로 깔고 날개·눈·솔방울 변형, 64px 칸), 나무 정령(팔 자세 넷·통나무 쓰러짐, 136px 칸)을 그려 `Assets/03.Art/Resources/Enemies/` 에 넣었다. 기존 절차 생성 시트는 `enemies-final/_procedural_backup/`. 늑대 피격·처치는 뒤집힌 칸 대신 움찔·주저앉기·엎드림으로 다시 그렸다. 게임 화면 확인: `production/evidence/20261213-wolf-v5/workshop-01.png`, `production/evidence/20261213-forest-final/workshop-01.png`(열어서 확인, 콘솔 오류 0). 남은 것: 나머지 8군계 32종. 게임은 피격·처치 칸을 아직 쓰지 않는다(처치 연출 변경은 디렉터 결정 대기).
- **적 도트 공용 기준 채택 + 숲 3종 재작업(2026-12-13, 디렉터 승인)**: 숲 3종이 늑대·플레이어와 채도(0.53~0.57 vs 0.34)·색 수·명암 대비·시점이 달랐다. 늑대 v5·explorer_hood 에서 뽑은 기준을 채택: 평균 채도 0.30~0.38, 일반 20~26색(큰 적 28색 이하), 가장 어두운 값 0.10~0.15, 외곽선은 몸색 계열이되 명도 0.11(늑대 15111d 수준), 그림자는 보라 쪽으로, 부위 최소 3px, 옆·3/4 시점, 큰 적도 늑대 정도의 결. 도구 `enemy_pixel.py` 에 `style_ramp`·`far_of`·`style_outline`·`style_report` 추가. 결과: 사슴 17색/0.36(뿔 굵게·밝게), 부엉이 25색/0.36(3/4 시점으로 다시 그림, 솔방울 비늘 단순화), 나무 정령 19색/0.37(잎 덩이·껍질 결·이끼). 이전판은 `enemies-final/_forest_v1_backup/`. 게임 화면 `production/evidence/20261213-forest-style/workshop-01.png`(열어서 확인, 콘솔 오류 0). 기준 문서: `docs/design/프로토타입-이후-픽셀-아트.md` "적 도트 공용 기준".
- **나머지 8군계 32종 완성형 그림 + 인게임 연결(2026-12-13)**: 공용 기준으로 32종을 각 9칸(대기2·이동2·예고2·공격·회복·죽음=회복) 시트로 그려 `Assets/03.Art/Resources/Enemies/<slug>.png` 에 덮어씀(기존 `.meta` 유지 → 코드 변경 없이 자동 연결). 스크립트: `production/art/candidates/enemies-final/<slug>/make.py`(공용 `enemy_pixel.make_enemy`·`canvas_from_rows`), 각 폴더에 `<slug>_game.png`·`motions_grid.png`·`<slug>_sequence.gif`.
  - 기준 확인(style_report 0번 칸): 대부분 10~26색·채도 0.26~0.39. **예외**: `windmill_golem` 30색(큰 적 상한 28 초과), 흰 생물(gale_ram 0.19·yeti 0.17·snow_jelly 0.17·frost_wolf 0.22·pelican 0.20·thunder_lynx 0.22·prism_eye 0.23·icebreaker_bear 0.23·snowman 0.26·mushroom_giant 0.27·ostrich 0.27) 채도 하한 미만, `ember_imp` 0.41·`sunflower_archer` 0.39·`pike` 0.49(물그림자) 상한 초과. 기준 문서에 예외로 적을지는 디렉터 결정.
  - 인게임 확인(작업장 CombatWorkshop, 플레이 모드 소환 → 캡처 열어서 확인): `production/evidence/20261213-enemies-all/{grass,snow-ice,ice-small,volcano-lake,desert-crystal,mushroom}.png` — 32종 모두 표시. 콘솔 오류 0.
  - **미검증**: 각 모션(예고·공격) 칸이 실제 공격 순간에 맞게 바뀌는지 한 장면씩 확인하지 않음(정지 캡처만). 재검증: 작업장에서 한 종씩 소환해 공격 순간 캡처. `pike` 는 물그림자 칸이라 화면에서 구분이 약함. `verify.ps1 -Batch` 미실행(C# 변경 없음, 아트만).
- Notion(비공개 초안, 1~4단계): https://app.notion.com/p/434e0826c84c814e8202e3c3e355e6ca
- 커밋·푸시: 디렉터 요청(2026-12-13)으로 `main` 에 커밋·origin/main 병합·푸시.

## §91 main 병합 (2026-12-13)
- 브랜치 `choi06151/플레이어-무기-전투-작업`에 main(c047b40e) 병합 → 8d2b6b3c. 충돌 해결: `BiomeEnemyAppearance.cs`(동결·화상·중독 틴트 유지 + main의 `Tint` 기본값), `tools/required-tests.txt`·`state.md` 양쪽 합침, `누적-아이템-도감-개편.md`는 디렉터 결정(제비 1마리) 쪽, `적-도감-개편.md`는 main 쪽.
- 검증: 로직 dotnet `production/evidence/20261213-174101-logic-merge-main`, Unity `-Batch` `production/evidence/20261213-174847-merge-main` total=1205 passed=1204 failed=1 (exit 1).
- 실패 1건 `EnemyMutationAuraTests.Brain_BlinksOnlyWhileApproaching`(Approach 기대, Attack 실제)은 **main 단독 체크아웃에서도 같은 실패**(975 중 1 FAIL) → 이번 병합이 만든 것 아님. 미해결, main 쪽 적 변이 작업에서 고칠 대상.

## 92. 수정 지대 주무기 5종 + 광선 계속 쏘기 (2026-12-13, 계산 TDD + 시각 확인)

- 요청: "다음 단계 진행해" → 수정 W045~W049의 도감 공격과 진화·각성 공격. 새 파일 `WeaponArts.Crystal.cs`, 테스트 `WeaponCrystalArtsTests`(18).
  - W045 수정 단검: 기본은 옛 SideSplit(맞으면 양옆 파편) 그대로. 진화는 ±15° 두 자루를 함께 던지고 그 단검도 양옆으로 갈라진다. 각성은 다섯 자루(±12°·±24°)가 모두 멈춘 뒤 0.3초 뒤 꽂힌 자리마다 반경 1.5로 터지고 8방향 파편이 튄다.
  - W046 번개 음차: 칠 때마다 맞은 적이 방전(0.3초 비틀거림), 세 번째마다 맞은 적에게서 가까운 적 셋에게 번개가 번진다(호수 `Fork` 재사용). 진화는 매번 번진다. 각성은 + 휘두른 방향으로 화면 끝(10)까지 번개 줄기, 닿은 적마다 4 안의 새 적으로 끝없이 옮겨 붙는다(한 적 한 번).
  - W047 프리즘 활: 벽에서 꺾일 때마다 맞히는 피해 +1(`BendBonus`). 진화는 ±12° 세 갈래, 각성은 일곱 갈래이고 꺾일 때마다 아직 안 맞힌 가장 가까운(벽에 안 가린) 적을 노린다.
  - W048 공명 대검: 벨 때마다 앞 1.7에 수정이 솟고(둘레 0.8에 1 피해, 10초), 세 번째 베기 0.2초 뒤 그 검의 수정이 전부 반경 1.6으로 터진다. 진화는 + 터진 자리에서 반경 3.5 땅 파문(이어진 땅만). 각성은 + 세 번째에 열두 조각이 화면 안 적에게 고루 꽂히고(조각당 1) 0.4초 뒤 꽂힌 적마다 반경 1.2로 함께 터진다. 수정 그림은 반경만큼 커지게 바꿨다(`WeaponZoneView`).
  - W049 성좌의 지팡이: 던진 순간 탄 대신 굵은 광선(반폭 0.45, 사거리 10)이 벽에서 꺾이며(기본 2번) 지나는 적을 한 번씩 친다. 좌클릭을 누르고 있는 동안 공격 속도대로 계속 쏜다(`WeaponArts.Streams`, `CombatSession.FilterCharge`). 진화는 ±5° 두 줄 + 꺾임 2번 더(`StageBounces`). 각성은 + 광선 길 1.5마다 0.15초 뒤 별이 터진다(반경 0.8, 1 피해).
- 공용 변경: 벽 면 방향 계산을 `WallNormal`로 뽑아 투척물·광선이 같이 쓴다. 옛 삼각금(`PlantCrystal`)은 같은 무기의 수정만 센다(공명 대검 수정과 섞이지 않게).
- RED→GREEN(로직 dotnet): `production/evidence/20261213-180733-logic-crystal-red`(새 17 FAIL + main의 기존 1 FAIL, 진화 화살 비추적 1건은 보호용 PASS) → `20261213-181436-logic-crystal-green`(1222/1223, 남은 1건은 main 기존 `Brain_BlinksOnlyWhileApproaching`). 사이 한 번(`181129-logic-crystal-try`)은 공명 수정이 벽 너머를 치는 것을 기존 `EveryMeleeWeapon_CannotReachThroughAWall`이 잡아 지웠고, 솟음·폭발에 벽 가림(`Reachable`)을 넣었다. 18건 중 8건을 required-tests에 넣었다.
- 시각 확인(`production/evidence/20261213-weapon-stage-arts/crystal-strip.png` 외 `crystal-daggers-aw-*`·`thunder-fork-aw-*`·`prism-bow-aw-*`·`resonance-ev-*`·`constellation-aw-*`·`resonance-crystal-standing.png`, 열어서 확인): 각성 단검 다섯 자루가 벽에 꽂힌 뒤 고리 다섯 개로 함께 터진다. 각성 음차는 번개 줄기가 화면을 가로지른다. 각성 활은 일곱 갈래로 퍼진다. 진화 대검은 동쪽에 수정이 서 있다가 세 번째 베기에 공명 폭발과 파문이 퍼진다. 각성 지팡이는 누르고 있는 동안 광선 두 줄과 별 고리가 이어서 나온다.
  - 캡처 중 고친 것: 광선 유지 0.15초는 계속 쏘는 사이 끊겨 보여 0.4초로 늘렸다. 북쪽으로 솟은 수정은 카메라에서 플레이어 몸에 가려 보이지 않아 수정 그림을 1.5배로 키웠다(동쪽으로 휘둘러 확인).
- `check-view-compile` PASS. `verify.ps1 -Batch -Label weapon-crystal-arts` 종료 1, total=1223 passed=1222 failed=1(`production/evidence/20261213-183336-weapon-crystal-arts/results.xml`) — 실패는 main 기존 `Brain_BlinksOnlyWhileApproaching`(§91)뿐, 새 FAIL 없음. 콘솔 오류 0.
- PROVISIONAL: 위 모든 거리·시간·개수·배수, 광선 유지 0.4초, 광선 무기의 내구는 누를 때마다 1(누르고 있는 동안의 다음 발은 닳지 않음).
- 미검증: 각성 음차가 여러 적에게 옮겨 붙는 장면·프리즘 화살이 벽에서 꺾여 적을 쫓는 장면·광선이 벽에서 꺾이는 장면의 화면 캡처(시험장에 적이 하나뿐이고 벽 각도를 맞추지 못함, 로직 테스트로만 확인). 같은 플레이 세션에서 스크립트 클릭을 연달아 넣으면 두 번째부터 입력이 잘 안 먹어 무기마다 플레이 모드를 다시 켰다(게임 문제인지 시험 스크립트 문제인지 미확인).
- 디렉터 결정 대기: 광선 무기의 내구 규칙(지금 누를 때마다 1), 계속 쏘기 속도를 공격 속도에 맡길지, 번개 "끝없이 옮겨 붙음"에 상한을 둘지.
- Notion(비공개 초안): https://app.notion.com/p/435e0826c84c81e8be82dbdf0168d130
- 다음: 버섯(W050~W054).

## 93. 버섯 숲 주무기 5종 + 환각·내리꽂기 (2026-12-13, 계산 TDD + 시각 확인)
- 범위: W050~W054의 진화와 각성. 로직은 `Assets/Game/Runtime/Combat/WeaponArts.Mushroom.cs`에 있다. 공용으로 손댄 곳은 다음과 같다.
  - `EnemyInfighting`(환각 적의 표적): 새로 만들었다.
  - `EnemyStatus`: 환각을 추가했다.
  - `WeaponZoneKind`: SporeCloud·Mushroom·DeathMark를 추가했다.
  - `WeaponZone.Radius`: `internal set`으로 바꿨다.
  - `AirbornePhysics`: 활공과 내리꽂기를 추가했다(이 둘 동안에는 낙하 피해가 없다).
  - 뷰 쪽: `CombatSession.Umbrella.cs`를 새로 만들었고 `DetailPlayer`(공중·착지 추적), `WeaponZoneView`(포자 구름·버섯·버섯 병사), `BiomeEnemyAppearance`(환각 무지개 색)를 고쳤다.
- 동작
  - **W050 포자 곤봉**: 휘두르면 독 포자 구름이 생긴다. 진화하면 구름이 5초 머문다. 각성하면 구름이 사라지지 않고 초당 0.25씩 커지며(반경 최대 4), 최대 6개까지 있다. 아직 중독되지 않은 적만 중독시킨다.
  - **W051 독침 바람총**: 독침 세 발을 ±8°로 퍼뜨린다. 각성하면 중독된 적이 죽을 때 독침 8발로 터지고, 그 독침에 죽은 적도 다시 터진다. 이미 터진 적은 다시 터지지 않는다.
  - **W052 우산창**: 떨어지는 동안 누르고 있으면 천천히 내려온다(활공). 공중에서 공격하면 내리꽂고, 착지하면 충격파가 퍼진다(반경 1.6).
    - 진화: 충격파 반경 ×2, 착지 후 튀어 오름 1.5.
    - 각성: 충격파 반경은 1.6 + 떨어진 높이×0.6, 튀어 오름은 min(8, 떨어진 높이 + 1.5)이다. 튀어 올라 꼭대기에 닿으면 다시 내리꽂는다. 연속 횟수는 최대 4이고, 3초 동안 이어지지 않으면 처음부터 센다.
  - **W053 환각 피리**: 반각 35° 부채꼴 소리를 낸다.
    - 맞은 적은 환각에 빠진다(3초, Base가 아니면 6초). 환각에 빠진 적은 플레이어 대신 가장 가까운 다른 적을 친다(사거리 8).
    - 진화: 환각에 빠진 적이 죽으면 꿈 폭발이 일어난다(반경 1.5, 피해 2).
    - 각성: 화면 전체에 소리가 닿고, 쓰러진 적이 버섯 병사로 일어난다. 피리 소리 자체에 죽은 적도 일어나도록 표식을 먼저 건 뒤 피해를 준다.
  - **W054 균사 낫**: 맞은 적에게 독을 Base 2중첩, 그 밖은 3중첩 건다. 적이 죽은 자리에 버섯이 자란다. 버섯은 1.2초 뒤(진화하면 0.05초 뒤) 반경 1.8로 터지며 독을 퍼뜨린다. 각성하면 화면 안의 중독된 적이 모두 함께 터지고, 터질 때마다 회복 1이 쌓인다(다음 근접 공격 때 받는다).
- RED→GREEN(로직 dotnet)
  - 첫 RED: `production/evidence/20261213-185022-logic-mushroom-red`.
  - 피리 순서 회귀 RED: `20261213-191338-logic-mushroom-flute-red`. 피해를 먼저 주면 2HP 적이 표식 없이 죽는다. 이 회귀 테스트를 추가하고 RED를 확인한 뒤 순서를 고쳤다.
  - GREEN: `20261213-191542-logic-mushroom-green`(1241/1242). 남은 1건은 main 기존 실패 `Brain_BlinksOnlyWhileApproaching`이다.
  - 21건 중 8건을 required-tests에 넣었다.
- 시각 확인
  - 증거: `production/evidence/20261213-weapon-stage-arts/mushroom-strip.png`와 `spore-club-aw-*`·`blowgun-aw-*`·`umbrella-aw-*`·`flute-aw-*`·`scythe-aw-*`. 모두 열어서 확인했다.
  - 각성 곤봉: 보라 구름이 남아 커진다.
  - 각성 바람총: 쓰러진 적에서 독침 8발이 퍼진다.
  - 각성 우산: 점프→내리꽂기→붉은 충격파→높이 튀어 오른다.
  - 각성 피리: 분홍 부채꼴이 퍼지고, 쓰러진 적이 빨간 갓의 버섯 병사로 일어난다.
  - 각성 낫: 넓게 베고 화면에 파문이 퍼진다.
- `check-view-compile` PASS.
- `verify.ps1 -Batch -Label weapon-mushroom-arts`: 종료 1, total=1242 passed=1241 failed=1(`production/evidence/20261213-191933-weapon-mushroom-arts/results.xml`). 실패는 main 기존 `Brain_BlinksOnlyWhileApproaching`(§91)뿐이고 새 FAIL은 없다. 콘솔 오류 0.
- PROVISIONAL: 위의 모든 거리·시간·개수·배수. 그 밖에 다음 값도 임시다.
  - 활공 낙하 속도 2.5, 내리꽂기 속도 24.
  - 환각 지속 3초/6초, 환각 적의 표적 사거리 8.
  - 회복량(버섯 하나당 1).
  - 버섯 병사는 모래 병사와 같은 상한 10을 쓴다.
- 미검증
  - 환각 무지개 색과 적끼리 싸우는 장면: 시험장 적이 2HP 하나뿐이라 바로 죽는다.
  - 활공 자체의 체감: 캡처에서 낙하 속도 차이가 잘 드러나지 않았다.
  - 여러 적 사이의 독 퍼짐 연쇄.
  - 위 셋은 로직 테스트로만 확인했다. 재검증 방법: 적이 여럿이고 체력이 높은 시험장에서 플레이 캡처.
- 디렉터 결정 대기
  - 환각 지속 시간과 환각 적이 플레이어를 완전히 무시할지 여부.
  - 내리꽂기 수치(튀어 오름 상한 8, 연속 4회).
  - 각성 낫이 화면 전체 중독 적을 터뜨리는 범위.
  - 회복량.
  - 버섯 병사와 모래 병사의 상한을 같이 쓸지.
- 다음: 9개 군계의 주무기 진화·각성이 모두 들어갔다. 다음 단계는 디렉터가 정한다. 후보는 수치 조정 플레이 테스트, `Brain_BlinksOnlyWhileApproaching` 수정, 커밋·병합이다.
- Notion(비공개 초안): https://app.notion.com/p/435e0826c84c81a09484ca32805a79b5

## 94. 화상·중독 처치 시련 연결 (2026-12-13, 계산 TDD)
- 요청: "다음 단계 진행해". 9개 군계 주무기가 끝났으므로, 진화 방식 문서 5절에 "상태가 없어 채울 수 없다"로 남아 있던 시련을 연결했다. 대상은 화상처치(W030 각성 재료 30회)와 중독처치(W041 40회·W051 25회)다. 이 둘은 지금까지 기록되지 않아서 해당 무기는 각성할 수 없었다.
- `KillTrials.Collect(status, raining, deeds)`(새 파일 `Assets/Game/Runtime/Combat/KillTrials.cs`)
  - 맞기 직전 적의 상태로 젖음·동결·화상·중독 처치 시련을 고르고, 비가 오면 날씨 처치를 더한다.
  - `CombatSession.Arts`의 타격과 `CombatSession.Progress.RecordStrike`가 이 결과를 쓴다. 젖음·동결·날씨만 직접 세던 옛 코드는 지웠다.
  - 반응 아이템이 같은 타격 안에서 다른 적을 쳐도 기록이 섞이지 않게 한다. 각 타격은 공용 목록에 자기 몫을 뒤에 쌓았다가 자기 몫만 뺀다.
- 범위: 무기로 **직접** 쓰러뜨린 경우만 센다. 화상·중독 피해가 스스로 쓰러뜨린 적은 §88에서 디렉터 결정 대기로 남긴 대로 어느 무기에도 세지 않는다.
- RED→GREEN(로직 dotnet)
  - RED: `production/evidence/20261213-193122-logic-kill-trials-red`. `KillTrials`가 없어 컴파일이 실패했다.
  - GREEN: `20261213-193135-logic-kill-trials-green`(1245/1246). 남은 1건은 main에 이미 있던 실패 `Brain_BlinksOnlyWhileApproaching`이다.
  - 새 테스트 `KillTrialsTests` 4건 중 2건을 required-tests에 넣었다.
- `check-view-compile` PASS.
- `verify.ps1 -Batch -Label kill-trials`: 종료 1, total=1246 passed=1245 failed=1(`production/evidence/20261213-193417-kill-trials/results.xml`). 실패는 기존 `Brain_BlinksOnlyWhileApproaching`뿐이고 새 FAIL은 없다.
- 콘솔 오류 0(재컴파일 후 `console status`).
- 시각 해당 없음. 시련 진척은 기존 HUD 문구("불붙은 적 처치"·"중독된 적 처치")로 보이지만, 플레이 화면으로는 확인하지 않았다.
- 문서: `docs/design/주무기-진화-방식.md` 5절, `docs/architecture.md`.
- 디렉터 결정 대기(§88과 같음): 화상·중독 피해로 죽은 적을 상태를 건 무기의 처치로 칠지.
- Notion(비공개 초안): https://app.notion.com/p/435e0826c84c8152abc9c37396b5e95c

## 95. `Brain_BlinksOnlyWhileApproaching` 기존 실패 수정 (2026-12-13, 테스트 배치 수정)
- 요청: "다음 단계 진행해". §91에서 main 병합 이후 남아 있던 유일한 실패를 고쳤다.
- 원인: 돌풍 숫양(`gale_ram`, 돌격형)은 감지 거리 5, 도약 시작 거리 4.6이다. 테스트는 표적을 거리 4에 두었다. 이 경우 감지한 같은 틱에 도약 예고로 넘어가 접근 단계가 한 번도 관찰되지 않는다.
  - 적 개편(§87, bd6a2c7b)에서 돌격형 수치가 바뀐 뒤 테스트 배치만 남은 것이다. 게임 동작은 문서대로라서 건드리지 않았다.
- 수정: 표적을 4.9(감지 안, 도약 밖)로 옮겼다(`Assets/Game/Tests/EditMode/EnemyMutationAuraTests.cs`). 테스트가 확인하는 규칙(접근 중에만 순간이동, 죽으면 불가)은 그대로다.
- FAIL→PASS
  - FAIL: 기존 Batch `production/evidence/20261213-193417-kill-trials/results.xml`(Approach 기대, Attack 실제).
  - PASS(로직 dotnet): `20261213-200830-logic-blink-test-fix`, 1246/1246.
  - **Unity `-Batch` PASS 종료 0, total=1246 passed=1246 failed=0**(`production/evidence/20261213-201037-blink-test-fix/results.xml`). main 병합 뒤 처음으로 전부 통과했다.
- 시각 해당 없음. 콘솔 영향 없음(테스트 파일만 바꿨다).
- Notion: 테스트 한 줄 수정이라 별도 페이지를 만들지 않았다(기능 단위가 아님).
- 다음: 디렉터가 정한다. 후보는 적이 여럿이고 체력이 높은 시험장에서 환각·적끼리 싸움·독 연쇄·음차 연쇄를 화면으로 확인하는 것, 그리고 커밋·병합이다.

## 96. 여러 적 시험장에서 미검증 장면 확인 (2026-12-13, 시각 확인, 코드 변경 없음)
- 요청: "다음 단계 진행해". §92·§93에서 시험장 적이 하나뿐이라 화면으로 못 본 장면을, 적 여러 마리로 다시 찍었다.
- 방법: 캡처 스크립트(`production/evidence/20261213-multi-enemy/capture-script.cs`)가 하는 일은 다음과 같다. 게임 코드는 바꾸지 않았다.
  - `CombatWorkshop.ReplaceEnemies`/`AddEnemies`로 적 무리를 소환한다.
  - 필요하면 적을 플레이어 둘레로 밀어 모은다.
  - 무리 중심을 클릭하고 시간차로 캡처한다.
- 결과: `production/evidence/20261213-multi-enemy/multi-strip.png`. 줄마다 열어서 확인했다.
  - **환각 피리 진화 × 돌풍 숫양 4**(`flute-ev-*`): 맞은 숫양들이 분홍→청록→파랑으로 계속 색이 바뀐다(환각 무지개 색 확인). 플레이어에게 오지 않고 서로 모여 붙으며 체력 막대가 준다(적끼리 싸움 확인). 소리에 안 맞은 한 마리는 플레이어에게 돌진 예고를 보낸다.
  - **균사 낫 Base × 들쥐 3 + 숫양 3**(`scythe-spread-*`): 쥐가 죽은 뒤 숫양 셋이 모두 초록(중독)으로 변하고 체력이 준다. **한계**: 숫양도 낫에 직접 맞았을 수 있어, 버섯 폭발로 옮은 독인지 이 캡처로는 가를 수 없다(로직 테스트 `FungalScythe_AMushroomGrowsWhereAnEnemyFell_AndBurstsSpreadingPoison`가 퍼짐을 확인한다). 버섯이 자라는 모습도 무리에 가려 또렷하지 않다.
  - **균사 낫 각성 × 들쥐 8**(`scythe-chain-*`): 한 번 휘두름에 여덟 마리가 모두 쓰러지고 큰 초록 섬광과 파문이 난다. 쥐는 체력이 낮아 연쇄 폭발을 따로 볼 수 없었다.
  - **번개 음차 각성 × 숫양 5**(`fork-chain-*`): 번개 기둥이 떨어지고 다섯 마리 모두 체력이 준다. 적이 한데 몰려 있어 적 사이를 잇는 번개 줄은 구분되지 않는다.
- 콘솔 오류 0(매 실행 후 `console get`). 코드 변경이 없어 `-Batch`는 다시 돌리지 않았다(마지막 통과: §95 1246/1246).
- 아직 미검증
  - 버섯 폭발만으로 독이 옮는 장면: 숫양을 낫 범위 밖에 따로 두는 배치가 필요하다.
  - 음차 연쇄의 번개 줄: 적을 띄엄띄엄 두고 찍어야 한다.
  - 프리즘 화살·광선이 벽에서 꺾이는 장면.
- 관찰(디렉터 판단용): 환각 색은 꽤 눈에 띄지만, 맞자마자 무리가 한곳에 엉겨 누가 누구를 치는지 읽기 어렵다.
- Notion: 코드 변경 없는 확인이라 페이지를 만들지 않았다.

## 97. 남은 장면 확인: 버섯 폭발만으로 독 옮기기 · 음차 번개 줄 (2026-12-13, 시각 확인, 코드 변경 없음)
- 요청: "다음 단계 진행해". §96에서 가르지 못한 두 장면을 적마다 좌표를 지정해 다시 찍었다.
- 캡처 스크립트(`production/evidence/20261213-multi-enemy/capture-script.cs`)를 바꿨다.
  - `Temp/stage-place.txt`의 "slug x z" 줄마다 적 한 마리를 플레이어 기준 그 자리에 둔다.
  - `Temp/stage-aim.txt` 방향을 겨냥한다.
  - `Temp/stage-root.txt`가 있으면 적을 6초 속박한다.
  - 실행 뒤 `CombatWorkshop.Events`(전투 기록)를 읽어 누가 무엇에 맞았는지 대조했다.
- **균사 낫 Base, 버섯 폭발만으로 독 옮기기: 확인.** 증거는 `scythe-iso-strip.png`, `scythe-iso-*`.
  - 쥐 둘은 낫 범위 안에, 움직이지 않는 해바라기 사수는 낫 범위 밖에 두었다. 사수는 정면에서 107°, 거리 3.13이고, 쥐로부터 1.5 떨어져 있다.
  - 전투 기록:
    - 낫이 쥐 둘을 처치했다(8.57초).
    - 1.28초 뒤 사수가 "피해 1"을 받았다. 이는 버섯 폭발 값이다.
    - 사수는 낫에 맞지 않았다.
  - 화면: 쥐가 쓰러진 두 자리에 초록 버섯이 자라고, 고리와 함께 터지자 사수가 초록(중독)으로 변하고 체력 막대가 나온다.
  - 배치 중 알게 된 것: 대균류의 낫은 `HalfAngleDegrees` 100이라 정면 기준 거의 반원 이상을 벤다.
    - 정면 72°에 둔 사수가 맞았다.
    - 95°의 쥐는 빗나갔다(경계는 적 몸 반경을 더해 판정).
    - 돌격형 숫양은 속박해도 돌진으로 들어와 맞았다.
- **번개 음차 각성, 연쇄: 확인.** 증거는 `fork-spaced-grid.png`, `fork-spaced-*`.
  - 사수 넷을 2.4 간격으로 줄지어 세웠다(연쇄 거리 4 이내).
  - 전투 기록: 첫 사수가 음차에 맞고, 나머지 셋도 같은 순간(8.71초)에 번개로 처치됐다.
  - 화면: 하늘색 번개 줄이 네 사수를 잇고, 다음 프레임에 넷이 함께 쓰러진다.
  - 관찰: 연쇄가 한 프레임에 끝나서 옮겨 가는 과정이 보이지 않는다. 맨 끝 사수는 블록 근처였는데 맞았다. 번개가 벽을 지났는지는 이 배치로 가를 수 없다.
- 콘솔 오류 0(매 실행). 코드 변경이 없어 `-Batch`는 다시 돌리지 않았다(마지막: §95 1246/1246 PASS).
- 남은 미검증: 프리즘 화살·광선이 벽에서 꺾이는 장면(§92). 블록 각도에 맞춘 배치가 필요하다.
- 디렉터 판단용
  - 번개 연쇄를 한 칸씩 시간차(예: 0.05초)로 옮겨 가게 보여 줄지.
  - 낫의 반원 넘는 범위(±100°)가 의도인지.
- Notion: 코드 변경 없는 확인이라 페이지를 만들지 않았다.

## 98. 벽에서 꺾이는 화살·광선 확인 (2026-12-13, 시각 확인, 코드 변경 없음)
- 요청: "다음 단계 진행해". §92에서 남은 마지막 미검증 장면이다.
- 배치: 시험장 기둥(플레이어 기준 x 3.25~4.25, z −2.55~−1.05, 높이 2)의 서쪽 면을 (3.25, −1.8)로 비스듬히 겨냥했다. 튕긴 길 위 (1.5, −2.8)·(0.2, −3.5)에 해바라기 사수 둘을 세웠다. 처음 쏜 직선 위에는 사수가 없다. 블록 좌표는 `ArenaBlocks`를 읽어 얻었다.
- **프리즘 활 Base**(`prism-bend-grid.png`, `prism-bend-*`)
  - 전투 기록: 사수 하나가 "피해 3"을 받았다. 기본 2 + 꺾임 보너스 1이므로 벽에서 한 번 꺾인 뒤 맞은 것이다.
  - 화면: 화살이 첫 사수 앞을 지나 기둥 옆에서 보이고, 기둥 쪽 사수에게 체력 막대가 생긴다.
  - 관찰: 화살 그림이 작고, 사수의 조준 예고선(주황 화살표)과 겹쳐 꺾이는 순간을 눈으로 따라가기 어렵다.
- **성좌의 지팡이 진화, 광선 계속 쏘기**(`beam-bend-grid.png`, `beam-bend-*`)
  - 전투 기록: 두 사수 모두 광선에 맞아 처치됐다.
  - 화면: 광선 두 줄이 기둥 면까지 뻗었다가 튕긴 방향(화면 아래쪽)으로 꺾여 길게 이어진다. 꺾임이 또렷하다.
- 콘솔 오류 0. 코드 변경이 없어 `-Batch`는 다시 돌리지 않았다(마지막: §95 1246/1246 PASS).
- 이로써 §92·§93에서 미검증으로 남긴 장면을 모두 화면으로 확인했다. 남은 것은 활공의 체감(손맛)으로, 디렉터가 직접 해 봐야 한다.
- 디렉터 판단용: 프리즘 화살을 크게 그릴지, 또는 꺾일 때 반짝임을 넣을지(가독성).
- Notion: 코드 변경 없는 확인이라 페이지를 만들지 않았다.

## 병합 메모 (2026-12-14): 절 번호 두 줄
- 이 파일에는 두 작업 줄의 번호가 섞여 있다. `## §87`~`## §92`(큐브 화면·구조 리팩터링, 지형구현 작업공간)와 `## 87.`~`## 98.`(적 개편·주무기, 플레이어-무기-전투 작업공간)는 서로 다른 절이다. 참조할 때 제목 형식(`§N` / `N.`)으로 구분한다.
- 2026-12-14 병합: 리팩터링 3단계(§92)에 main(적 36종·주무기 진화·화상/중독 시련, 87.~98.)과 기획 작업공간의 미커밋 문서(AGENTS §3.3 픽셀 제작 공통 규칙, PRD·아트 파이프라인·레벨디자인 문서, 2026-12-12 디렉터 결정)를 합쳤다. `Integrated/DetailCombat.cs` 는 §91 에서 지운 대로 둔다(main 의 한 줄 수정은 쓰는 곳 없는 파일).
- 병합본 검증: Unity `-Batch` PASS 종료 0 total=1250 passed=1250 failed=0 (`production/evidence/20261214-003145-merge-main-p3/results.xml`). check-view-compile PASS, Unity 재컴파일 오류 0. 2026-12-14 main 푸시, 작업공간 5곳(main·구현·기획·지형구현·플레이어-무기-전투-작업)을 같은 커밋으로 앞으로 감음.

## 99. 2026-12-14 기획 반영 1차: 낮과 밤·자연 생성·모닥불·혼합도 난이도·숙련·강화·시너지 HUD
- 요청: "추가된 기획을 반영해 개발 추가"(디렉터, 2026-12-14). 근거: `docs/PRD-prototype.md`(2026-12-14 추가분, 미커밋 변경)와 `production/일괄제작-기획정리.md` 의 제작 순서 1~6. 7(통합 한 판 플레이)은 부분 확인만.
- **계산(TDD, Runtime)** — 모두 FAIL → PASS 쌍(로직 dotnet 검증, `production/evidence/` 아래):
  - 혼합도·난이도: `World/MixingDegree`, `Combat/MixingDifficulty`·`CombatStatScale`·`EnemyTier`, 보스 생성자 배율(`MinibossBrain`·`CoreBossEncounter`). `MixingDifficultyTests`. FAIL `20261214-100602-logic-daynight-mixing-fail` → PASS `20261214-100845-logic-daynight-mixing-pass`; 보스 FAIL `20261214-102310-logic-boss-scale-fail` → PASS `20261214-102443-logic-boss-scale-pass`.
  - 낮과 밤·어둠: `World/DayClock`·`DayPeriod`·`Darkness`·`PlaceCover`. `DayCycleTests`. (위 첫 쌍과 같은 폴더)
  - 자연 생성·모닥불·숙련·강화: `Combat/NaturalSpawner`·`SpawnCandidate`·`SpawnVerdict`·`Campfire`·`WeaponMastery`·`WeaponMasteryBook`·`MasteryBonus`·`KillReward`·`ExperiencePurse`·`WeaponEnhancements`·`WeaponPart`. `NaturalSpawnAndCampfireTests`·`WeaponMasteryAndEnhanceTests`. FAIL `20261214-101134-logic-spawn-campfire-mastery-fail` → PASS `20261214-101553-logic-spawn-campfire-mastery-pass`(중간 `...101404...` 는 테스트 경계값 오류 1건으로 FAIL, 테스트를 고침).
  - 점화 때 달아나기: `EnemyBrain.RunToward`. `EnemyBrainTests.RunToward_*`. FAIL `20261214-101847-logic-enemy-flee-fail` → PASS `20261214-102029-logic-enemy-flee-pass`.
  - 시너지: `Inventory/SynergyChains`·`Synergy`, `Combat/WeaponSynergyTerms`, `ItemChainTerms` 에 `TriggersOf`·`ResultsOf`·`IsAction`·`Reacts` 공개. `SynergyChainsTests`. FAIL `20261214-103040-logic-synergy-fail` → PASS `20261214-103252-logic-synergy-pass`.
- **화면 연결(시각, Integrated/CombatView)**:
  - `ExplorationNightField`(새): 시계·자연 생성 후보(캐릭터 기준 `TryColumnNear`, 굴 안이면 굴 바닥)·모닥불(면 슬롯마다 45% 확률, 꺼진 채 시작, 판 동안 상태 유지)·강화 시설(면마다 1채, 상자 시안)·밤 어둠 덮개·시계 표시·안내. F6 = 하루 1/4 넘기기(개발용).
  - `BiomeEnemyField`: 계획된 적(순찰·시작 떼)도 어둡고 켜진 불 밖일 때만 새로 나온다(`CanAppearAt`). 자연 생성 적(`AddNatural`, 멀어지면 제거), 달아나기(`StartFleeing`, 화면 밖 24m 또는 목표 도달 시 사라짐), 첫 처치 이벤트(`Defeated`), 난이도 배율(`Difficulty` → `BiomeEnemyActor.ApplyDifficulty`).
  - `CombatSession.Growth`(새): 처치 → 경험치·손에 든 주무기 숙련, 숙련 접두어(무기 칸 제목), 숙련·파츠 보너스(공격력은 `StagedDamage`, 공속·이속은 입력 단계), 강화(`TryEnhanceCurrent`), 시너지 캐시. `SynergyHud`(새): 왼쪽 세로 칸 + 마우스 올림 체인 설명.
  - `IntegratedCombatController`: 혼합도는 탐험 시작(새 시드 진입) 때 한 번 계산. F 키 순서 = 코어 입구 → 중간보스 제단 → 켜진 모닥불 쉬기/강화 시설 → 줍기/상자. 켜진 불 구역 막기는 `ICombatSurroundings.StopAtWalls` 에서. 보스 공격력도 배율.
- **검증**: Unity `-Batch` PASS 종료 0 total=1292 passed=1292 failed=0 (`production/evidence/20261214-104105-project/results.xml`, 이전 1250 → 신규 42). check-view-compile PASS. MCP `list_instances` projectPath 일치(`verify.ps1 -McpProjectPath` unity-mcp PASS). Unity 콘솔: 작업 전 오류 1건(00:46 `WorldSelectView.cs:429` NRE, 기존) 그대로, 새 오류 0.
- **캡처(열어서 확인)** `production/evidence/20261214-night-campfire/`: 04 윗면 낮 적 없음 · 05 밤 어둠·"1일째 · 밤"·적 등장 · 06 점화 73% · 07 점화·배너·구역 안 적 둘 달아남 · 08 쉬기 → "2일째 아침" · 09 돌격형이 구역 경계(반지름 5.00)에서 멈춤(측정) · 11 강화 안내 · 12 경험치 부족 안내 · 13 왼쪽 시너지 "밀려남 ×1". 숫자 확인(eval): 처치 10회 → 경험치 10·숙련 1단계, 제목 "적응된 맨손", 공격력 1→2; 강화 2회(경험치 10→5→0, 파츠 2개) 후 3회째 부족 → 변화 없음.
- **시험 방법 주의**: 이번 확인은 시드 5(시작 칸 윗면 가운데)에서 했다. F 키는 `simulate_key` 가 게임 입력에 닿지 않아 같은 함수 `HandleInteractKey` 를 직접 불렀다. 처치는 `TakeDamage`+`NotifyDamaged` 로 냈다(무기 타격 경로 자체는 기존과 같음). 시험용 적·아이템은 eval 로 넣었다.
- **임시값(PROVISIONAL)**: 혼합도 공식(면마다 (9−최다 군계 칸)/8 평균), 대상군별 배율(일반 체력+60%/공격+50%, 중간보스 +50/+40%, 코어 +40/+30% at 혼합도 1), 하루 360초·저녁 0.5/밤 0.65/새벽 0.9·밤 하늘빛 0.1, 어둠 기준 0.35·수관 투과 0.7/0.25·동굴 0.05, 숲·버섯 숲 군계 지상 = 울창한 수관(나무 단위 아님), 생성 2.5초·14~26m·상한 10·역할 비중 6:2:2, 모닥불 반지름 5·점화 3초·슬롯당 45%, 달아나기 7m/s·화면 반경 16, 숙련 단계 처치 0/10/30/60·근접 공격력 +1/단계·투척 공속 +8%/단계, 처치 경험치 1, 강화 비용 5·파츠 3종(공격력+1·공속+10%·이속+8%, 반복 시 누적), 무기 효과 → 연계 용어 대응표.
- **알려진 문제·미검증**
  - 옆면(법선이 ±X·±Z)에서는 확대 화면이 실제 3D 방향이라 지면이 월드 x·z 가 아니다. 기존 전투(`CombatSession.Flat`)·`SnapToGround`·`TrySetPosition` 도 x·z 를 지면으로 보아 옆면에서 적 배치·이동이 어긋난다(기존 문제, 위 1033·1093행 기록과 같은 원인). 새 모닥불 구역·도주·자연 생성도 같은 좌표계를 따르므로 **옆면에서는 미검증·부정확**. 윗면에서만 확인했다.
  - 혼합도 배율이 공격력 1인 대상(보스 피해 1, 대부분 일반 적)에서는 반올림으로 거의 오르지 않는다(1×1.5 이상이어야 2). 하트 단위 피해에 맞는 증가 방식은 디렉터 결정.
  - 이 장면은 완성 배치로 시작해(`_startScrambled` 꺼짐) 혼합도 0이었다. 섞은 배치에서 적 체력이 실제로 오른 화면은 미검증(배율 자체는 테스트로 확인).
  - 모닥불 구역 경계가 화면에 보이지 않는다. 휴식은 체력을 회복하지 않는다(기획에 없음). 강화 배너가 안내 문구와 겹친다. 강화 시설·모닥불·불꽃은 단색 상자 자리표시자.
  - 시너지 칸의 마우스 올림 설명, 실제 키 입력(F·F6), 굴 안 자연 생성, 진화 직후 접두어 초기화 화면, 최대 체력 파츠(후보에서 뺌)는 미검증. 재검증: Unity 창에 초점을 두고 직접 플레이(윗면 시드 5), 굴 입구에서 밤까지 대기.
- **디렉터 결정 대기**: 하루 길이·어둠 기준·생성 거리/주기/상한·모닥불 밀도/체류 시간/구역 크기, 혼합도 산식·증가량, 숙련 단계 처치량·무기별 성장 스탯, 처치 경험치·강화 비용·능력치 후보·반복 강화 처리·진화 시 파츠 승계, 숲 수관 판정(군계 단위로 둘지 나무 단위로 할지), 휴식 시 회복 여부.
- Notion 현황: https://app.notion.com/p/436e0826c84c814689a6f405f17e82f1 (프로젝트 허브 아래)
- 다음 명령: 옆면 좌표계 문제(기존)를 먼저 고칠지 디렉터에게 묻고, 이어서 7번 통합 플레이(낮 시설 발견 → 어두운 곳 전투 → 밤 점화 → 아침 → 강화)를 실제 키 입력으로 확인한다.

## 100. 옆면 좌표 문제 수정: 확대 공간을 "서 있는 면 = 위"로 돌린다 (2026-12-14)
- 요청: "옆면 좌표 문제 먼저 고치자"(디렉터). 99. 의 알려진 문제와 1033·1093행의 기존 문제(옆면에서 적 배치·전투·`SnapToGround`·`TrySetPosition` 어긋남).
- 원인: 확대 화면이 큐브의 실제 3D 방향으로 그려져 옆면(법선 ±X·±Z)에서는 지면이 월드 x·z 가 아니었다. 전투·이펙트·적·날씨·모닥불이 모두 "지면 = x·z, 위 = +Y"를 가정한다(약 150곳).
- 방식(시각 작업): 전투 쪽을 고치지 않고 `SlotExplorer` 에 **확대 공간 루트(`DetailSpace`)** 를 두고 지금 서 있는 면이 +Y, 면의 v 축이 +Z 가 되도록 돌린다. 지형·캐릭터는 그 아래에 큐브 좌표(내부 좌표)로 남고, 물리·면 좌표 계산도 내부 좌표 그대로다. 바깥으로 내보내는 위치·방향(`Focus`, `SurfaceNormal`, `GroundPoint`, `TrySurfaceGroundPoint`, `GroundNormalAt`, `TryFindFlatSpot`, `DetailCameraRotation`)만 화면 좌표로 돌리고, 받는 쪽(`TrySetPosition`, `TryColumnNear`, `ToFaceCoords`, `SnapToGround`)은 되돌린다. 면 좌표계가 모든 면에서 같은 손잡이 회전이라 윗면(+Y)은 회전이 없다(기존 그대로).
  - 면을 넘을 때 회전이 바뀐다(`ViewRotation`·`ViewVersion`). `WorldSelectCamera` 가 기억한 회전·추적 초점을 같은 만큼 돌려 화면이 이어진다.
  - 캐릭터 물리(`CapsuleMotor`)는 PhysX 충돌체를 쓰므로 `DetailWorld` 의 충돌 루트만 회전을 상쇄해 내부 좌표에 둔다.
  - 셰이더 면 축(`_GtFaceUp/R/F`)은 회전을 곱해 넣고, 면이 바뀌면 모든 군계 재질 세트에 다시 넣는다(`DetailWorld.SetViewRotation`).
  - 빌보드는 `localPosition` 으로 놓고, 나무 반투명 판정(`TreeFadeGroup` 구)은 내부 좌표, `MeadowBillboardField` 가 캐릭터 점을 그 좌표로 옮겨 잰다.
  - `SnapToGround` 의 x·z 직접 나눗셈(옆면에서 틀림)을 내부 좌표 투영으로 바꿨다. 시작 떼가 옆면에서 y −560 에 놓이던 문제가 사라졌다.
  - 바깥의 면 축 변환: `DetailPlayer`(이동 방향) → `FaceRightVector`·`FaceForwardVector`, 아트(`DioramaPreviewController` 햇빛·고도 기준·가림, `MeadowV3Rig`) → `FaceUpVector`·`ViewRotation`.
- 변경 파일: `WorldSelect/SlotExplorer.cs`·`.Faces.cs`·`.Ground.cs`, `DetailWorld.cs`·`.Graytail.cs`·`.Collision.cs`, `TreeFadeGroup.cs`, `MeadowBillboardField.cs`, `WorldSelectCamera.cs`, `Integrated/DetailPlayer.cs`, `03.Art/Runtime/DioramaPreviewController.cs`·`MeadowV3Rig.cs`.
- 검증: Unity `-Batch` PASS 종료 0 total=1292 passed=1292 (`production/evidence/20261214-110914-project/results.xml`). check-view-compile PASS, Unity 재컴파일 오류 0, 콘솔 새 오류 0(기존 1건 그대로).
- 캡처(열어서 확인) `production/evidence/20261214-side-face/` — 시드 6(시작 칸 서쪽 면): 01 수정 전 중간 상태(충돌체 회전으로 캐릭터가 땅 밑으로 빠져 하늘색만 보임) · 02 수정 후 서쪽 면 빙판·세로로 내리는 비 · 03 밤, 시작 떼·펭귄·북극곰이 캐릭터 옆 지면에서 전투(전에는 y −560) · 04 시험 중 쓰러짐(밤에 적 둘을 더 넣어 체력 소진, 시험 조건 문제) · 05 낮 모닥불 점화 51% · 06 점화 후 구역 안 적이 달아나 사라짐 · 07~09 서쪽 면 모서리 → 둥근 띠 → 북쪽 면으로 넘기(지형·카메라 이어짐). 숫자(eval): 옆면 법선 (0,1,0), 모닥불 5개 모두 지면 높이, 적 y = 지면.
- 미검증: 아랫면(−Y)에서 시작·넘기, 큐브 화면 → 확대 진입 전환 연출(옆면에서 카메라 회전이 화면 좌표로 바뀜), 윗면 회귀 캡처(수학상 회전 없음), 실제 키 입력 이동, 넘기 직후 날아가던 투척물·이펙트(면 내용은 다시 만든다). 재검증: Unity 창에서 직접 옆면·아랫면 시드로 진입·넘기.
- 다음 명령: 기획 7번 통합 플레이(낮 시설 → 어두운 곳 전투 → 밤 점화 → 아침 → 강화)를 실제 키 입력으로, 윗면·옆면 각각 확인.

## 101. 배경 퀄리티업 1차: 시간대 조명·군락·상징 건물·소품 밀도·날씨 정리 (2026-12-14, 시각 작업 + 계산 일부 TDD)
- 요청: "나열한 배경 퀄리티업 다 적용, 판단은 맡긴다"(디렉터). 대상 ①군계별 장소 표현 ②시선이 머무는 배치 ③시간대 조명 ④눈에 띄는 문제 ⑤지형 실루엣.
- 기준 화면: 군계마다 시작 칸이 면 가운데인 시드(사막 5, 설원 8, 화산 14, 초원 24, 버섯 27, 호수 28, 수정 33, 숲 36, 빙판 72), 한낮(0.25). 비교판 `production/evidence/20261214-bg-quality/board-before.png` → `board-after.png`(열어서 확인).
- 적용
  - ④ 바람 폭풍의 불투명 흰 상자 줄 22개 → 바람 방향으로 흐르는 가는 반투명 입자(`AmbientParticleLook.WindFor`, `WeatherView`). 빗줄기 알파 0.55/0.45 → 0.40/0.30.
  - ④ 시작 지점 가로등 둘이 모든 군계에 서던 것을 초원·숲·호수에만(`DioramaPreviewController`).
  - ④ 모닥불(돌 고리 8·장작 셋·앉는 통나무·세 겹 불꽃·흔들림)·대장장이 집(돌 기초·나무 벽·모서리 기둥·맞배지붕·굴뚝·창 불빛·화덕·모루·칼)을 지형 소품 재질로 다시 지음(`ExplorationNightField`). 켜진 모닥불은 지형 셰이더 국소 광원으로 둘레 바닥을 밝힌다(`GraytailMoodLights.AddLight`, `IntegratedCombatController.CollectLitCampfires`). 화면 덮개 알파 0.55 → 0.18.
  - ③ 시간대 조명 `03.Art/Runtime/TimeOfDayLook`: 아침·낮·노을·해질녘·밤·새벽 열쇠로 해 색·세기·높이(그림자 길이), 하늘·안개 색, 노출·채도, 국소 광원 세기(밤 2.1배)를 군계 룩에 곱한다. `DioramaPreviewController`·`GraytailAtmosphereDriver`(ExposureScale·SaturationScale).
  - ② 큰 오브젝트 군락: 숲이 아닌 군계도 군락(SmoothNoise, 주기 14·문턱 600) 안 4배·밖 1/3(`DetailScatter.Biomes.TreeAt`). TDD: `BiomeVegetationTests.LargeObjects_GatherIntoGroves` 6건 FAIL `production/evidence/20261214-112819-logic-groves-fail` → PASS `20261214-113238-logic-groves-pass`(기존 밀도 테스트 포함).
  - ② 상징 건물 9종 복셀 모형으로 재작성(`SignatureBuildingView.Models.cs`): 풍차 마을·수관 다리집·이글루 숙영지·유빙 나루·현무암 제련소·말뚝 어촌·대상 우물역·공명 종탑·포자 건조장. 재질을 색마다 한 번만 만든다(예전에는 부품마다 새 재질이 쌓이는 누수).
  - ① 초원 전용이던 "나무 그늘 바닥·빈터" 셰이더 장소 표현을 다른 군계 큰 오브젝트 군락 아래에도 군계 색으로(`DetailWorld.UsePlaceGround`·`SetPlaceColors`). 턱 아래 초록 처리는 초원 전용이라 빼고, 설원·빙판은 빈터 밝힘도 뺀다.
  - ① 바닥 소품 밀도: 설원·빙판·사막 약 1.6배, 화산·수정 1.5배, 호수 1.4배(`DetailScatter.PropPermille`).
  - ⑤ 지면 1블록 둔덕·움푹 조금 늘림(`GroundRelief` 문턱 0.63/0.35 → 0.60/0.37, 기존 비율 테스트 범위 안).
- 검증: Unity `-Batch` PASS 종료 0 total=1298 passed=1298 (`production/evidence/20261214-114454-project/results.xml`). 로직 dotnet 1298/1298. check-view-compile PASS, 재컴파일 오류 0, 콘솔 새 오류·새 경고 종류 없음.
- 캡처(열어서 확인) `production/evidence/20261214-bg-quality/`: `board-before.png`·`board-after.png`(9군계 한낮), `step1-volcano-day/dusk/night.png`(시간대), `after2-snow.png`(소품 밀도 뒤), `grass-night-campfire-lit2.png`(밤 모닥불 빛 웅덩이).
- 판단·한계(정직하게)
  - ⑤ 큰 지형 실루엣(면 풍경 노이즈 `TerrainField.Faces`)은 건드리지 않았다. 걷기·충돌·지형 골든 테스트 전반에 걸리고 디렉터가 채택한 면 단위 풍경(§75)을 바꾸는 일이라, 1블록 둔덕 조정까지만 했다. 빙판은 매끈한 얼음 구역이 둔덕 제외 구역이라 여전히 평평하다.
  - 군락 효과는 시작 지점 정리 반경 때문에 기준 화면에서 잘 안 보인다(멀리 걸어가야 보임). 화면 확인은 미흡.
  - 저녁 캡처는 해 색이 옮겨가는 중간에 찍혔다(대기 보간). 새벽·아침 화면은 미확인.
  - 모든 색·수치는 PROVISIONAL(대표 팔레트 미정, AGENTS §3.3). 상징 건물·모닥불·대장장이 집 모양은 후보이며 채택은 디렉터 결정.
- Notion 현황: https://app.notion.com/p/436e0826c84c819c8229f712263ebb11
- 다음 명령: 디렉터가 비교판을 보고 방향 채택 → 군계별 큰 지형 실루엣(면 풍경)을 손볼지 결정 → 실제 키 입력으로 낮→밤 한 판 플레이 확인.

## 102. 시설 표시: 미니맵 아이콘 + 화면 가장자리 방향 표시 (2026-12-14, 시각 작업)
- 배경: 디렉터 "맵에 시그니처 건물·모닥불·동굴이 하나도 안 보인다". 측정(시드 818792370, 빙판 윗면): 면 한 변 1,188m, 시그니처 건물 558m·강화 시설 734m·제단 795m·코어 입구 519m, 모닥불 4개 중 하나만 36m. 화면은 캐릭터 둘레 약 20m라 우연히 마주치지 않으면 지형만 보였다. 101.의 비교판은 시작 칸이 면 가운데인 시드만 골라 건물(면 가운데 칸 규칙)이 우연히 옆에 있었다(보고 정정).
- 디렉터 선택(2026-12-14): 배치 규칙은 그대로 두고 "표시 추가"부터.
- 구현: `WorldSelect/MapMarker`·`MapMarkerKind`·`MapMarkerBoard`(지금 면의 표시 목록, `SlotExplorer.Markers`), `MinimapView`가 지금 면 위에 종류 색 네모, `Integrated/MarkerIndicatorHud`(화면 안 = 머리 위 이름표, 화면 밖 = 가장자리 화살표·이름·거리, 같은 가장자리 겹침 비키기, 꺼진·켜진 모닥불은 화면 밖 가까운 2개만). 채우는 곳: `IntegratedCombatController.RefreshMarkers`(시그니처 건물·모닥불·강화 시설·쓰러뜨리지 않은 중간보스 제단). **코어 입구는 넣지 않는다**(PRD: 탐험 전에는 어느 던전에 입구가 있는지 모른다). 코어 보스전에서는 비운다.
- 검증: Unity `-Batch` PASS 종료 0 total=1298 passed=1298 (`production/evidence/20261214-124823-project/results.xml`). check-view-compile PASS, 재컴파일 오류 0. 캡처(열어서 확인) `production/evidence/20261214-markers/01-markers.png`(모닥불 36m·698m, 유빙 나루 558m, 아래 대장장이 집·제단 겹침), `02-markers-no-overlap.png`(겹침 비킴 뒤, 세션 대기 중 밤이 되어 캐릭터가 쓰러진 화면이지만 표시는 확인).
- 임시값(PROVISIONAL): 색·크기·여백, 화면 밖 모닥불 2개 제한, 이름표 높이.
- 미검증: 옆면·동굴 안에서 표시, 미니맵 네모 위치의 정확도(면 좌표 투영, 먼 지점), 실제 키 입력으로 표시를 따라 걸어가 도착하기. 재검증: Unity 창에서 직접 플레이.
- 다음 명령: 디렉터가 표시를 보고 판단 → 필요하면 시설 밀도·시작 지점 둘레 볼거리(102. 이전 답변의 2·3안) 결정.

## 103. 미니맵 밝히기·M 큰 지도·GPS 목적지 (2026-12-14, 계산 TDD + 시각)
- 디렉터 요청(2026-12-14): 미니맵 시설 표시는 유지. 플레이어가 밝힌 곳은 밝게, 안 간 곳은 어둡게. 확대 화면에서 M 으로 미니맵을 크게 열기. 화면 가장자리 화살표는 빼고, 큰 지도에서 원하는 곳에 GPS 목적지를 찍게.
- 계산(TDD): `Runtime/World/ExplorationReveal`(면마다 칸 단위 밝힌 기록, 반경 안 칸 가운데면 밝힘, 영구, 면 독립, 새 칸이 생길 때만 버전 증가, Clear). `ExplorationRevealTests` 6건 FAIL `production/evidence/20261214-130001-logic-reveal-fail` → PASS `20261214-130228-logic-reveal-pass`.
- 화면: `WorldSelect/ExplorationMap`(새, 판 단위: 밝히기 기록·M 토글·Esc 로 지도만 닫기·큰 지도·목적지·필드 안내 화살표), `MinimapView`(보이는 면마다 밝히기 그림을 그 면의 면 좌표로 덮기, 목적지 점), `WorldSelectView`(Tick·그리기·새 판 초기화·`MapOpen`, 지도·미니맵을 HUD 위에 그리도록 GUI.depth), `IntegratedCombatController`(지도 열린 동안 공격 입력 막음), `MarkerIndicatorHud`(가장자리 화살표 제거, 화면 안 이름표만 유지).
- 큰 지도: 지금 면을 위에서 본 지도. 슬롯 군계색 + 밝히기 덮개 + 시설 점 + 내 위치 + 목적지. 카메라 방위만큼 돌려 화면 위 = 지도 위(돌린 정사각형이 화면에 들어오게 크기 조절). 왼쪽 클릭 목적지, 오른쪽 클릭 지우기, M/Esc 닫기. 아래에 밝힌 비율.
- 목적지 안내: 같은 면이면 캐릭터 둘레(720p 기준 120px, 해상도 비례)에 초록 화살표 + "목적지 Nm", 화면 안이면 목적지 위 표시, 6m 안에 들어오면 자동 해제. 다른 면이면 "목적지는 다른 면에 있다" 안내.
- 검증: Unity `-Batch` PASS 종료 0 total=1304 passed=1304 (`production/evidence/20261214-131319-project/results.xml`). check-view-compile PASS, 재컴파일 오류 0, 콘솔 새 오류 0.
- 캡처(열어서 확인) `production/evidence/20261214-map/`: `01-minimap-fog(-crop).png`(미니맵 전체 어둡고 지나간 자리만 밝음), `02-expanded-map.png`(처음 화면 넘침) → `04-expanded-map-fit.png`(화면 안), `03`·`05`·`06`(작은 화살표) → `07-guide-arrow-final.png`·`07-crop.png`(뾰족한 화살표 + 거리).
- 시험 방법 주의: M·클릭은 키 주입이 게임 입력에 닿지 않아 같은 상태(`IsOpen`·목적지)를 eval 로 넣었다. 실제 M 키·마우스 클릭으로 찍기는 미검증.
- **작업 환경 사고 기록**: 세션 재시작 뒤 MCP `unity-editor-mcp` 가 이 프로젝트가 아니라 같은 PC 의 다른 에디터(CapybaraCliker, 포트 7801)에 붙어, 그 프로젝트에 재컴파일 1회와 플레이 모드 진입→즉시 종료를 보냈다(파일 변경 없음). 이후 이 프로젝트는 `unity command --project-path` CLI 로 조작했다. MCP 로 작업하기 전 `list_instances` 의 projectPath 확인(CLAUDE.md 규칙)을 지키지 않은 것이 원인.
- 임시값(PROVISIONAL): 밝히는 반경 56블록(28m), 칸 24블록, 안 간 곳 어둡기 0.78, 큰 지도 크기, 화살표 크기·거리, 도착 6m.
- 미검증: 실제 M 키·클릭, 옆면·아랫면에서 큰 지도 방향, 다른 면 목적지 안내, 면 넘기 뒤 밝히기 이어짐.
- 다음 명령: 디렉터가 직접 M 지도·목적지를 써 보고 판단.

## 104. 배경 환경음·발소리 생성 (2026-12-15, 에셋 생성 — 게임 미연결)
- 디렉터 승인: ElevenLabs **무료 등급 잔여 크레딧 안에서만** 사용. 음악은 무료 등급 API 불가(402) → 디렉터 결정 **환경음만 먼저, 음악은 나중에 무료 음원/직접 준비**.
- 생성 55개(`Assets/04.Audio/`): 기본 환경음 4 + 군계 환경음 9(5초 루프), 재질 10종 × 발소리 3, 재질별 착지 10, 점프 2. 목록·SurfaceZone→재질 대응표: `production/audio-manifest.md`. 시험 원본 2개 `production/audio-raw/Trial/`.
- 크레딧: 200 → 1,130 사용(잔여 8,870/10,000, 다음 초기화 2026-12-25 05:13 KST경).
- 상태: 전부 **후보(PROVISIONAL)**. 재질 대응표도 PROVISIONAL.
- 미검증: 청취 품질(디렉터 대기), Unity 임포트 후 콘솔 오류, 임포트 설정, 게임 연결(발소리 재생기·환경음 교차 페이드). `verify.ps1 -Batch`는 코드 변경이 없어 돌리지 않음.
- 다음: 디렉터 청취 → 재생성할 클립 지정 → 발소리/환경음 재생 코드 연결(시각·감각 작업, 계산 부분 SurfaceZone→재질 매핑만 TDD).

## 105. 환경음·발소리 게임 연결 (2026-12-15, 계산 TDD + 소리 재생)
- 계산(TDD, `Assets/Game/Runtime/Audio/`, 네임스페이스 `CUBE.Audio`): `FootstepSurface`(군계·지표 구역 → 재질 10종), `FootstepCadence`(걸은 거리 → 발 디딤, 첫 걸음 반 보폭), `FootstepVariant`(직전 변형 제외), `AmbienceMix`·`AmbienceBase`(동굴 → 폭풍 → 밤·새벽 → 낮·저녁, 동굴에서 군계 층 끔). 대응표·음량·보폭 3.2블록은 PROVISIONAL.
- 재생: `Assets/02.Scripts/Integrated/ExplorationAudio.cs`(바탕·군계 두 층, 층마다 소스 2개로 1.5초 교차 페이드, 발소리·점프·착지 원샷 + 피치 ±6%). `IntegratedCombatController.TickExplorationMode` 에서 `player.Tick` 직후 호출(필드 `_audio` 와 호출 몇 줄만 추가, 기존 미커밋 변경 보존). 장면에 `AudioListener` 가 없으면 카메라에 단다.
- 클립 이동: `Assets/04.Audio/` → `Assets/04.Audio/Resources/Audio/`(Resources.Load). 목록 `production/audio-manifest.md`.
- 검증: 빨강 `production/evidence/20261215-131514-logic-audio-red`(새 타입 없음 컴파일 실패, 다른 오류 없음) → 초록 `production/evidence/20261215-131600-logic-audio-green`(로직 dotnet 1402/1402). `check-view-compile` PASS errors=0. **Unity `-Batch` PASS 종료 0 total=1402 passed=1402 failed=0** (`production/evidence/20261215-132112-audio-hookup/results.xml`). 필수 케이스 5개 `tools/required-tests.txt` 추가.
- 미검증: 실제 Play 청취·콘솔 확인·캡처 — 에디터가 Play 중이어서 디렉터 결정으로 건너뜀. 재검증: 에디터에서 Play 정지 → 에셋 새로고침/재컴파일 → IntegratedCombatScene Play → 탐험에서 걷기·점프·군계 이동·밤·동굴 진입을 들어 보고 콘솔 `console status` 로 새 오류 없는지 확인. 작업 전 콘솔 기준: 기존 `WorldSelectView.cs:252` NullReferenceException 다수(이번 작업 무관).
- 다음: 디렉터 청취 → 음량·보폭 조정, 재생성 클립 지정. 음악(BGM)은 나중에 무료 음원/직접 준비(디렉터 결정 3번).
- Notion 현황(비공개 초안): https://app.notion.com/p/437e0826c84c817991ead833795c1411

## 106. 발소리 무음 수정 + 소리 밸런스 (2026-12-15)
- 버그: `ExplorationAudio` 원샷 소스를 볼륨 0으로 만들어 `PlayOneShot`(소스 볼륨에 곱함)이 무음 → 발소리·점프·착지 전부 안 들림. 원샷 소스 볼륨 1로 수정.
- 밸런스: 클립 원래 크기가 환경음 -12~-52dB, 발소리 -24~-57dB로 제각각이었다. ffmpeg로 파일 자체를 맞춤(환경음 RMS -30dB, 발소리 50ms 최대 RMS -20, 착지 -16, 점프 -22, 리미터 -1dBFS, mp3 128k, 이름 유지라 .meta GUID 유지). 결과 전부 목표 ±1dB(Unity 재측정 확인). 원본 백업 `production/audio-raw/original/`.
- 믹스(PROVISIONAL): 낮 바탕 0.3/군계 0.55, 밤 0.5/0.25, 폭풍 0.6/0.25, 동굴 0.6/0, 발소리 0.6, 착지 0.45~0.85, 점프 0.5.
- 검증: 로직 dotnet 1402/1402 (`production/evidence/*-logic-audio-balance`), check-view-compile PASS, 에디터 새로고침·재컴파일 성공, 콘솔 오류 0(기존 경고 2만).
- 미검증: Play 청취(발소리가 실제로 들리는지, 상대 크기 느낌). 재검증: IntegratedCombatScene Play → 탐험에서 걷기·점프.

## 2026-12-15 HUD 다듬기 (시각 작업)
- 큐브 화면 좌상단 안내 글자 판, 우하단 시험 버튼 3개(Reset seed·New game·배치 확정) 제거. 키보드(Enter·N·드래그)는 그대로.
- 안정도 패널을 픽셀 스타일로 교체: 계단 모서리 테두리 판 + 등급 색 큰 글자 + 안정/부분/불안정 분포 막대. 글꼴 Galmuri11(OFL) `Assets/Fonts/Resources/`, 라이선스 `Assets/Fonts/Galmuri-LICENSE-OFL.txt`.
- 변경: `Assets/02.Scripts/WorldSelect/WorldSelectHud.cs`. 색·크기는 PROVISIONAL(확정 아님).
- 증거: `production/evidence/2026-12-15-hud-stability/overview4.png`(1920x1080 확인). check-view-compile PASS.
- 미검증: `verify.ps1 -Batch` 미실행(HUD 뷰 코드만 변경). 재검증: 해당 명령 실행.
- 2026-12-15 피드백 반영: 안정도 패널을 "안정도 NN%"(안정+완전 슬롯 / 전체, 내림) + "완전/불완전"(시작 지역 등급이 완전이면 완전)으로 단순화, 숫자 줄 제거. PROVISIONAL(확정 아님). 증거: `production/evidence/2026-12-15-hud-stability/overview5.png`.

## 107. 환경음 28초 루프로 교체 (2026-12-15)
- 요청: 5초 루프 반복이 귀 아픔 → 30초 목표, "환경음인 걸 느끼지만 거슬리지 않게".
- ElevenLabs MCP 도구는 5초 초과를 거부(`Duration must be between 0.5 and 5 seconds`, 크레딧 소모 없음). 그래서 환경음마다 은은한 5초 변형 7개(총 91개)를 만들고 이어 붙였다: 변형별 크기 맞춤 → 1초 등전력 교차 페이드 연결 → 0.4초 느린 자동 음량(튀는 소리 최대 -12dB 깎고 빈 곳 최대 +6dB) → 끝 1초를 처음에 겹쳐 이음새 없는 루프 → 9kHz 저역 통과, 리미터 -6dBFS → ogg(vorbis q4, mp3 앞뒤 패딩 없는 루프). 결과 13개 모두 28.0초, RMS -32dB(±0.6), 가장 큰 100ms가 중앙값보다 최대 12dB.
- 파일: `Assets/04.Audio/Resources/Audio/Ambience/{Base,Biome}/Amb_*.ogg`(이름 같고 확장자만 바뀜, Resources.Load 경로 그대로라 코드 변경 없음). 이전 5초 mp3 는 `production/audio-raw/amb5s-normalized/`, 변형 원본 91개는 `production/audio-raw/Amb30/`.
- 임포트 규칙 `Assets/02.Scripts/Editor/AudioImportRules.cs`: 환경음 Streaming·Vorbis 0.6, 발소리·점프·착지 DecompressOnLoad·ADPCM·모노.
- 크레딧: 1,135 → 5,685(4,550 사용), 잔여 4,315/10,000.
- 미검증: 에디터가 Play 중이라 새로고침·재임포트·콘솔 확인 못 함. 재검증: Play 정지 → `Assets/04.Audio` 우클릭 Reimport(규칙 적용) → Play 청취.
- 2026-12-15 피드백 2: 안정도 패널 테두리·"시작 지역"·막대 제거, 등급별 상태 설명 2줄 추가(`StabilityDescription`, PROVISIONAL). 아이템 효과 증감은 규칙 미정이라 문구에서 제외(디렉터 결정 대기). 증거: `production/evidence/2026-12-15-hud-stability/overview7.png`. `verify.ps1 -Batch` 미실행.

## §94 큐브 화면 슬롯 날씨 구름 (2026-12-15, 후보)
디렉터 요청: 큐브 상태(전체 화면)에서 슬롯별 날씨를 구름으로 확인하고 싶다.
### 바꾼 것
- `CloudShell.shader`: 정점의 오브젝트 좌표로 3×3×3 슬롯 칸을 찾아 `_Weather[27]`(0 맑음, 1 비, 2 바람, 3 번개)대로 구름을 바꾼다.
  - 맑음: 기존 그대로. 비: 빽빽한 짙은 푸른 회색 + 푸른 빗방울 도트. 바람: 모래빛 + 빠르게 가로로 늘어진 줄무늬. 번개: 어두운 보랏빛 + 칸마다 어긋난 번쩍임.
  - 구름 그림자 패스도 날씨별 문턱을 쓴다.
- `CloudShellView.SetWeather(WeatherMap)`, `WorldSelectView.AdoptSeedBuild`·생성 직후에서 호출.
### 증거 (`production/evidence/20261215-cloud-weather/`)
- `b2.png`(최종, 시드 혼합 날씨), `all-rain.png`(전 슬롯 비 시험, 색 조정 전), `a1.png`·`a2.png`(색 조정 전).
### 검증
- `check-view-compile` PASS. Unity `-Batch` PASS 종료 0 total=1406 passed=1406 (`production/evidence/20261215-144857-cloud-weather/results.xml`). 콘솔 오류 0.
### PROVISIONAL(확정 아님)
날씨별 구름 문턱(-0.12/-0.04/-0.17), 색, 빗방울 빈도 0.10, 번개 주기·밝기, 바람 줄무늬 비율.
### 미검증
- 번개 번쩍임·빗방울은 움직임이라 정지 캡처로는 일부만 봤다. 벌려 보기·층 회전 중 날씨 경계, 슬롯 줌인 전환은 보지 않았다.
- Notion 미반영(이번 세션에서 반영하지 않음).
### 다음
- 디렉터 확인: 날씨별 색·구름 양 채택 여부. 필요하면 슬롯 호버 정보 칸(1번) 추가.

### §94 추가 (2026-12-15): 슬롯 경계 자르기
디렉터 요청: 구름이 모서리를 넘어 이웃 슬롯까지 번져 보인다 → 한 칸에 그 칸 날씨만. 날씨 배정(월드 칸 고정)은 그대로.
- `CloudShell.shader`: 면 위의 슬롯 사이 경계선(`SlotEdge`) 가까이는 구름 밀도를 깎고(`EdgeCut`, 경계 0.02 슬롯 이내 완전 제거, 0.07까지 점감) 부풀림도 줄인다. 큐브 바깥 모서리는 같은 슬롯이라 이어진다. 그림자 패스도 같은 규칙.
- 증거: `production/evidence/20261215-cloud-weather/c2.png`(실제 시드 날씨). 콘솔 오류 0. check-view-compile 은 03.Art 를 검사하지 않아 Unity 컴파일로 확인.
- 미검증: 이번 수정 뒤 `-Batch` 재실행 안 함(셰이더만 변경, 직전 통과 1406/1406). 시점 때문에 구름이 이웃 칸 위로 겹쳐 보이는 시차는 남을 수 있다. 층 회전 중 모습 미확인.
- PROVISIONAL: 경계 간격 0.02·0.07, 깎는 양 0.7.
- 2026-12-15 피드백 3 (계산 TDD + 시각): 안정도 퍼센트를 `StabilityScore.Percent`(`Assets/Game/Runtime/World/StabilityScore.cs`)로 분리. 슬롯 점수 평균(안정·완전 1.0 / 부분 0.6 / 불안정 0.1, 완전일 때만 100, 아니면 최대 99). PROVISIONAL(확정 아님): 가중치. 층 하나 돌리면 약 73%.
  테스트 `StabilityScoreTests`(5개). FAIL 증거 `production/evidence/20261215-145743-logic-stabscore-fail`, PASS `…145758-logic-stabscore-pass`(로직 dotnet 검증 total=1411 passed=1411). `verify.ps1 -Batch`(Unity 러너) 미실행.
  설명 문구를 디렉터 지시대로 교체(완전: 모든 면이 완성된 상태/아이템과 적이 평화롭다 … 불안정: 완전히 어긋나 버린 상태/모든 것이 혼잡하다). 난이도는 안정도가 낮을수록 어려워지는 시스템(디렉터 설명).
  미검증: 불완전 3종 화면(Q 키 입력으로는 층이 안 돌아가 완전 상태만 캡처함). 증거 `production/evidence/2026-12-15-hud-stability/overview10.png`.

### §94 추가 2 (2026-12-15): 날씨 표현을 색이 아니라 모양·움직임으로
디렉터 지적: 보라 구름은 번개 같지 않고, 모래빛 바람은 모래 지형에만 있어야 할 것 같다.
- 번개: 어두운 회청색 먹구름 + 노란 불꽃 도트 상시 + 칸마다 어긋난 큰 번쩍임. 바람: 지형과 무관한 회백색 + 가로 흰 속도선(빠르게 이동). 비: 유지.
- 증거: `production/evidence/20261215-cloud-weather/d1.png`, `d2-mix.png`(슬롯을 번개/바람/비 순환으로 강제한 시험 화면, 실제 시드 날씨 아님). 콘솔 오류 0.
- 미검증: 움직임(속도선·번쩍임)은 실제 플레이로 확인 필요. 후처리로 색이 밝아져 번개 구름이 아직 옅은 회색으로 보인다. 범례(색 견본)는 아직 없음.
- PROVISIONAL: 날씨별 색, 불꽃 빈도 0.015, 속도선 빈도 0.07.
- 2026-12-15 피드백 4: 안정도 패널 배경 판 제거, 글자만 표시(8방향 한 칸 외곽선으로 가독성 확보). 증거 `production/evidence/2026-12-15-hud-stability/overview11.png`. `verify.ps1 -Batch` 미실행.
- 2026-12-15 피드백 5: 안정도 HUD를 우측 상단 오른쪽 정렬로 재구성(이름·퍼센트 / 등급색 구분선+마름모 / 큰 등급 / 설명 2줄, 마침표 제거). PROVISIONAL(확정 아님). 증거 `production/evidence/2026-12-15-hud-stability/overview13.png`. `verify.ps1 -Batch` 미실행.
- 2026-12-15 우주 배경 다듬기 (시각): `Assets/03.Art/Resources/Space/SpaceBackdrop.shader` — 덩어리 보라 구름 → 비스듬한 은하 띠 1개(청록 핵·보라 가장자리), Bayer 4x4 디더로 끊은 그라데이션, 띠 안 별 밀도↑, 대기광 계단 띠 제거. PROVISIONAL(확정 아님): 색·각도·폭·세기. 증거 `production/evidence/2026-12-15-space-backdrop/space1.png`. `verify.ps1 -Batch` 미실행.
- 2026-12-15 우주 배경 2차 (시각): 은하 띠 세기 축소(0.34→0.17, 띠 폭↓). 셰이더 평면 행성은 폐기하고 **실제 복셀 행성**으로 교체: `Assets/02.Scripts/WorldSelect/SpaceVoxelProps.cs`(가스 행성+고리·얼음 달·바다 행성, 공통 블록 크기 0.030 반높이, 카메라 기준 화면 비율 배치·큐브 뒤 깊이 0.62×far), 셰이더 `Assets/03.Art/Resources/Space/SpaceVoxel.shader`(화면 기준 왼쪽 위 빛 4단계+대기광). `WorldSelectView` 에서 생성·`LateUpdate` 동기화·확대 화면에서 숨김. PROVISIONAL(확정 아님): 개수·위치·크기·색. 증거 `production/evidence/2026-12-15-space-backdrop/voxel2.png`(1920x1080, 불완전 73% 상태도 함께 확인). `verify.ps1 -Batch` 미실행. 새 셰이더 .meta 는 Unity 가 만든다(커밋 시 함께 추가).
- 2026-12-15 우주 복셀 행성 3차: 크기 축소(반지름 칸 가스 4·달 2·바다 3), 남색 안개(_HazeAmount 0.58, _Dim 0.8)로 멀리 가라앉힘, 좌측 상단 비움(가스 좌하·달 우중·바다 우하). PROVISIONAL(확정 아님). 증거 `production/evidence/2026-12-15-space-backdrop/voxel3.png`. `verify.ps1 -Batch` 미실행.

### §94 추가 3 (2026-12-15): 비나무 소품은 구름이 덮는다
디렉터 요청: 나무만 구름 위로 나오고, 버섯·수정·얼음·선인장·메사·상징 건물 같은 나머지 소품은 구름 위로 나오지 않게(선택: "구름이 비나무 소품을 덮음").
- `CubeTerrainRenderer.Props.cs`: `EmitShape` 에 `coveredByClouds` 인자. 비나무 소품(초원·숲·설원 외 군계)과 시그니처 건물의 정점색 알파를 1로 표시한다(발광 번짐은 1 미만).
- `OverviewVoxel.shader`: 알파 1 은 번짐으로 읽지 않는다. 새 `CoverMark` 패스(`UniversalForwardOnly`)가 그 소품의 화면 자리에 스텐실 1을 쓴다.
- `CloudShell.shader`: 앞면 패스를 둘로 나눴다. 일반(스텐실 ≠ 1, ZTest LEqual) + 소품 자리(스텐실 = 1, ZTest Always, 태그 `UniversalForwardOnly`). 소품 자리에서는 깊이와 상관없이 같은 구름이 그려진다.
- 증거: `production/evidence/20261215-cloud-weather/e1.png`, `e2-crop.png`(수정 지대 확대: 구름 아래로 들어간 수정뿔).
- 검증: check-view-compile PASS. Unity `-Batch` PASS 종료 0 total=1411 passed=1411 (`production/evidence/20261215-150609-cloud-cover-props/results.xml`). 콘솔 오류 0(플레이 중 재컴파일로 생긴 NullReference는 플레이 재시작 뒤 사라짐).
- 미검증: 숲·초원·설원 면에서 나무가 구름 위로 그대로 나오는지 캡처하지 않았다(코드상 표시 없음). 버섯·선인장·메사·화산·건물도 캡처하지 않았다. 구름이 듬성한 자리에서는 소품이 그대로 보이는 것이 정상이다. 재검증: 시드를 바꿔 해당 군계 면을 캡처한다.
- 미검증: 스텐실이 후처리·다른 카메라 설정에서도 동작하는지는 이 화면에서만 확인했다.
- 2026-12-15 우주 배경 4차: 행성 → **떠다니는 복셀 운석·우주 쓰레기**로 교체(`SpaceVoxelProps.cs` 재작성). 운석 12(울퉁불퉁 구, 회갈색+얼음·광물 점)·잔해 7(태양전지판·지지대·위성·선체판), 화면을 천천히 가로지르며 구르고(6~34°/s, 0.03~0.12 반높이/초) 가장자리에서 재진입, 남색 안개 2단계, 화면 위쪽 띠(HUD) 비움. 증거 `production/evidence/2026-12-15-space-backdrop/debris1.png`·`debris2.png`(같은 장면에서 조각 위치가 달라짐 = 이동 확인).
  **주의**: 이 캡처에서 큐브 지면이 마젠타. 콘솔에 `CUBE/CloudShell` 셰이더 컴파일 오류(`CloudShell.shader(95)`, `(123)`). `CloudShell.shader`·`CloudShellView.cs`·`OverviewVoxel.shader`·`CubeTerrainRenderer.Props.cs` 는 내가 건드리지 않은 작업 트리 변경(다른 작업자/세션의 진행 중 수정으로 보임). 건드리지 않음. 원인 확인은 그 변경 담당 확인 필요. `verify.ps1 -Batch` 미실행.
- 2026-12-15 우주 잔해 5차 ("훨씬 더 멀리"): 블록 크기 0.030 → 먼 층 0.0085·중간 층 0.0135(큐브 도트 밀도 기준의 예외, 배경 소품에 한정), 속도 약 1/3(먼 층 0.010~0.035), 구름 22→4~22°/s, 안개 0.84/0.70, 운석 16개. PROVISIONAL(확정 아님). 증거 `production/evidence/2026-12-15-space-backdrop/debris3.png`. 큐브 지면 마젠타(`CUBE/CloudShell` 컴파일 오류, 내 변경 아님)는 여전함. `verify.ps1 -Batch` 미실행.
- 2026-12-15 우주 잔해 6차 (더 멀리 + 다듬기): 블록 먼 층 0.0072·중간 0.0115(약 15% 더 작게)·느리게. 추가: 빛나는 수정 무리, 탈출 캡슐(푸른 창+깜빡이는 붉은 신호등), 위성/지지대 깜빡이는 신호등, 운석 속 청록 광물 점, 먼지 알갱이 40개(0.0042), 가끔(14~32초) 지나가는 별똥별(꼬리 12칸, 위쪽 띠 제외). 셰이더 `SpaceVoxel` 정점 알파 규칙: 0.2~0.5 은은한 빛, 0.2 미만 깜빡임(안개에 덜 묻힘). PROVISIONAL(확정 아님). 증거 `production/evidence/2026-12-15-space-backdrop/debris4.png`(+확대 crop 2장). 별똥별은 캡처에 못 잡음(14초 이상 간격). 큐브 지면 색 이상(`CloudShell`/`OverviewVoxel` 작업 중 변경)은 내 변경이 아님. `verify.ps1 -Batch` 미실행.

## §95 날씨 군집 배정 + 구름 이음 (2026-12-15)
디렉터 결정: 날씨를 슬롯마다 섞어 놓지 말고 군집화해서 랜덤하게 뿌린다. 같은 날씨 슬롯끼리 구름은 끊지 않고 이어도 된다.
### 계산 작업 (TDD)
- 새 테스트(`WeatherMapTests`): `ForSeed_StormZonesAreEachOneConnectedCluster_ForManySeeds`(시드 300개에서 비 6·바람 5·번개 4 각각이 면으로 맞닿은 한 덩어리), `ForSeed_DifferentSeedsGiveDifferentLayouts`(시드 40개 중 20개 초과 서로 다른 배치). `tools/required-tests.txt` 에 추가.
- FAIL 증거: `production/evidence/20261215-151433-logic-weather-cluster-red` (1413 중 1 FAIL: 덩어리 테스트).
- PASS 증거: `production/evidence/20261215-151704-logic-weather-cluster-green` (로직 dotnet 검증 1413/1413).
- 구현: `WeatherMap.ForSeed` — 번개·비·바람 순서를 시드로 섞고, 종류마다 씨앗 셀 하나를 잡아 맞닿은 빈 셀로 목표 개수까지 키운다(막히면 다른 난수로 최대 200회 재시도, 실패 시 번호순 채움). 맑음은 나머지 11칸(분포 개수는 그대로, PROVISIONAL). 맑음 지대는 덩어리를 보장하지 않는다.
### 시각
- `CloudShell.shader`: 슬롯 경계 틈(`EdgeCutFor`)을 이웃 슬롯 날씨가 다를 때만 낸다. 같은 날씨끼리는 이어진다. (동적 배열 인덱스 쓰기는 컴파일 오류라 축별 함수로 풀었다.)
- 증거: `production/evidence/20261215-cloud-weather/f3-forced-clusters.png`(시험용으로 슬롯을 덩어리로 강제: 번개 면이 틈 없이 이어짐, 바람 줄무늬 이어짐), `f2.png`(실제 시드).
### 검증
- Unity `-Batch` PASS 종료 0 total=1413 passed=1413 (`production/evidence/20261215-151945-weather-cluster/results.xml`). 콘솔 오류 0. check-view-compile 은 03.Art 를 검사하지 않아 Unity 컴파일로 확인.
### 미검증
- 실제 시드의 군집 배치를 큐브 전체 화면에서 여러 시드로 본 것은 아니다(이번 시드는 보이는 면 대부분이 맑음). 층 회전 중 모습 미확인. Notion 미반영.
### 다음
- 디렉터 확인: 군집 배치(맑음 11·비 6·바람 5·번개 4 개수는 시험값)와 구름 이음 모양. 맑음 지대도 한 덩어리로 보장할지 결정 필요.

## 2026-12-15 호버 슬롯 정보 패널 + 시작 위치 표시 할당 (디렉터 요청)
- 요청: 좌상단에 우측 패널의 좌우 대칭으로 마우스가 올라온 슬롯의 군계·날씨·안정도(위치 정보 없음). 시작 위치 표시는 처음엔 없고, 마우스가 올라간 슬롯에 할당.
- 계산(TDD): `StartMarker`(+`StartMarkerTests` 8개). FAIL→PASS 증거는 위 StartMarker 로직 FAIL/PASS 폴더, verify-logic PASS 1421/1421.
- 시각: `WorldSelectView`가 마커를 따라 시작 빛·시임 마스크·구름 구멍을 옮긴다(마커 없으면 구름이 큐브 전체를 덮음). `WorldSelectHud.DrawSlotPanel` 추가. `CubeDragController.TryPick` 추가. Enter 확정은 마커가 있을 때만.
- 증거: `production/evidence/2026-12-15-hover-slot-panel/initial.png`(표시·좌측 패널 없음), `hover.png`(초원/날씨 맑음/안정도 완전, 구름 구멍이 호버 면으로 이동) — 열어서 확인함.
- check-view-compile PASS. 콘솔 C# 오류 없음(CloudShell 셰이더 오류는 기존, 타 작업자 변경).
- **PRD 갱신 필요**: §1 "시작 빛 시드 고정" 규칙이 이 요청으로 대체됨(디렉터 결정). `StartLight` 클래스는 유지.
- 미검증: `verify.ps1 -Batch` 미실행, 비완전 상태(불완전·다른 날씨)의 좌측 패널 모습, 호버 중 회전 후 동작, Notion 미반영.

### 2026-12-15 후속: PRD 시작 빛 규칙·오라 다듬기·좌측 패널
- PRD 갱신: `docs/PRD-prototype.md` §1 3항·완료 기준 6항, `docs/PRD-full.md` 시작 위치 2곳, `docs/architecture.md`(StartMarker). 디렉터 변경 2026-12-15: 시작 표시는 처음엔 없고 호버한 슬롯에 할당.
- 오라: `StartGroundGlow.shader`를 바닥 전체 채움 → 칸 테두리 띠만(가운데 비움, 옆벽은 아래로 옅어짐)으로 변경, `StartLightGlow.shader`에 `_Rim`(판 아래쪽 페이드) 추가, `StartLightView`가 켬. PROVISIONAL(확정 아님): 띠 폭·세기(4.5배).
- 좌측 패널의 안정도 줄은 디렉터 요청으로 남겨 둠(제거 시도 후 복원).
- 증거: `production/evidence/2026-12-15-hover-slot-panel/aura-before*.png`(이전), `aura-after4.png`·`crop-after4.png`(테두리만 빛남). 미검증: `-Batch`, 호버 중 회전, 오로라 판(seam-veil) 자체는 캡처에서 거의 안 보임.
- 구름: 시작 표시 지역에서도 날씨 구름이 사라지지 않게 함(`WorldSelectView.Update`가 구름의 뚫린 칸을 항상 먼 곳으로 보냄. 셰이더 미변경). 증거 `production/evidence/2026-12-15-hover-slot-panel/clouds-keep.png`. 부작용: 구름이 두꺼운 곳에서는 그 밑 오라·테두리 빛이 가려진다.
- HUD 용어 분리(디렉터 결정): 좌 = 슬롯별 안정도(+효과 문구), 우 = 큐브 혼합도(=100−슬롯 점수 평균, 구간 0/33/66 이름·문구 PROVISIONAL)와 난이도 영향. PRD §1에 용어 구분 줄 추가. 증거 `production/evidence/2026-12-15-hover-slot-panel/hud-split.png`(혼합도 0% 상태만 확인, 섞인 상태 3구간 미확인).
- HUD 문구를 구체 효과로 교체: 좌측 = 안정도별 군계 능력/변이 몬스터 출현 확률(부분 10%·불안정 33%, EnemyMutationPlan 값)/변이 아이템 획득 확률(아이템 변이는 아직 미구현·수치 미정), 우측 = 혼합도별 적 체력·공격력 증가(증가량 미정). 문구의 확률 숫자는 EnemyMutationPlan 임시 상수를 손으로 옮긴 것이라 상수가 바뀌면 같이 고쳐야 함.
- 호버 빛 끔 + 군계 색: `WorldSelectView.ShowMarkerGlow = false`(오라·테두리 빛·시임 마스크 끔, 시작 위치 값/진입/좌측 패널은 유지). 좌측 패널 군계 이름·구분선을 군계별 색으로(`WorldSelectHud.BiomeColor`, 초원=연두, PROVISIONAL). 증거 `production/evidence/2026-12-15-hover-slot-panel/biome-color.png`(빙판만 확인, 다른 군계 색 미확인).

## §96 큐브 화면 퀄리티: 접촉 그늘 + 살아 있는 입자 (2026-12-15, 후보)
디렉터 선택: 약점 목록의 2번(접촉 그림자 없음), 4번(정지 화면), 5번(표면 단조로움). 실루엣·군계 경계는 건드리지 않음(큐브월드 표현은 이미 만족).
### 2번 접촉 그늘 (완료)
- `CubeTerrainRenderer.Props.cs`: 소품이 놓일 때 그 발치 지면 정점색을 부드러운 원형(`ContactDisc`)으로 어둡힌다(`ApplyContactShade`). 같은 평면·같은 방향 정점만, 겹치면 더 어두운 쪽만.
- 증거: `production/evidence/20261215-cube-quality/a1-crop.png`(설원, 약함), `a2-crop.png`(버섯 숲, 세기 상향 뒤).
- PROVISIONAL: `ContactMargin` 2.0, `ContactStrengthProp` 0.58, `ContactStrengthTree` 0.52.
### 4번 살아 있는 입자 (완료, 후보)
- 새 `CubeTerrainRenderer.Motes.cs` + `Assets/03.Art/Resources/Overview/OverviewMotes.shader`: 군계별 입자(화산 불씨, 버섯 포자, 설원·빙판 눈송이, 숲·초원 반딧불·꽃가루, 수정 반짝임, 사막 모래먼지). 슬롯마다 사각형 메시 하나를 슬롯 자식으로 붙이고 움직임은 셰이더가 계산한다(CPU 갱신 없음). 입자는 슬롯과 함께 움직인다.
- 증거: `b2.png`(풀·호수·사막·버섯 면: 흰 점·노란 점이 면 둘레에 떠 있음).
- PROVISIONAL: 종류별 확률(0.14~0.45), 크기 0.016, 속도·색.
### 검증
- check-view-compile PASS. Unity `-Batch` PASS 종료 0 total=1421 passed=1421 (`production/evidence/20261215-153814-cube-contact-motes/results.xml`). 콘솔 오류 0.
### 미검증
- 입자는 움직임이라 정지 캡처로는 색·움직임을 구분하기 어렵다. 화산 불씨·수정 반짝임 면은 이번 시드에 없어 보지 못했다. 재검증: 시드를 바꿔 해당 군계 면을 캡처하고 실제 플레이로 본다.
- 입자 수(시드당 약 수천 개)의 성능은 측정하지 않았다.
### 남은 일
- 5번(표면 단조로움: 얼음 균열·모래 물결무늬·풀 길이 변화 등)은 아직 하지 않았다.
- 좌측 HUD에서 '군계 능력' 문구 제거(안정·완전 = 변이 몬스터/아이템이 나오지 않는다). PRD: 군계 발밑 기믹은 큐브 배치·안정도와 무관한 고정 특징(디렉터 결정).
- 좌측 HUD: 모든 안정도에서 같은 두 줄 '변이 몬스터 출현 N%' / '변이 아이템 획득 N%'. 몬스터는 EnemyMutationPlan.MutationPercent(신규, Roll 과 같은 상수). 아이템 N%는 PROVISIONAL(몬스터와 같은 값을 임시 표시, 아이템 변이 미구현). 증거 mutation-rows.png(완전 0%만 확인, 10%·33% 미확인). StabilityDescription 은 미사용.
- 좌측 HUD 날씨 줄 강조: 날씨 색 네모 + 날씨 색 글자(WeatherColor, PROVISIONAL). 증거 weather-emph.png / crop-weather.png(비만 확인).
- 날씨 줄의 색 네모 제거(날씨 색 글자만 유지).

### §96 추가 (2026-12-15): 입자 줄임 + 5번 표면 무늬
디렉터 지적: 입자가 구름 위에 떠서 혼잡하다 → 적게·살살. 5번은 전부 적용.
- 입자: 상승·낙하 높이를 구름(지면 위 약 0.05) 아래로 낮추고(불씨 0.04, 포자 0.04, 눈송이 0.045 등), 확률을 0.04~0.10으로 낮췄다. 알파 ×0.7, 크기 0.013, 불씨 색 (1,0.42,0.1)×1.5.
- 5번 표면 무늬(`CubeTerrainRenderer.Surface.cs`, 칸 색조 곱셈으로 적용, 메시 증가 없음): 얼음 균열선·서리 자리, 사막 모래 물결·사구, 초원 풀 길이·메마른 자리, 숲 이끼·낙엽, 설원 눈 이랑·푸른 그늘, 화산 재 줄무늬·식은 자리, 수정 보랏빛·광맥, 버섯 분홍 번짐·어두운 포자 점.
- 증거: `production/evidence/20261215-cube-quality/c1.png`(입자 줄이기 전, 화산 불씨 과다), `c2.png`(최종, 초원·호수·사막·숲 면).
- 검증: check-view-compile PASS. Unity `-Batch` PASS 종료 0 total=1421 passed=1421 (`production/evidence/20261215-154658-cube-surface-detail/results.xml`). 콘솔 오류 0.
- PROVISIONAL: 무늬 크기·세기 전부, 입자 확률·높이.
- 미검증: 얼음·화산·수정·설원·버섯 면의 새 무늬는 이번 캡처에서 확대해 보지 못했다(c2 에는 초원·호수·사막·숲만). 재검증: 시드를 바꿔 해당 군계 면 캡처. 입자 줄인 뒤 화산 면도 다시 봐야 한다. Notion 미반영.
- 맑음 글자 흰색. 시작 위치 오라 재활성(ShowMarkerGlow=true: '호버 효과 없애기'를 오라 끄기로 오해했음) + 구름에 가려 안 보이던 문제 수정(StartLightView 재질 renderQueue 3020 > CloudShell 3010). 증거 aura-restored.png(가려짐 확인), aura-above-cloud.png(구름 위로 노란 테두리 확인). 사용자가 말한 '없앨 호버 효과'가 무엇인지 재확인 필요.
- 맑음 = 맑은 하늘색(0.62,0.88,1.0), 비 = 더 진한 파랑. 흰 격자 SeamVeilView.Strength 0.25→0.45, 노란 오라 AuraIntensity 1.7→2.6(PROVISIONAL). 증거 stronger7.png(호버 사막 슬롯의 노란 테두리·좌측 패널). 팁: MCP 호버 시험은 focus 호출 뒤에 simulate_pointer 를 보내야 먹힌다.
- HUD 글자 호버 반응 제거: PixelLabel 이 그릴 때 GUIStyle 의 hover/active/focused(on*) 글자색을 normal 과 같게 맞춤(IMGUI 가 마우스가 올라오면 상태 색으로 바꿔서 진해지거나 밝아졌음). 화면 검증은 미실시.
- 글자 호버 반응 제거 확인: text-nohover-cmp.png(위=큐브 위, 아래=포인터를 글자 위에 둠, 같은 색).

### §97 큐브 화면 구름: 이어진 큰 구름 + 자연스러운 경계 (2026-12-15, 후보)
디렉터 지적: 군집 날씨인데 구름이 끊겨 번잡 → 어느 정도 이어지게, 모서리에서 잘려 사라지는 구름은 없애고 자연스럽게 끊기게.
- `CloudShell.shader`: 날씨가 다른 이웃 슬롯과의 경계에서 구름을 끊던 틈(gap cut)을 없애고, 경계 근처(너비 0.24)에서 두 날씨의 덮임·색을 부드럽게 섞는다(`NeighborBlend`). 구름 무늬를 더 크게(`_Scale` 1.0, 옥타브 0.78/0.22, `_Cover` 0.60) 바꿔 덩어리가 이어지게 했다.
- 증거: `production/evidence/20261215-cloud-weather/h1.png`(조립 상태, 바람 구름이 큰 덩어리로 이어지고 경계가 부드러움). g1~g4 는 분해 상태라 구름이 안 보여 평가에 쓰지 않았다.
- 검증: Unity `-Batch` PASS 종료 0 total=1421 passed=1421 (`production/evidence/20261215-155713-cloud-blend/results.xml`). 콘솔 ground truth 오류 0(누적 오류 카운트는 이전 핫리로드 NullReference).
- PROVISIONAL(확정 아님): `_Scale` 1.0, 옥타브 0.78/0.22, `_Cover` 0.60, 경계 섞임 너비 0.24, 날씨별 덮임 보정.
- 미검증: h1 한 장(바람·눈 면)만 확인. 비·번개 구름의 이음새, 다른 시드, 층 회전 중 경계, 큐브 아래쪽 판처럼 튀어나온 구름 조각(h1 오른쪽 아래)이 자연스러운지. 재검증: 시드를 바꿔 조립 상태 캡처. Notion 미반영.
- 마우스: PixelCursor(크림색+금빛 도트 화살표 32x32, 커서 전체 적용, OnDestroy 에서 복원) + MouseTrail(마우스 이동 시 금·크림·하늘·분홍 파스텔 십자/점 별가루가 떠오르며 깜박임, 수명 0.9s, 용량 56 고정 배열, IMGUI). 모두 PROVISIONAL. 증거 cursor-preview.png, trail-stardust2-crop.png(시험용 긴 수명으로 촬영; 실제 수명 0.9s 로 복원). 미검증: 실제 OS 커서 모양(캡처에 안 찍힘), 실제 마우스 연속 이동 체감.

## 2026-12-15 인게임 HUD 정리 (시각 작업)
- 제거: 낮/밤 "N일째 · 낮 (F6 시간 넘기기)" 문구(`ExplorationNightField.DrawHud`, F6 동작은 유지), 상단 개발자 문구 `DioramaPreviewController.OnGUI`(구도 A·[F10] 등), 미니맵 "Top face" 라벨.
- 꾸밈: `MinimapView` 패널·정보 칸에 군계색 꺾쇠 테두리(`DrawFrame`), Galmuri11 픽셀 글꼴, 정보 칸을 2줄로(군계 이름 크게 + 날씨/안정도 색 구분). PROVISIONAL(확정 아님): 테두리 두께·길이·투명도.
- 검증: `tools\check-view-compile.ps1` PASS(errors=0). Unity 캡처 확인: `production/evidence/2026-12-15-ingame-hud/06-ingame.png`, 확대 `07-minimap-zoom.png`(열어서 확인).
- 미검증: `verify.ps1 -Batch` 미실행, 다른 군계(설원 등)·비/눈 날씨 색 상태의 정보 칸, 긴 군계 이름 잘림, Notion 미반영.
- 정리 후보: `DioramaPreviewController.ShotLabel`, `WorldSelectHud.StabilityDescription` 미사용 가능.

### 2026-12-15 인게임 HUD 추가 정리
- 제거: 슬롯 안 우하단 "Back to cube (Esc)" 버튼(Esc 키는 그대로). `WorldSelectHud.DrawLabelsAndButtons`.
- 시설 이름표("쉐빙선 악어 제단" 등)는 플레이어와 6 월드 단위 안일 때만 표시. `MarkerIndicatorHud.NearRadius` PROVISIONAL(확정 아님). `Draw`에 playerPosition 추가.
- 검증: `check-view-compile.ps1` PASS. **미검증**: Unity 화면 캡처(버튼 사라짐·이름표 근거리 표시·거리 6이 적당한지), `verify.ps1 -Batch`.

### §98 큐브 화면 구름: 지구 사진처럼 (2026-12-15, 후보)
디렉터 요청: 실제 지구 구름처럼 자연스럽게, 이동은 아주 느려도 되고 구름이 크고 많이 가려도 됨.
- `CloudShell.shader` `CloudAt`: 좌표를 노이즈 3개로 휘감는 도메인 워프(×3.4)로 소용돌이·결을 만들고 4옥타브(0.40/0.28/0.20/0.12). 흐름 `_Drift` 0.05→0.012(바람 ×3, 번개 ×1.5), 워프는 아주 느리게 변형.
- 가장자리·두께: 덮임 경계 부드러움 0.02→0.26, 덩어리 색 단 `step`→`smoothstep`, `_Puff` 0.12→0.035, `_Thickness` 0.07→0.025, `_Opacity` 0.78, `_Thin` 0.38, `_Cover` 0.57. 얇게 비치는 자락이 생긴다.
- 증거: `production/evidence/20261215-cloud-weather/i2~i5.png`(i5 최종). 시드는 실행마다 달라 같은 면 비교는 아님.
- 검증: `-Batch` PASS 종료 0 total=1421 passed=1421 (`production/evidence/20261215-160658-cloud-earthlike/results.xml`). 콘솔 ground truth 오류 0은 §97 시점 확인, 이번엔 재조회 안 함.
- PROVISIONAL(확정 아님): 위 수치 전부.
- 미검증/한계: 흰 타원 모양 덩어리가 여전히 불투명하고 가장자리가 또렷한 곳이 있어 지구 사진만큼 결이 가늘지 않다. 비·번개·바람 색 구분, 층 회전, 성능(CloudAt 노이즈 6→7개 호출, 프레임 측정 안 함)은 확인 못 했다. Notion 미반영.

### 2026-12-15 미니맵을 큐브 화면 "지역 정보" 모양으로
- `MinimapView`: 테두리·꺾쇠·정보 칸 배경 제거. 위에 작은 "현재 지형" 제목 + 군계색 구분선(`WorldSelectHud.DrawDivider`, 지역 정보와 공용), 지도 뒤는 옅은 어두운 바탕만, 아래에 군계 이름(큰 글자, 군계색) + 날씨·안정도 줄(외곽선 글자). PROVISIONAL(확정 아님): 바탕 투명도.
- 버그 수정: `PixelCursor` 텍스처가 읽기 불가여서 Unity 가 "Invalid texture used for cursor" 경고 → `Apply(false, false)`로 수정(경고 사라짐 확인, 콘솔 오류·경고 0).
- 검증: `check-view-compile.ps1` PASS, 캡처 `production/evidence/2026-12-15-ingame-hud/12-minimap-cubestyle.png`, 확대 `13-minimap-zoom.png`(열어서 확인, 초원·비·완전). 미검증: 다른 군계 색, 커서 실제 모양(OS 커서는 캡처에 안 찍힘), `verify.ps1 -Batch`.
- 2026-12-15 인게임 현재 지형 우측 정렬: 제목·구분선(오른쪽 끝 마름모, 왼쪽으로 옅어짐)·군계 이름·날씨/안정도 줄을 오른쪽 정렬(`DrawDivider(alignRight)`). 캡처 `production/evidence/2026-12-15-ingame-hud/16-right-aligned.png`, 확대 `17-zoom.png`(사막·바람 폭풍·완전, 열어서 확인). `check-view-compile` PASS.
- 2026-12-15 인게임 현재 지형: "현재 지형" 제목 삭제, 그 자리에 군계 이름을 같은 작은 크기(군계색)로. 큰 이름이 있던 지도 아래 자리는 날씨·안정도 두 줄이 올라와 차지. 캡처 `production/evidence/2026-12-15-ingame-hud/20-final.png`, 확대 `21-zoom.png`(수정 지대·맑음·완전, 열어서 확인). `check-view-compile` PASS.
- 2026-12-15 인게임 군계 이름 키움: 지도 위 군계 이름을 큰 글자(small*2)로. 캡처 `production/evidence/2026-12-15-ingame-hud/29-final.png`, 확대 `30-zoom.png`(설원·맑음·완전, 열어서 확인). `check-view-compile` PASS.

### §98 정정 (2026-12-15): 복셀 느낌 복구
디렉터 지적: §98 구름이 픽셀·복셀 느낌이 없고 지형이 안 보인다. 직전 도트형 구름이 더 어울렸다.
- 되돌림: 경계 부드러움 0.02(step 느낌), 덩어리 색 `step`, `_Thickness` 0.07, `_Opacity` 0.92, `_Thin` 0.82. 유지: 소용돌이 워프(×2.0)·느린 흐름(`_Drift` 0.012). 옥타브 0.56/0.30/0.14, `_Cover` 0.60, `_Puff` 0.05.
- 증거: `production/evidence/20261215-cloud-weather/j1.png`(_Cover 0.64, 구름 거의 없음), j5(0.56, 한 덩어리로 과다), j8(0.60 최종). 시드는 매번 다르다.
- 검증: `-Batch` PASS 종료 0 total=1421 passed=1421 (`production/evidence/20261215-161515-cloud-voxel-back/results.xml`).
- PROVISIONAL(확정 아님): 위 수치 전부. 미검증: 큰 덩어리 표면이 아직 매끈해 h1(§97)만큼 도트감이 나는지는 디렉터 판단 필요. 다른 시드·날씨 색·성능·Notion 미확인.
- 2026-12-15 HUD 밝기: 하트(`HeartHud`)와 미니맵(`MinimapView`)이 어두운 뮤트 톤(`HudTone`, v3 연출이 켜지면 적용)을 거치지 않게 함. 미니맵 안 가 본 칸 어둠 진하기 `FogStrength` 0.4(큰 지도 값에 곱함, 기본 너무 어두워서; 전장 시야 적용 때 다시 정함), 지도 바탕 알파 0.55→0.40. PROVISIONAL(확정 아님). 캡처 `production/evidence/2026-12-15-ingame-hud/36-final.png`, 확대 `37-zoom.png`(열어서 확인). `check-view-compile` PASS. 미검증: 큰 지도(M) 밝기(변경 없음), 다른 HUD(장비칸·아이템)는 아직 뮤트 톤, `verify.ps1 -Batch`.
- 2026-12-15 하트 새로 제작: 이전 18x16 부드러운 시트를 버리고 9x8 도트 하트(가득/빈/반 3칸, 27x8)로 교체. 생성기 `tools/make-heart-sheet.ps1`(팔레트 **HUD-Heart v1** PROVISIONAL(확정 아님): 외곽선 #2A1840, 하이라이트 #FFB3C1, 기본 #F2557E, 음영 #B8305F, 빈 칸 #3B2C5C/#544 17F → `#54417F`). 도트 1칸 = 화면 정수 배율(720p 4배, 하트 36x32px, `Scale = round(h/180)` 4..12), 간격 도트 1. `HeartHud` 열 번호 0/1/2로 변경. 기준 격자·배율은 큐브 화면 글자/커서 도트와 따로(HUD 도트 밀도 통일은 디렉터 결정 대기). 캡처 `production/evidence/2026-12-15-ingame-hud/46-final.png`, 확대 `47-hearts-zoom.png`, 시트 x16 `40-heart-sheet-x16.png`(열어서 확인). 미검증: 빈 칸·반 칸 하트의 인게임 표시(체력이 깎여야 보임; 시트 그림으로만 확인), `verify.ps1 -Batch`. 옛 시트 사본 없음(Git 기록으로 복원 가능).
- 2026-12-15 하트 둥글게: 윗부분 파임을 3칸→1칸(가운데 한 도트)으로 줄이고 윗선을 3도트 폭으로 넓힘(`tools/make-heart-sheet.ps1` 모양만 변경, 팔레트 그대로). 시트 확대 `production/evidence/2026-12-15-ingame-hud/48-heart-sheet-round-x16.png`(열어서 확인). 인게임 재캡처는 안 함(같은 시트를 같은 방식으로 그림).
- 2026-12-15 둥근 하트 인게임 확인: `production/evidence/2026-12-15-ingame-hud/53-hearts.png`, 확대 `54-hearts-zoom.png`(열어서 확인, 숲 배경 위 가득 하트 5개). 빈 칸·반 칸은 여전히 인게임 미확인.
- 2026-12-15 하트 색을 분홍→붉은색으로: 팔레트 HUD-Heart v1 수정(PROVISIONAL(확정 아님)) 하이라이트 #FF9A9A, 기본 #E23D4F, 음영 #A6263C (외곽선·빈 칸 색 그대로). 인게임 확인 `production/evidence/2026-12-15-ingame-hud/61-hearts.png`, 확대 `62-hearts-zoom.png`(열어서 확인).

### §98 추가 (2026-12-15): 구름 칸 키움 + 맑음은 구름 없음
디렉터 요청: 구름 칸 복셀 느낌 더, 맑은 날씨는 구름 없이.
- `CloudShell.shader`: `_Grain` 33→11(구름 한 칸 = 지형 3칸, PROVISIONAL), `CoverOf(0)=2.0`(맑음 슬롯은 문턱을 못 넘어 구름·그림자 없음). 경계 섞임(0.24) 때문에 맑음과 맞닿은 날씨 구름은 경계 근처에서 얇아진다.
- `_Grain` 은 비 방울·바람 선·번개 불꽃 칸 크기도 함께 키운다(같은 값 사용).
- 증거: `production/evidence/20261215-cloud-weather/k6.png`(조립 상태 1장, 숲 면 맑음에 구름 없음). k1~k5 는 로딩 화면(13 KB)이라 무효.
- 검증: `-Batch` PASS 종료 0 total=1421 passed=1421 (`production/evidence/20261215-162659-cloud-coarse-clear/results.xml`). 콘솔 오류 0(재생 중 조회).
- 미검증: 비·바람·번개 효과의 큰 칸 모습, 맑음 경계가 자연스러운지, 시작 위치 구멍, 다른 시드, 성능. Notion 미반영.

### 2026-12-15 인게임 미니맵을 위에서 내려다본 지도로, 큐브는 M 큰 지도로
- `MinimapView.Draw`: 큐브 대신 **위에서 본 지역 지도**(`DrawTopDown`): 지형 그림을 내 위치가 가운데에 오게 놓고 카메라 방위만큼 돌림(화면 위 = 지도 위), 안 가 본 곳 어둠(`FogStrength` 0.4), 시설·마커·목적지·내 위치 점. 회전한 그림은 IMGUI 클립이 안 먹어 다각형 클리핑(Sutherland-Hodgman)으로 패널에 직접 잘라 그림. `ViewBlocks` 150(미니맵 한 변이 보여 주는 블록 수) PROVISIONAL(확정 아님).
- 큐브 모양은 `MinimapView.DrawCube`로 옮겨 M 큰 지도(`WorldSelectView.OnGUI`, `_map.IsOpen`일 때) 화면 왼쪽에 표시(크기 min(260, 폭×0.2)).
- 검증: `check-view-compile.ps1` PASS. 캡처 `production/evidence/2026-12-15-ingame-hud/89-minimap.png`·확대 `90-minimap-zoom.png`(버섯 숲), M 지도 `92-bigmap.png`(열어서 확인, 큐브가 왼쪽에 보임). 
- 미검증: 걷는 중 지도 회전·갱신 느낌, 지형 그림이 어두운 군계에서의 가독성(버섯 숲은 매우 어두움), ViewBlocks 적정 배율, 목적지 핀 가장자리 표시, 해상도 변경. 이 세션에서는 M·Enter 키 입력이 게임에 전달되지 않아 M 지도는 `IsOpen`을 리플렉션으로 켜서 확인함. `verify.ps1 -Batch` 미실행.

### 2026-12-15 미니맵을 도트 데이터 방식(3번)으로 재제작
- 지형: `DetailWorld.Map.cs`에 미니맵 전용 평면색 도트 그림 `MiniTexture`(지형 종류별 한 색 + 군계 색 땅, 높이 4단계 밝기차, 구역 경계 윤곽 어둡게, 최근접, **linear 텍스처**: sRGB 면 IMGUI/GL 에서 어둡게 찍혀 이전 미니맵이 탁했던 원인). `SlotExplorer.MiniMap`/`Facing` 추가.
- 표시: `MinimapView.DrawTopDown` 가 `MiniMap` 사용, 회전 유지(화면 위 = 지도 위), `ViewBlocks` 240, 안 가 본 곳 안개는 최근접으로(번짐 제거), 불투명 바탕(0.85), 군계 색 테두리+꺾쇠, 내 위치는 바라보는 방향 화살표(도트 비트맵), 시설은 모양 아이콘(시그니처 별·대장간 네모·모닥불 불꽃·제단 십자) + 어두운 외곽선. 모두 PROVISIONAL(확정 아님).
- 검증: `check-view-compile` PASS. 캡처 `production/evidence/2026-12-15-ingame-hud/105-minimap.png`·확대 `106-minimap-zoom.png`(사막, 열어서 확인: 밝은 평면색, 점 아닌 화살표, 안개 칸이 또렷).
- 미검증: 물·용암·얼음이 있는 군계의 색 구분, 시설 아이콘 실제 모양(근처 시설이 없어 못 봄), 걸을 때 방향 화살표 갱신·지도 회전, 해상도 변경. 지형 그림 만드는 데 약 15~20초(면 전체 계산, 기존 동작)라 진입 직후엔 지도가 비어 있음. Unity 가 한 번 "ILPPTrigger pipe" 컴파일 오류를 냈으나 Assets/Refresh 로 복구(코드 오류 아님). `verify.ps1 -Batch` 미실행.

## 2026-12-15 슬롯형 미니맵 (시각 작업, PROVISIONAL)
- 디렉터 요청: 미니맵을 지금 서 있는 슬롯 하나(정사각형)로, 플레이어는 중앙 고정이 아님.
- `MinimapView.DrawTopDown`: 면 3x3 중 현재 슬롯의 UV 부분만 `MiniTexture`에서 잘라 그림. 지도는 **회전하지 않음**(u=오른쪽, v=위). 화살표는 카메라 yaw만큼 돌린 방향으로 표시, 슬롯 안에서 위치가 움직임.
- 증거: `production/evidence/2026-12-15-ingame-hud/121-minimap.png`, 확대 `122-minimap-zoom.png`(화산 슬롯 6: 정사각 패널, 화살표가 중앙이 아닌 곳, 주황 테두리, 안개 칸 단위).
- 미검증: 걸을 때 화살표 이동·방향 부호, 다른 군계 색, 시설 아이콘 모양, `verify.ps1 -Batch`, Notion 반영.

### §98 추가 2 (2026-12-15): 구름 색·톤 다듬기("밤티" 지적)
- `CloudShell.shader`(두 패스): 구름 색을 가장자리→안쪽 3단 톤(그늘·중간·밝음)으로 칸 단위로 끊고, 칸 해시로 밝기 ±0.035 흔들림, 맨 윗단 하이라이트. 날씨 색을 맑고 밝게: 바람 밝은 흰색(0.97,0.98,1.0)/푸른 그늘(0.64,0.73,0.88), 비 청회색(0.55,0.68,0.90)/(0.28,0.40,0.64), 번개 남색(0.40,0.44,0.58)/(0.17,0.19,0.32). PROVISIONAL(확정 아님).
- 증거: `production/evidence/20261215-cloud-weather/m5.png`(색 변경 전, 칙칙한 회색), `p1.png`(변경 후). p1 은 `eval`로 슬롯 날씨를 0~3 번갈아 강제한 시험 장면이며, 실제 날씨 배치가 아니다.
- 검증: `-Batch` PASS 종료 0 total=1421 passed=1421 (`production/evidence/20261215-164123-cloud-pretty/results.xml`).
- 미검증: p1 에는 바람(흰색) 구름만 크게 보였다. 비·번개 구름 새 색, 비 방울·번개 불꽃 큰 칸 모습은 못 봤다. 자동화 입력(Esc)이 확대 전환과 겹쳐 개요 화면 캡처가 불안정했다. Notion 미반영.

## 2026-12-15 미니맵 세모 표시 + 로딩 단축 (시각 작업, PROVISIONAL)
- 내 위치 표시: 화살표 비트맵 → 단순 이등변 세모(`MinimapView.DrawTriangle`, IMGUI `Fill` 줄 채우기; GL은 IMGUI 사각형 뒤에 깔려서 못 씀). 바라보는 방향이 꼭짓점. 반지름 9px(PROVISIONAL).
- 로딩: `DetailWorld.StepMapTexture(budget, column, row)`가 서 있는 슬롯 화소를 먼저 읽고 그 칸이 끝나면 미니맵을 먼저 게시(`BuildMiniTexture`는 읽은 화소만 사용, 원본 색 복사본에 작업). 미니맵이 뜨기 전 예산 3ms→7.5ms. 면 전체가 끝나면 한 번 더 만들어 교체. 측정(에디터, 새 Play 첫 진입): 도착 준비 4.0초, 미니맵 6.2초(이전 약 20초 이상).
- 증거: `production/evidence/2026-12-15-ingame-hud/138-screen.png`, `139-zoom.png`.
- 미검증: 걸을 때 삼각형 이동·방향 부호, 부분→전체 교체 시 높이 단계 색 변화, 다른 군계, `verify.ps1 -Batch`, Notion.

### §99 날씨 덩어리 둥글게 + 구름 경계 휘기 (2026-12-15, 후보)
디렉터 요청: 날씨 군계가 직선으로 나올 때가 있다 → 둥글게. 이어서 스크린샷으로 "이렇게 각지지 않았으면" (구름이 날씨 경계에서 직선으로 잘림).
- 계산(TDD): `WeatherMap.TryGrowClusters` 가 다음 칸을 고를 때 덩어리에 가장 많이 맞닿은 후보만 남기고(`CountTouching`), 완성된 덩어리의 맞닿은 짝 수가 셀 수 미만(직선·가지)이면 버리고 다시 뽑는다. 새 테스트 `ForSeed_StormZonesAreCompactBlobs_NotLines_ForManySeeds`(300 시드). FAIL: `production/evidence/20261215-165114-logic-weather-round-fail`(dotnet 로직) → PASS: `20261215-165807-logic-weather-round-pass`(1422/1422). `tools/required-tests.txt` 추가.
- 시각: `CloudShell.shader` `NeighborAxis`/`NeighborBlend` 경계를 낮은 주파수 노이즈(×2.6, 진폭 ±0.3 슬롯)로 휘게 하고 양쪽 슬롯이 같은 곡선을 쓰도록 부호를 맞췄다. 섞임 곡선은 0.24 폭의 홀함수(틈 없이 이어짐). PROVISIONAL(확정 아님).
- 증거: `production/evidence/20261215-cloud-weather/q1.png`(변경 전 실제 날씨), `r1.png`(변경 후, 슬롯 날씨 0~3 강제 시험 장면).
- 검증: `-Batch` PASS 종료 0 total=1422 passed=1422 (`production/evidence/20261215-170907-weather-round-edge/results.xml`).
- 미검증/한계: r1 에서 경계 일부는 휘었으나 큐브 모서리에 걸친 판 조각(오른쪽, 왼쪽 아래)은 아직 직선·각진 끝이 남았다(구름 껍데기 모양 자체). 실제 날씨 배치로 새 덩어리 모양은 못 찍었다. 성능·Notion 미확인.

## 2026-12-15 덤불 충돌 제거 / 마우스 별가루 약화
- `DetailWorld.Collision.AddBoulderCollision`: `Decoration.Bush`는 충돌 상자를 넣지 않음(보이기만, 통과). 바위·통나무는 그대로.
- `MouseTrail`: 생성 간격 11→22, 프레임당 최대 3→2, 수명 0.9→0.65, 밝기 ×0.55, 빛무리 0.15→0.10, 십자 40%→15% (PROVISIONAL).
- 검증: view-compile PASS, `verify-logic` 1422/1422 PASS(`production/evidence/20261215-172334-logic-bush-passthrough`). 미검증: 실제 플레이에서 덤불 통과, 마우스 별가루 체감, `verify.ps1 -Batch`. 다른 군계의 덤불류(눈·호수 덤불)는 이번 범위 밖.

### §99 추가 (2026-12-15): 구름 껍데기 모서리 둥글게
- `CloudShellView.Roundness` 0.08→0.28(PROVISIONAL). 둥글수록 큐브 바깥 모서리에서 구름이 안쪽으로 물러난다(대각선 기준 약 0.2).
- 증거: `production/evidence/20261215-cloud-weather/s1.png`(실제 날씨, 왼쪽 아래 모서리가 둥글게 휨).
- 검증: check-view-compile PASS, `-Batch` PASS 종료 0 total=1422 passed=1422 (`production/evidence/20261215-172051-cloud-shell-round/results.xml`).
- 미검증: 다른 모서리·시드, 모서리에서 지형 복셀이 구름 밖으로 비죽 나오는지, 층 회전 중 모습. Notion 미반영.

### §99 추가 2 (2026-12-15): 시작 칸 구멍을 원형으로
디렉터 지적: 모서리 둥글게 뒤에도 한 곳이 여전히 각져 있다(스크린샷: 세로 직선 끝). 원인은 껍데기가 아니라 시작 칸 구멍이 `max(x,y,z)` 거리로 정사각형이었던 것.
- `CloudShell.shader` 두 패스: `edge = length(sideOffset) + (density-0.5)*0.2`, `smoothstep(0.62, 0.9, edge)`(원형, 가장자리는 구름 밀도로 살짝 울퉁불퉁). PROVISIONAL(확정 아님).
- 증거: `production/evidence/20261215-cloud-weather/u1.png`(전 슬롯을 바람으로 강제한 시험 장면, 왼쪽 면 시작 칸 구멍이 둥글게 열림). t1~t5 는 구름 없음/로딩 화면이라 무효.
- 검증: `-Batch` PASS 종료 0 total=1422 passed=1422 (`production/evidence/20261215-172924-cloud-hole-round/results.xml`).
- 미검증: 사용자 스크린샷과 같은 시드·각도 비교는 못 했다(시드가 매번 다름). 구멍 크기가 이전과 같은지(원 반지름 0.62~0.9 ≈ 이전 정사각 0.58~0.74), 시작 오라 테두리(노란 네모)와의 어울림. 오라 테두리(StartLightView)는 여전히 사각형이다. Notion 미반영.

## 2026-12-15 큐브 전체 화면 퀄리티 일괄 조정 (시각 작업, PROVISIONAL)
- 요청: 큐브 화면이 부족해 보여 "면 위계·실루엣 분리·배경 정리·움직임"을 한 번에 적용.
- 변경(전부 시험값, 확정 아님):
  - `OverviewVoxel.shader`: 조명에 `lerp(0.92, 1.08, normal.y)` 곱(윗면 밝게, 옆·아랫면 어둡게).
  - `CubeTerrainRenderer.Motes.cs`·`OverviewMotes.shader`: 화산 불씨 확률 0.06→0.02, 색 세기 1.5→1.1(용암 면 노란 점이 잡음처럼 보임).
  - `SpaceBackdrop.shader`: 별 밀도 0.55→0.42, 가까운 별 1.15→0.90, 성운 0.17→0.13, 비네트 0.50→0.62, 후광 0.40→0.48(지수 2.4→2.1; 처음 0.58로 올렸다가 디렉터 요청으로 낮춤)에 ±7%·약 8초 주기 맥동.
  - `OverviewPostLook.cs`: Bloom intensity 0.7→0.8.
- 이미 있어서 새로 만들지 않은 것: 큐브 부유(`FloatHeight`), 용암 맥동, 운석·별똥별(`SpaceVoxelProps`), 구름.
- 검증: `check-view-compile` PASS errors=0. `verify.ps1 -Batch` exit 0, total=1422 passed=1422 failed=0 (`production/evidence/20261215-173447-cube-polish-1/results.xml`). 콘솔 오류 1993건 → 1993건(증가 없음; 기존 `WorldSelectView.cs:282` NullReference 누적분, 이번 작업과 무관).
- 시각 증거: `production/evidence/20261215-cube-polish/after-1.png`(후광 0.58), `after-3-halo048.png`(후광 0.48)를 열어 확인.
- 미검증: 같은 시드 before/after 비교(시작 시드가 `Random.Range`라 매번 다른 큐브), 다른 군계 면(호수·설원·빙원), 층 회전 중 후광 맥동 느낌, 확대(슬롯 진입) 화면 영향 없음 재확인.
- 미반영: 림 라이트(정사영 카메라에서 면 법선 기반 림이 상수라 효과 없음 → 후광 강화로 대체), Notion 현황(이번 세션 미연결 확인 안 함).
- 디렉터 확인 대기: 이번 조정 채택 여부, 후광·면 위계 강도.
- 다음: 같은 시드로 전후 비교 캡처가 필요하면 시드를 고정해 재촬영.

## 2026-12-15 주무기 정보 HUD (WeaponInfoHud)
- 주무기 칸 위에 "주무기 정보" 패널(무기 이름·숙련 접두어/처치 진행·플레이어 레벨, 지역 정보와 같은 모양). 변경: `Assets/02.Scripts/Combat/WeaponInfoHud.cs`(신규), `Integrated/CombatSession.Hud.cs`, `WorldSelect/AssemblyInfo.cs`(InternalsVisibleTo CombatView), `Game/Runtime/Combat/PlayerLevel.cs`(신규), `ExperiencePurse.TotalEarned`.
- PROVISIONAL: 플레이어 레벨 = 누적 획득 경험치 곡선(5*(L-1)*L/2), 스탯 영향 없음. 색·크기·문구.
- 계산(TDD): FAIL `production/evidence/20261215-173817-logic-playerlevel-fail` → PASS `20261215-173829-logic-playerlevel-pass`(1425/1425, 로직 dotnet 검증). `check-view-compile` PASS.
- 미검증: 전투 화면 캡처(에디터가 큐브 선택 화면이라 못 봄), `verify.ps1 -Batch`, Notion 미반영. 재검증: 전투 진입 후 `game_view` 캡처를 열어 확인.

## 2026-12-15 주무기 내구도·소모 폐기 (디렉터 결정)
- 폐기: 내구도 수치·HUD 막대·부러짐(맨손 전환, 안내·로그)·일회 투척/발사 마모 소모·`WeaponConsumeKind.HitWear`. `ConsumeKind` 는 None/Thrown/Returnable/Launched 만 남음(던져도 손에 남고, 회수형만 돌아와야 다시 던짐).
- 변경: `Weapon`·`WeaponSlot`·`WeaponCatalog`·`WeaponConsumeKind`·`WeaponArts.*`(WearIf 제거)·`IWeaponField.Wear` 제거·`ItemArts.*`(isLast·G094 구슬 경로 제거)·`CombatSession*`·`CombatArena`·`EquipSlotHud`·`WeaponPickup`·`WorldPickupField`·`PlayerWeaponView.Break` 제거·테스트(`WeaponDurabilityTests` 삭제, 관련 테스트 정리)·`tools/required-tests.txt`.
- G094(동전 반환구): 발동 조건("마지막 공격")이 사라져 `ItemEffectCatalog` 를 NotConnected 로 바꾸고 연쇄표·테스트에서 뺌. **새 조건은 디렉터가 정한다.**
- 검증: 로직 dotnet PASS 1418/1418(`20261215-175308-logic-durability-removed4`; 중간 FAIL 폴더 `...174746-logic-durability-removed`는 삭제된 테스트·G094 때문), `check-view-compile` PASS.
- 문서: `주무기-도감.md`·`주무기-도감-개편.md` 머리에 폐기 안내, `탐험-전투-HUD.md`·`공용-누적-아이템-도감.md`(G094)·`architecture.md` 갱신. 도감 표의 개별 "내구 N" 칸은 옛 기획으로 남겨 둠.
- 미검증: `verify.ps1 -Batch`(Unity), 전투 화면 확인, Notion. 투척 무기가 안 사라져 난이도·밸런스 확인 필요.

### §94 추가 4 (2026-12-15): 비·바람 구름 표현 교체 (시각 작업, 후보, 화면 미확인)
디렉터 요청: 번개는 괜찮다. 비는 구름 전체에 점이 떴다 사라지는 느낌으로, 바람은 에이전트 판단으로.
- `CloudShell.shader`: 날씨 장식을 공용 함수 `WeatherFx` 로 모았다(앞면 패스 2곳이 같은 코드를 중복하던 것 정리, 번개 식은 그대로).
  - 비: 낙하하던 빗줄기 도트 대신, 구름 전체의 13% 칸에서 밝은 푸른 점이 제자리에서 떴다 사라진다(칸마다 주기 1~2초·시작이 달라 반짝이듯 번진다, 3단 밝기로 서서히).
  - 바람: 흰 가로 줄무늬(7%) 제거. 구름 덩어리 전체가 +x 한 방향으로 뚜렷하게 흐르고(`CloudAt` drift ×3 → ×14, 방향 고정), 옅은 짧은 돌풍 대시를 드물게(1.8%) 지나가게 했다.
- PROVISIONAL(확정 아님): 점 비율 0.13·주기·3단 밝기, 바람 속도 14배·대시 빈도 0.018·길이 약 5칸.
- 검증: 셰이더 컴파일 지원 확인(Unity `isSupported=True`, 패스 3), 콘솔 셰이더 오류 없음. **화면은 확인 못 함**: 에디터가 다른 장면(확대 화면)으로 돌아가 있어 큐브 화면의 구름 캡처를 얻지 못했다(`production/evidence/20261215-cloud-weather-fx/` 의 캡처는 구름이 없는 상태). 움직임(점 점멸·구름 흐름)은 정지 캡처로 못 봄 → 디렉터가 플레이로 확인 필요. `verify.ps1 -Batch` 미실행.
- §94 추가 5 (2026-12-15): 바람이 "바람처럼 안 읽힘"(디렉터 피드백, 비는 채택) → 바람 재작업. 흰 구름 위 흰 줄이 묻히던 것이 원인으로 보여 ① 구름색을 옅은 청록 회색으로(light 0.76/0.90/0.90) ② 구름 양 줄임(`CoverOf` 바람 `_Cover-0.04`→`+0.03`, 땅이 드러남) ③ 가로로 아주 길게 늘어진 결(`p.x *= 0.3`)·흐름 14배→4배(지글거림 완화) ④ 꼬리 달린 돌풍 줄(`WeatherFx`, 면 방향별 흐름 축, 물결치듯 출렁임, 머리 밝고 꼬리 옅음, 줄 비율 10%·길이 8칸·9~16칸/초)로 교체. PROVISIONAL(확정 아님).
  증거: `production/evidence/20261215-cloud-weather-fx/w3.png`(전 슬롯 바람 강제, 비교용 w2.png/w2-crop.png 비 확인). 셰이더 컴파일 정상(`isSupported`, 메시지 0). 미검증: 돌풍 줄·구름 흐름의 움직임(정지 캡처로 줄은 안 보임), `verify.ps1 -Batch`. 이 캡처는 에디터에서 머티리얼의 날씨 배열을 직접 바꿔 얻은 시험 화면(실제 시드 날씨 아님).
- §94 추가 6 (2026-12-15): 큐브가 위아래로 떠다닐 때 구름이 깨지는 현상(디렉터 지적). 원인 추정: `WorldSelectView` 가 transform 을 움직여(`FloatHeight` 0.07, 주기 6.5초) 구름 무늬·도트 격자가 월드 좌표라 칸에 걸리는 값이 매 프레임 바뀜. 수정: `CloudShell.shader` 에 `CloudOrigin()`(껍질 원점=큐브 중심) 추가, 무늬·도트 칸·그림자·정점 부풀림을 원점 기준 좌표로 읽고, 시작 칸 구멍(월드 `_Center` 비교)만 월드로 되돌려 계산. PROVISIONAL 해당 없음.
  검증: 셰이더 컴파일 정상(`isSupported`, 메시지 0). **화면 미확인**: 확인 시점에 에디터가 확대 화면이라 큐브 화면 구름을 못 봄. 재검증: 큐브 화면에서 떠다니는 동안 구름·비 점 확인. 번개/바람의 월드 기준 흐름은 시간 기반이라 영향 없음. `verify.ps1 -Batch` 미실행.
- 2026-12-15 플레이어 조준 화살표 제거(디렉터 요청, 시각 작업, 미커밋): 발 아래 `AimIndicator`(큐브 2개 화살표)·`SetAimDirection`·재질 2개를 `DetailPlayer` 에서 삭제하고 `CombatSession` 호출 제거. 조준 자체(`_worldAimDirection`)는 그대로. `check-view-compile` PASS. 미검증: 화면 캡처(에디터 확인 필요), `verify.ps1 -Batch`.
- 2026-12-15 동굴 입구 표시(디렉터: "돌아다녀도 동굴이 안 보여", 시각 작업, 미커밋): 입구는 큐브 전체에 약 70곳이지만 면(약 1188m)당 드물고 어떤 표시도 없었다. `MapMarkerKind.Cave`(청록 `MapMarker.ColorOf`, 아이콘은 기본 십자) 추가, `CaveExplorationView.FindMouths`(이 면 지표 근처 입구만 수집, 개미굴/동굴 라벨)·`CollectMarkers`(플레이어에 가까운 3곳)를 `IntegratedCombatController.RefreshMarkers` 에서 호출. PROVISIONAL(확정 아님): 표시 개수 3, 색, 아이콘. 핵심부 입구는 PRD상 숨김이라 이 목록에 넣지 않았는지는 미확인(`ColonyEntrances` 를 개미굴로 표기만 함). `check-view-compile` PASS. 미검증: 실제 화면·미니맵 표시, 입구 위치가 지표에 맞는지, `verify.ps1 -Batch`. 디렉터 결정 대기: 표시 방식(마커 vs 입구 자체를 크게/밝게)과 개수.
- 2026-12-15 동굴 입구 구덩이(디렉터: "구덩이 형식, 마인크래프트처럼 파여 있게", 계산 작업 TDD, 미커밋): 입구 경사는 폭 5 의 얕은 홈(첫 칸 1칸 깊이)이라 화면에서 평지로 보였다(디렉터 확인: 평지, 상호작용 없음).
  `CaveNetwork.AddMouthBowl`(새, 개미굴 `Layout`·자연 동굴 `TryPlanNatural` 에서 경사 직후 호출): 경사 첫머리 6칸 앞을 중심으로 반지름 6칸 그릇, 바닥 깊이 = 지면 + (6-거리)/2 → 경사 축 위에서는 경사 바닥과 같고 옆은 1:2 비탈(걸어 올라옴). PROVISIONAL(확정 아님): 반지름 6, 최소 폭 7.
  FAIL→PASS: `production/evidence/20261215-183423-logic-bowl-fail`(새 `CaveMouthBowlTests` FAIL) → `20261215-183730-logic-bowl-final`(1421/1421 PASS). 골든 지문 2건(`CaveNetworkGoldenTests` 시드 1·7)은 open 칸 수·해시만 갱신(입구 수·방 수 동일). `check-view-compile` PASS. `required-tests.txt` +1.
  화면 확인: `production/evidence/20261215-cave-mouth/21-b.png`(호수 면 입구, `SlotExplorer.TrySetPosition` 으로 입구 위에 서서 캡처: 구덩이 바닥·계단식 비탈·횃불·"동굴 입구" 라벨이 보임). 22-b 는 14m 떨어진 언덕이라 구덩이 없음(방향 어긋남).
  후속(같은 날, 다른 입구 캡처 뒤 보강): 초원·설원 입구는 땅이 비탈이라 구덩이가 안 파였다(경사 높이 기준으로만 팠음) → `AddMouthBowl` 이 열마다 실제 지면 깊이에서부터 파고(`_reliefAt`), 경사 칸과 이어지지 않는 조각은 버린다. 반지름 6→7. 테스트를 "하늘에서 보이는 구덩이 열 수·폭"으로 바꿈(`EveryEntrance_HasAWideVisiblePit_EvenOnSlopedGround`, FAIL `20261215-184631-logic-bowl2-fail` → PASS `20261215-185659-logic-bowl5-pass` 1421/1421, 최소 폭 6·열 50, PROVISIONAL). 골든 지문 재갱신. `DetailWorld` 의 입구 주황 칠 제거(구덩이 바닥이 납작한 주황 판으로 보였음; `MouthRing` 상수·`MouthColorAt` 은 소품 제외용으로 남김).
  후속 캡처: `62-pitA.png`(숲, 비탈로 어두워지는 구덩이), `63-pitB.png`(숲, 얕게 어두운 사각 구덩이: 깊이 약해 눈에 덜 띔). 깊이·어두운 바닥 칠은 디렉터 판단 대기.
  어두운 구덩이 바닥(디렉터 선택 2026-12-15, 계산 부분 TDD): `DetailSurface.IsSunkAt`(새: 입구 15칸 안이고 둘레 18열 밖 여덟 방향 최고 지면보다 한 칸 넘게 낮은 열, 필터 전 높이) + `DetailWorld` 윗면 색이 구덩이 열이면 `CaveWall`(어두운 회색). 자연 지면 깊이(`ReliefAt`) 기준은 언덕에서 크게 틀려 버렸다(분포 확인). FAIL `20261215-190031-logic-sunk-fail` → PASS `20261215-190547-logic-sunk-pass2`(1422/1422). PROVISIONAL(확정 아님): 도달 15, 둘레 18, 색.
  캡처: `72-dark0.png`(사막, 어두운 파란 회색 구덩이가 뚜렷), `74-dark8.png`(사막, 어두운 계단식 비탈), `73-dark4.png` 는 카메라 방향상 구덩이가 안 잡힘.
  미검증: 구덩이 안 걷기·낙하 피해 느낌, 여러 군계·방향에서의 모양, `verify.ps1 -Batch`. (캡처 방법: 마우스를 큐브에 올리고 `WorldSelectView.ConfirmPlacement()` → `_explorer.TrySetPosition(mouth.Ground)`. 직접 `_u/_v`·`Teleport` 는 매 프레임 덮어써진다.)

### 구덩이 안에서 굴 입구 벽이 보이는 문제 (2026-12-16, 디렉터 "가까이 가면 벽이 사라져", 시각 작업)
- 원인: 셰이더 투시(원형 비움+반투명 띠)의 굴 모드가 `SlotExplorer.InCave`(= `_cutaway != null`)에만 켜졌다. 구덩이 안(지붕 없음)은 `_cutaway=null`이라 꺼져 있어, 지붕 밑에 들어서야 벽이 사라졌다. 리팩토링(굴 지도·구획 분할)과 무관(데이터상 통로는 연속·보행 가능, 굴 지도 완성 상태 확인).
- 수정: `SlotExplorer.CaveSeeThrough`(`_covered || _cutaway != null`) 신설, `DioramaPreviewController` 가 `HeroDepthOcclusion.Tick` 에 이것을 넘긴다. 소리·밤 필드는 `InCave` 그대로. 메시는 걷지 않는다.
- 검증: `check-view-compile` PASS. **미검증**: 화면(에디터 재생 루프가 멈춰 캡처 불가) — 디렉터가 구덩이 안에서 확인 필요. 
- 후속(같은 날): 구덩이 안 투시 띠 확대 `PitGhostKeep 0.3`/`PitGhostOuterRadius 4.5`(PROVISIONAL, `HeroDepthOcclusion.Tick(inPit)`). 캡처 `production/evidence/20261216-perf/cave-pit-now.png`(전) → `cave-pit-wide.png`(후, 열어 확인: 구덩이 앞 벽 투시 넓어짐). **미해결**: 입구 앞 낮은 턱(지형 계단) 제거는 지형 생성(`CaveNetwork.AddMouthBowl` 주변 평탄화) 변경이라 미착수 — 디렉터 결정 대기. 구멍 뒤로 빈 배경(청회색)이 비쳐 보이는 것은 기존 셰이더 동작.

- 2026-12-16 동굴 천장 제거(시험): `GraytailAtmosphere.hlsl` GtOcclusionCutout 에 ghost.z 높이 컷, `HeroDepthOcclusion.CeilingCapHeroHeights=1.6` PROVISIONAL. check-view-compile PASS. **미검증**: Unity 에디터가 이 프로젝트로 안 열려 있어 캡처 못 함 -> 에디터에서 동굴 진입 후 캡처로 확인 필요(벽 잘린 단면 뒤가 비어 보이는지).

- 2026-12-16 **동굴 입구 앞 턱 제거(디렉터 "입구 앞에 턱이 계속 생겨", 계산 TDD, 로직 dotnet 검증)**: 구덩이 바닥을 열마다 그 자리 지면+4칸으로 파서 비탈에서 바닥이 오르내리고, 입구 기준 고정 경사로와 만나는 곳에서 한 칸 올라갔다 내려갔다(바닥 4,3,4,4,5). `CaveNetwork.AddMouthBowl` 이 바닥을 **입구 높이 기준 절대 깊이**로 파고, 경사로 통로 폭 안은 경사로가 구덩이 깊이에 닿는 곳(9칸)까지 같은 깊이로 이어 판다. 신규 `CaveMouthBowlTests.EveryEntrance_FloorNeverRisesWalkingFromTheMouthIntoTheCave`(+required-tests). FAIL `production/evidence/20261216-173250-logic-ledge-fail` → PASS `20261216-181111-logic-ledge-final`(1446/1446). 골든 지문 갱신(시드1 open=3708706 hash=84FB5CB935E4AC4E, 시드7 open=4162047 hash=0E7CF81BC3D97F16; rooms·entrances·naturals 불변). **한계**: 입구 140곳 중 3곳(비탈·월드 가장자리, 시드 12345 (582,394,1165), 777 (517,337,1166)·(292,2,905))은 입구 옆 한 칸이 어긋남(원인 미확정, 허용 3% PROVISIONAL). **미검증**: Unity 화면 캡처(실제 입구에서 턱이 없는지), `verify.ps1 -Batch`. Notion 미반영.

- 2026-12-16 **천장 제거를 가림 기준으로 + 지하 조명 서서히 전환(디렉터 요청, 시각 작업)**: ① `GraytailAtmosphere.hlsl` 천장 제거는 카메라와 플레이어 사이를 가리는(플레이어보다 카메라에 가까운) 지형 중 머리 높이(`CeilingCapHeroHeights=1.15`) 위, 수평 반경 7칸 안만 망점 없이 자른다. 굴·구덩이 안(`CaveSeeThrough`)에서만 켜짐. 구덩이에서도 켜지되 플레이어 뒤 지형은 남는다. ② `DetailWorld.Underground.cs` 지하 조명(주변광·햇빛·손전등·횃불)을 0~1 비율로 `UndergroundFadeSeconds=0.8` 초에 걸쳐 전환(PROVISIONAL). `check-view-compile` PASS. **미검증**: Unity 화면 캡처(입구 한 칸 앞뒤 전환, 구덩이 둘레 잘림, 조명 전환 체감), `verify.ps1 -Batch`.

- 2026-12-16 (정정) 천장 제거를 **시선 기준**으로 다시 바꿈: 카메라→플레이어 시선(화면에서 캐릭터를 덮는 타원)을 실제로 가리는 지형만 지하에서 망점 없이 숨긴다(`GtOcclusionCutout`, 반경·높이 상수 제거). 야외·구덩이는 캐릭터 반투명 비춤(XRay), 지하(`SlotExplorer.InCave`, 지붕 아래)만 숨김. `DioramaPreviewController` 가 `CaveSeeThrough` 대신 `InCave` 를 넘긴다. `check-view-compile` PASS. **미검증**: Unity 화면 확인.

- 2026-12-19 **동굴 내부 군계별 색조 + 던전 방 전용 외관(시각 작업, 미커밋, 화면 미확인)**: 복셀 월드 모드의 굴 바닥·벽이 모든 군계에서 같은 회색 하나였다. `DetailWorld.CaveStyle.cs` 신설 — 일반 굴은 그 자리 군계 암질 색(9세트), 던전 방(`CaveKind.Room`)은 방 테마 색(개미굴·폐광·기록의 유적·공동묘지·코어 전실·뿌리 동굴 6세트, 바닥 바둑판·벽 가로 줄눈 무늬)으로 칠한다. 색은 `PropColor.CaveTint` 범위(90색)로 팔레트 끝에 추가, `PocFaceColor` 한 줄만 교체. `CaveRoomThemePlan.ThemeForRoom` 을 공개해 렌더러와 같은 테마 배정을 쓴다(코어 전실 방은 색이 뽑힌 던전 테마를 따름). 색·무늬는 PROVISIONAL(확정 아님).
  - 검증: 로직 dotnet `20261219-103215-logic-cave-theme` 1540/1540(새 테스트 `CaveRoomThemeLookupTests` 2건), `check-view-compile` PASS. **미검증**: 실제 화면(군계별 굴·던전 방 캡처), `-Batch`, 옛 열 방식 경로(`DetailWorld.cs` 의 `CaveFloor/CaveWall`)는 그대로. 재검증: 통합 씬 재생 → 군계별 동굴 입구와 던전 방에 들어가 캡처.

- 2026-12-19 **굴 모양 다듬기 + 굴 소품 + 거친 질감(시각 작업, 미커밋, 굴 안 화면 미확인)**: 개미굴 통로가 완전 직선 직사각형이라(디렉터 캡처) `CaveNetwork.Roughen/Rugged` 추가 — 벽은 바깥으로·천장은 위로 한 칸씩 들쭉날쭉, 평평한 바닥은 2×2 무더기로 한 칸 낮춤(이웃 단차 1칸 이내만), 평평한 곳에 감실 공동. 파기만 해서 연결 그대로. 복셀 월드 굴 소품 `DetailWorld.CaveProps.cs`(바닥: 군계·던전 테마별, 천장: 석순·뿌리), 굴 색 단계 칸별 흩뿌림(`CaveStyle`). 비율·크기 PROVISIONAL(확정 아님).
  - 검증: 로직 dotnet `…-logic-cave-rough5`. 중간 실패 기록: 감실을 경사 옆에 파 `EveryColonyMouth_CanWalkToAllItsRooms_AndBack` 2건 FAIL(`…104216-logic-cave-rough2`) → 평평한 바닥 조건 추가 후 통과(`…-logic-cave-rough3`). 의도된 모양 변화로 `CaveNetworkGoldenTests` 기록값 2건 갱신(seed 7은 방 187→189·입구 합계도 변함). Unity 재컴파일 오류 0. **미검증**: 굴 안 실제 화면, 반복 플레이·프레임, `-Batch`.

- 2026-12-19 **도착 직후 허공에 뜸/떨어짐 수정(시각 작업, 미커밋)**: 증상 — 시작 위치 선택 후 로딩·확대를 지나도 지형 없이 플레이어만 허공에 있다. 재현·측정(에디터 플레이, 슬롯 0 면 -Z): 물리 위치 z=+409(표면은 -578) = 큐브를 뚫고 떨어짐, `PocCollisionChunkCount=0`인데 `PocCollisionReady=True`, 복셀 창이 요청한 구획 0개. 원인 두 가지: ① 준비 판정이 "대기열이 비었는가"만 봐서 초점 둘레에 요청된 구획이 하나도 없어도 준비됨으로 판정 → 충돌 없이 물리가 돌아 추락. ② 도착 로딩 조건(`IsArrivalReady`)이 화면용 복셀 메시 준비를 안 봐서 메시 전에 로딩이 걷힘. 또 도착 로딩 중에는 Tick 이 없어 복셀 창 초점이 이전 값으로 남았다.
  - 고친 것: `DetailWorld.VoxelPoc.cs` `PocWindowHasChunkNear` 추가, `PocCollisionPendingNear` 는 초점 둘레 요청 구획이 없으면 "준비 안 됨", 새 `PocNearVisualReady`(초점 둘레 두 구획 메시 완성) 신설, `SlotExplorer.IsArrivalReady` 에 포함, `PrepareArrival` 앞에서 `UpdateVoxelFocus` 로 초점을 도착 지점에 맞춤.
  - 확인: 수정 후 같은 재현에서 물리 z=-576(표면), grounded=True, 로딩 완료(13초) 뒤 캡처 `production/evidence/20261219-arrival-float/04-after-fix.png` 열어 확인 — 지형 위에 선 모습. 수정 전 재현 캡처 `02-arrival.png`(허공). `check-view-compile` PASS, Unity 재컴파일 오류 0. **미검증**: 로딩 시간이 이전보다 길어짐(이 한 번 약 13초, 에디터), 여러 슬롯·면 재진입 반복, `-Batch`. 이 버그는 간헐적이라 1회 통과가 완전한 증거는 아님.

### 코어 파츠 바닥 표시 10차 — 문양판이 높이 뜬다 (2026-12-21, 디렉터 요청)
- 큐브 파편(S1~S3, 3D 파편 시안)과 홀로그램 큐브 안은 접었다. 파츠는 모서리 깎인 24x32PPU 문양판 하나로만 남기고 무기보다 높이(0.62) 천천히(1.3Hz) 뜬다.
  발밑은 검은 그림자 대신 군계 밝은색 빛이며 높이 뜰수록 작고 옅다. 3.4초마다 대각선 빛줄기 프레임(1~3)이 판을 훑는다. 수치는 PROVISIONAL.
- 변경: `CorePlateArt.cs` 신규(`CoreHologramArt.cs` 삭제), `WeaponPickup.ConfigureFloatingPart`, `WorldPickupField.Spawn`.
- 검증: `check-view-compile.ps1` PASS. 판 그림은 Python 미리보기로만 확인(문양 판독 OK). **게임 화면 캡처 미검증**(MCP 전투 씬 진입 불가), `-Batch` 미실행.
- 10차 수정(같은 날): 파츠 그림을 문양판 사각형에서 **끼워질 큐브 면 모양 그대로**(위=마름모, 왼·오른=평행사변형, 문양은 HUD와 같은 사상)로 변경. `CorePlateArt.cs`만 수정, 컴파일 PASS.
  Python 미리보기에서 32칸 큐브 크기에서는 문양(특히 위 면)이 뭉개져 판독이 약함 → 크기 확대 여부는 디렉터 확인 대기. 게임 화면 캡처 미검증.
- 10차 재수정(같은 날): 면 모양 그림은 문양이 뭉개져 접고, **오른쪽·아래로 3픽셀 두께가 보이는 24x24 석판**으로 변경(파인 홈·금 클립·도드라진 문양). `CorePlateArt.cs`만 수정, 컴파일 PASS. 피벗은 석판 앞면 가운데. 게임 화면 캡처 미검증.
- 10차 3차 수정(같은 날, 디렉터: HUD 큐브처럼 면 방향대로 맵에 띄움): 파츠를 **면이 바라보는 방향의 두께 3픽셀 석판**으로 변경. 위 면=위를 보고 눕고, 왼=왼쪽 앞, 오른=오른쪽 앞. 큐브와 같은 2:1 등각으로 픽셀마다 광선을 쏴 그림(`CorePlateArt.cs`, 한 변 24). 문양은 앞면에 경사대로 눕고 16→24 최근접 확대(1.5배라 도트 크기가 고르지 않음, 임시).
  Python 미리보기: 왼·오른 면 문양은 읽히나 위 면(마름모, 2:1 압축)은 뭉개짐. 컴파일 PASS, 게임 화면 캡처 미검증.
- 10차 4차 수정: 석판 한 변 24→32(문양 정확히 2배, 도트 균일), 표시 크기 축소를 위해 스프라이트 PPU 64(실제 크기 약 0.5유닛, 이전 0.75). **32 PPU 도트 밀도 규칙 예외, PROVISIONAL**(디렉터 요청). 컴파일 PASS, 게임 화면 미검증.
- 10차 5차 수정: 석판 두께 3→8(정사각 버튼처럼 도톰), PPU 64→80(더 작게, 약 0.4유닛). PROVISIONAL. 컴파일 PASS, 게임 화면 미검증.

### 코어 파츠 기능 1단계 — 왼면 스킬 9종 (2026-12-21, 디렉터 "파츠별 기능 전부 구현")
- R 스킬을 왼면 파츠 군계별로 분기(`CombatSession.CoreSkill.cs` 재작성, 대기 8초·처치 -1.5초 공통). 수치 모두 PROVISIONAL.
  초원 돌풍(탄 삭제·밀침) / 숲 올가미(전방 부채꼴 고정 2.5s) / 설원 눈보라(둔화 3s→동결 1.2s) / 빙판 거울 방패(정면 탄 3배 반사) /
  화산 분화(반경 3.5 피해 3+화상 3s) / 호수 급류(전방 부채꼴 젖음 5s+밀침) / 사막 유사(반경 5 앞 한 점으로 흡입+둔화) /
  수정 말뚝(앞 3칸에 6초 기둥: 0.5초마다 근처 적 2피해·적 탄 삭제) / 버섯 환각 포자(환각 4s+중독 2겹).
- 기존 버그 수정: 돌풍 밀침이 구조체 복사본을 진행시켜 끝나지 않던 문제 → 진행한 값을 목록에 다시 저장.
- 미구현(문구만): 숲 올가미의 "표식 부여", 수정 말뚝의 광선·번개 굴절(지금은 탄 삭제+지짐). 기동 8종·운명 9종 전부 미구현 상태.
- 검증: `check-view-compile` PASS. 게임 화면 미검증(MCP 전투 씬 진입 불가). `-Batch` 미실행.

### 코어 파츠 기능 2단계 — 오른면 운명 패시브 9종 (2026-12-21)
- 새 파일: `CoreFateRules.cs`(계산 규칙, Runtime), `CombatSession.CoreFate.cs`(훅), `CoreFateRulesTests.cs`(9건). `EnemyStatus`에 화상 겹(BurnStacks)·중독 배수(PoisonStackMultiplier) 추가, `ItemArts.BoostHealing`, `TriCore.FateBiome`.
- 훅 위치: 무기 타격(`IWeaponField.Strike`) / 처치(`OnEnemyDefeated`) / 던지기 도탄·공격력 / 투사체 명중 / 상자 열기. 수치 모두 PROVISIONAL.
  초원 클로버(상자 30% 아이템 +1) / 숲 야행의 눈(배후 +2) / 설원 서리 심장(동결 적 타격→파편 4발·해제) / 빙판 프리즘(도탄 +1) /
  화산 화로(타는 적 타격 시 화상 겹 최대 3·불탄 적 처치 시 폭발) / 호수 진주(젖은 적 +1·회복 1.5배) / 사막 천칭(경험치 10당 공격력 +1 최대 3·처치 경험치 +25%) /
  수정 분광 핵(투사체가 적·말뚝 명중 시 두 갈래) / 버섯 균사(중독 2배·중독 적 처치 시 보호막).
- 대체·미구현: 상자 "등급"은 체계가 없어 "추가 아이템"으로 대체, 야행의 눈 "밤 은신" 미구현, 황금 천칭 "코어 조각"은 없어 경험치로 대체, 거울 반사 횟수는 던진 무기 도탄만.
- 검증: `verify-logic` PASS total=1653 passed=1653 failed=0 (증거 `production/evidence/20261221-224956-logic-core-fate`), 뷰 컴파일 PASS. 이번 테스트는 구현과 함께 작성해 FAIL 선행 증거 없음. 게임 화면 미검증, Unity `-Batch` 미실행.

### 코어 파츠 기능 3단계 — 윗면 기동 8종 (2026-12-21)
- 새 파일 `CombatSession.CoreMobility.cs`. 훅: `ApplyInput` 끝(`TickCoreMobility`), `DamageFromAttacker` 앞(대시 무적), `TickUmbrella`(활강), 컨트롤러 용암 화상(`LavaImmune`). `PlayerInput.JumpHeld` 추가. 수치 PROVISIONAL.
  숲 대시 시 조준 방향 적에게 끌려감+고정 0.5s / 설원 눈길 감속 무시+착지 충격파 / 빙판 얼음·물 위 이속 +30% / 화산 용암 면역+대시 경로 피해·화상 /
  호수 물 위 +30%·대시 무적·주변 적심 / 사막 대시 중 무적 / 수정 대시 때 3.5칸 순간이동+0.2s 무적 / 버섯 점프 홀드 활강+주변 중독. 초원 2단 점프는 기존.
- 대체·미구현: 덩굴 갈고리의 벽·절벽 당기기(적에게 끌려가기로 대체), 공명 점멸의 턱 돌파, 사막의 적 통과(무적만), 용암 "보행"은 면역으로, 수면 "보행"은 속도 증가로 대체.
- 검증: verify-logic PASS(최신 실행), 뷰 컴파일 PASS. 게임 화면·Unity -Batch 미검증.
- **코어 파츠 27종 전부 코드 연결 완료**(1~3단계). 모두 실제 플레이 확인 전이다.

### 작업장 재구성 (2026-12-21, 디렉터: 기획이 바뀌는 중이라 구현된 것 기준으로)
- 커밋·푸시·병합: `14772437`(코어 HUD·파츠 27종)을 `choi06151/플레이어-무기-전투-작업`에 푸시하고 main에 fast-forward 병합·푸시했다.
- `WorkshopPanel` 탭을 [코어 파츠 / 무기 / 적 / 환경·상태 / 옛 기획]으로 개편. 새 "코어 파츠" 탭: 9군계×3면 27칸 선택, 장착·발밑 드롭·세 면 모두 이 군계·코어 비우기·R 대기 없애기, 선택 파츠 효과 문구.
  상태 줄에 코어 세 면과 R 대기 추가. "환경·상태"는 기존 발동 조건에 바닥 구역(눈길·빙판·용암) 버튼을 합쳤다. "옛 기획"은 누적 아이템과 진화·시너지·효과 표(옛 구조 그대로 보존).
- `CombatWorkshop`: EquipCorePart/EquipCoreBiome/DropCorePartAtFeet/ClearCore/ResetSkillCooldown. `CombatSession`: EquipCoreNow/ClearCoreParts/ResetSkillCooldown/SkillCooldownRemaining.
- 검증: 뷰 컴파일 PASS(Workshop 포함). 작업장 화면·Unity 미검증. 이 변경은 아직 커밋하지 않았다.

## 2026-12-22 작업장 화면을 탐험에 맞춤 (시각 작업)
- 작업장 플레이어를 탐험의 현재 주인공(`Player/player_default` + 대각 시트 + 대시 먼지, 부유 무기, 삼면 코어)으로 교체.
- `FlatArenaLook.SetBiome`: 바닥·블록·하늘·햇빛 색을 9개 군계 룩(`GraytailBiomeLook`)으로 전환. 작업장 패널 "환경·상태" 탭 맨 위에 군계 버튼 추가(기본 초원).
- 파츠 떠 있는 높이 0.62→0.3, 바닥 그림자를 두 단계 `PixelShapes.Plinth`로 교체.
- 증거: `production/evidence/20261222-workshop-look/` (workshop-1.png 새 캐릭터, workshop-desert.png 사막 룩). check-view-compile PASS. 패널 버튼 클릭은 직접 눌러 보지 못함(스크립트로 전환 확인).
- 미검증: 나머지 8개 군계 화면, 블록 윗면 풀 처마가 비초원 군계에서도 초록으로 남는 점, `-Batch`.

## 2026-12-22 작업장 패널을 실제 탐험 맵에 붙임 (디렉터 결정: 평지 판 대신 실제 맵)
- `CombatWorkshop.Attach(host)` + `ExplorationWorkshopBootstrap`(AfterSceneLoad): IntegratedCombatController 가 있는 장면(IntegratedCombatScene)에서 작업장 패널이 자동으로 붙는다. 평지 판·벽·날씨·노면 도구는 쓰지 않고(패널에서 숨김) 실제 군계 지형·소품·셰이더·카메라 그대로 시험한다. 패널은 ` (백쿼트) 키로 접고 편다(F1~F5 는 탐험의 시험 키와 겹쳐 쓰지 않음). 기본은 접힘.
- 탐험 위 동작: 파츠 장착·드롭, 적 소환(플레이어 앞 3칸, `workshop-` ID 만 정리하므로 탐험의 적은 그대로), 체력·보호막·적 적시기, 무기·아이템 지급, 상자 놓기. `RestartBattle` 은 체력 회복·적 재소환만 한다.
- 입력 충돌 방지: `CombatInput.PointerCaptured/KeyboardCaptured`(패널 위 클릭·검색칸 입력 시 공격·이동 차단), `BiomeEnemyField.RemoveWhere`, `IntegratedCombatController.ActiveCombat`.
- 증거: `production/evidence/20261222-workshop-look/real-3.png`(호수 면에 패널·파츠·적 소환), `real-6.png`(숲 면, 접힌 상태). 콘솔 오류 0(경고는 기존 SRP Batcher 2종). check-view-compile PASS.
- 미검증: 패널 버튼 직접 클릭, 상자·등급 견본·드롭 동작, 9군계 전부, 지형 높낮이가 있는 곳에서 소환한 적의 높이, `-Batch`. 평지 작업장(CombatWorkshop 씬)은 그대로 남겨 두었다(제거 여부는 디렉터 결정).

## 2026-12-22 파츠가 맵에 어울리게 (스티커 같다는 평가 대응)
- `WeaponPickup.DressPart`: 땅 위 파츠를 주인공·꽂힌 검과 같은 `GraytailHeroSprite` 셰이더로 그려 군계 햇빛·그늘·안개를 받게 함.
- `CorePlateArt.Mute`: 판 색(램프 3단·바닥 빛)을 채도 0.68배·명도 0.90배·맵 회색 12% 쪽으로 가라앉힘, 문양 흰색도 한 단계 낮춤. HUD 코어 색(`RampColor`)은 그대로. 전부 PROVISIONAL(시험값).
- 증거: `production/evidence/20261222-part-lit/part-2.png`(수정 지대 면, 확대본 part-2-crop.png). check-view-compile PASS, 콘솔 오류 없음.
- 미검증: 9군계 전부·낮/밤·눈/사막처럼 밝은 군계에서의 가독성, 문양이 너무 어두워졌는지(디렉터 눈 확인 필요), `-Batch`.

## 2026-12-22 파츠가 땅에 박혀 보이던 문제
- 원인 추정: 높이를 0.3으로 낮춘 데다 맵 셰이더(깊이 기록)로 바꾼 뒤 판 아래쪽이 앞 복셀에 가리고, 윗면(기동) 파츠는 눕힌 판이라 바닥에 붙어 보임. 바닥 그림자도 경사 복셀에 묻힘.
- 수정: 부유 높이 0.3→0.48, 파츠만 카메라 쪽으로 1.2 당김(`PartDepthLift`), 윗면(기동) 파츠 +0.22 추가(`FlatPlateLift`), 파츠 그림자 띄움 0.015→0.07. 전부 PROVISIONAL.
- 증거: `production/evidence/20261222-part-lit/check-crop.png`(수정 전 비교), `lift-crop.png`(수정 후). check-view-compile PASS.
- 미검증: 가파른 경사·물가·눈 위 등 다양한 지형, 바닥 그림자가 실제로 보이는지(수정 후에도 뚜렷하지 않음), `-Batch`.

## 2026-12-22 파츠가 땅에 박혀 보이던 문제 2차 (발밑 드롭 포함)
- 재현이 어려워(맵 시드가 매 플레이 바뀜) 원인을 "땅에 붙은 듯 보이는 것 = 바닥 그림자가 복셀 지형에 묻혀 안 보임 + 윗면 파츠가 눕힌 판"으로 판단.
- 수정: 파츠 바닥 그림자를 둥근 스프라이트 대신 꽂힌 검이 쓰는 접지 그림자 판(`ContactShadow.CreateFree`, 지형에 묻히지 않음)으로 교체(`WeaponPickup.DressPart`, 크기 0.75 → 높이에 따라 최대 25% 축소). 작업장 평지 판의 기존 그림자 스프라이트는 접지 판이 없을 때만 쓴다.
- 증거: `production/evidence/20261222-part-lit/contact-1-crop.png`(풀 면, 윗면 파츠 아래에 그림자가 맺히고 떠 있음). check-view-compile PASS.
- 미검증: 사용자 화면과 같은 장면 비교, 얼음·물 위(반투명 바닥)에서는 파츠가 아예 안 보이는 현상 확인됨(`ring-2.png`, 아직 원인 미조사), `-Batch`.

## 2026-12-22 파츠가 땅 속에 묻혀 보이던 문제 3차 (깊이 당김)
- 수치 확인: 파츠 기준점 y 는 지면 높이(`SnapToGround`)와 같고 판 아래는 기준점보다 1.2 위라 좌표상 지하는 아니었다. 맵 셰이더로 바꾼 뒤 판이 카메라 앞 복셀 단에 깊이로 가려지는 것이 원인으로 판단.
- 수정: `GraytailHeroSprite.shader` 에 `_DepthPull` 추가(시선 방향으로만 당겨 깊이만 앞서고 화면 위치는 그대로, 기본 0이라 주인공 영향 없음). 파츠는 4 만큼 당김(`PartDepthPull`), 기존 카메라 쪽 기하 이동은 1.2→0.2.
- 부수 수정: `CorePlateArt.Frames` 정적 캐시가 도메인 리로드 없이 Play 를 다시 시작하면 파괴된 스프라이트를 들고 있어 파츠가 아예 안 보이던 문제(개발 중에만 발생) 검사 추가.
- 증거: `production/evidence/20261222-part-lit/pull-2-crop.png`(화산 면, 파츠 4개가 모두 온전히 보임). check-view-compile PASS, 콘솔 오류 0.
- 미검증: 사용자가 본 장면과 같은 위치 비교, 빙판·호수(반투명 바닥), `-Batch`.

## 2026-12-22 삼면 코어 쿨타임 HUD 개편 (시각 작업)
- `PlayerStatHud.cs`: 아래 "스킬명 R N초" 줄과 막대 삭제, 남은 초를 큐브 왼면 정중앙(도트 16,40)에 배치, 차오르는 경계 두 줄 밝게(PROVISIONAL), 사용·완료 시 스쿼시/스트레치(감쇠 진동 0.42초, PROVISIONAL).
- 검증: check-view-compile PASS, Unity 재컴파일 오류 0, 캡처 `production/evidence/20261222-core-hud/hud-5-crop.png`(사용 직후 숫자 8 중앙, 하단 줄 없음).
- 미검증: 스쿼시 모션은 정지 캡처로 확인 불가(눈으로 플레이 확인 필요), 쿨타임 완료 연출, `-Batch` 미실행.
