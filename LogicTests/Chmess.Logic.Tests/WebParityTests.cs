using System.IO;
using System.Text.Json;
using NUnit.Framework;

namespace Chmess.Logic.Tests
{
    /// <summary>
    /// 웹 데모(chmess, TypeScript)의 솔버가 낸 결과와 똑같은지 확인한다.
    /// Fixtures/takeaway-web.json은 chmess 저장소의 솔버로 뽑은 값이다.
    /// </summary>
    public class WebParityTests
    {
        private static JsonElement Load()
        {
            string path = Path.Combine(TestContext.CurrentContext.TestDirectory, "Fixtures", "takeaway-web.json");
            return JsonDocument.Parse(File.ReadAllText(path)).RootElement;
        }

        private static Player? WinnerOf(int code) => code < 0 ? (Player?)null : (Player)code;

        [Test]
        public void 돌_줍기_조합마다_정답_결정_수_상태_수가_웹과_같다()
        {
            int checkedCount = 0;
            foreach (JsonElement row in Load().GetProperty("grid").EnumerateArray())
            {
                var p = new TakeawayParams(row.GetProperty("n").GetInt32(), row.GetProperty("maxTake").GetInt32(), row.GetProperty("misere").GetBoolean());
                var start = Takeaway.Instance.Init(p);
                var sol = Solver.Solve(Takeaway.Instance, start);
                var v = sol.ValueOf(start);
                string where = $"n={p.N}, max={p.MaxTake}, misere={p.Misere}";
                Assert.AreEqual(WinnerOf(row.GetProperty("winner").GetInt32()), v.Winner, where);
                Assert.AreEqual(row.GetProperty("depth").GetInt32(), v.Depth, where);
                Assert.AreEqual(row.GetProperty("stateCount").GetInt32(), sol.StateCount, where);
                checkedCount++;
            }
            Assert.AreEqual(2 * 6 * 41, checkedCount);
        }

        [Test]
        public void 웹의_돌_줍기_레벨_세_개가_같은_답을_낸다()
        {
            foreach (JsonElement level in Load().GetProperty("levels").EnumerateArray())
            {
                string id = level.GetProperty("id").GetString();
                var p = new TakeawayParams(level.GetProperty("n").GetInt32(), level.GetProperty("maxTake").GetInt32(), level.GetProperty("misere").GetBoolean());
                var start = Takeaway.Instance.Init(p);
                var sol = Solver.Solve(Takeaway.Instance, start);

                Verdict expected = level.GetProperty("verdict").GetString() switch
                {
                    "FIRST" => Verdict.FirstWins,
                    "SECOND" => Verdict.SecondWins,
                    _ => Verdict.Draw,
                };
                Assert.AreEqual(expected, sol.VerdictOf(start), id);
                Assert.AreEqual(level.GetProperty("stateCount").GetInt32(), sol.StateCount, id);

                foreach (JsonElement sample in level.GetProperty("samples").EnumerateArray())
                {
                    var s = new TakeawayState(p, sample.GetProperty("left").GetInt32(), (Player)sample.GetProperty("turn").GetInt32());
                    var v = sol.ValueOf(s);
                    Assert.AreEqual(WinnerOf(sample.GetProperty("winner").GetInt32()), v.Winner, $"{id} {s}");
                    Assert.AreEqual(sample.GetProperty("depth").GetInt32(), v.Depth, $"{id} {s}");
                }
            }
        }
    }
}
