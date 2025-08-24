using System.Collections.Generic;

namespace Capstone.Models.Map
{
    public interface IMapData
    {
        int Width { get; }
        int Height { get; }
        int TileSize { get; }
        MapTile[,] Tiles { get; }
        
        MapTile GetTile(int x, int y);
        bool IsValidPosition(int x, int y);
        IEnumerable<MapTile> GetTilesOfType(TileType type);
        void SetTileVisibility(int x, int y, bool visible);
        void ResetMap(); // Reiniciar mapa a estado inicial
    }
}
