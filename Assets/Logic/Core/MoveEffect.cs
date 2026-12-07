using System;

namespace Chmess.Logic
{
    /// <summary>
    /// 한 수가 무엇을 바꿨는지. 화면은 이 정보로 연출만 하면 된다.
    /// 칸 번호와 돌 번호의 뜻은 계열마다 다르며 각 계열 파일에 적혀 있다.
    /// </summary>
    public sealed class MoveEffect
    {
        /// <summary>그 수를 둔 쪽.</summary>
        public Player By { get; set; }

        /// <summary>격자가 아닌 계열의 행동 이름 (예: "take").</summary>
        public string Action { get; set; } = "";

        /// <summary>새로 놓인 칸.</summary>
        public int[] Placed { get; set; } = Array.Empty<int>();

        /// <summary>사라진 칸 또는 돌.</summary>
        public int[] Captured { get; set; } = Array.Empty<int>();

        /// <summary>완성된 줄 (n목 등).</summary>
        public int[] Line { get; set; } = Array.Empty<int>();
    }
}
