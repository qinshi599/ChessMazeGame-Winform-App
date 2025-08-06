using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public abstract class ChessPiece : IPiece
    {

        public PieceType Type { get; protected set; }

        public ChessPiece(PieceType type)
        {
            Type = type;
        }

        /// <summary>
        /// Add a validate methoad to allow all PieceType validate their own move rules
        /// </summary>
        public abstract bool IsChessRuleApplied(IPosition start, IPosition end);
    }
}
