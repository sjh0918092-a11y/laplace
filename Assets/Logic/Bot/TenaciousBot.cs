using System;
using System.Collections.Generic;

namespace Chmess.Logic
{
    /// <summary>
    /// 솔버 값을 바탕으로 매 차례 수를 고른다. 이전 대국 기록이나 가중치는 쓰지 않는다.
    /// - 이기는 국면: 가장 빨리 이기는 수 (동률이면 균등 무작위)
    /// - 비기는 국면: 무승부를 유지하는 수 중 균등 무작위
    /// - 지는 국면: 가능한 수 중 균등 무작위
    /// 무승부·필패에서는 바로 끝나는 수보다 계속 진행하는 수를 우선한다.
    /// </summary>
    public static class TenaciousBot
    {
        /// <param name="rng">0 이상 1 미만의 수를 돌려주는 함수.</param>
        public static TMove ChooseMove<TState, TMove, TParams>(
            GameFamily<TState, TMove, TParams> family, Solution<TState> solution, TState s, Func<double> rng)
        {
            Player me = family.ToMove(s);
            IReadOnlyList<TMove> moves = family.Moves(s);
            if (moves.Count == 0) throw new InvalidOperationException("둘 수 있는 수가 없습니다");

            var nexts = new TState[moves.Count];
            var values = new Value[moves.Count];
            for (int i = 0; i < moves.Count; i++)
            {
                nexts[i] = family.Play(s, moves[i]);
                values[i] = solution.ValueOf(nexts[i]);
            }

            // 이기는 수 중 가장 빠른 것
            var fastest = new List<int>();
            int best = int.MaxValue;
            for (int i = 0; i < moves.Count; i++)
            {
                if (values[i].Winner != me) continue;
                if (values[i].Depth < best) { best = values[i].Depth; fastest.Clear(); }
                if (values[i].Depth == best) fastest.Add(i);
            }
            if (fastest.Count > 0) return moves[Pick(fastest, rng)];

            var draws = new List<int>();
            for (int i = 0; i < moves.Count; i++) if (values[i].Winner == null) draws.Add(i);
            List<int> choices = draws;
            if (choices.Count == 0)
            {
                choices = new List<int>(moves.Count);
                for (int i = 0; i < moves.Count; i++) choices.Add(i);
            }

            var ongoing = new List<int>();
            foreach (int i in choices)
                if (!family.GetOutcome(nexts[i]).HasValue && family.HasMoves(nexts[i])) ongoing.Add(i);

            return moves[Pick(ongoing.Count > 0 ? ongoing : choices, rng)];
        }

        private static int Pick(List<int> xs, Func<double> rng)
        {
            int i = (int)Math.Floor(rng() * xs.Count);
            return xs[Math.Min(Math.Max(i, 0), xs.Count - 1)];
        }
    }
}
