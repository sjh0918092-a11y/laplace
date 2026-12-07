using System.Linq;
using NUnit.Framework;

namespace Chmess.Logic.Tests
{
    public class TakeawayTests
    {
        private static readonly Takeaway T = Takeaway.Instance;

        [Test]
        public void 시작_국면은_선공_차례이고_돌이_모두_남아_있다()
        {
            var s = T.Init(new TakeawayParams(12, 3));
            Assert.AreEqual(12, s.Left);
            Assert.AreEqual(Player.First, s.Turn);
            Assert.IsNull(T.GetOutcome(s));
        }

        [Test]
        public void 남은_돌보다_많이_주울_수_없다()
        {
            var s = new TakeawayState(new TakeawayParams(12, 3), 2, Player.Second);
            CollectionAssert.AreEqual(new[] { 1, 2 }, T.Moves(s).ToArray());
            Assert.Throws<System.ArgumentOutOfRangeException>(() => T.Play(s, 3));
        }

        [Test]
        public void 마지막_돌을_주운_쪽이_이긴다()
        {
            var s = new TakeawayState(new TakeawayParams(12, 3), 2, Player.First);
            var end = T.Play(s, 2);
            Assert.AreEqual(Outcome.Win(Player.First), T.GetOutcome(end));
        }

        [Test]
        public void 미제르에서는_마지막_돌을_주운_쪽이_진다()
        {
            var s = new TakeawayState(new TakeawayParams(12, 3, misere: true), 2, Player.First);
            var end = T.Play(s, 2);
            Assert.AreEqual(Outcome.Win(Player.Second), T.GetOutcome(end));
        }

        [Test]
        public void 연출_정보에는_위에서부터_주운_돌_번호가_들어_있다()
        {
            var s = T.Init(new TakeawayParams(12, 3));
            var after = T.Play(s, 3);
            var effect = T.Effect(s, 3, after);
            Assert.AreEqual(Player.First, effect.By);
            Assert.AreEqual("take", effect.Action);
            CollectionAssert.AreEqual(new[] { 11, 10, 9 }, effect.Captured);
        }

        [Test]
        public void 범용_솔버와_전용_솔버가_모든_국면에서_같은_값을_낸다()
        {
            foreach (bool misere in new[] { false, true })
            for (int maxTake = 1; maxTake <= 7; maxTake++)
            for (int n = 0; n <= 60; n++)
            {
                var p = new TakeawayParams(n, maxTake, misere);
                var start = T.Init(p);
                var general = RetrogradeSolver.Solve(T, start);
                var fast = TakeawaySolver.Solve(start);
                for (int left = 0; left <= n; left++)
                foreach (Player turn in new[] { Player.First, Player.Second })
                {
                    var s = new TakeawayState(p, left, turn);
                    if (!general.Knows(s)) continue;
                    var a = general.ValueOf(s);
                    var b = fast.ValueOf(s);
                    Assert.AreEqual(a.Winner, b.Winner, $"n={n}, max={maxTake}, misere={misere}, left={left}, turn={turn}");
                    Assert.AreEqual(a.Depth, b.Depth, $"n={n}, max={maxTake}, misere={misere}, left={left}, turn={turn}");
                }
            }
        }

        [Test]
        public void 돌이_256개를_넘으면_전용_솔버를_쓴다()
        {
            var small = Solver.Solve(T, T.Init(new TakeawayParams(256, 3)));
            var big = Solver.Solve(T, T.Init(new TakeawayParams(257, 3)));
            Assert.Less(small.StateCount, 257 * 2, "범용 솔버는 닿는 국면만 센다");
            Assert.AreEqual(258 * 2, big.StateCount, "전용 솔버는 모든 잔여 개수와 양쪽 차례를 센다");
        }
    }
}
