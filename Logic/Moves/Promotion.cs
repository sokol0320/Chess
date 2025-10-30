using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Promotion : IMove
    {
        public override MoveType Type => MoveType.PawnProm;

        public override Position PositionA {get;}

        public override Position PositionB { get; }
        private readonly PieceType NewPieceType;
        public Promotion(Position positionA, Position positionB, PieceType pieceType)
        {
            PositionA = positionA;
            PositionB = positionB;
            this.NewPieceType = pieceType;
        }
        private Piece CreatePromotionPiece(Player color)
        {
            switch (NewPieceType)
            {
                case PieceType.Queen: return new Queen(color);
                case PieceType.Bishop: return new Bishop(color);
                case PieceType.Knight: return new Knight(color);
                case PieceType.Rook: return new Rook(color);
                default: return new Queen(color);
            }
        }
        public override void Execute(Board board)
        {
            Piece pawn = board[PositionA];
            board[PositionA] = null;
            Piece prom = CreatePromotionPiece(board[PositionA].Color);
            prom.hasMoved = true;
            board[PositionB] = prom;
        }
    }
}
