using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class Knight : ChessPiece
    {
        public Knight() : base(PieceType.Knight) { }

        public override bool IsChessRuleApplied(IPosition start, IPosition end)
        {
            // Knights move in an L-shape
            int dRow = Math.Abs(start.Row - end.Row);
            int dColumn = Math.Abs(start.Column - end.Column);
            return dRow == 2 && dColumn == 1 || dRow == 1 && dColumn == 2;
        }
    }

}
