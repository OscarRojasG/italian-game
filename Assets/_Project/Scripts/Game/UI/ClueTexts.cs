using System;
using ItalianGame.Core.Rosco;

namespace ItalianGame.Game.UI
{
    /// <summary>Player-facing texts (Spanish) derived from the game model.</summary>
    public static class ClueTexts
    {
        /// <summary>"Empieza por la A" / "Contiene la H".</summary>
        public static string Instruction(RoscoItem item)
        {
            if (item == null) throw new ArgumentNullException(nameof(item));

            return item.Kind switch
            {
                ClueKind.StartsWith => $"Empieza por la {item.Letter}",
                ClueKind.Contains => $"Contiene la {item.Letter}",
                _ => throw new ArgumentOutOfRangeException(nameof(item), item.Kind, "Unknown clue kind.")
            };
        }
    }
}
