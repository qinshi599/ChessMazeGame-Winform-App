using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class PiecePosition : IPosition
    {
        public int Row { get; }
        public int Column { get; }

        public PiecePosition(int row, int column)
        {
            Row = row;
            Column = column;
        }

    }
}
