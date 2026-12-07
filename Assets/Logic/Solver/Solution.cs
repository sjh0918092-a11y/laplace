using System;

namespace Chmess.Logic
{
    /// <summary>한 국면의 값: 최선 진행일 때 누가 이기는지, 몇 수 만에 결정되는지.</summary>
    public readonly struct Value
    {
        /// <summary>이기는 쪽. 무승부면 null.</summary>
        public Player? Winner { get; }

        /// <summary>결정까지 남은 수 (최선 진행 기준). 무승부는 -1.</summary>
        public int Depth { get; }

        public Value(Player? winner, int depth)
        {
            Winner = winner;
            Depth = depth;
        }

        public override string ToString() => Winner.HasValue ? $"{Winner} 승, {Depth}수" : "무승부";
    }

    /// <summary>솔버가 푼 결과표. 풀 때 닿은 모든 국면의 값을 알고 있다.</summary>
    public sealed class Solution<TState>
    {
        private readonly Func<TState, long> key;
        private readonly Func<long, int> indexOf;
        private readonly sbyte[] winner; // -1 = 무승부, 0 = 선공 승, 1 = 후공 승
        private readonly int[] depth;

        /// <summary>저장한 국면 수.</summary>
        public int StateCount { get; }

        internal Solution(Func<TState, long> key, Func<long, int> indexOf, sbyte[] winner, int[] depth, int stateCount)
        {
            this.key = key;
            this.indexOf = indexOf;
            this.winner = winner;
            this.depth = depth;
            StateCount = stateCount;
        }

        public bool Knows(TState s) => indexOf(key(s)) >= 0;

        public Value ValueOf(TState s)
        {
            int i = indexOf(key(s));
            if (i < 0) throw new InvalidOperationException("솔버가 모르는 국면입니다");
            return new Value(winner[i] < 0 ? (Player?)null : (Player)winner[i], depth[i]);
        }

        public Verdict VerdictOf(TState s)
        {
            Player? w = ValueOf(s).Winner;
            return w == null ? Verdict.Draw : w == Player.First ? Verdict.FirstWins : Verdict.SecondWins;
        }
    }
}
