using System;
using System.Collections.Generic;

namespace Capstone.Models.Map
{
    public class MapData : IMapData
    {
        private readonly MapTile[,] _tiles;
        
        public int Width { get; private set; }
        public int Height { get; private set; }
        public int TileSize { get; private set; } = 22;
        public MapTile[,] Tiles => _tiles;

        // Mapa
        private readonly string[] _mapLayout = {
/*Filas→ */ "#############",  // Columnas ▽
            "#...........#",
            "#.###.#.###.#",
            "#OC#..C....O#",
            "#.###.#.###.#",
            "#.....#.....#",
            "###.#####.###",
            "#...........#",
            "#.#########.#",
            "#.... # ....#",
            "#.###.#.###.#",
            "#...........#",
            "###.#####.###",
            "#.....C.....#",
            "###.#####.# #",
            "#...#.C.#.#.#",
            "#.....#.....#",
            "#.#########.#",
            "#O.........O#",
            "#.#.#.#.#.#.#",
            "#.##  #  ##.#",
            "#.....C.....#",
            "#############",
        };

        public MapData()
        {
            Width = _mapLayout[0].Length;
            Height = _mapLayout.Length;
            _tiles = new MapTile[Width, Height];
            LoadMapFromText();
        }

        private void LoadMapFromText()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    char mapChar = x < _mapLayout[y].Length ? _mapLayout[y][x] : ' ';
                    
                    var tileType = mapChar switch
                    {
                        '#' => TileType.Wall,
                        '.' => TileType.Dot,
                        'O' => TileType.PowerPellet,
                        'C' => TileType.Cherry,
                        _ => TileType.Empty
                    };

                    _tiles[x, y] = new MapTile(x, y, tileType);
                }
            }

            Console.WriteLine($"Mapa cargado: {Width}x{Height}");
        }

        public MapTile GetTile(int x, int y)
        {
            if (!IsValidPosition(x, y))
                throw new ArgumentOutOfRangeException($"Posicion invalida: ({x}, {y})");
            
            return _tiles[x, y];
        }

        public bool IsValidPosition(int x, int y)
        {
            return x >= 0 && x < Width && y >= 0 && y < Height;
        }

        public IEnumerable<MapTile> GetTilesOfType(TileType type)
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    if (_tiles[x, y].Type == type)
                    {
                        yield return _tiles[x, y];
                    }
                }
            }
        }

        public void SetTileVisibility(int x, int y, bool visible)
        {
            if (IsValidPosition(x, y))
            {
                _tiles[x, y].IsVisible = visible;
            }
        }

        public void ResetMap()
        {
            // Recargar el mapa desde el texto original para restaurar todos los dots y power pellets
            LoadMapFromText();
        }
    }
}
