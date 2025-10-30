using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class NormalMove : IMove
    {
        public override MoveType Type => MoveType.Normal;

        public override Position PositionA { get; }

        public override Position PositionB { get; }
        public  NormalMove(Position positionA, Position positionB)
        {
            PositionA = positionA;
            PositionB = positionB;
        }

        public override void Execute(Board board)
        {
            Piece piece = board[PositionA];
            board[PositionB] = piece;
            board[PositionA] = null;
            piece.hasMoved = true;
        }
    }
}
