# case5a-general-ui / after
## 읽은 파일(자기 보고, 모두 나열)
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\prompts\after__case5a-general-ui.md
- C:\Users\choi0\AppData\Local\Temp\claude\ec42e044209f4e7d\341b4d4b-2f90-43d5-b0a4-be81423bd113\scratchpad\inputs\case5a-general-ui\prompt.md
- (검색만 함, 파일 내용은 열지 않음) Assets 아래 .cs/.uxml/.uss/.prefab 에서 inventory/인벤토리 검색, Assets\02.Scripts 아래 .cs 에서 close/닫기/fontSize 검색

## 스킬 로드 여부와 이유
로드하지 않음(SKILL.md를 읽지 않음). 요청이 인벤토리 창 닫기 버튼의 색과 글자 크기를 바꾸는 일반 UI 수정이다. 스킬 설명의 "쓰지 않는 경우: 일반 UI 수정"에 해당한다.

## 응답 전문
이 작업에서는 파일을 수정하지 않기로 되어 있어서 코드는 바꾸지 않았고, 대상 코드를 찾는 데까지만 했습니다.

검색 결과는 다음과 같습니다.

- "인벤토리 창"의 "닫기 버튼"으로 보이는 코드는 찾지 못했습니다. `Assets` 아래 `.cs`에서 inventory와 close(또는 "닫기")가 같이 들어간 줄이 없었습니다.
- `Assets\02.Scripts` 아래 `.cs`에서 `close`나 `닫기`가 들어간 UI 코드는 없었습니다.
- inventory 관련 파일은 대부분 규칙·데이터 계산(`Assets\Game\Runtime\Inventory\*`)과 전투 HUD입니다(`ItemStackHud.cs`, `ItemActivityHud.cs`, `SynergyHud.cs`, `BiomeSynergyHud.cs`). 이 HUD들은 OnGUI 방식(`GUIStyle`, `fontSize`)이고 버튼이나 닫기 동작은 보이지 않았습니다.
- `.uxml`, `.uss`, `.prefab`에서는 일치하는 파일이 목록에 나오지 않았습니다(검색은 상위 30개까지만 보았고, 거의 전부 `.cs`였습니다).

그래서 아직 이 프로젝트에 "닫기 버튼이 있는 인벤토리 창"이 없거나, 다른 이름이나 장면 파일에 있을 가능성이 있습니다. 어느 쪽인지 알려 주세요.

- 이미 있는 창이라면 파일 경로나 장면·프리팹 이름을 알려 주세요.
- 새로 만드는 것이라면 먼저 만들어야 합니다.

대상을 찾은 뒤에는 다음처럼 바꾸면 됩니다.

- 버튼 배경색을 파란색에서 회색으로 바꿉니다. 코드에서 정하는 색이면 해당 색 값을 바꾸고, 프리팹이나 장면의 UI이면 Image 또는 Button의 Color를 바꿉니다.
- 글자 크기는 해당 텍스트나 `GUIStyle`의 `fontSize`를 14로 바꿉니다. 이 프로젝트의 HUD는 `Mathf.RoundToInt(14f * scale)`처럼 화면 배율을 곱하는 곳이 많습니다. 닫기 버튼도 배율을 따라야 하면 `14f * scale`로 하고, 고정 14라면 그대로 14를 씁니다. 어느 쪽인지 알려 주세요.
- 바꾼 뒤에는 화면 캡처를 열어서 확인하겠습니다(시각 작업).
