using System.Windows.Media;
using System.Windows.Media.Imaging;
using Logic;

namespace Chesses
{
    public class Images
    {
        private static readonly Dictionary<PieceType, ImageSource> WhiteSources = new Dictionary<PieceType, ImageSource>() {
            { PieceType.Pawn, LoadImage("assets/PawnW.png")},
            { PieceType.Bishop, LoadImage("assets/BishopW.png")},
            { PieceType.King, LoadImage("assets/KingW.png")},
            { PieceType.Queen, LoadImage("assets/QueenW.png")},
            { PieceType.Knight, LoadImage("assets/KnightW.png")},
            { PieceType.Rook, LoadImage("assets/RookW.png")}
        };
        private static readonly Dictionary<PieceType, ImageSource> BlackSources = new Dictionary<PieceType, ImageSource>() {
            { PieceType.Pawn, LoadImage("assets/PawnB.png")},
            { PieceType.Bishop, LoadImage("assets/BishopB.png")},
            { PieceType.King, LoadImage("assets/KingB.png")},
            { PieceType.Queen, LoadImage("assets/QueenB.png")},
            { PieceType.Knight, LoadImage("assets/KnightB.png")},
            { PieceType.Rook, LoadImage("assets/RookB.png")}
        };
        private static ImageSource LoadImage(string path)
        {
            return new BitmapImage(new Uri(path, UriKind.Relative));
        }
        public static ImageSource GetImage(Player color, PieceType type)
        {
            switch (color)
            {
                case Player.White:
                    return WhiteSources[type];
                case Player.Black:
                    return BlackSources[type];
                default:
                    return null;
            }
        }
        public static ImageSource GetImage(Piece piece)
        {
            if(piece == null)
            {
                return null;
            }
            return GetImage(piece.Color, piece.Type);
        }
    }
}
