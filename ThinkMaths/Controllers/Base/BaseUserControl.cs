using System.ComponentModel;
using System.Windows.Controls;

/// <summary>
/// Base UserControl with INotifyPropertyChanged
/// </summary>
namespace ThinkMaths.Controllers
{
    public class BaseUserControl : UserControl, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public void OnPropertyChanged(string properyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(properyName));

        }
    }
}
