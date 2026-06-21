using System.ComponentModel;

/// <summary>
/// Base class for View Models.
/// </summary>
namespace ThinkMaths.ViewModel
{
    public class BaseViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Invoke when a property gets changed
        /// </summary>
        /// <param name="properyName"></param>
        public void OnPropertyChanged(string properyName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(properyName));

    }
}
