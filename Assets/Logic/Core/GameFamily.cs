using System.Collections.Generic;

namespace Chmess.Logic
{
    /// <summary>
    /// 모든 게임 계열이 따르는 규칙의 틀.
    /// 새 계열은 이것만 구현하면 솔버, 봇, 대국 진행이 그대로 동작한다.
    /// 국면(TState)은 바꾸지 않는 값으로 다룬다: Play는 새 국면을 돌려준다.
    /// </summary>
    public abstract class GameFamily<TState, TMove, TParams>
    {
        public abstract string Id { get; }

        /// <summary>파라미터로 시작 국면을 만든다.</summary>
        public abstract TState Init(TParams parameters);

        /// <summary>국면을 유일하게 식별하는 정수 (같은 국면 = 같은 키). 차례도 포함해야 한다.</summary>
        public abstract long Key(TState s);

        public abstract Player ToMove(TState s);

        public abstract IReadOnlyList<TMove> Moves(TState s);

        /// <summary>둘 수 있는 수가 하나라도 있는가. 계열이 더 싸게 알 수 있으면 덮어쓴다.</summary>
        public virtual bool HasMoves(TState s) => Moves(s).Count > 0;

        public abstract TState Play(TState s, TMove m);

        /// <summary>끝난 국면이면 결과, 아니면 null. 둘 곳이 없는 경우도 여기서 판정한다.</summary>
        public abstract Outcome? GetOutcome(TState s);

        /// <summary>착수 연출 정보.</summary>
        public virtual MoveEffect Effect(TState before, TMove m, TState after) => new MoveEffect { By = ToMove(before) };

        /// <summary>수를 사람이 읽는 표기로.</summary>
        public abstract string Label(TState s, TMove m);

        /// <summary>실제 대국에서 같은 국면이 이 횟수만큼 나오면 무승부. 0이면 반복 규칙 없음.</summary>
        public virtual int RepetitionLimit => 0;

        /// <summary>전용 솔버가 있으면 결과를 돌려준다. null이면 범용 후퇴 분석을 쓴다.</summary>
        public virtual Solution<TState> SolveFast(TState start) => null;
    }
}
