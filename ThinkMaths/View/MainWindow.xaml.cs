using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using ThinkMaths.ViewModel;

namespace ThinkMaths
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        MainViewModel mainViewModel;

        public MainWindow()
        {
            mainViewModel = new MainViewModel();
            InitializeComponent();
            DataContext = mainViewModel;

        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Maximized;
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void Frame_LoadCompleted(object sender, NavigationEventArgs e)
        {
            try
            {
                var frame = (sender as Frame);
                var content = frame.Content as FrameworkElement;
                if (content != null)
                {
                    content.DataContext = mainViewModel.PageViewModel;

                }
            }
            catch (Exception ex) when (ex.LogException())
            {
                MessageBox.Show("Ooops.. Something went wrong.", "Error!", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
