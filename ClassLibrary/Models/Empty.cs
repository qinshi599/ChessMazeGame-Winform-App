using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class Empty : ChessPiece
    {
        public Empty() : base(PieceType.Empty) { }

        public override bool IsChessRuleApplied(IPosition start, IPosition end)
        {

            return false;
        }
    }
}
