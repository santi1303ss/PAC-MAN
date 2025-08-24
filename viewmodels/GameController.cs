using System;
using Avalonia.Threading;
using Capstone.Models.Entities;
using Capstone.Models.Services;

namespace Capstone.ViewModels
{
    public interface IGameController
    {
        event Action? GameUpdate;
        event Action? GameOver;
        
        void StartGame(Player? player, IGameEventCoordinator gameEventCoordinator, IPlayerMovementController playerMovementController, IGhostManager ghostManager);
        void StopGame();
        bool IsRunning { get; }
    }

    public class GameController : IGameController
    {
        private DispatcherTimer? _gameUpdateTimer;
        private Player? _player;
        private IGameEventCoordinator? _gameEventCoordinator;
        private IPlayerMovementController? _playerMovementController;
        private IGhostManager? _ghostManager;
        private bool _isRunning;

        public event Action? GameUpdate;
        public event Action? GameOver;
        public bool IsRunning => _isRunning;

        public void StartGame(Player? player, IGameEventCoordinator gameEventCoordinator, IPlayerMovementController playerMovementController, IGhostManager ghostManager)
        {
            _player = player;
            _gameEventCoordinator = gameEventCoordinator;
            _playerMovementController = playerMovementController;
            _ghostManager = ghostManager;
            
            if (_gameUpdateTimer != null)
            {
                _gameUpdateTimer.Stop();
            }
            
            StartGameUpdateTimer();
            _isRunning = true;
        }

        public void StopGame()
        {
            _gameUpdateTimer?.Stop();
            _gameUpdateTimer = null;
            _isRunning = false;
        }

        private void StartGameUpdateTimer()
        {
            _gameUpdateTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(33) // 30 FPS
            };

            _gameUpdateTimer.Tick += OnGameUpdate;
            _gameUpdateTimer.Start();
        }

        private void OnGameUpdate(object? sender, EventArgs e)
        {
            // Actualizar movimiento del jugador
            _playerMovementController?.UpdatePlayer();
            
            // Actualizar movimiento de fantasmas
            _ghostManager?.UpdateGhosts();
            
            // Manejar logica de colisiones y eventos
            if (_player != null && _gameEventCoordinator != null)
            {
                _gameEventCoordinator.HandlePlayerMovement(_player);
            }
            
            GameUpdate?.Invoke();
        }
    }
}
