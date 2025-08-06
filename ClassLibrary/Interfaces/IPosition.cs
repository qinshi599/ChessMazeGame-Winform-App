using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Interfaces
{
    public interface IPosition
    {
        /// <summary>
        /// Gets the row number of the position.
        /// </summary>
        int Row { get; }

        /// <summary>
        /// Gets the column number of the position.
        /// </summary>
        int Column { get; }

    }
}
