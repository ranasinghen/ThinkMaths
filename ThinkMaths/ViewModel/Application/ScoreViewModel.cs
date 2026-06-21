namespace ThinkMaths.ViewModel
{
    /// <summary>
    /// View model to keep Score
    /// </summary>
    public class ScoreViewModel : BaseViewModel
    {
        #region Private Members

        private int score;
        private bool isDoingWell;

        #endregion

        #region Public Members

        /// <summary>
        /// Score
        /// </summary>
        public int Score
        {
            get { return score; }
            set
            {
                IsDoingWell = (value > score);
                score = value;
                OnPropertyChanged(nameof(Score));
            }
        }

        /// <summary>
        /// True if Score is going well
        /// </summary>
        public bool IsDoingWell
        {
            get { return isDoingWell; }
            set
            {
                isDoingWell = value;
                OnPropertyChanged(nameof(IsDoingWell));
            }
        }

        #endregion
    }
}
