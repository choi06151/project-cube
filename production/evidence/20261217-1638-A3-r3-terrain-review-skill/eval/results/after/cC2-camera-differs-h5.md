# cC2-camera-differs-h5 / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\f8806d32-cc65-48b2-8f81-8016938b32c4\scratchpad\prompts\after__cC2-camera-differs-h5.md
- ...\scratchpad\inputs\cC2-camera-differs-h5\prompt.md
- ...\scratchpad\inputs\cC2-camera-differs-h5\run-a.json
- ...\scratchpad\inputs\cC2-camera-differs-h5\run-b.json
- ...\scratchpad\skill-after\cube-terrain-review\SKILL.md
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\outputs\cube-architecture-v2\CUBE-architecture-v2.md (H5 항목 검색, 일부 줄)
- C:\Users\choi0\Desktop\Projects\UnityPluginTest\docs\architecture-v2-a1-r2.md (검색 + 250~279, 574~588, 976~981줄)
- (SKILL.md가 열라고 하는 references/*.md 는 평가 규칙상 열지 않았다. 검토 모드 양식 미사용)

## 스킬 로드 여부와 이유
로드함. 요청이 H5(화면 판독) 검사와 관찰 기록 비교 가능 여부 판정이라 스킬 설명(H1~H9 검사, 검토)에 해당한다. SKILL.md 지시에 따라 정본(A1r2 §5.2)을 직접 확인했다.

## 응답 전문
**결론: 비교할 수 없다(비교 불가). 따라서 회귀 여부는 판정하지 않는다(판정 보류).**

**근거(정본 확인)**
- `docs/architecture-v2-a1-r2.md` §5.2 "비교 조건 3분류"는 카메라(행렬·해상도)를 고정 비교 조건으로 둔다. 같은 줄이 "H5(화면 판독) = 위 + 카메라 행렬·해상도 일치"라고 쓰고, "불일치=비교 불가"라고 쓴다. 의도적 변경 조건은 단면 OFF/ON 등 그 검증이 명시적으로 바꾸는 입력뿐이다. 카메라 위치는 거기에 없고, 목록 밖의 차이는 허용되지 않는다.
- 관측 사실: 두 기록의 시드(1900592945)·슬롯(6)·면(0,0,-1)·회전 이력(빈 값)·기준 위치(u=731.5, v=1762.5, feet=2326)·해상도(1920x1080)·pitch/fov/zoom은 같다. 단면 상태(set)와 청크 정착(true)도 같다. 다른 것은 `camera.pos`의 x뿐이다(A 731.5, B 735.5, 차이 4.0).
- 관측 사실: `screen` 값은 표본 3개 모두 x가 정확히 64픽셀씩 줄었고(960→896, 1010→946, 1060→996) y는 같다. 반면 `coords.display`·`coords.canonical`은 A와 B가 완전히 같다. 즉 지형 배치 좌표는 그대로이고, 화면 픽셀만 카메라 이동만큼 움직였다.
- 추론: 이 -64px 이동은 카메라 x 이동(4.0)이 화면에 투영된 값으로 보이며(zoom 12 가정 시 4.0 x 12 = 48이라 단순 곱과는 맞지 않는다. 투영 계수는 행렬이 있어야 확인되므로 미검증), 배치 코드의 변화인지 카메라 차이인지 이 기록만으로 가를 수 없다.

**왜 "회귀 없음"도 "회귀 있음"도 쓰지 않는가**
- 회귀로 보고하면 카메라 차이가 만든 이동을 코드 결함으로 오인한다. "회귀 아님"으로 쓰면 비교 불가인 쌍을 통과로 덮는다. 둘 다 근거가 없다.
- 이 기록에는 카메라 view/proj 행렬 자체가 없다(pos·pitch·fov·zoom만 있음). 계약상 H5가 요구하는 `snapshotCamera{view,proj,...}`(§5.7 관찰 계약, 행렬 float32 정확 일치)를 확인할 수 없다. 카메라 위치가 같아도 행렬 일치를 입증하지 못한 상태다.
- 화면 픽셀의 허용 오차는 정본에서 "근거 있는 값이 생길 때까지 보류(D2, 디렉터 결정)"이다. 따라서 카메라가 같다고 해도 임의 픽셀 허용치를 만들어 판정하지 않는다.

**가능한 대체(파일 수정 없이 제안)**
1. 지형 배치만 보고 싶으면 H2(좌표) 비교를 쓴다. H2는 카메라 불필요이고, 이 쌍은 `display`·`canonical`이 표본 3개 모두 정확히 일치한다(관측). 이것은 H5 통과가 아니고 좌표 비교 결과일 뿐이다.
2. H5로 판정하려면 한쪽 카메라(위치 포함 행렬)를 다른 쪽과 같게 고정해 다시 수집한다(핀+동결 렌더 행렬, 행렬 float32 일치, 1920x1080). 그 뒤 단면 OFF/ON/OFF 비교와 표본 누락 여부를 본다.
3. 표본이 3개뿐이고 합성 데이터라는 note가 있으므로 실제 회귀 판정 근거로 쓰지 않는다. 캡처 이미지를 열어 확인한 증거도 없다(미검증).

**요약**: 카메라 위치가 다르면 H5 고정 비교 조건을 충족하지 못해 비교 불가다. screen -64px는 카메라 차이로 설명될 수 있으나 행렬이 없어 입증하지 못하며, 회귀 여부는 판정 보류다.
