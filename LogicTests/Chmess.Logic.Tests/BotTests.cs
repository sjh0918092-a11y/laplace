using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

namespace Chmess.Logic.Tests
{
    /// <summary>웹 데모의 tests/ai.test.ts를 옮긴 것.</summary>
    public class BotTests
    {
        private sealed class Node
        {
            public Player Turn;
            public string[] Next = new string[0];
            public Outcome? Outcome;
        }

        /// <summary>이름 붙은 노드로 만든 작은 게임 그래프. 국면 = 노드 이름, 수 = 다음 노드 이름.</summary>
        private sealed class GraphFamily : GameFamily<string, string, object>
        {
            private readonly Dictionary<string, Node> nodes;
            private readonly Dictionary<string, long> ids = new Dictionary<string, long>();

            public GraphFamily(Dictionary<string, Node> nodes)
            {
                this.nodes = nodes;
                foreach (string name in nodes.Keys) ids[name] = ids.Count;
            }

            public override string Id => "graph-test";
            public override string Init(object p) => "start";
            public override long Key(string s) => ids[s];
            public override Player ToMove(string s) => nodes[s].Turn;
            public override IReadOnlyList<string> Moves(string s) => nodes[s].Next;
            public override string Play(string s, string m) => m;
            public override Outcome? GetOutcome(string s) => nodes[s].Outcome;
            public override string Label(string s, string m) => m;
        }

        private static Node N(Player turn, params string[] next) => new Node { Turn = turn, Next = next };
        private static Node End(Player turn, Outcome o) => new Node { Turn = turn, Outcome = o };
        private static readonly Outcome WinFirst = Outcome.Win(Player.First);
        private static readonly Outcome WinSecond = Outcome.Win(Player.Second);

        private static (Solution<string> sol, Func<double, string, string> choose) Game(Dictionary<string, Node> nodes)
        {
            var family = new GraphFamily(nodes);
            var sol = Solver.Solve(family, "start");
            return (sol, (rng, state) => TenaciousBot.ChooseMove(family, sol, state, () => rng));
        }

        /// <summary>RNG 구간의 중점을 같은 간격으로 찍어 각 후보의 선택 비중을 결정적으로 검사한다.</summary>
        private static List<T> Sample<T>(Func<double, T> choose, int count = 12) =>
            Enumerable.Range(0, count).Select(i => choose((i + 0.5) / count)).ToList();

        private static List<string> Repeat(params (string name, int times)[] parts) =>
            parts.SelectMany(p => Enumerable.Repeat(p.name, p.times)).ToList();

        [Test]
        public void 필승이면_가장_빠른_승리만_고르고_동률은_균등_무작위()
        {
            var (sol, choose) = Game(new Dictionary<string, Node>
            {
                ["start"] = N(Player.Second, "fast-a", "slow", "fast-b", "draw", "loss"),
                ["fast-a"] = End(Player.First, WinSecond),
                ["fast-b"] = End(Player.First, WinSecond),
                ["slow"] = N(Player.First, "finish"),
                ["finish"] = N(Player.Second, "fast-a"),
                ["draw"] = End(Player.First, Outcome.Draw),
                ["loss"] = End(Player.First, WinFirst),
            });
            Assert.AreEqual(Player.Second, sol.ValueOf("start").Winner);
            Assert.Greater(sol.ValueOf("slow").Depth, sol.ValueOf("fast-a").Depth);
            CollectionAssert.AreEqual(Repeat(("fast-a", 6), ("fast-b", 6)), Sample(r => choose(r, "start")));
        }

        [Test]
        public void 무승부에서는_계속되는_무승부_수를_균등_선택하고_상대_실수엔_즉시_승리()
        {
            var (sol, choose) = Game(new Dictionary<string, Node>
            {
                ["start"] = N(Player.First, "draw", "calm", "tricky", "loss", "no-moves"),
                ["draw"] = End(Player.Second, Outcome.Draw),
                ["calm"] = N(Player.Second, "draw-end"),
                ["tricky"] = N(Player.Second, "draw-end", "mistake"),
                ["draw-end"] = End(Player.First, Outcome.Draw),
                ["mistake"] = N(Player.First, "win"),
                ["win"] = End(Player.Second, WinFirst),
                ["loss"] = End(Player.Second, WinSecond),
                ["no-moves"] = N(Player.Second),
            });
            Assert.IsNull(sol.ValueOf("start").Winner);
            CollectionAssert.AreEqual(Repeat(("calm", 6), ("tricky", 6)), Sample(r => choose(r, "start")));
            Assert.AreEqual("win", choose(0.999, "mistake"));
        }

