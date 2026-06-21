using System;
using System.Windows;


namespace ThinkMaths.Controllers
{
    /// <summary>
    /// Interaction logic for TimeReminder.xaml
    /// </summary>
    public partial class TimeReminder : BaseUserControl
    {
        #region Private Members

        private int min;
        private int seconds;
        private int remainingSeconds;
        private System.Timers.Timer timer;

        #endregion

        #region Events
        public event Action CountDownDone;
        #endregion

        #region Ctor

        public TimeReminder()
        {
            timer = new System.Timers.Timer();
            timer.Elapsed += Timer_Elapsed;
            timer.Interval = 1000;
            InitializeComponent();
        }

        #endregion

        #region Private Methods

        private void Timer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            RemainingSeconds = RemainingSeconds - 1;

            if (RemainingSeconds >= 0)
            {
                Min = RemainingSeconds / 60;
                Seconds = RemainingSeconds % 60;
            }
            else
            {
                timer.Stop();
                Notify();
            }
        }

        private void Notify() => CountDownDone?.Invoke();
        #endregion

        #region Public Methods

        /// <summary>
        /// Start Timer
        /// </summary>
        public void StartCountDown()
        {
            var totalDuration = DurationInMin;
            TotalSeconds = RemainingSeconds = totalDuration * 60;
            timer.Start();
        }
        #endregion

        #region Public Properties

        /// <summary>
        /// Remaining Minutes
        /// </summary>
        public int Min
        {
            get { return min; }
            set
            {
                min = value;
                OnPropertyChanged(nameof(Min));
            }
        }

        /// <summary>
        /// Remaining Seconds
        /// </summary>
        public int Seconds
        {
            get { return seconds; }
            set
            {
                seconds = value;
                OnPropertyChanged(nameof(Seconds));
            }
        }

        /// <summary>
        /// Remaining Total Seconds
        /// </summary>
        public int RemainingSeconds
        {
            get { return remainingSeconds; }
            set
            {
                remainingSeconds = value;
                OnPropertyChanged(nameof(RemainingSeconds));
            }
        }

        /// <summary>
        /// Total Seconds
        /// </summary>
        public int TotalSeconds { get; set; }
        #endregion

        #region DependencyProperty DurationInMin
        public int DurationInMin
        {
            get { return (int)GetValue(DurationInMinProperty); }
            set { SetValue(DurationInMinProperty, value); }
        }

        public static readonly DependencyProperty DurationInMinProperty = DependencyProperty.Register(nameof(DurationInMin), typeof(int), typeof(TimeReminder), new PropertyMetadata(1), ValidateDurationInMin);

        /// <summary>
        /// Make sure duratoin should alway be >= 1 min
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool ValidateDurationInMin(object value)
        {
            int min;
            if (!int.TryParse(value.ToString(), out min) || min <= 0)
            {
                return false;
            }
            else
            {
                return true;
            }

        }

        #endregion
    }
}
