using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public abstract class Piece
    {
        public abstract PieceType Type { get;}

        public abstract Player Color { get; }

        public abstract bool hasMoved { get; set; }

        public abstract Piece Copy();

        public abstract IEnumerable<IMove> GetMoves(Position pos, Board board);

        protected IEnumerable<Position> MovePositionInDir(Position pos, Board board, Direction dir)
        {
            for (Position p = pos + dir; Board.isInside(p); p += dir)
            {
                if (board.isEmpty(p))
                {
                    yield return p;
                    continue;
                }
                Piece piece = board[p];
                if (piece.Color != Color)
                {
                    yield return p;
                }
                yield break;
            }
        }
        protected IEnumerable<Position> MovePositionInDirs(Position pos, Board board, Direction[] dirs)
        {
            return dirs.SelectMany(dir => MovePositionInDir(pos, board, dir));
        }
        public virtual bool CanCaptureOpponentKing(Position pos, Board board)
        {
            return GetMoves(pos, board).Any(Move =>
            {
                Piece piece = board[Move.PositionB];
                return piece != null && piece.Type == PieceType.King;
            });
        }
    }
}
