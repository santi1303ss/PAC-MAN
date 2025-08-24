using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace Capstone.Models.Services
{
    public class SpriteLoader : ISpriteLoader
    {
        private readonly Dictionary<string, Bitmap?> _loadedSprites = new();
        private readonly Dictionary<string, string> _spriteAssets = new()
        {
            // Player sprites
            ["pacman-base"] = "avares://Capstone/Assets/pacmanBase.png",
            ["pacman-up"] = "avares://Capstone/Assets/pacmanUp.png",
            ["pacman-down"] = "avares://Capstone/Assets/pacmanDown.png",
            ["pacman-left"] = "avares://Capstone/Assets/pacmanLeft.png",
            ["pacman-right"] = "avares://Capstone/Assets/pacmanRight.png",
            
            // Ghost sprites
            ["redGhost"] = "avares://Capstone/Assets/redGhost.png",
            ["blueGhost"] = "avares://Capstone/Assets/blueGhost.png",
            ["pinkGhost"] = "avares://Capstone/Assets/pinkGhost.png",
            ["orangeGhost"] = "avares://Capstone/Assets/orangeGhost.png",
            ["scaredGhost"] = "avares://Capstone/Assets/scaredGhost.png",
            
            // Game objects
            ["cherry"] = "avares://Capstone/Assets/cherry.png",
            ["power-food"] = "avares://Capstone/Assets/powerFood.png"
        };

        public Bitmap? LoadSprite(string spriteName)
        {
            if (_loadedSprites.ContainsKey(spriteName))
            {
                return _loadedSprites[spriteName];
            }

            if (!_spriteAssets.ContainsKey(spriteName))
            {
                return null;
            }

            try
            {
                var uri = new Uri(_spriteAssets[spriteName]);
                using var stream = AssetLoader.Open(uri);
                var bitmap = new Bitmap(stream);
                _loadedSprites[spriteName] = bitmap;
                return bitmap;
            }
            catch (Exception)
            {
                _loadedSprites[spriteName] = null;
                return null;
            }
        }
    }
}