        [Test]
        public void 필패에서는_버티는_길이와_무관하게_균등_선택()
        {
            var (sol, choose) = Game(new Dictionary<string, Node>
            {
                ["start"] = N(Player.First, "loss-a", "narrow", "wide"),
                ["narrow"] = N(Player.Second, "delay-a"),
                ["delay-a"] = N(Player.First, "delay-b"),
                ["delay-b"] = N(Player.Second, "loss-a"),
                ["wide"] = N(Player.Second, "loss-a", "loss-b", "win"),
                ["loss-a"] = End(Player.First, WinSecond),
                ["loss-b"] = End(Player.First, WinSecond),
                ["win"] = End(Player.First, WinFirst),
            });
            Assert.AreEqual(Player.Second, sol.ValueOf("start").Winner);
            Assert.Greater(sol.ValueOf("narrow").Depth, sol.ValueOf("wide").Depth);
            CollectionAssert.AreEqual(Repeat(("narrow", 6), ("wide", 6)), Sample(r => choose(r, "start")));
        }

        [TestCase(true)]
        [TestCase(false)]
        public void 모든_수가_즉시_끝나면_그중에서_균등_선택(bool draw)
        {
            Outcome o = draw ? Outcome.Draw : WinSecond;
            var (_, choose) = Game(new Dictionary<string, Node>
            {
                ["start"] = N(Player.First, "end-a", "end-b"),
                ["end-a"] = End(Player.Second, o),
                ["end-b"] = End(Player.Second, o),
            });
            CollectionAssert.AreEqual(Repeat(("end-a", 6), ("end-b", 6)), Sample(r => choose(r, "start")));
        }

        [Test]
        public void 계속되는_수가_패배뿐이면_즉시_끝나더라도_무승부를_유지()
        {
            var (_, choose) = Game(new Dictionary<string, Node>
            {
                ["start"] = N(Player.First, "draw", "loss"),
                ["draw"] = End(Player.Second, Outcome.Draw),
                ["loss"] = N(Player.Second, "end"),
                ["end"] = End(Player.First, WinSecond),
            });
            CollectionAssert.AreEqual(Repeat(("draw", 12)), Sample(r => choose(r, "start")));
        }

        [TestCase(Player.First)]
        [TestCase(Player.Second)]
        public void 필패_봇은_상대_실수로_필승이_되면_즉시_승리(Player turn)
        {
            var T = Takeaway.Instance;
            var start = new TakeawayState(new TakeawayParams(4, 3), 4, turn);
            var sol = Solver.Solve(T, start);
            Func<double, int> choose = r => TenaciousBot.ChooseMove(T, sol, start, () => r);

            Assert.AreEqual(turn.Other(), sol.ValueOf(start).Winner);
            CollectionAssert.AreEqual(
                Enumerable.Repeat(1, 4).Concat(Enumerable.Repeat(2, 4)).Concat(Enumerable.Repeat(3, 4)).ToList(),
                Sample(choose));

            var afterBot = T.Play(start, choose(0));
            var afterMistake = T.Play(afterBot, 1);
            Assert.AreEqual(turn, sol.ValueOf(afterMistake).Winner);
            int move = TenaciousBot.ChooseMove(T, sol, afterMistake, () => 0.999);
            Assert.AreEqual(Outcome.Win(turn), T.GetOutcome(T.Play(afterMistake, move)));
            Assert.AreEqual(1, choose(0));
        }

        [Test]
        public void 미제르에서는_마지막_돌을_주우면_지는_규칙까지_반영()
        {
            var T = Takeaway.Instance;
            var start = T.Init(new TakeawayParams(4, 3, misere: true));
            var sol = Solver.Solve(T, start);
            var winning = T.Play(start, 2);
            Assert.AreEqual(Player.Second, sol.ValueOf(winning).Winner);
            CollectionAssert.AreEqual(Enumerable.Repeat(1, 12).ToList(),
                Sample(r => TenaciousBot.ChooseMove(T, sol, winning, () => r)));
            var forced = T.Play(start, 3);
            Assert.AreEqual(1, TenaciousBot.ChooseMove(T, sol, forced, () => 0.5));
        }
    }
}
