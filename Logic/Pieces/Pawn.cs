using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Pawn : Piece
    {
        public override PieceType Type => PieceType.Pawn;
        private readonly Direction direction;
        public override Player Color { get; }
        public Pawn(Player color) { 
            Color = color;
            if(color == Player.White)
            {
                direction = Direction.North;
            }
            else
            {
                direction = Direction.South;
            }
        }
        public override bool hasMoved { get ; set ; } = false;

        public override Piece Copy()
        {
            Pawn copy = new Pawn(Color);
            copy.hasMoved = hasMoved;
            return copy;
        }
        private static bool CanMoveTo(Position p, Board board) { 
            return Board.isInside(p) && board.isEmpty(p);
        }
        private bool CanCaptureAt(Position p, Board board) {
            if (!Board.isInside(p) || board.isEmpty(p)) { 
                return false;
            }
            return board[p].Color != Color;
        }
        private static IEnumerable<IMove> PromotionMoves(Position from, Position To)
        {
            yield return new Promotion(To, from, PieceType.Knight);
            yield return new Promotion(To, from, PieceType.Bishop);
            yield return new Promotion(To, from, PieceType.Rook);
            yield return new Promotion(To, from, PieceType.Queen);

        }
        private IEnumerable<IMove> ForwardMoves(Position p, Board b)
        {
            Position oneMovePos = p + direction;
            if (CanMoveTo(oneMovePos, b))
            {

                    yield return new NormalMove(p, oneMovePos);

                
                Position twoMovePos = oneMovePos + direction;
                if (!hasMoved && CanMoveTo(twoMovePos, b))
                {
                    yield return new NormalMove(p, twoMovePos);
                }
            }
            
        }
        private IEnumerable<IMove> DiagonalMoves(Position p, Board b)
        {
            foreach(Direction dir in new Direction[] { Direction.East, Direction.West })
            {
                Position to = p+ direction+dir;
                if (CanCaptureAt(to, b)) {

                        yield return new NormalMove(p, to);

                }
            }
        }
        public override IEnumerable<IMove> GetMoves(Position pos, Board board)
        {
            return ForwardMoves(pos, board).Concat(DiagonalMoves(pos,board));
        }
        public override bool CanCaptureOpponentKing(Position pos, Board board)
        {
            return DiagonalMoves(pos, board).Any(Move =>
            {
                Piece piece = board[Move.PositionB];
                return piece != null && piece.Type == PieceType.King;
            });
        }
    }
}
