using System;
using System.Collections.Generic;
using Avalonia.Threading;
using Capstone.Models.Entities;

namespace Capstone.Models.Services
{
    public class AnimationController : IAnimationController
    {
        private readonly Dictionary<IGameEntity, DispatcherTimer> _activeAnimations = new();
        private readonly ISpriteLoader _spriteLoader;

        // Constructor de las animaciones
        public AnimationController(ISpriteLoader spriteLoader)
        {
            _spriteLoader = spriteLoader ?? throw new ArgumentNullException(nameof(spriteLoader));
        }

        // Inicio de animacion de entidad
        public void StartAnimation(IGameEntity entity)
        {
            if (_activeAnimations.ContainsKey(entity))
                return;

            var timer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(150)
            };

            timer.Tick += (sender, e) => UpdateAnimation(entity);
            _activeAnimations[entity] = timer;
            timer.Start();
        }

        // Detiene la abimacion
        public void StopAnimation(IGameEntity entity)
        {
            if (_activeAnimations.TryGetValue(entity, out var timer))
            {
                timer.Stop();
                _activeAnimations.Remove(entity);
            }
        }

        // Update frame de animacion
        public void UpdateAnimation(IGameEntity entity)
        {
            entity.Update();
        }

        public void Dispose()
        {
            foreach (var timer in _activeAnimations.Values)
            {
                timer.Stop();
            }
            _activeAnimations.Clear();
        }
    }
}
