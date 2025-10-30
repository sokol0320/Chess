using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Bishop : Piece
    {
        private static readonly Direction[] dirs = new Direction[]
        {
            Direction.NorthEast, Direction.NorthWest, Direction.SouthEast, Direction.SouthWest
        };
        public override PieceType Type => PieceType.Bishop;

        public override Player Color { get; }

        public override bool hasMoved { get ; set; }
        public Bishop(Player color)
        {
            Color = color;
        }
        public override Piece Copy()
        {
            Bishop copy = new Bishop(Color);
            copy.hasMoved = hasMoved;
            return copy;
        }

        public override IEnumerable<IMove> GetMoves(Position pos, Board board)
        {
            return MovePositionInDirs(pos, board, dirs).Select(to => new NormalMove(pos, to));
        }
    }
}
