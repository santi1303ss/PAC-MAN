using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Threading;
using Capstone.Models.Entities;
using Capstone.Models.Map;
using GhostEntity = Capstone.Models.Entities.Ghost;
using Capstone.Models.Services.Ghost;

namespace Capstone.Models.Services
{
    public interface IGhostManager
    {
        IReadOnlyList<GhostEntity> Ghosts { get; }
        event Action<GhostEntity, Entities.Player>? GhostPlayerCollision;
        event Action<GhostEntity, Entities.Player>? ScaredGhostEaten;
        
        void CreateGhosts(ISpriteLoader spriteLoader, IMapData mapData);
        void StartGhostMovement(ICollisionDetector collisionDetector);
        void StopGhostMovement();
        void UpdateGhosts(); // Nuevo metodo para update manual
        void SetGhostsScared(bool scared);
        bool CheckGhostPlayerCollision(Entities.Player player);
        void ResetGhostPosition(GhostEntity ghost);
        void ResetGhosts(); // Reiniciar todos los fantasmas
    }

    public class GhostManager : IGhostManager
    {
        private readonly List<GhostEntity> _ghosts = new();
        private readonly IGhostAI _ghostAI;
        private readonly IGhostMovement _ghostMovement;
        private readonly IGhostCollision _ghostCollision;

        public IReadOnlyList<GhostEntity> Ghosts => _ghosts.AsReadOnly();
        public event Action<GhostEntity, Entities.Player>? GhostPlayerCollision;
        public event Action<GhostEntity, Entities.Player>? ScaredGhostEaten;

        public GhostManager(IGhostAI ghostAI, IGhostMovement ghostMovement, IGhostCollision ghostCollision)
        {
            _ghostAI = ghostAI;
            _ghostMovement = ghostMovement;
            _ghostCollision = ghostCollision;
        }

        // Crear fantasmas
        public void CreateGhosts(ISpriteLoader spriteLoader, IMapData mapData)
        {
            _ghosts.Clear();

            var ghostPositions = new[]
            {
                (Color: GhostColor.Red, X: 5 * 22, Y: 9 * 22),
                (Color: GhostColor.Blue, X: 5 * 22, Y: 20 * 22),
                (Color: GhostColor.Pink, X: 7 * 22, Y: 20 * 22),
                (Color: GhostColor.Orange, X: 7 * 22, Y: 9 * 22)
            };

            foreach (var (color, x, y) in ghostPositions)
            {
                _ghosts.Add(new GhostEntity(spriteLoader, color, x, y));
            }

            _ghostCollision.InitializeGhosts(_ghosts);
        }

        // Iniciar movimiento
        public void StartGhostMovement(ICollisionDetector collisionDetector)
        {
            _ghostMovement.Initialize(collisionDetector);
            _ghostCollision.SetCollisionDetector(collisionDetector);
        }

        // Detener movimiento
        public void StopGhostMovement()
        {
            foreach (var ghost in _ghosts)
            {
                ghost.IsActive = false;
            }
        }

        public void UpdateGhosts()
        {
            foreach (var ghost in _ghosts.Where(g => g.IsActive))
            {
                ghost.Update();
                _ghostAI.UpdateAI(ghost);
                _ghostMovement.UpdateGhost(ghost);
            }
        }

        // Cambiar estado de miedo
        public void SetGhostsScared(bool scared)
        {
            foreach (var ghost in _ghosts)
            {
                ghost.State = scared ? GhostState.Scared : GhostState.Normal;
            }
        }

        // Verificar colisiones
        public bool CheckGhostPlayerCollision(Entities.Player player)
        {
            foreach (var ghost in _ghosts.Where(g => g.IsActive))
            {
                if (_ghostCollision.CheckCollision(ghost, player))
                {
                    if (ghost.State == GhostState.Scared)
                    {
                        ScaredGhostEaten?.Invoke(ghost, player);
                        ResetGhostPosition(ghost);
                        ghost.State = GhostState.Normal;
                    }
                    else
                    {
                        GhostPlayerCollision?.Invoke(ghost, player);
                    }
                    return true;
                }
            }
            return false;
        }

        // Resetear posicion
        public void ResetGhostPosition(GhostEntity ghost)
        {
            _ghostCollision.ResetGhostPosition(ghost);
        }

        // Reiniciar todos los fantasmas a su estado inicial
        public void ResetGhosts()
        {
            foreach (var ghost in _ghosts)
            {
                // Resetear posición a la inicial
                ResetGhostPosition(ghost);
                
                // Resetear estado (no asustados)
                ghost.State = GhostState.Normal;
                ghost.IsActive = true;
                ghost.CurrentDirection = Direction.None;
            }
        }
    }
}
