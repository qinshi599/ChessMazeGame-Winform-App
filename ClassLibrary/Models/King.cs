using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class King : ChessPiece
    {
        public King() : base(PieceType.King) { }
        public override bool IsChessRuleApplied(IPosition start, IPosition end)
        {
            // Kings move one square in any direction
            int dRow = Math.Abs(start.Row - end.Row);
            int dColumn = Math.Abs(start.Column - end.Column);
            return dRow <= 1 && dColumn <= 1;
        }
    }
}
