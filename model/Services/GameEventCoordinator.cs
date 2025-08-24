using System;
using Avalonia.Threading;

namespace Capstone.Models.Services
{
    public class GameEventCoordinator : IGameEventCoordinator
    {
        private IScoreManager? _scoreManager;
        private ILifeManager? _lifeManager;
        private IGhostManager? _ghostManager;
        private DispatcherTimer? _scaredTimer;

        public event Action<int>? ScoreUpdated;
        public event Action<int>? LivesUpdated;
        public event Action? GameOverOccurred;
        public event Action? MapElementsChanged;
        public event Action? GhostCollisionOccurred;

        // Coordinador de eventos
        public void Initialize(IScoreManager scoreManager, ILifeManager lifeManager, IGhostManager ghostManager)
        {
            _scoreManager = scoreManager ?? throw new ArgumentNullException(nameof(scoreManager));
            _lifeManager = lifeManager ?? throw new ArgumentNullException(nameof(lifeManager));
            _ghostManager = ghostManager ?? throw new ArgumentNullException(nameof(ghostManager));

            _scoreManager.ScoreChanged += OnScoreChanged;
            _scoreManager.PowerPelletEaten += OnPowerPelletEaten;
            _lifeManager.LivesChanged += OnLivesChanged;
            _lifeManager.GameOver += OnGameOver;
            _ghostManager.GhostPlayerCollision += OnGhostPlayerCollision;
            _ghostManager.ScaredGhostEaten += OnScaredGhostEaten;
        }

        // Manejo de movimiento del jugador
        public void HandlePlayerMovement(Entities.Player player)
        {
            if (_scoreManager == null) return;

            if (_scoreManager.CheckDotCollision(player.X, player.Y, player.Size))
            {
                MapElementsChanged?.Invoke();
            }

            if (_ghostManager?.CheckGhostPlayerCollision(player) == true)
            {
                GhostCollisionOccurred?.Invoke();
            }
        }

        // Disparar eventos
        public void TriggerPlayerHit()
        {
            Console.WriteLine("Jugador golpeado");
            
            // Disparar evento de colision
            GhostCollisionOccurred?.Invoke();
            
            _lifeManager?.LoseLife();
            
            if (_lifeManager?.IsGameOver == true)
            {
                TriggerGameOver();
            }
        }

        // Disparo de actualizacion de score
        public void TriggerScoreUpdate(int newScore)
        {
            ScoreUpdated?.Invoke(newScore);
        }

        public void TriggerLivesUpdate(int newLives)
        {
            LivesUpdated?.Invoke(newLives);
        }

        // Disparo de game over
        public void TriggerGameOver()
        {
            Console.WriteLine("GAME OVER!");
            _ghostManager?.StopGhostMovement();
            GameOverOccurred?.Invoke();
        }

        public void HandleGhostPlayerCollision(Models.Entities.Ghost ghost, Entities.Player player)
        {
            Console.WriteLine($"Colision con fantasma {ghost.Color}!");
            _lifeManager?.LoseLife();
            
            if (_lifeManager?.IsGameOver == false)
            //Posicion de reset | collision fantasma
            {
                player.X = 6 * 22; 
                player.Y = 1 * 22;
                player.CurrentDirection = Entities.Direction.None;
                player.IsMoving = false;
            }
        }

        private void OnScoreChanged(int newScore)
        {
            ScoreUpdated?.Invoke(newScore);
        }

        private void OnLivesChanged(int newLives)
        {
            LivesUpdated?.Invoke(newLives);
        }

        private void OnGameOver()
        {
            Console.WriteLine("GAME OVER!");
            _ghostManager?.StopGhostMovement();
            GameOverOccurred?.Invoke();
        }

        private void OnGhostPlayerCollision(Models.Entities.Ghost ghost, Entities.Player player)
        {
            HandleGhostPlayerCollision(ghost, player);
        }

        private void OnPowerPelletEaten()
        {
            Console.WriteLine("Fantasmas asustados");
            _ghostManager?.SetGhostsScared(true);
            
            // Detener timer anterior si existe
            _scaredTimer?.Stop();
            
            _scaredTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromSeconds(6)
            };
            
            _scaredTimer.Tick += (sender, e) =>
            {
                Console.WriteLine("Ghost normalidad");
                _ghostManager?.SetGhostsScared(false);
                _scaredTimer?.Stop();
            };
            
            _scaredTimer.Start();
        }

        private void OnScaredGhostEaten(Models.Entities.Ghost ghost, Entities.Player player)
        {
            Console.WriteLine($"Fantasma {ghost.Color} comido +200 puntos");
            _scoreManager?.AddPoints(200); // Puntos extra por comer fantasma
        }
    }
}
