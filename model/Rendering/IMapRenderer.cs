using System.Collections.Generic;

using Avalonia.Controls.Shapes;

namespace Capstone.Models.Rendering
{
    public interface IMapRenderer
    {
        List<Rectangle> RenderWalls();
        List<Ellipse> RenderDots();
        List<Avalonia.Controls.Image> RenderCherries();
        List<Avalonia.Controls.Image> RenderPowerFoods();
    }
}
