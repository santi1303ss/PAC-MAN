using System;
using Capstone.Models.Entities;
using Capstone.Models.Map;

namespace Capstone.Models.Services
{
    public class CollisionDetector : ICollisionDetector
    {
        private readonly IMapData _mapData;

        public CollisionDetector(IMapData mapData)
        {
            _mapData = mapData ?? throw new ArgumentNullException(nameof(mapData));
        }

        // Se puede mover?
        public bool CanMove(IGameEntity entity, double newX, double newY)
        {
            // 4 posiciones de verificacion
            return IsWalkable(newX, newY) &&
                   IsWalkable(newX + entity.Size, newY) &&
                   IsWalkable(newX, newY + entity.Size) &&
                   IsWalkable(newX + entity.Size, newY + entity.Size);
        }

        // La posicion es caminable?
        public bool IsWalkable(double x, double y)
        {
            int tileX = (int)(x / _mapData.TileSize);
            int tileY = (int)(y / _mapData.TileSize);

            if (!_mapData.IsValidPosition(tileX, tileY))
                return false;

            var tile = _mapData.GetTile(tileX, tileY);
            return tile.Type != TileType.Wall;
        }

        public bool CheckCollision(IGameEntity entity1, IGameEntity entity2)
        {
            if (!entity1.IsActive || !entity2.IsActive)
                return false;

            // Detectar colision usando Axis-Aligned Bounding Box
            return entity1.X < entity2.X + entity2.Size &&
                   entity1.X + entity1.Size > entity2.X &&
                   entity1.Y < entity2.Y + entity2.Size &&
                   entity1.Y + entity1.Size > entity2.Y;
        }

        // Colicionaria con pared
        public bool WouldCollideWithWall(IGameEntity entity, Direction direction, IMapData mapData)
        {
            double newX = entity.X;
            double newY = entity.Y;
            const double moveStep = 4.0;

            switch (direction)
            {
                case Direction.Up:
                    newY -= moveStep;
                    break;
                case Direction.Down:
                    newY += moveStep;
                    break;
                case Direction.Left:
                    newX -= moveStep;
                    break;
                case Direction.Right:
                    newX += moveStep;
                    break;
            }

            return !IsWalkable(newX, newY);
        }

        public bool CheckEntityCollision(IGameEntity entity1, IGameEntity entity2)
        {
            return CheckCollision(entity1, entity2);
        }
    }
}
