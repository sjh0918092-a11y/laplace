using System;

namespace Chmess.Logic
{
    /// <summary>
    /// 큰 돌 줍기 전용 솔버. 돌이 줄어드는 순서대로 계산하며 전체 착수 그래프를 만들지 않는다.
    /// 이동 구간의 깊이 최솟값·최댓값을 단조 큐로 유지해 시간과 메모리를 O(n)으로 제한한다.
    /// </summary>
    public static class TakeawaySolver
    {
        public static Solution<TakeawayState> Solve(TakeawayState start)
        {
            int n = start.Left, limit = start.Params.MaxTake;
            if (n < 0 || limit < 1) throw new ArgumentException("돌 개수와 주울 개수를 확인해 주세요");

            // win[left] = 지금 둘 차례인 쪽이 이기는가
            var win = new bool[n + 1];
            var depth = new int[n + 1];
            win[0] = start.Params.Misere;
            var losing = new int[n + 1];
            var winning = new int[n + 1];
            int loHead = 0, loTail = 0, hiHead = 0, hiTail = 0;

            for (int left = 1; left <= n; left++)
            {
                int child = left - 1;
                if (!win[child])
                {
                    while (loTail > loHead && depth[losing[loTail - 1]] >= depth[child]) loTail--;
                    losing[loTail++] = child;
                }
                else
                {
                    while (hiTail > hiHead && depth[winning[hiTail - 1]] <= depth[child]) hiTail--;
                    winning[hiTail++] = child;
                }
                int first = left - limit;
                while (loHead < loTail && losing[loHead] < first) loHead++;
                while (hiHead < hiTail && winning[hiHead] < first) hiHead++;
                bool canWin = loHead < loTail;
                win[left] = canWin;
                depth[left] = 1 + depth[canWin ? losing[loHead] : winning[hiHead]];
            }

            // 모든 잔여 개수와 양쪽 차례를 저장해 연구·연습의 모든 합법 수에 응답한다.
            // 키 = left * 2 + turn 이므로 키가 곧 배열 위치다.
            int count = (n + 1) * 2;
            var winners = new sbyte[count];
            var depths = new int[count];
            for (int left = 0; left <= n; left++)
            {
                for (int turn = 0; turn <= 1; turn++)
                {
                    int i = left * 2 + turn;
                    winners[i] = (sbyte)(win[left] ? turn : 1 - turn);
                    depths[i] = depth[left];
                }
            }

            return new Solution<TakeawayState>(
                Takeaway.Instance.Key,
                k => k >= 0 && k < count ? (int)k : -1,
                winners, depths, count);
        }
    }
}
