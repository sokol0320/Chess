using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class GameState
    {
        public Board Board { get; }
        public Player CurrentPlayer { get; private set; }
        public Result Result { get; private set; } = null;
        public GameState (Board board, Player player)
        {
            this.Board = board;
            this.CurrentPlayer = player;
        }
        public IEnumerable<IMove> LegalMovesForPiece(Position pos)
        {
            if(Board.isEmpty(pos) || Board[pos].Color != CurrentPlayer)
            {
                return Enumerable.Empty<IMove>();
            }
            Piece piece = Board[pos];
            IEnumerable<IMove> moveCandidates = piece.GetMoves(pos, Board);
            return moveCandidates.Where(move => move.IsLegal(Board));
        }
        public void MakeMove(IMove move)
        {
            move.Execute(Board);
            CurrentPlayer = CurrentPlayer.Opponent();
            CheckForGameOver();
        }
        public IEnumerable<IMove> allLegalMovesFor(Player player)
        {
            IEnumerable<IMove> moveCandidates = Board.PiecePositionsFor(player).SelectMany(pos =>
            {
                Piece piece = Board[pos];
                return piece.GetMoves(pos, Board);
            });
            return moveCandidates.Where(move => move.IsLegal(Board));

        }
        private void CheckForGameOver()
        {
            if (!allLegalMovesFor(CurrentPlayer).Any())
            {
                if(Board.isInCheck(CurrentPlayer))
                {
                    Result = Result.win(CurrentPlayer.Opponent());
                }
                else
                {
                    Result = Result.Draw(EndReason.Stalemate);
                }
            }
        }
        public bool IsGameOver()
        {
            return Result != null;
        }
    }
}
