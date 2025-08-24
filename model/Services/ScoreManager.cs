using System;
using Capstone.Models.Map;

namespace Capstone.Models.Services
{
    public class ScoreManager : IScoreManager
    {
        private readonly IMapData _mapData;
        private int _currentScore;

        public int CurrentScore 
        {
            get => _currentScore;
            private set
            {
                if (_currentScore != value)
                {
                    _currentScore = value;
                    ScoreChanged?.Invoke(_currentScore);
                }
            }
        }

        public event Action<int>? ScoreChanged;
        public event Action? PowerPelletEaten;
        public event Action? VictoryAchieved;

        // Constructor del gestor de puntuacion
        public ScoreManager(IMapData mapData)
        {
            _mapData = mapData ?? throw new ArgumentNullException(nameof(mapData));
        }

        // Agrego puntos al score actual
        public void AddPoints(int points)
        {
            CurrentScore += points;
        }

        // Reseteo el score a cero
        public void ResetScore()
        {
            CurrentScore = 0;
        }

        public bool CheckDotCollision(double playerX, double playerY, double playerSize)
        {
            int tileX = (int)((playerX + playerSize / 2) / _mapData.TileSize);
            int tileY = (int)((playerY + playerSize / 2) / _mapData.TileSize);

            if (!_mapData.IsValidPosition(tileX, tileY))
                return false;

            var tile = _mapData.GetTile(tileX, tileY);
            
            if (!tile.IsVisible)
                return false;

            bool hasCollision = tile.Type switch
            {
                TileType.Dot => true,
                TileType.PowerPellet => true,
                TileType.Cherry => true,
                _ => false
            };

            if (hasCollision)
            {
                _mapData.SetTileVisibility(tileX, tileY, false);
                
                int points = tile.Type switch
                {
                    TileType.Dot => 10,
                    TileType.PowerPellet => 50,
                    TileType.Cherry => 100,
                    _ => 0
                };

                AddPoints(points);
                
                // Disparar evento si se comio una power pellet
                if (tile.Type == TileType.PowerPellet)
                {
                    PowerPelletEaten?.Invoke();
                }
                
                // Verificar condición de victoria después de comer cualquier elemento
                CheckVictoryCondition();
                
                return true;
            }

            return false;
        }

        public bool CheckVictoryCondition()
        {
            // Contar cuántos dots y power pellets quedan en el mapa
            int remainingCollectibles = 0;
            
            for (int y = 0; y < _mapData.Height; y++)
            {
                for (int x = 0; x < _mapData.Width; x++)
                {
                    if (_mapData.IsValidPosition(x, y))
                    {
                        var tile = _mapData.GetTile(x, y);
                        if (tile.IsVisible && (tile.Type == TileType.Dot || tile.Type == TileType.PowerPellet))
                        {
                            remainingCollectibles++;
                        }
                    }
                }
            }
            
            // Si no quedan elementos coleccionables, el jugador ganó
            if (remainingCollectibles == 0)
            {
                VictoryAchieved?.Invoke();
                return true;
            }
            
            return false;
        }
    }
}
