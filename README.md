# Chess Maze Game

A Windows Forms application that combines chess piece movement rules with maze-solving gameplay. Players must navigate through levels using different chess pieces, each following their traditional movement patterns.

## 🎮 Game Features

- **Chess Piece Movement**: Control various chess pieces (King, Queen, Rook, Bishop, Knight, Pawn) with authentic movement rules
- **Multiple Levels**: Progress through different maze configurations
- **Visual Interface**: Clean WinForms GUI with chess piece graphics
- **Move History**: Track and undo moves
- **Level System**: Load custom levels from text files

## 🏗️ Project Structure

The project follows a clean architecture pattern:

```
ChessMazeGame/
├── ClassLibrary/                   # Core game logic
│   ├── Models/                     # Game entities (Player, Board, Pieces, etc.)
│   ├── Interfaces/                 # Abstractions for game components
│   └── Enum/                       # Game enumerations
├── chessmazegame - WinForms/       # UI Layer
│   ├── Views/                      # Windows Forms
│   ├── Controller/                 # Game controller
│   └── Resources/                  # Images and assets
└── GameFile-Please load from here/ # Level definitions
```

## 🎯 How to Play

1. **Objective**: Navigate your chess piece from the starting position to the end position
2. **Movement**: Each piece follows standard chess movement rules:
   - **King**: One square in any direction
   - **Rook**: Horizontal and vertical lines
   - **Bishop**: Diagonal lines
   - **Knight**: L-shaped moves (2+1 squares)
   - **Pawn**: Forward movement (with special rules)
3. **Controls**: Click on valid squares to move your piece
4. **Winning**: Reach the target position to complete the level

## 🔧 Technical Requirements

- **.NET 8.0** with Windows Forms
- **Windows OS** (Required for WinForms)
- **Visual Studio 2022** or compatible IDE

## 🚀 Running the Game

### Prerequisites
- Windows operating system
- .NET 8.0 Runtime
- Visual Studio 2022 (recommended)

### Build Instructions
1. Clone this repository
2. Open `ChessMazeGame-Manually.sln` in Visual Studio
3. Build the solution (`Ctrl+Shift+B`)
4. Run the project (`F5`)

### For macOS Users
**Note**: This is a Windows Forms application and requires Windows to run. Consider:
- Running on Windows VM (Parallels, VMware)
- Using Bootcamp for dual-boot
- Exploring cross-platform alternatives like .NET MAUI for future versions

## 📁 Level Format

Levels are defined in text files with the following format:
```
3,3          # Board dimensions (width, height)
0,0          # Start position (x, y)
2,2          # End position (x, y)
0,0          # Player initial position
R,E,Kn       # Board row 1 (R=Rook, E=Empty, Kn=Knight)
E,P,R        # Board row 2 (P=Pawn)
B,B,Kg       # Board row 3 (B=Bishop, Kg=King)
```

## 🎨 Assets

The game includes chess piece graphics:
- King, Queen, Rook, Bishop, Knight, Pawn pieces
- Clean, modern visual design
- Resource management for optimal performance

## 🏗️ Architecture Highlights

- **Interface-based Design**: Extensive use of interfaces for testability
- **Separation of Concerns**: Clear separation between UI, business logic, and data
- **Event-driven Architecture**: Controller pattern with event handling
- **Resource Management**: Proper image and file handling

## 🚀 Future Enhancements

- Cross-platform support with .NET MAUI
- Sound effects and animations
- Online multiplayer capabilities
- Level editor
- Achievement system
- Save/load game state

## 🤝 Contributing

Feel free to fork this project and submit pull requests for improvements!

## 📄 License

This project is available for educational and personal use.

---

*Developed as a demonstration of C# WinForms development with clean architecture principles.*