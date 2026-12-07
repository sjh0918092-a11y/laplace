using System;
using System.Collections.Generic;

namespace Chmess.Logic
{
    /// <summary>돌 줍기 파라미터: 돌 N개, 한 번에 1~MaxTake개, 미제르면 마지막 돌을 주운 쪽이 패배.</summary>
    public sealed class TakeawayParams
    {
        public int N { get; }
        public int MaxTake { get; }
        public bool Misere { get; }

        public TakeawayParams(int n, int maxTake, bool misere = false)
        {
            if (n < 0) throw new ArgumentOutOfRangeException(nameof(n), "돌 개수는 0 이상이어야 합니다");
            if (maxTake < 1) throw new ArgumentOutOfRangeException(nameof(maxTake), "한 번에 주울 수 있는 개수는 1 이상이어야 합니다");
            N = n;
            MaxTake = maxTake;
            Misere = misere;
        }
    }

    /// <summary>돌 줍기 국면: 남은 돌 개수와 차례.</summary>
    public readonly struct TakeawayState
    {
        public TakeawayParams Params { get; }
        public int Left { get; }
        public Player Turn { get; }

        public TakeawayState(TakeawayParams parameters, int left, Player turn)
        {
            Params = parameters;
            Left = left;
            Turn = turn;
        }

        public override string ToString() => $"{Left}개 남음, {Turn} 차례";
    }

    /// <summary>
    /// 돌 줍기 계열. 수(TMove)는 주울 개수(int)다.
    /// 돌 번호는 처음 쌓인 순서로 0..N-1이며, 위(번호가 큰 쪽)부터 줍는다.
    /// MoveEffect.Captured에는 이번에 주운 돌 번호가 들어 있다.
    /// </summary>
    public sealed class Takeaway : GameFamily<TakeawayState, int, TakeawayParams>
    {
        public static readonly Takeaway Instance = new Takeaway();

        /// <summary>남은 돌이 이보다 많으면 전용 선형 솔버를 쓴다 (웹 데모와 같은 기준).</summary>
        public const int FastSolveThreshold = 256;

        private Takeaway() { }

        public override string Id => "takeaway";

        public override TakeawayState Init(TakeawayParams p) => new TakeawayState(p, p.N, Player.First);

        public override long Key(TakeawayState s) => (long)s.Left * 2 + (int)s.Turn;

        public override Player ToMove(TakeawayState s) => s.Turn;

        public override IReadOnlyList<int> Moves(TakeawayState s)
        {
            int max = Math.Min(s.Params.MaxTake, s.Left);
            var moves = new int[Math.Max(0, max)];
            for (int k = 1; k <= max; k++) moves[k - 1] = k;
            return moves;
        }

        public override bool HasMoves(TakeawayState s) => s.Left > 0;

        public override TakeawayState Play(TakeawayState s, int k)
        {
            if (k < 1 || k > s.Params.MaxTake || k > s.Left)
                throw new ArgumentOutOfRangeException(nameof(k), $"{k}개는 지금 주울 수 없습니다");
            return new TakeawayState(s.Params, s.Left - k, s.Turn.Other());
        }

        public override Outcome? GetOutcome(TakeawayState s)
        {
            if (s.Left > 0) return null;
            // 방금 둔 쪽(지금 차례가 아닌 쪽)이 마지막 돌을 주웠다.
            Player last = s.Turn.Other();
            return Outcome.Win(s.Params.Misere ? s.Turn : last);
        }

        public override MoveEffect Effect(TakeawayState before, int k, TakeawayState after)
        {
            var taken = new int[k];
            for (int i = 0; i < k; i++) taken[i] = before.Left - 1 - i;
            return new MoveEffect { By = before.Turn, Action = "take", Captured = taken };
        }

        public override string Label(TakeawayState s, int k) => $"{k}개";

        public override Solution<TakeawayState> SolveFast(TakeawayState start) =>
            start.Left > FastSolveThreshold ? TakeawaySolver.Solve(start) : null;
    }
}
