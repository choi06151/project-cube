using System.Runtime.CompilerServices;

// 전투 작업장(CUBE.Workshop)은 개발용 도구라 실제 게임과 같은 전투 세션·적 배치·화면 연출을 안에서 그대로 조립한다.
// 그 때문에 공개 API 로 올리지 않은 내부 타입을 작업장에만 보여 준다.
[assembly: InternalsVisibleTo("CUBE.Workshop")]
