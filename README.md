# laplace

Higher-Order Truths about Chmess의 Unity 버전입니다.

- `Assets/Logic/` — 두뇌: 규칙, 솔버(정답 계산), 봇, 대국 진행. Unity 화면 코드와 분리되어 있습니다.
- `Assets/View/` — 얼굴: 화면 (직접 제작)
- `LogicTests/` — 로직 테스트 (Unity 밖에서 실행)

## 화면에서 로직 쓰는 법

화면 스크립트는 `GameSession` 하나만 알면 됩니다.

```csharp
using Chmess.Logic;
using UnityEngine;

public class TakeawayScreen : MonoBehaviour
{
    GameSession<TakeawayState, int, TakeawayParams> game;

    void Start()
    {
        game = GameSessions.Takeaway(new TakeawayParams(12, 3)); // 돌 12개, 한 번에 1~3개

        game.MoveApplied += effect =>
        {
            // effect.By       : 누가 뒀는지 (Player.First / Player.Second)
            // effect.Captured : 이번에 주운 돌 번호 (위에서부터)
            // 여기서 돌을 치우는 연출을 한다
        };
        game.GameEnded += outcome =>
        {
            // outcome.Winner : 이긴 쪽 (무승부면 null)
        };
    }

    // "2개 줍기" 버튼에 연결
    public void OnTakeButton(int count)
    {
        if (!game.TryPlay(count)) return; // 둘 수 없는 수면 false
        if (!game.IsOver) game.PlayBotMove(); // 봇 차례. 기다렸다 두려면 코루틴으로 감싸면 된다
    }
}
```

| 읽을 것 | 뜻 |
|---|---|
| `game.State.Left` | 남은 돌 개수 |
| `game.ToMove` | 지금 차례 |
| `game.LegalMoves` | 지금 둘 수 있는 수 (돌 줍기는 주울 개수 목록) |
| `game.IsOver`, `game.Outcome` | 끝났는지, 결과 |
| `game.History` | 지금까지 둔 수 |
| `game.Label(수)` | 수순표용 글자 (예: `2개`) |
| `game.Restart()` | 처음부터 다시 |
| `game.Answer` | 정답. 증명 판정용이며 화면에 그대로 보여 주지 않음 |

웹 데모의 돌 줍기 레벨 파라미터:

| 레벨 | 파라미터 |
|---|---|
| 1-2 돌 줍기 | `new TakeawayParams(12, 3)` |
| 3-1 돌 줍기 2 | `new TakeawayParams(12, 3, misere: true)` |
| 3-2 아주 많은 돌 줍기 | `new TakeawayParams(30000, 5000)` |

## 로직 테스트

```
dotnet test LogicTests/Chmess.Logic.Tests
```
