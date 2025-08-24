namespace Capstone.Models.Map
{
    public class MapTile
    {
        public TileType Type { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public bool IsVisible { get; set; } = true;
        
        public MapTile(int x, int y, TileType type)
        {
            X = x;
            Y = y;
            Type = type;
        }
    }
}
