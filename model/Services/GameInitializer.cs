using System;
using Capstone.Models.Entities;
using Capstone.Models.Map;

namespace Capstone.Models.Services
{
    public class GameInitializer : IGameInitializer
    {
        // Jugador principal
        public Player InitializePlayer(ISpriteLoader spriteLoader, IAnimationController animationController)
        {
            // Posicion 
            double startX = 6 * 22;
            double startY = 1 * 22;
            
            return new Player(spriteLoader, animationController, startX, startY);
        }

        public void InitializeGhosts(IGhostManager ghostManager, ISpriteLoader spriteLoader, IMapData mapData, ICollisionDetector collisionDetector)
        {
            ghostManager.CreateGhosts(spriteLoader, mapData);
            ghostManager.StartGhostMovement(collisionDetector);
        }

        // Estado general del juego
        public void InitializeGame(ILifeManager lifeManager)
        {
            Console.WriteLine("funciona");
        }
    }
}
