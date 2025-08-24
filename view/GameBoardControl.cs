using System;
using System.Collections.Generic;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Input;
using Avalonia;
using Avalonia.Threading;
using Capstone.ViewModels;
using Capstone.Models.Services;

namespace Capstone.Views.View;

public partial class GameBoardControl : UserControl
{
    private GameBoardViewModel? _vm;
    private Canvas? _gameCanvas;
    private DispatcherTimer? _autoRefreshTimer;

    // Constructor del control principal
    public GameBoardControl()
    {
        AvaloniaXamlLoader.Load(this);

        var serviceContainer = ServiceContainer.Instance;
        _vm = new GameBoardViewModel(
            serviceContainer.MapRenderer,
            serviceContainer.PlayerMovementController,
            serviceContainer.GameEventCoordinator,
            serviceContainer.GameInitializer,
            serviceContainer.GhostManager,
            serviceContainer.GameController,
            serviceContainer.GameStateManager,
            serviceContainer.GameInitializationService,
            serviceContainer.ScoreManager
        );

        this.DataContext = _vm;

        _vm.GoHomeRequested += () =>
        {
            if (this.VisualRoot is MainWindow mainWindow)
                mainWindow.ShowStartMenu();
        };

        _vm.GameStateChanged += () =>
        {
            Dispatcher.UIThread.Post(() =>
            {
                if (_gameCanvas != null)
                {
                    DrawMapElements();
                }
            });
        };

        this.AttachedToVisualTree += OnAttachedToVisualTree;
        this.KeyDown += OnKeyDown;

    }
    
    // TODO remover este metodo y usar eventos del ViewModel para actualizar
    private void OnAttachedToVisualTree(object? sender, VisualTreeAttachmentEventArgs e)
    {
        this.Focus();
        _gameCanvas = this.Find<Canvas>("GameCanvas");

        if (_gameCanvas != null)
        {
            DrawMapElements();
            StartAutoRefresh();
        }
    }

    // Dibujo de elementos del mapa
    private void DrawMapElements()
    {
        if (_vm == null || _gameCanvas == null) return;

        var elementsToRemove = new List<Control>();
        foreach (var child in _gameCanvas.Children)
        {
            if (child.Name != "PlayerImage")
            {
                elementsToRemove.Add(child);
            }
        }
        
        foreach (var element in elementsToRemove)
        {
            _gameCanvas.Children.Remove(element);
        }

        _vm.UpdateMapElements();

        foreach (var wall in _vm.WallElements)
        {
            _gameCanvas.Children.Add(wall);
        }

        foreach (var dot in _vm.DotElements)
        {
            _gameCanvas.Children.Add(dot);
        }

        foreach (var cherry in _vm.CherryElements)
        {
            _gameCanvas.Children.Add(cherry);
        }

        foreach (var powerFood in _vm.PowerFoodElements)
        {
            _gameCanvas.Children.Add(powerFood);
        }

        foreach (var ghost in _vm.Ghosts)
        {
            var ghostImage = new Image
            {
                Source = ghost.CurrentSprite,
                Width = 18,
                Height = 18
            };
            Canvas.SetLeft(ghostImage, ghost.X);
            Canvas.SetTop(ghostImage, ghost.Y);
            _gameCanvas.Children.Add(ghostImage);
        }

    }

    // Manejo teclas presionadas
    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (_vm?.Player == null) return;

        string direction = e.Key switch
        {
            Key.Up or Key.W => "up",
            Key.Down or Key.S => "down",
            Key.Left or Key.A => "left",
            Key.Right or Key.D => "right",
            _ => ""
        };

        if (!string.IsNullOrEmpty(direction))
        {
            _vm.MovePlayer(direction);
            
            DrawMapElements();
            
            e.Handled = true;
        }
    }

    // TODO remover este metodo y usar eventos del ViewModel para actualizar
    private void StartAutoRefresh()
    {
        _autoRefreshTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(100)
        };

        _autoRefreshTimer.Tick += (s, e) =>
        {
            if (_vm != null && _gameCanvas != null)
            {
                // TODO optimizar para solo actualizar posiciones
                DrawMapElements();
            }
        };

        _autoRefreshTimer.Start();
    }
}
