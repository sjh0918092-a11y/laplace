# laplace — AI 작업 규칙

Chmess 웹 데모(github.com/sjh0918092-a11y/chmess)를 Unity로 다시 만드는 프로젝트입니다.
**화면은 사람이 100% 직접 만들고, AI는 로직(두뇌)만 맡습니다.**

## AI가 고칠 수 있는 곳
- `Assets/Logic/` 의 `.cs`, `.asmdef`
- `LogicTests/` (테스트 프로젝트)
- `CLAUDE.md`, `README.md`

## AI가 건드리지 않는 곳
- 씬(`.unity`), 프리팹(`.prefab`), 머티리얼·스프라이트 등 에셋
- `.meta` 파일 (Unity가 직접 만들게 둔다)
- `Assets/View/` 등 화면 코드, `ProjectSettings/`, `Packages/`

## 로직 코드 규칙
- `Assets/Logic`은 `UnityEngine`을 쓰지 않는다 (asmdef의 `noEngineReferences`로 막혀 있음).
- Unity 조건에 맞춘다: C# 9, .NET Standard 2.1. `record`, `init`, 파일 범위 namespace, global using은 쓰지 않는다.
- 네임스페이스는 `Chmess.Logic` 하나.
- 정답은 코드에 적지 않고 솔버가 실행 중에 계산한다.
- 규칙 동작은 웹 데모와 같아야 한다. 웹 데모 코드가 사양이다.
- 화면과의 창구는 `GameSession`이다. 바꿀 때는 사람과 먼저 합의한다.
  지연·애니메이션·사운드 같은 연출은 로직에 넣지 않는다. 로직은 무엇이 일어났는지(`MoveEffect`)만 알린다.

## 검증
Unity 없이 테스트한다 (.NET 8 SDK 필요).

```
dotnet test LogicTests/Chmess.Logic.Tests
```

- `Chmess.Logic.Build`가 `Assets/Logic`을 Unity와 같은 조건(C# 9, netstandard2.1, 경고=오류)으로 컴파일한다.
- `WebParityTests`는 웹 데모 솔버의 결과(`Fixtures/*.json`)와 똑같은지 확인한다.
  새 계열을 옮길 때도 웹 데모에서 결과를 뽑아 같은 방식의 일치 테스트를 추가한다.
- 로직을 고쳤으면 테스트를 통과시킨 뒤에 넘긴다.
