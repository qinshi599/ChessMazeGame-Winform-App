using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class Pawn : ChessPiece
    {
        public ChessPiece LastMovedPiece { get; private set; }

        public Pawn() : base(PieceType.Pawn) { }

        public void SetLastMovedPiece(ChessPiece lastMovePiece)
        {
            this.LastMovedPiece = lastMovePiece;
        }

        public override bool IsChessRuleApplied(IPosition start, IPosition end)
        {
            if (LastMovedPiece == null)
                return false;
            

            
            return LastMovedPiece.IsChessRuleApplied(start, end);
        }

    }
}
