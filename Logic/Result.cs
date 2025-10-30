using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class Result
    {
        public Player Player { get; }
        public EndReason EndReason { get; }
        public Result(Player player, EndReason endReason)
        {
            Player = player;
            EndReason = endReason;
        }
        public static Result win(Player winner)
        {
            return new Result(winner, EndReason.Checkmate);
        }
        public static Result Draw(EndReason reason)
        {
            return new Result(Player.None, reason);
        }
    }
}
