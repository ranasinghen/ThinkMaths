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

namespace ThinkMaths.Pages
{
    /// <summary>
    /// Interaction logic for MathPage.xaml
    /// </summary>
    public partial class MathPage : Page
    {
        public MathPage()
        {
            InitializeComponent();
            StartCountDownTimer();
        }

        /// <summary>
        /// Invoke Session is over once countdown timer hits zero:
        /// </summary>
        private void TimeReminder_CountDownDone()
        {
            Application.Current.Dispatcher.InvokeAsync(() =>
            {
                try
                {
                    var dataContext = this.DataContext as PageViewModel;
                    if (dataContext != null)
                    {
                        dataContext.NotifySessionOver();
                    }
                }
                catch (Exception ex) when (ex.LogException())
                {

                }
            });
        }

        /// <summary>
        /// Start CountDown Timer
        /// </summary>
        private void StartCountDownTimer()
        {
            CountDownTimer.StartCountDown();
        }
    }
}
