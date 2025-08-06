using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{
    public class Player : IPlayer
    {
        public IPosition CurrentPosition { get; set; }
        public Player(IPosition startPosition)
        {
            CurrentPosition = startPosition;
        }

        public bool CanMove(IPosition newPosition, IBoard board)
        {
            return board.IsMoveLegal(CurrentPosition, newPosition);
        }

        public void Move(IPosition newPosition, IBoard board)
        {
            if (CanMove(newPosition, board))
            {
                // Move the player and update the position
                CurrentPosition = newPosition;
            }
            else
            {
                throw new ArgumentException("Move is not allowed.");
            }
        }

    }
}
