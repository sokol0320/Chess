using Logic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Chesses
{
    /// <summary>
    /// Interaction logic for GameOver.xaml
    /// </summary>
    public partial class GameOver : UserControl
    {
        public event Action<Option> Selected;
        public GameOver(GameState gameState)
        {
            Result result = gameState.Result;
            WinnerText.Text = GetWinnerText(result.Player);
            ReasonText.Text = GetReason(result.EndReason, result.Player);
            InitializeComponent();
        }
        private static string GetWinnerText(Player winner)
        {
            switch (winner)
            {
                case Player.White:
                    return "White Won!";
                case Player.Black: return "Black Won!";
                default:
                    return "Draw!!!";
            }
            
        }
        private static string PlayerString(Player player) { 
            switch (player)
            {
                case Player.White:return "White";
                case Player.Black: return "Black";
                default: return "";
            }
        }
        private static string GetReason(EndReason reason, Player player)
        {
            switch (reason)
            {
                case EndReason.Stalemate:
                    return $"Stalemate - {PlayerString(player)} Can't move";
                case EndReason.Checkmate:
                    return $"Checkmate - {PlayerString(player)} can't move";
                case EndReason.FiftyMoveRule:
                    return "Fifty-Move Rule";
                case EndReason.InsufficientMaterial:
                    return "Insufficient Material";
                case EndReason.ThreeFoldRepetition:
                    return "Threefold Repetition";
                default:
                    return "";
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            Selected?.Invoke(Option.Exit);
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            Selected?.Invoke(Option.Restart);
        }
    }
}
