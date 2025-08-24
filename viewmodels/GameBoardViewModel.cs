using System;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Avalonia.Controls.Shapes;
using Capstone.Models.Entities;
using Capstone.Models.Services;
using Capstone.Models.Rendering;

namespace Capstone.ViewModels
{
    public class GameBoardViewModel : INotifyPropertyChanged
    {
        private readonly IMapRenderer _mapRenderer;
        private readonly IPlayerMovementController _playerMovementController;
        private readonly IGameEventCoordinator _gameEventCoordinator;
        private readonly IGameInitializer _gameInitializer;
        private readonly IGhostManager _ghostManager;
        
        private readonly IGameController _gameController;
        private readonly IGameStateManager _gameStateManager;
        private readonly IGameInitializationService _gameInitializationService;
        private readonly IScoreManager _scoreManager;

        public ICommand GoHomeCommand { get; }
        public event Action? GoHomeRequested;
        public event Action? GameStateChanged;

        private bool _isGameOverVisible;
        public bool IsGameOverVisible
        {
            get => _isGameOverVisible;
            private set
            {
                if (_isGameOverVisible != value)
                {
                    _isGameOverVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isVictory;
        public bool IsVictory
        {
            get => _isVictory;
            private set
            {
                if (_isVictory != value)
                {
                    _isVictory = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isGameOver;
        public bool IsGameOver
        {
            get => _isGameOver;
            private set
            {
                if (_isGameOver != value)
                {
                    _isGameOver = value;
                    OnPropertyChanged();
                }
            }
        }

        public ICommand PlayAgainCommand { get; }
        public ICommand GoToMenuCommand { get; }

        private Player? _player;
        public Player? Player
        {
            get => _player;
            private set
            {
                if (_player != value)
                {
                    _player = value;
                    OnPropertyChanged();
                }
            }
        }

        // Delegamos las propiedades al GameStateManager
        public int Score
        {
            get => _gameStateManager.Score;
        }

        public int Lives
        {
            get => _gameStateManager.Lives;
        }

        public ObservableCollection<int> LivesCollection
        {
            get => _gameStateManager.LivesCollection;
        }

        public List<Rectangle> WallElements
        {
            get => _gameStateManager.WallElements;
        }

        public List<Ellipse> DotElements
        {
            get => _gameStateManager.DotElements;
        }

        public List<Avalonia.Controls.Image> CherryElements
        {
            get => _gameStateManager.CherryElements;
        }

        public List<Avalonia.Controls.Image> PowerFoodElements
        {
            get => _gameStateManager.PowerFoodElements;
        }

        public List<Ghost> Ghosts
        {
            get => _gameStateManager.Ghosts;
        }

        public GameBoardViewModel(
            IMapRenderer mapRenderer,
            IPlayerMovementController playerMovementController,
            IGameEventCoordinator gameEventCoordinator,
            IGameInitializer gameInitializer,
            IGhostManager ghostManager,
            IGameController gameController,
            IGameStateManager gameStateManager,
            IGameInitializationService gameInitializationService,
            IScoreManager scoreManager)
        {
            _mapRenderer = mapRenderer ?? throw new ArgumentNullException(nameof(mapRenderer));
            _playerMovementController = playerMovementController ?? throw new ArgumentNullException(nameof(playerMovementController));
            _gameEventCoordinator = gameEventCoordinator ?? throw new ArgumentNullException(nameof(gameEventCoordinator));
            _gameInitializer = gameInitializer ?? throw new ArgumentNullException(nameof(gameInitializer));
            _ghostManager = ghostManager ?? throw new ArgumentNullException(nameof(ghostManager));

            // Usar las dependencias inyectadas en lugar del ServiceContainer
            _gameController = gameController ?? throw new ArgumentNullException(nameof(gameController));
            _gameStateManager = gameStateManager ?? throw new ArgumentNullException(nameof(gameStateManager));
            _gameInitializationService = gameInitializationService ?? throw new ArgumentNullException(nameof(gameInitializationService));
            _scoreManager = scoreManager ?? throw new ArgumentNullException(nameof(scoreManager));

            GoHomeCommand = new RelayCommand(GoHome);
            PlayAgainCommand = new RelayCommand(PlayAgain);
            GoToMenuCommand = new RelayCommand(GoToMenu);

            // Inicializar propiedades de estado
            IsGameOverVisible = false;
            IsVictory = false;
            IsGameOver = false;

            InitializeGame();
        }

        private void GoHome()
        {
            StopGame();
            GoHomeRequested?.Invoke();
        }

        private void PlayAgain()
        {
            if (Player == null) return;
            
            // Reiniciar el juego manteniendo el score en caso de victoria
            bool preserveScore = IsVictory;
            
            StopGame();
            _gameInitializationService.RestartGame(Player, _ghostManager, preserveScore);
            
            // Ocultar Game Over y reiniciar el juego
            IsGameOverVisible = false;
            IsVictory = false;
            IsGameOver = false;
            
            // Reiniciar el controlador del juego
            _gameController.StartGame(Player, _gameEventCoordinator, _playerMovementController, _ghostManager);
            
            // Actualizar elementos visuales
            UpdateMapElements();
            UpdateGhostsCollection();
        }

        private void GoToMenu()
        {
            StopGame();
            GoHomeRequested?.Invoke();
        }

        private void StopGame()
        {
            _gameController.StopGame();
            _playerMovementController.StopMovement();
        }

        public void MovePlayer(string direction)
        {
            if (Player == null) return;

            var dir = direction.ToLower() switch
            {
                "up" => Direction.Up,
                "down" => Direction.Down,
                "left" => Direction.Left,
                "right" => Direction.Right,
                _ => Direction.None
            };

            if (dir != Direction.None)
            {
                _playerMovementController.StartMovement(Player, dir);
            }
        }

        private void InitializeGame()
        {
            // Configurar el GameStateManager
            _gameStateManager.Initialize(_gameEventCoordinator);

            // Suscribirse a eventos del GameStateManager
            _gameStateManager.ScoreChanged += OnScoreChanged;
            _gameStateManager.LivesChanged += OnLivesChanged;
            _gameStateManager.MapElementsChanged += OnMapElementsChanged;

            // Inicializar el jugador usando el servicio de inicialización
            Player = _gameInitializationService.InitializePlayer(_gameInitializer);

            // Inicializar fantasmas usando el servicio de inicialización
            _gameInitializationService.InitializeGhosts(_gameInitializer, _ghostManager);

            // Inicializar sistemas del juego usando el servicio de inicialización
            _gameInitializationService.InitializeGameSystems(_gameInitializer);

            // Inicializar coordinador de eventos usando el servicio de inicialización
            _gameInitializationService.InitializeEventCoordinator(_gameEventCoordinator, _ghostManager);

            // Suscribirse a eventos de juego
            _gameEventCoordinator.GameOverOccurred += OnGameOver;
            _scoreManager.VictoryAchieved += OnVictoryAchieved;

            // Actualizar elementos visuales iniciales
            UpdateMapElements();
            UpdateGhostsCollection();

            // Configurar y iniciar el controlador del juego
            _gameController.GameUpdate += OnGameUpdate;
            _gameController.GameOver += OnGameOver;
            _gameController.StartGame(Player, _gameEventCoordinator, _playerMovementController, _ghostManager);
        }

        private void OnGameUpdate()
        {
            // Actualizar elementos visuales
            UpdateMapElements();
            UpdateGhostsCollection();
            
            GameStateChanged?.Invoke();
        }

        public void UpdateMapElements()
        {
            _gameStateManager.UpdateMapElements(_mapRenderer);
            // Notificar cambios en las propiedades que ahora son read-only
            OnPropertyChanged(nameof(WallElements));
            OnPropertyChanged(nameof(DotElements));
            OnPropertyChanged(nameof(CherryElements));
            OnPropertyChanged(nameof(PowerFoodElements));
        }

        public void UpdateGhostsCollection()
        {
            _gameStateManager.UpdateGhostsCollection(_ghostManager);
            OnPropertyChanged(nameof(Ghosts));
        }

        private void OnScoreChanged(int newScore)
        {
            OnPropertyChanged(nameof(Score));
            GameStateChanged?.Invoke();
        }

        private void OnLivesChanged(int newLives)
        {
            OnPropertyChanged(nameof(Lives));
            OnPropertyChanged(nameof(LivesCollection));
            GameStateChanged?.Invoke();
        }

        private void OnGameOver()
        {
            _gameController.StopGame();
            _playerMovementController.StopMovement();
            IsGameOverVisible = true;
            IsVictory = false;
            IsGameOver = true;
        }

        private void OnVictoryAchieved()
        {
            _gameController.StopGame();
            _playerMovementController.StopMovement();
            IsGameOverVisible = true;
            IsVictory = true;
            IsGameOver = false;
        }

        private void OnMapElementsChanged()
        {
            UpdateMapElements();
            GameStateChanged?.Invoke();
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
