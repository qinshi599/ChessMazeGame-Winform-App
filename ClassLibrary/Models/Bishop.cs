using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class Bishop : ChessPiece
    {
        public Bishop() : base(PieceType.Bishop) { }

        public override bool IsChessRuleApplied(IPosition start, IPosition end)
        {
            return Math.Abs(start.Row - end.Row) == Math.Abs(start.Column - end.Column);
        }
    }
}
