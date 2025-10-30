using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using Logic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace Chesses
{
    public partial class GameWindow : Window
    {
        private readonly Image[,] pieceImages = new Image[8, 8];
        private readonly Rectangle[,] highlights = new Rectangle[8, 8];
        private readonly Dictionary<Position, IMove> moveCache = new Dictionary<Position, IMove>();
        private GameState gameState;
        private Position selected = null;
        private ChatService chatService;
        private string playerName;
        private bool isMyTurn = true;
        private bool isGameSynced = false;

        public GameWindow()
        {
            InitializeComponent();
            InitializeBoard();
            gameState = new GameState(Board.Initial(), Player.White);
            DrawBoard(gameState.Board);
            SetCursor(gameState.CurrentPlayer);

            // Инициализация чата
            chatService = new ChatService();
            chatService.MessageReceived += OnMessageReceived;
            chatService.ConnectionStatusChanged += OnConnectionStatusChanged;
            chatService.NetworkMessageReceived += OnNetworkMessageReceived;

            // Генерируем случайное имя игрока
            playerName = $"Player_{new Random().Next(1000, 9999)}";
        }

        private void InitializeBoard()
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Image image = new Image();
                    pieceImages[i, j] = image;
                    PieceGrid.Children.Add(image);
                    Rectangle highlight = new Rectangle();
                    highlights[i, j] = highlight;
                    HighLightGrid.Children.Add(highlight);
                }
            }
        }

        private void DrawBoard(Board board)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Piece piece = board[i, j];
                    pieceImages[i, j].Source = Images.GetImage(piece);
                }
            }
        }

        private void SetCursor(Player player)
        {
            if (player == Player.White)
            {
                Cursor = ChessCursors.WhiteCursor;
            }
            else
            {
                Cursor = ChessCursors.BlackCursor;
            }
        }

        // === МЕТОДЫ ЧАТА === 
        private void OnMessageReceived(ChatMessage message)
        {
            Dispatcher.Invoke(() =>
            {
                ChatListBox.Items.Add(message);
                ChatListBox.ScrollIntoView(ChatListBox.Items[ChatListBox.Items.Count - 1]);
            });
        }

        private void OnConnectionStatusChanged(string status)
        {
            Dispatcher.Invoke(() =>
            {
                ConnectionStatus.Text = status;
                SendButton.IsEnabled = chatService.IsConnected;
                ChatStatus.Text = chatService.IsConnected ? "Connected - You can chat now!" : "Not connected";

                if (!chatService.IsConnected)
                {
                    ConnectButton.IsEnabled = true;
                    ConnectButton.Content = "Connect";
                }
            });
        }

        private void OnNetworkMessageReceived(NetworkMessage message)
        {
            switch (message.Type)
            {
                case MessageType.Move:
                    HandleRemoteMove(message.Data);
                    break;
            }
        }

        private void HandleRemoteMove(string moveJson)
        {
            try
            {
                var moveData = JsonConvert.DeserializeObject<MoveData>(moveJson);

                Dispatcher.Invoke(() =>
                {
                    IMove move = CreateMoveFromData(moveData);

                    if (move != null)
                    {
                        gameState.MakeMove(move);
                        DrawBoard(gameState.Board);
                        SetCursor(gameState.CurrentPlayer);

                        isMyTurn = true;

                        ChatListBox.Items.Add(new ChatMessage("System", $"Opponent moved: {moveData.From.Row},{moveData.From.Column} to {moveData.To.Row},{moveData.To.Column}"));

                        if (gameState.IsGameOver())
                        {
                            ShowGameOver();
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                Dispatcher.Invoke(() =>
                {
                    ChatListBox.Items.Add(new ChatMessage("System", $"Error processing opponent's move: {ex.Message}"));
                });
            }
        }

        private IMove CreateMoveFromData(MoveData moveData)
        {
            Position from = moveData.From;
            Position to = moveData.To;

            var possibleMoves = gameState.LegalMovesForPiece(from);

            foreach (var move in possibleMoves)
            {
                if (move.PositionB.Row == to.Row && move.PositionB.Column == to.Column)
                {
                    return move;
                }
            }

            return null;
        }

        private void ConnectButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string ip = IpTextBox.Text.Trim();
                int port = int.Parse(PortTextBox.Text.Trim());

                ConnectButton.IsEnabled = false;
                ConnectButton.Content = "Connecting...";

                if (ServerRadio.IsChecked == true)
                {
                    chatService.StartServer(ip, port);
                    ChatListBox.Items.Add(new ChatMessage("System", "Server started. You play as WHITE (first move)."));
                    isMyTurn = true;
                    gameState = new GameState(Board.Initial(), Player.White);
                }
                else
                {
                    chatService.ConnectToServer(ip, port);
                    ChatListBox.Items.Add(new ChatMessage("System", "Connected to server. You play as BLACK (second move)."));
                    isMyTurn = false;
                    gameState = new GameState(Board.Initial(), Player.White);
                }

                DrawBoard(gameState.Board);
                SetCursor(gameState.CurrentPlayer);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Connection error: {ex.Message}");
                ConnectButton.IsEnabled = true;
                ConnectButton.Content = "Connect";
                ChatStatus.Text = "Connection failed";
            }
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            SendMessage();
        }

        private void MessageTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                SendMessage();
            }
        }

        private void SendMessage()
        {
            string message = MessageTextBox.Text.Trim();
            if (!string.IsNullOrEmpty(message) && chatService.IsConnected)
            {
                chatService.SendChatMessage(message);

                var chatMessage = new ChatMessage(playerName, message);
                ChatListBox.Items.Add(chatMessage);
                ChatListBox.ScrollIntoView(ChatListBox.Items[ChatListBox.Items.Count - 1]);

                MessageTextBox.Clear();
            }
        }

        private void SendMoveToOpponent(IMove move)
        {
            var moveData = new MoveData
            {
                MoveType = move.Type.ToString(),
                From = move.PositionA,
                To = move.PositionB,
                PromotionType = null // Просто установите null
            };

            chatService.SendMove(moveData);
            ChatListBox.Items.Add(new ChatMessage("System", $"Sent move: {move.PositionA.Row},{move.PositionA.Column} to {move.PositionB.Row},{move.PositionB.Column}"));
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            chatService?.Disconnect();
            Application.Current.Shutdown();
        }

        // === МЕТОДЫ ШАХМАТ ===
        private void GridBoard_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (IsMenuOnScreen() || !isMyTurn)
            {
                if (!isMyTurn)
                {
                    ChatListBox.Items.Add(new ChatMessage("System", "Wait for your turn!"));
                }
                return;
            }
            Point point = e.GetPosition(GridBoard);
            Position pos = ToSquarePosition(point);
            if (selected == null)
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
            if (moveCache.TryGetValue(pos, out IMove move))
            {
                if (move.Type == MoveType.PawnProm)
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
            if (isMyTurn)
            {
                gameState.MakeMove(move);
                DrawBoard(gameState.Board);
                SetCursor(gameState.CurrentPlayer);

                SendMoveToOpponent(move);

                isMyTurn = false;

                if (gameState.IsGameOver())
                {
                    ShowGameOver();
                }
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

        private Position ToSquarePosition(Point point)
        {
            double squareSize = GridBoard.ActualWidth / 8;
            int row = (int)(point.Y / squareSize);
            int col = (int)(point.X / squareSize);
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
            foreach (Position to in moveCache.Keys)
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

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            // Обработка кнопки "Нова гра"
            RestartGame();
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
            SetCursor(gameState.CurrentPlayer);
            isMyTurn = (ServerRadio.IsChecked == true);

            if (isMyTurn)
            {
                ChatListBox.Items.Add(new ChatMessage("System", "Game restarted. Your turn!"));
            }
            else
            {
                ChatListBox.Items.Add(new ChatMessage("System", "Game restarted. Opponent's turn."));
            }
        }

        protected override void OnClosed(EventArgs e)
        {
            chatService?.Disconnect();
            base.OnClosed(e);
        }
    }
}