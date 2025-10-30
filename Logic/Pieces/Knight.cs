using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Knight : Piece
    {
        public override PieceType Type => PieceType.Knight;

        public override Player Color { get; }
        public override bool hasMoved { get ; set ; }

        public  Knight(Player color)
        {
            Color = color;
        }
        public override Piece Copy()
        {
            Knight copy = new Knight(Color);
            copy.hasMoved = hasMoved;
            return copy;
        }
        private static IEnumerable<Position> PotentialToPositions(Position from)
        {
            foreach(Direction vDir in new Direction[] {Direction.North, Direction.South })
            {
                foreach(Direction hDir in new Direction[] { Direction.West, Direction.East })
                {
                    yield return from + 2* vDir+hDir;
                    yield return from + 2* hDir+vDir;
                }
            }
        }
        private IEnumerable<Position> MovePositions(Position from, Board board)
        {
            return PotentialToPositions(from).Where(pos => Board.isInside(pos) && (board.isEmpty(pos) || board[pos].Color != Color));
        }
        public override IEnumerable<IMove> GetMoves(Position pos, Board board)
        {
            return MovePositions(pos, board).Select(to=> new NormalMove(pos, to));
        }
    }
}
