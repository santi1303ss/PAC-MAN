using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Controls.Shapes;
using Avalonia.Media;
using Capstone.Models.Map;
using Capstone.Models.Services;

namespace Capstone.Models.Rendering
{
    public class MapRenderer : IMapRenderer
    {
        private readonly IMapData _mapData;
        private readonly ISpriteLoader _spriteLoader;

        public MapRenderer(IMapData mapData, ISpriteLoader spriteLoader)
        {
            _mapData = mapData ?? throw new ArgumentNullException(nameof(mapData));
            _spriteLoader = spriteLoader ?? throw new ArgumentNullException(nameof(spriteLoader));
        }

        public List<Rectangle> RenderWalls()
        {
            var walls = new List<Rectangle>();

            foreach (var tile in _mapData.GetTilesOfType(TileType.Wall))
            {
                var wall = new Rectangle
                {
                    Width = _mapData.TileSize,
                    Height = _mapData.TileSize,
                    Fill = Brushes.Blue
                };
                
                Canvas.SetLeft(wall, tile.X * _mapData.TileSize);
                Canvas.SetTop(wall, tile.Y * _mapData.TileSize);
                walls.Add(wall);
            }

            return walls;
        }

        public List<Ellipse> RenderDots()
        {
            var dots = new List<Ellipse>();

            foreach (var tile in _mapData.GetTilesOfType(TileType.Dot))
            {
                if (!tile.IsVisible) continue;

                const int dotSize = 4;
                var dot = new Ellipse
                {
                    Width = dotSize,
                    Height = dotSize,
                    Fill = Brushes.Yellow
                };

                Canvas.SetLeft(dot, tile.X * _mapData.TileSize + (_mapData.TileSize - dotSize) / 2);
                Canvas.SetTop(dot, tile.Y * _mapData.TileSize + (_mapData.TileSize - dotSize) / 2);
                dots.Add(dot);
            }

            return dots;
        }

        public List<Avalonia.Controls.Image> RenderCherries()
        {
            var cherries = new List<Avalonia.Controls.Image>();
            var cherrySprite = _spriteLoader.LoadSprite("cherry");

            if (cherrySprite == null) return cherries;

            foreach (var tile in _mapData.GetTilesOfType(TileType.Cherry))
            {
                if (!tile.IsVisible) continue;

                const int cherrySize = 18;
                var cherry = new Avalonia.Controls.Image
                {
                    Source = cherrySprite,
                    Width = cherrySize,
                    Height = cherrySize
                };

                Canvas.SetLeft(cherry, tile.X * _mapData.TileSize + (_mapData.TileSize - cherrySize) / 2);
                Canvas.SetTop(cherry, tile.Y * _mapData.TileSize + (_mapData.TileSize - cherrySize) / 2);
                cherries.Add(cherry);
            }

            return cherries;
        }

        public List<Avalonia.Controls.Image> RenderPowerFoods()
        {
            var powerFoods = new List<Avalonia.Controls.Image>();
            var powerFoodSprite = _spriteLoader.LoadSprite("power-food");

            if (powerFoodSprite == null) return powerFoods;

            foreach (var tile in _mapData.GetTilesOfType(TileType.PowerPellet))
            {
                if (!tile.IsVisible) continue;

                const int powerFoodSize = 16;
                var powerFood = new Avalonia.Controls.Image
                {
                    Source = powerFoodSprite,
                    Width = powerFoodSize,
                    Height = powerFoodSize
                };

                Canvas.SetLeft(powerFood, tile.X * _mapData.TileSize + (_mapData.TileSize - powerFoodSize) / 2);
                Canvas.SetTop(powerFood, tile.Y * _mapData.TileSize + (_mapData.TileSize - powerFoodSize) / 2);
                powerFoods.Add(powerFood);
            }

            return powerFoods;
        }
    }
}
