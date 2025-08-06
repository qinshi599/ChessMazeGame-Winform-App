using ChessMazeGame.Models.Interfaces;
using ChessMazeGame.Models.Models;
using chessmazegame____WinForms___clean_functional_.Controller;

namespace WinFormUseGui
{
    public partial class Form1 : Form
    {
        private readonly GameController _gameController;
        private readonly Dictionary<string, Image> _pieceImages;
        private RulesForm _rulesForm;

        //Constructor for the Form1 class
        public Form1()
        {
            InitializeComponent();
            _gameController = new GameController();
            _pieceImages = InitializePieceImages();

            SubscribeToGameEvents();
            UpdateButtonStates(false);
        }

        // Subscribes to the GameController's events
        private void SubscribeToGameEvents()
        {
            _gameController.GameState += OnGameStateChanged;
            _gameController.ErrorOccurred += OnErrorOccurred;
        }

        //Event handler for the GameState changed event
        private void OnGameStateChanged(object sender, GameStateEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnGameStateChanged(sender, e)));
                return;
            }

            UpdateUI();

            if (e.IsGameOver)
            {
                MessageBox.Show("Congratulations! You reached the end position!",
                    "Game Over", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        //Event handler for the ErrorOccurred event
        private void OnErrorOccurred(object sender, string errorMessage)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnErrorOccurred(sender, errorMessage)));
                return;
            }

            MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        //Updates the UI elements based on the current game state
        private void UpdateUI()
        {
            UpdatePlayerPosition();
            UpdateMoveCount();
            UpdateChessBoard();
            UpdateButtonStates(_gameController.IsGameLoaded());
        }

        //Image Management method
        private Dictionary<string, Image> InitializePieceImages()
        {
            return new Dictionary<string, Image>
            {
                { "R", LoadImage("Images/RookW.png") },
                { "Kn", LoadImage("Images/KnightW.png") },
                { "B", LoadImage("Images/BishopW.png") },
                { "P", LoadImage("Images/PawnW.png") },
                { "Kg", LoadImage("Images/KingW.png") },
                { "E", null }
            };
        }

        private Image LoadImage(string relativePath)
        {
            string fullPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, relativePath);
            return File.Exists(fullPath) ? Image.FromFile(fullPath) : null;
        }

        private Image GetPieceImage(IPiece piece)
        {
            if (piece == null) return null;
            _pieceImages.TryGetValue(piece.GetType().Name switch
            {
                "Rook" => "R",
                "Knight" => "Kn",
                "Bishop" => "B",
                "Pawn" => "P",
                "King" => "Kg",
                "Empty" => "E",
                _ => "E"
            }, out var image);
            return image;
        }

        //Setting and updating gameboard
        private void SetupChessBoard(int rows, int columns)
        {

            chessBoardPanel.Controls.Clear();
            chessBoardPanel.RowStyles.Clear();
            chessBoardPanel.ColumnStyles.Clear();

            chessBoardPanel.RowCount = rows;
            chessBoardPanel.ColumnCount = columns;

            float rowPercentage = 100f / rows;
            float colPercentage = 100f / columns;

            // Add row and column styles for uniform cell sizes
            for (int i = 0; i < rows; i++)
            {
                chessBoardPanel.RowStyles.Add(new RowStyle(SizeType.Percent, rowPercentage));
            }

            for (int j = 0; j < columns; j++)
            {
                chessBoardPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, colPercentage));
            }

            // Add PictureBox controls for each cell in the grid
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < columns; col++)
                {
                    var pictureBox = new PictureBox
                    {
                        Dock = DockStyle.Fill,
                        BorderStyle = BorderStyle.FixedSingle,
                        SizeMode = PictureBoxSizeMode.StretchImage,
                        BackColor = Color.White
                    };

                    pictureBox.Click += PictureBox_Click;
                    chessBoardPanel.Controls.Add(pictureBox, col, row);
                }
            }
        }

        private void UpdateChessBoard()
        {
            var board = _gameController.Board;
            var startPosition = _gameController.StartPosition;
            var endPosition = _gameController.EndPosition;
            var playerPosition = _gameController.PlayerPosition;

            for (int i = 0; i < board.Rows; i++)
            {
                for (int j = 0; j < board.Columns; j++)
                {
                    var piece = board.GetPieceAt(new PiecePosition(i, j));
                    var pictureBox = (PictureBox)chessBoardPanel.GetControlFromPosition(j, i);

                    if (pictureBox != null)
                    {
                        pictureBox.Image = GetPieceImage(piece);

                        // Apply background color based on the cell type
                        if (i == startPosition.Row && j == startPosition.Column)
                        {
                            pictureBox.BackColor = Color.HotPink; // Start position
                        }
                        else if (i == endPosition.Row && j == endPosition.Column)
                        {
                            pictureBox.BackColor = Color.LightCoral; // End position
                        }
                        else if (i == playerPosition.Row && j == playerPosition.Column)
                        {
                            pictureBox.BackColor = Color.LightPink; // Player's current position
                        }
                        else
                        {
                            pictureBox.BackColor = Color.White; // Default background color
                        }
                    }
                }
            }
        }

        //enable button depeds on gamestates
        private void UpdateButtonStates(bool gameLoaded)
        {
            Save.Enabled = gameLoaded;
            Restart.Enabled = gameLoaded;
            Undo.Enabled = _gameController.CanUndo();
        }

        private void UpdateMoveCount()
        {
            MoveCount.Text = $"Move Count: {_gameController.MoveCount}";
        }

       
        private void UpdatePlayerPosition()
        {
            var position = _gameController.PlayerPosition;
            PlayerPosition.Text = $"Player's Position: {position.Row},{position.Column}";
        }


        private void HandlePlayerMove(PiecePosition newPosition)
        {
            if (_gameController.IsGameOver) return;
            _gameController.MovePlayer(newPosition);
        }

        //Handles the click event for the chess board cells
        private void PictureBox_Click(object sender, EventArgs e)
        {
            if (_gameController.IsGameOver) return;

            var pictureBox = sender as PictureBox;
            if (pictureBox == null) return;

            // Get the position of the clicked cell
            int column = chessBoardPanel.GetColumn(pictureBox);
            int row = chessBoardPanel.GetRow(pictureBox);
            var newPosition = new PiecePosition(row, column);

            // Delegate the move handling to the new method
            HandlePlayerMove(newPosition);
        }

       //Responsive Form
        private void Form1_Resize(object sender, EventArgs e)
        {
           
            int panelWidth = splitContainer1.Panel2.Width;
            int panelHeight = splitContainer1.Panel2.Height;

            // setting the maximum grid size is 10*10
            int maxGridSize = 10; 
            int cellSize = Math.Min(panelWidth / maxGridSize, panelHeight / maxGridSize);

            int boardSize = cellSize * maxGridSize;
            chessBoardPanel.Width = boardSize;
            chessBoardPanel.Height = boardSize;
            chessBoardPanel.Left = (panelWidth - chessBoardPanel.Width) / 2;
            chessBoardPanel.Top = (panelHeight - chessBoardPanel.Height) / 2;
        }


        private void GameRules_Click(object sender, EventArgs e)
        {
            // Check if the RulesForm is already open
            if (_rulesForm == null || _rulesForm.IsDisposed)
            {
                // Create a new instance if it's not open
                _rulesForm = new RulesForm();
            }

            // Show the form without blocking the main form
            _rulesForm.Show();
            _rulesForm.BringToFront(); // Bring it to the front if already open
        }

        private void Load_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        chessBoardPanel.BackgroundImage = null;
                        _gameController.LoadLevel(openFileDialog.FileName);
                        SetupChessBoard(_gameController.Rows, _gameController.Columns);
                        UpdateUI(); // This includes UpdateMoveCount, UpdatePlayerPosition, UpdateChessBoard
                    }
                    catch (Exception ex)
                    {
                        OnErrorOccurred(this, $"Error loading level: {ex.Message}");
                    }
                }
            }
        }

        private void Save_Click(object sender, EventArgs e)
        {
            if (!_gameController.IsGameLoaded())
            {
                OnErrorOccurred(this, "Please load a game first before saving.");
                return;
            }

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        _gameController.SaveLevel(saveFileDialog.FileName);
                        MessageBox.Show("Game saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        OnErrorOccurred(this, $"Error saving game: {ex.Message}");
                    }
                }
            }

        }

        private void Restart_Click(object sender, EventArgs e)
        {
            if (!_gameController.IsGameLoaded())
            {
                MessageBox.Show("Please load a game first before restarting.",
                    "No Game Loaded", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _gameController.RestartGame();
            UpdateUI();

            MessageBox.Show("Game has been restarted.", "Restart", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Undo_Click(object sender, EventArgs e)
        {
            if (!_gameController.CanUndo())
            {
                string message = !_gameController.HasMadeMoveSinceLoad
                    ? "Cannot undo. No moves have been made since loading the game."
                    : "Cannot undo further. This is where the game was saved.";

                OnErrorOccurred(this, message);
                return;
            }

            _gameController.UndoLastMove();
            UpdateUI();
        }

    }
}
