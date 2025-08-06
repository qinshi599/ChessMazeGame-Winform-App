using ChessMazeGame.Models.Interfaces;
using ChessMazeGame.Models.Models;


namespace chessmazegame____WinForms___clean_functional_.Controller
{
    public class GameController
    {
        public event EventHandler<GameStateEventArgs> GameState;
        public event EventHandler<string> ErrorOccurred;

        private Game _game; // Nullable until a game is loaded
        private readonly FileHandler _fileHandler;
        private string _currentFilePath;
        public bool HasMadeMoveSinceLoad { get; private set; }
        private int _savedMoveCount = 0; // Add this to track initial move count from saved game

        public GameController()
        {
            _fileHandler = new FileHandler();
        }

        // Property to expose the current game
        public Game CurrentGame => _game;

        // Properties to expose game state, null checks added
        public int Rows => _game?.CurrentLevel?.Board?.Rows ?? 0;
        public int Columns => _game?.CurrentLevel?.Board?.Columns ?? 0;
        public int MoveCount => _game?.GetMoveCount() ?? 0;
        public bool IsGameOver => _game != null && _game.IsGameOver;


        public PiecePosition StartPosition => (PiecePosition)_game?.CurrentLevel?.StartPosition;
        public PiecePosition EndPosition => (PiecePosition)_game?.CurrentLevel?.EndPosition;
        public PiecePosition PlayerPosition => (PiecePosition)_game?.CurrentLevel?.Player?.CurrentPosition;
        public IBoard Board => _game?.CurrentLevel?.Board;


        public bool IsGameLoaded() => _game != null;
        public bool CanUndo() => _game != null && HasMadeMoveSinceLoad && _game.GetMoveCount() > _savedMoveCount;


        // Load a level and initialize game state
        public void LoadLevel(string filePath)
        {
            try
            {
                _currentFilePath = filePath;
                ILevel level = _fileHandler.LoadLevel(filePath);
                _game = new Game();
                _game.LoadLevel(level);
                HasMadeMoveSinceLoad = false;
                _savedMoveCount = 0;
                ReadSavedMoveCount(filePath);
                OnGameStateChanged("Game loaded successfully");
            }
            catch (Exception ex)
            {
                OnErrorOccurred($"Error loading level: {ex.Message}");
                throw;
            }
        }


        // Restart the game, resetting player position and move history
        public void RestartGame()
        {
            if (_game != null && _currentFilePath != null)
            {
                // reload the current file
                LoadLevel(_currentFilePath);
            }
        }


        // Undo the last move
        public void UndoLastMove()
        {
            if (_game != null)
            {
                _game.Undo(); // Move the player back to the last position
            }
        }



        // Handle player movement using Game's MakeMove method
        public bool MovePlayer(PiecePosition newPosition)
        {
            if (_game == null)
            {
                OnErrorOccurred("No game is currently loaded.");
                return false;
            }

            try
            {
                bool moveSuccess = _game.MakeMove(newPosition);
                if (moveSuccess)
                {
                    HasMadeMoveSinceLoad = true;
                    OnGameStateChanged("Move successful");
                }
                else
                {
                    var piece = _game.CurrentLevel.Board.GetPieceAt(_game.CurrentLevel.Player.CurrentPosition);
                    OnErrorOccurred($"Invalid move for {piece?.GetType().Name ?? "Unknown"}! Please check the game rules.");
                }
                return moveSuccess;
            }
            catch (Exception ex)
            {
                OnErrorOccurred($"An error occurred while moving: {ex.Message}");
                return false;
            }
        }

        // Method to raise the GameStateChanged event
        protected virtual void OnGameStateChanged(string message = "")
        {
            GameState?.Invoke(this, new GameStateEventArgs(
                MoveCount,
                PlayerPosition,
                IsGameOver,
                message
            ));
        }

        protected virtual void OnErrorOccurred(string errorMessage)
        {
            ErrorOccurred?.Invoke(this, errorMessage);
        }


        // Save the current game file including their movecount status
        public void SaveLevel(string filePath)
        {
            if (_game != null)
            {
                // Save the level using FileHandler
                _fileHandler.SaveLevel(_game.CurrentLevel, filePath);

                // Append the move count to the file
                using (StreamWriter writer = new StreamWriter(filePath, true))
                {
                    writer.WriteLine($"MoveCount:{_game.GetMoveCount()}");
                }
            }
        }

        //Reload saved game file we need find the original movecount
        private void ReadSavedMoveCount(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                var moveCountLine = lines.FirstOrDefault(l => l.StartsWith("MoveCount:"));
                if (moveCountLine != null)
                {
                    int moveCount = int.Parse(moveCountLine.Replace("MoveCount:", "").Trim());
                    _game.SetMoveCount(moveCount);
                    _savedMoveCount = moveCount;
                }
                else
                {
                    _game.SetMoveCount(0);
                    _savedMoveCount = 0;
                }
            }
            catch (Exception ex)
            {
                OnErrorOccurred($"Error reading move count: {ex.Message}");
                _game.SetMoveCount(0);
                _savedMoveCount = 0;
            }

        }

    }

    public class GameStateEventArgs : EventArgs
    {
        public int MoveCount { get; }
        public PiecePosition PlayerPosition { get; }
        public bool IsGameOver { get; }
        public string Message { get; }

        public GameStateEventArgs(int moveCount, PiecePosition playerPosition, bool isGameOver, string message = "")
        {
            MoveCount = moveCount;
            PlayerPosition = playerPosition;
            IsGameOver = isGameOver;
            Message = message;
        }
    }
}