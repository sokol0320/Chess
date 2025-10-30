using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic.Pieces
{
    public class King:Piece
    {
        private static readonly Direction[] dirs = new Direction[]
        {
            Direction.East, Direction.North, Direction.South, Direction.West, Direction.SouthWest, Direction.NorthEast, Direction.SouthEast, Direction.NorthWest
        };
        public override PieceType Type => PieceType.King;

        public override Player Color { get; }

        public override bool hasMoved { get; set; }
        public King(Player color)
        {
            Color = color;
        }
        public override Piece Copy()
        {
            King copy = new King(Color);
            copy.hasMoved = hasMoved;
            return copy;
        }
        private IEnumerable<Position> MovePositions(Position from, Board board)
        {
            foreach(Direction dir in dirs)
            {
                Position to = from + dir;
                if (!Board.isInside(to))
                {
                    continue;
                }
                if(board.isEmpty(to)|| board[to].Color != Color)
                {
                    yield return to;
                }
            }
        }
        public override IEnumerable<IMove> GetMoves(Position pos, Board board)
        {
            foreach(Position to in MovePositions(pos, board))
            {
                yield return new NormalMove(pos, to);
            }
        }
        public override bool CanCaptureOpponentKing(Position pos, Board board)
        {
            return MovePositions(pos, board).Any(Move =>
            {
                Piece piece = board[Move];
                return piece != null && piece.Type == PieceType.King;
            }); 
        }
    }
}
