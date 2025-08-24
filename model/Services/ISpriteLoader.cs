using Avalonia.Media.Imaging;

namespace Capstone.Models.Services
{
    public interface ISpriteLoader
    {
        Bitmap? LoadSprite(string spriteName);
    }
}
