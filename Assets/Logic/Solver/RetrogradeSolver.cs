using System.Collections.Generic;

namespace Chmess.Logic
{
    /// <summary>
    /// 범용 솔버: 시작 국면에서 닿는 모든 국면을 열거한 뒤 후퇴 분석으로 값을 정한다.
    /// 순환(반복 국면)이 있어도 동작하며, 끝까지 결정되지 않는 국면은 무승부로 판정한다.
    /// </summary>
    public static class RetrogradeSolver
    {
        private const sbyte Undecided = -2;
        private const sbyte DrawValue = -1;

        public static Solution<TState> Solve<TState, TMove, TParams>(GameFamily<TState, TMove, TParams> family, TState start)
        {
            // 1) 열거
            var index = new Dictionary<long, int>();
            var states = new List<TState>();
            var children = new List<int[]>();

            int Add(TState s)
            {
                long k = family.Key(s);
                if (!index.TryGetValue(k, out int i))
                {
                    i = states.Count;
                    index.Add(k, i);
                    states.Add(s);
                }
                return i;
            }

            Add(start);
            for (int i = 0; i < states.Count; i++)
            {
                TState s = states[i];
                if (family.GetOutcome(s).HasValue)
                {
                    children.Add(System.Array.Empty<int>());
                    continue;
                }
                IReadOnlyList<TMove> moves = family.Moves(s);
                var ch = new int[moves.Count];
                for (int j = 0; j < moves.Count; j++) ch[j] = Add(family.Play(s, moves[j]));
                children.Add(ch);
            }

            int n = states.Count;

            // 부모 목록 (압축 배열)
            var predStart = new int[n + 1];
            for (int i = 0; i < n; i++) foreach (int c in children[i]) predStart[c + 1]++;
            for (int i = 0; i < n; i++) predStart[i + 1] += predStart[i];
            var preds = new int[predStart[n]];
            var fill = (int[])predStart.Clone();
            for (int i = 0; i < n; i++) foreach (int c in children[i]) preds[fill[c]++] = i;

            // 2) 후퇴 분석
            var winner = new sbyte[n];
            var depth = new int[n];
            var remaining = new int[n];
            var mover = new sbyte[n];
            var queue = new int[n];
            int tail = 0;

            for (int i = 0; i < n; i++)
            {
                TState s = states[i];
                winner[i] = Undecided;
                depth[i] = -1;
                mover[i] = (sbyte)family.ToMove(s);
                remaining[i] = children[i].Length;
                Outcome? o = family.GetOutcome(s);
                if (o.HasValue)
                {
                    if (o.Value.IsDraw) winner[i] = DrawValue;
                    else
                    {
                        winner[i] = (sbyte)o.Value.Winner.Value;
                        depth[i] = 0;
                        queue[tail++] = i;
                    }
                }
                else if (children[i].Length == 0)
                {
                    winner[i] = DrawValue; // 둘 곳이 없는데 결과 규칙이 없으면 무승부
                }
            }

            for (int q = 0; q < tail; q++)
            {
                int c = queue[q];
                for (int e = predStart[c]; e < predStart[c + 1]; e++)
                {
                    int p = preds[e];
                    if (winner[p] != Undecided) continue;
                    if (winner[c] == mover[p])
                    {
                        winner[p] = mover[p];
                        depth[p] = depth[c] + 1;
                        queue[tail++] = p;
                    }
                    else if (--remaining[p] == 0)
                    {
                        winner[p] = (sbyte)(1 - mover[p]);
                        depth[p] = depth[c] + 1;
                        queue[tail++] = p;
                    }
                }
            }
            for (int i = 0; i < n; i++) if (winner[i] == Undecided) winner[i] = DrawValue;

            return new Solution<TState>(
                family.Key,
                k => index.TryGetValue(k, out int i) ? i : -1,
                winner, depth, n);
        }
    }
}
