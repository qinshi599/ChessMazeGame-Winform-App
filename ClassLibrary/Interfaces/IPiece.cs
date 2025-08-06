using ChessMazeGame.Models.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Interfaces
{
    public interface IPiece
    {
        /// <summary>
        /// Gets the type of the chess piece.
        /// </summary>
        PieceType Type { get; }

        bool IsChessRuleApplied(IPosition start, IPosition end);
    }
}
