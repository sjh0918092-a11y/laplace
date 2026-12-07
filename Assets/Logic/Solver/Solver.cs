namespace Chmess.Logic
{
    /// <summary>계열에 맞는 솔버를 골라 푼다. 화면은 이것만 부르면 된다.</summary>
    public static class Solver
    {
        public static Solution<TState> Solve<TState, TMove, TParams>(GameFamily<TState, TMove, TParams> family, TState start) =>
            family.SolveFast(start) ?? RetrogradeSolver.Solve(family, start);
    }
}
