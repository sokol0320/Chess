using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public abstract class IMove
    {
        public abstract MoveType Type { get; }
        public abstract Position PositionA { get; }
        public abstract Position PositionB { get; }
        public abstract void Execute(Board board);
        public virtual bool IsLegal(Board board)
        {
            Player player = board[PositionA].Color;
            Board boardCopy = board.Copy();
            Execute(boardCopy);
            return !boardCopy.isInCheck(player);
        }
    }
}
