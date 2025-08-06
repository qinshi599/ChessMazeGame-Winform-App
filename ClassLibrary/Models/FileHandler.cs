using ChessMazeGame.Models.Interfaces;
using System;
using System.IO;
using System.Xml.Linq;

namespace ChessMazeGame.Models.Models
{
    public class FileHandler : IFileHandler
    {
        // Save the player's current level state
        public void SaveLevel(ILevel level, string filePath)
        {
            using (StreamWriter writer = new StreamWriter(filePath))
            {
                // Save board dimensions, start, end, and player position
                writer.WriteLine($"{level.Board.Rows},{level.Board.Columns}");
                writer.WriteLine($"{level.StartPosition.Row},{level.StartPosition.Column}");
                writer.WriteLine($"{level.EndPosition.Row},{level.EndPosition.Column}");
                writer.WriteLine($"{level.Player.CurrentPosition.Row},{level.Player.CurrentPosition.Column}");
                // Write the board state
                for (int i = 0; i < level.Board.Rows; i++)
                {
                    for (int j = 0; j < level.Board.Columns; j++)
                    {
                        var piece = level.Board.GetPieceAt(new PiecePosition(i, j));
                        string pieceCode = GetPieceCode(piece);
                        writer.Write(pieceCode + (j < level.Board.Columns - 1 ? "," : ""));
                    }
                    writer.WriteLine();
                }
            }
        }


        // Load the level from the file
        public ILevel LoadLevel(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                var dimensionsLine = reader.ReadLine()?.Trim();
                var dimensions = dimensionsLine.Split(',');
                int rows = int.Parse(dimensions[0]);
                int columns = int.Parse(dimensions[1]);

                var startCoords = reader.ReadLine()?.Split(',');
                var startPosition = new PiecePosition(int.Parse(startCoords[0]), int.Parse(startCoords[1]));

                var endCoords = reader.ReadLine()?.Split(',');
                var endPosition = new PiecePosition(int.Parse(endCoords[0]), int.Parse(endCoords[1]));

                var playerCoords = reader.ReadLine()?.Split(',');
                int playerRow = int.Parse(playerCoords[0]);
                int playerCol = int.Parse(playerCoords[1]);
                var playerPosition = new PiecePosition(playerRow, playerCol);

                IBoard board = new Board(rows, columns);
                for (int i = 0; i < rows; i++)
                {
                    var line = reader.ReadLine()?.Trim();
                    var rowPieces = line.Split(',');
                    for (int j = 0; j < columns; j++)
                    {
                        string pieceCode = rowPieces[j].Trim().ToUpper();
                        IPiece piece = CreatePieceFromCode(pieceCode);
                        board.PlacePiece(piece, new PiecePosition(i, j));
                    }
                }

                Level level = new Level(board, startPosition, endPosition);
                level.Player.CurrentPosition = playerPosition;
                return level;
            }
        }



        // Save the entire game state including move count and other properties
        public void SaveGame(IGame game, string filePath)
        {
            throw new NotImplementedException("SaveGame is not needed as LoadLevel covers this functionality");
        }

        // Load the entire game from the file
        public IGame LoadGame(string filePath)
        {
            throw new NotImplementedException("LoadGame is not needed as LoadLevel covers this functionality");
        }

        // Helper methods to convert pieces
        private IPiece CreatePieceFromCode(string pieceCode)
        {
            return pieceCode.Trim().ToUpper() switch
            {
                "R" => new Rook(),
                "KN" => new Knight(),
                "B" => new Bishop(),
                "P" => new Pawn(),
                "KG" => new King(),
                "E" => new Empty(),
                _ => throw new ArgumentException($"Unknown piece code: {pieceCode}")
            };
        }

        private string GetPieceCode(IPiece piece)
        {
            if (piece is Rook) return "R";
            if (piece is Knight) return "KN";
            if (piece is Bishop) return "B";
            if (piece is Pawn) return "P";
            if (piece is King) return "KG";
            if (piece is Empty) return "E";
            throw new ArgumentException("Unknown piece type");
        }
    }
}
