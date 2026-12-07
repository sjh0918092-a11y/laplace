using System.Collections.Generic;
using NUnit.Framework;

namespace Chmess.Logic.Tests
{
    public class GameSessionTests
    {
        [Test]
        public void 돌_12개_1에서_3개는_후공_필승이다()
        {
            var game = GameSessions.Takeaway(new TakeawayParams(12, 3));
            Assert.AreEqual(Verdict.SecondWins, game.Answer);
        }

        [Test]
        public void 둘_수_없는_수는_거절하고_아무것도_바꾸지_않는다()
        {
            var game = GameSessions.Takeaway(new TakeawayParams(12, 3));
            int events = 0;
            game.MoveApplied += _ => events++;

            Assert.IsFalse(game.TryPlay(0));
            Assert.IsFalse(game.TryPlay(4));
            Assert.AreEqual(12, game.State.Left);
            Assert.AreEqual(0, game.History.Count);
            Assert.AreEqual(0, events);
        }

        [Test]
        public void 수를_두면_연출_정보가_오고_차례가_넘어간다()
        {
            var game = GameSessions.Takeaway(new TakeawayParams(12, 3));
            MoveEffect got = null;
            game.MoveApplied += e => got = e;

            Assert.IsTrue(game.TryPlay(3));
            Assert.AreEqual(9, game.State.Left);
            Assert.AreEqual(Player.Second, game.ToMove);
            Assert.AreEqual(Player.First, got.By);
            CollectionAssert.AreEqual(new[] { 11, 10, 9 }, got.Captured);
            Assert.AreEqual("3개", game.Label(3));
        }

        [Test]
        public void 마지막_돌을_주우면_대국이_끝나고_더_둘_수_없다()
        {
            var game = GameSessions.Takeaway(new TakeawayParams(3, 3));
            var ended = new List<Outcome>();
            game.GameEnded += ended.Add;

            Assert.IsTrue(game.TryPlay(3));
            Assert.IsTrue(game.IsOver);
            Assert.AreEqual(Outcome.Win(Player.First), game.Outcome);
            CollectionAssert.AreEqual(new[] { Outcome.Win(Player.First) }, ended);
            Assert.AreEqual(0, game.LegalMoves.Count);
            Assert.IsFalse(game.TryPlay(1));
        }

        [Test]
        public void 필승_진영의_봇은_어떤_상대에게도_이긴다()
        {
            // 후공 필승 판에서 사람(선공)이 무엇을 두든 후공 봇이 이긴다.
            for (int seed = 0; seed < 50; seed++)
            {
                var human = new System.Random(seed);
                var game = GameSessions.Takeaway(new TakeawayParams(12, 3), rng: new System.Random(seed + 1000).NextDouble);
                while (!game.IsOver)
                {
                    if (game.ToMove == Player.First)
                    {
                        var moves = game.LegalMoves;
                        Assert.IsTrue(game.TryPlay(moves[human.Next(moves.Count)]));
                    }
                    else game.PlayBotMove();
                }
                Assert.AreEqual(Outcome.Win(Player.Second), game.Outcome, $"seed {seed}");
            }
        }

        [Test]
        public void 다시_시작하면_처음_국면으로_돌아간다()
        {
            var game = GameSessions.Takeaway(new TakeawayParams(12, 3));
            game.TryPlay(2);
            game.PlayBotMove();
            game.Restart();
            Assert.AreEqual(12, game.State.Left);
            Assert.AreEqual(Player.First, game.ToMove);
            Assert.AreEqual(0, game.History.Count);
            Assert.IsFalse(game.IsOver);
        }

        [Test]
        public void 아주_많은_돌_줍기도_세션에서_바로_풀린다()
        {
            var game = GameSessions.Takeaway(new TakeawayParams(30000, 5000));
            Assert.AreEqual(Verdict.FirstWins, game.Answer);
            Assert.AreEqual(60002, game.Solution.StateCount);
            int bot = game.PlayBotMove();
            Assert.AreEqual(Player.First, game.Solution.ValueOf(game.State).Winner,
                $"선공 봇이 {bot}개를 주운 뒤에도 선공 필승이 유지되어야 한다");
        }
    }
}
