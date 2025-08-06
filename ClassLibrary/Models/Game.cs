using ChessMazeGame.Models.Enum;
using ChessMazeGame.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChessMazeGame.Models.Models
{

    public class Game : IGame
    {
        public ILevel CurrentLevel { get; set; }
        public Stack<IPosition> MoveHistory { get; set; }
        public Game()
        {
            MoveHistory = new Stack<IPosition>();
        }

        public bool IsGameOver
        {
            get
            {
                return CurrentLevel.Player.CurrentPosition.Row == CurrentLevel.EndPosition.Row &&
                   CurrentLevel.Player.CurrentPosition.Column == CurrentLevel.EndPosition.Column;
            }
        }

        public void LoadLevel(ILevel level)
        {
            if (level == null)
            {
                throw new ArgumentNullException(nameof(level), "Level cannot be null.");
            }

            CurrentLevel = level;
            MoveHistory.Clear();
            MoveHistory.Push(CurrentLevel.Player.CurrentPosition);
        }

        public void Restart()
        {
            MoveHistory.Clear();
            LoadLevel(CurrentLevel);
        }


        public bool MakeMove(IPosition newPosition)
        {
            if (CurrentLevel.Player.CanMove(newPosition, CurrentLevel.Board))
            {
                var lastPositionBeforeMove = CurrentLevel.Player.CurrentPosition;
                CurrentLevel.Player.Move(newPosition, CurrentLevel.Board);
                MoveHistory.Push(CurrentLevel.Player.CurrentPosition);

                var currentPiece = CurrentLevel.Board.GetPieceAt(CurrentLevel.Player.CurrentPosition);
                //if player moved to Pawn, then setting Pawn's LastMovedPiece to player's last ChessPiece
                if (currentPiece.Type == PieceType.Pawn)
                {
                    Pawn currentPawn = (Pawn)currentPiece; // downcasting to Pawn
                    var lastPieceBeforeMove = CurrentLevel.Board.GetPieceAt(lastPositionBeforeMove);
                    currentPawn.SetLastMovedPiece((ChessPiece)lastPieceBeforeMove); // downcasting here
                }

                return true;
            }
            else
            {
                Console.WriteLine("You cannot move this way");
                return false;
            }
        }


        public int GetMoveCount()
        {
            return MoveHistory.Count - 1;
        }

        public void SetMoveCount(int count)
        {
            MoveHistory.Clear();
            for (int i = 0; i < count + 1; i++) // +1 to account for the initial position
            {
                MoveHistory.Push(CurrentLevel.Player.CurrentPosition);
            }
        }


        public void Undo()
        {
            if (MoveHistory.Count > 1)
            {
                MoveHistory.Pop();//remove new move first 

                IPosition lastPosition = MoveHistory.Peek();//get the last move position

                CurrentLevel.Player.CurrentPosition = lastPosition;//change player's postion back
            }
            else
            {
                Console.WriteLine("No move to undo.");
            }
        }
        }
    }

