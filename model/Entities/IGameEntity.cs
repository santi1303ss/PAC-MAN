using System.ComponentModel;

namespace Capstone.Models.Entities
{
    public interface IGameEntity : INotifyPropertyChanged
    {
        double X { get; set; }
        double Y { get; set; }
        double Size { get; set; }
        bool IsActive { get; set; }
        
        void Update();
        bool CanMoveTo(double x, double y);
    }
}
