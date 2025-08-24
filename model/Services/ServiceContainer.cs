using Capstone.Models.Map;
using Capstone.Models.Rendering;
using Capstone.ViewModels;

namespace Capstone.Models.Services
{
    public class ServiceContainer
    {
        private static ServiceContainer? _instance;
        
        public static ServiceContainer
        Instance => _instance ??= new ServiceContainer();

        // Contenedor de sprites
        public ISpriteLoader SpriteLoader { get; private set; } = null!;

        // Datos del laberinto
        public IMapData MapData { get; private set; } = null!;
        // Detector de choques 
        public ICollisionDetector CollisionDetector { get; private set; } = null!;
        // Contador de puntos
        public IScoreManager ScoreManager { get; private set; } = null!;
        // Motor de animaciones
        public IAnimationController AnimationController { get; private set; } = null!;
        // Renderizador del mapa
        public IMapRenderer MapRenderer { get; private set; } = null!;
        // Controlador de fantasmas
        public IGhostManager GhostManager { get; private set; } = null!;
        // Gestor de vidas 
        public ILifeManager LifeManager { get; private set; } = null!;
        // Controlador de movimiento
        public IPlayerMovementController PlayerMovementController { get; private set; } = null!;
        // Coordinador de eventos
        public IGameEventCoordinator GameEventCoordinator { get; private set; } = null!;
        // Inicializador del juego
        public IGameInitializer GameInitializer { get; private set; } = null!;

        public IGameController GameController { get; private set; } = null!;
        public IGameStateManager GameStateManager { get; private set; } = null!;
        public IGameInitializationService GameInitializationService { get; private set; } = null!;

        private ServiceContainer()
        {
            InitializeServices();
        }

        private void InitializeServices()
        {
            SpriteLoader = new SpriteLoader();
            MapData = new MapData();
            CollisionDetector = new CollisionDetector(MapData);
            ScoreManager = new ScoreManager(MapData);
            AnimationController = new AnimationController(SpriteLoader);
            MapRenderer = new MapRenderer(MapData, SpriteLoader);
            
            // Servicios ¬ fantasmas
            var ghostAI = new Ghost.GhostAI();
            var ghostMovement = new Ghost.GhostMovement();
            var ghostCollision = new Ghost.GhostCollision();
            GhostManager = new GhostManager(ghostAI, ghostMovement, ghostCollision);
            
            LifeManager = new LifeManager();
            PlayerMovementController = new PlayerMovementController(CollisionDetector);
            GameEventCoordinator = new GameEventCoordinator();
            GameInitializer = new GameInitializer();

            GameController = new GameController();
            GameStateManager = new GameStateManager();
            GameInitializationService = new GameInitializationService();
        }

        public void Reset()
        {
            ScoreManager.ResetScore();
            LifeManager.ResetLives();
            GhostManager.StopGhostMovement();
            
            MapData = new MapData();
            CollisionDetector = new CollisionDetector(MapData);
            ScoreManager = new ScoreManager(MapData);
            MapRenderer = new MapRenderer(MapData, SpriteLoader);
        }
    }
}
