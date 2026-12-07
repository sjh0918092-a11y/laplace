using System;
using System.Collections.Generic;

namespace Chmess.Logic
{
    /// <summary>
    /// 대국 한 판. 화면(얼굴)과 로직(두뇌)이 대화하는 창구다.
    ///
    /// 화면이 할 일:
    ///   - State를 읽어 판을 그린다.
    ///   - 플레이어가 누르면 TryPlay(수)를 부른다. false면 둘 수 없는 수다.
    ///   - 봇 차례면 원하는 만큼 기다린 뒤 PlayBotMove()를 부른다. 지연·연출은 화면 몫이다.
    ///   - MoveApplied(연출 정보), GameEnded(결과) 이벤트를 받아 보여 준다.
    ///
    /// 정답(Answer)은 증명 판정용이다. 화면에 그대로 보여 주지 않는다.
    /// </summary>
    public sealed class GameSession<TState, TMove, TParams>
    {
        private readonly Func<double> rng;
        private readonly List<TMove> history = new List<TMove>();
        private readonly Dictionary<long, int> seen = new Dictionary<long, int>();
        private static readonly TMove[] NoMoves = new TMove[0];

        public GameFamily<TState, TMove, TParams> Family { get; }
        public Solution<TState> Solution { get; }
        public TState Start { get; }
        public TState State { get; private set; }

        /// <summary>끝났으면 결과, 진행 중이면 null.</summary>
        public Outcome? Outcome { get; private set; }

        public bool IsOver => Outcome.HasValue;
        public Player ToMove => Family.ToMove(State);
        public IReadOnlyList<TMove> History => history;

        /// <summary>지금 둘 수 있는 수. 끝났으면 비어 있다.</summary>
        public IReadOnlyList<TMove> LegalMoves => IsOver ? NoMoves : Family.Moves(State);

        /// <summary>이 판의 정답 (양쪽 최선일 때의 결과).</summary>
        public Verdict Answer => Solution.VerdictOf(Start);

        /// <summary>수가 반영된 직후. 연출 정보가 함께 온다.</summary>
        public event Action<MoveEffect> MoveApplied;

        /// <summary>대국이 끝난 직후.</summary>
        public event Action<Outcome> GameEnded;

        /// <param name="solution">미리 풀어 둔 결과. null이면 여기서 바로 푼다 (큰 판은 시간이 걸릴 수 있다).</param>
        /// <param name="rng">봇의 무작위 선택용. 0 이상 1 미만. null이면 System.Random.</param>
        public GameSession(GameFamily<TState, TMove, TParams> family, TParams parameters,
            Solution<TState> solution = null, Func<double> rng = null)
        {
            Family = family ?? throw new ArgumentNullException(nameof(family));
            Start = family.Init(parameters);
            Solution = solution ?? Solver.Solve(family, Start);
            if (rng == null)
            {
                var random = new Random();
                rng = random.NextDouble;
            }
            this.rng = rng;
            Restart();
        }

        /// <summary>처음 국면으로 되돌린다. 기록도 지운다.</summary>
        public void Restart()
        {
            State = Start;
            history.Clear();
            seen.Clear();
            seen[Family.Key(Start)] = 1;
            Outcome = Family.GetOutcome(Start);
        }

        public bool IsLegal(TMove move)
        {
            if (IsOver) return false;
            var cmp = EqualityComparer<TMove>.Default;
            foreach (TMove m in Family.Moves(State)) if (cmp.Equals(m, move)) return true;
            return false;
        }

        /// <summary>수를 둔다. 둘 수 없는 수거나 이미 끝났으면 false.</summary>
        public bool TryPlay(TMove move)
        {
            if (!IsLegal(move)) return false;

            TState before = State;
            TState after = Family.Play(before, move);
            State = after;
            history.Add(move);

            long key = Family.Key(after);
            seen.TryGetValue(key, out int count);
            seen[key] = ++count;

            Outcome? result = Family.GetOutcome(after);
            if (!result.HasValue && Family.RepetitionLimit > 0 && count >= Family.RepetitionLimit)
                result = Logic.Outcome.Draw;
            if (!result.HasValue && !Family.HasMoves(after))
                result = Logic.Outcome.Draw; // 둘 곳이 없는데 결과 규칙이 없으면 무승부 (솔버와 같은 판정)
            Outcome = result;

            MoveApplied?.Invoke(Family.Effect(before, move, after));
            if (result.HasValue) GameEnded?.Invoke(result.Value);
            return true;
        }

        /// <summary>봇이 지금 국면에서 둘 수를 고른다 (두지는 않는다).</summary>
        public TMove ChooseBotMove()
        {
            if (IsOver) throw new InvalidOperationException("이미 끝난 대국입니다");
            return TenaciousBot.ChooseMove(Family, Solution, State, rng);
        }

        /// <summary>봇이 수를 골라 바로 둔다. 둔 수를 돌려준다.</summary>
        public TMove PlayBotMove()
        {
            TMove move = ChooseBotMove();
            TryPlay(move);
            return move;
        }

        /// <summary>수를 사람이 읽는 표기로 (지금 국면 기준).</summary>
        public string Label(TMove move) => Family.Label(State, move);
    }

    /// <summary>계열별 대국을 짧게 만드는 도우미.</summary>
    public static class GameSessions
    {
        /// <example>var game = GameSessions.Takeaway(new TakeawayParams(12, 3));</example>
        public static GameSession<TakeawayState, int, TakeawayParams> Takeaway(
            TakeawayParams parameters, Solution<TakeawayState> solution = null, Func<double> rng = null) =>
            new GameSession<TakeawayState, int, TakeawayParams>(Logic.Takeaway.Instance, parameters, solution, rng);
    }
}
