using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Rook : Piece
    {
        private static readonly Direction[] dirs = new Direction[]
       {
            Direction.North, Direction.West, Direction.East, Direction.South
       };
        public override PieceType Type => PieceType.Rook;

        public override Player Color { get; }

        public override bool hasMoved { get; set; }
        public Rook(Player color)
        {
            Color = color;
        }
        public override Piece Copy()
        {
            Rook copy = new Rook(Color);
            copy.hasMoved = hasMoved;
            return copy;
        }

        public override IEnumerable<IMove> GetMoves(Position pos, Board board)
        {
            return MovePositionInDirs(pos, board, dirs).Select(to => new NormalMove(pos, to));
        }

    }
}
