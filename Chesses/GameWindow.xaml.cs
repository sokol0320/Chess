
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Logic;

namespace Chesses
{
    /// <summary>
    /// Interaction logic for GameWindow.xaml
    /// </summary>
    public partial class GameWindow : Window
    {
        private readonly Image[,] pieceImages = new Image[8, 8];
        private readonly Rectangle[,] highlights = new Rectangle[8, 8];
        private readonly Dictionary<Position, IMove> moveCache= new Dictionary<Position, IMove>();
        private GameState gameState;
        private Position selected = null;
        public GameWindow()
        {
            InitializeComponent();
            InitializeBoard();
            gameState = new GameState(Board.Initial(), Player.White);
            DrawBoard(gameState.Board);
            setCursor(gameState.CurrentPlayer);
            
        }

        private void InitializeBoard()
        {
            for (int i = 0;i<8;i++)
            {
                for(int j = 0; j < 8; j++)
                {
                    Image image = new Image();
                    pieceImages[i,j] = image;
                    PieceGrid.Children.Add(image);
                    Rectangle highlight = new Rectangle();
                    highlights[i, j] = highlight;
                    HighLightGrid.Children.Add(highlight);
                }
            }
        }
        private void DrawBoard(Board board)
        {
            for( int i = 0;i<8; i++)
            {
                for(int j=0;j<8;j++)
                {
                    Piece piece = board[i, j];
                    pieceImages[i, j].Source = Images.GetImage(piece);
                }
            }
        }

        private void GridBoard_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (IsMenuOnScreen())
            {
                return;
            }
            Point point = e.GetPosition(GridBoard);
            Position pos = ToSquarePosition(point);
            if(selected == null)
            {
                OnFromPositionSelected(pos);
            }
            else
            {
                OnToPositionSelected(pos);
            }
        }

        private void OnToPositionSelected(Position pos)
        {
            selected = null;
            HideHighlight();
            if(moveCache.TryGetValue(pos, out IMove move))
            {
                if(move.Type == MoveType.PawnProm)
                {
                    HandleProm(move.PositionA, move.PositionB);
                }
                else
                HandleMove(move);
            }
        }

        private void HandleProm(Position positionA, Position positionB)
        {
            pieceImages[positionB.Row, positionB.Column].Source = Images.GetImage(gameState.CurrentPlayer, PieceType.Pawn);
            pieceImages[positionA.Row, positionA.Column].Source = null;
            PromMenu prommenu = new PromMenu(gameState.CurrentPlayer);
            MenuContainer.Content = prommenu;
            prommenu.PieceSelected += type =>
            {
                MenuContainer.Content = null;
                IMove promMove = new Promotion(positionA, positionB, type);
                HandleMove(promMove);
            };
        }

        private void HandleMove(IMove move)
        {
            gameState.MakeMove(move);
            DrawBoard(gameState.Board);
            setCursor(gameState.CurrentPlayer);
            if (gameState.IsGameOver())
            {
                ShowGameOver();
            }
        }

        private void OnFromPositionSelected(Position pos)
        {
            IEnumerable<IMove> moves = gameState.LegalMovesForPiece(pos);
            if (moves.Any())
            {
                selected = pos;
                CacheMoves(moves);
                ShowHighlights();
            }
        }

        private Position ToSquarePosition (Point point)
        {
            double squareSize = GridBoard.ActualWidth / 8;
            int row = (int)(point.Y/squareSize);
            int col = (int)(point.X/squareSize);
            return new Position(row, col);
        }
        private void CacheMoves(IEnumerable<IMove> moves)
        {
            moveCache.Clear();
            foreach (var move in moves)
            {
                moveCache[move.PositionB] = move;
            }
        }
        private void ShowHighlights()
        {
            Color color = Color.FromArgb(150, 125, 255, 125);
            foreach(Position to in moveCache.Keys)
            {
                highlights[to.Row, to.Column].Fill = new SolidColorBrush(color);
            }
        }
        private void HideHighlight()
        {
            foreach (Position to in moveCache.Keys)
            {
                highlights[to.Row, to.Column].Fill = Brushes.Transparent;
            }
        }
        private void setCursor(Player player)
        {
            if(player == Player.White)
            {
                Cursor = ChessCursors.WhiteCursor;
            }
            else
            {
                Cursor = ChessCursors.BlackCursor;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
        private bool IsMenuOnScreen() { return MenuContainer.Content != null; }
        private void ShowGameOver()
        {
            GameOver gameOver = new GameOver(gameState);
            MenuContainer.Content = gameOver;
            gameOver.Selected += option =>
            {
                if (option == Option.Restart)
                {
                    MenuContainer.Content = null;
                    RestartGame();
                }
                else
                {
                    Application.Current.Shutdown();
                }
            };
        }

        private void RestartGame()
        {
            HideHighlight();
            moveCache.Clear();
            gameState = new GameState(Board.Initial(), Player.White);
            DrawBoard(gameState.Board);
            setCursor(gameState.CurrentPlayer);
        }
    }
}
