using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class Rook : ChessPiece
    {
        public Rook() : base(PieceType.Rook) { }

        public override bool IsChessRuleApplied(IPosition start, IPosition end)
        {
            // Rooks move horizontally or vertically
            return start.Row == end.Row || start.Column == end.Column;
        }
    }
}
