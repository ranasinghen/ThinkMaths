namespace ThinkMaths.ViewModel
{
    /// <summary>
    /// View model for User Inputs
    /// </summary>
    public class ResultsHistoryViewModel : BaseViewModel
    {
        #region Private Members

        private int number1;
        private int number2;
        private string operatorSign;
        private int yourInput;
        private bool? isCorrect;

        #endregion

        #region Public Members

        public bool? IsCorrect
        {
            get { return isCorrect; }
            set
            {
                isCorrect = value;
                OnPropertyChanged(nameof(IsCorrect));
            }
        }

        public int Number1
        {
            get { return number1; }
            set
            {
                number1 = value;
                OnPropertyChanged(nameof(Number1));
            }
        }
        
        public string Operator
        {
            get { return operatorSign; }
            set
            {
                operatorSign = value;
                OnPropertyChanged(nameof(Operator));
            }
        }

        public int Number2
        {
            get { return number2; }
            set
            {
                number2 = value;
                OnPropertyChanged(nameof(Number2));
            }
        }

        public int YourInput
        {
            get { return yourInput; }
            set
            {
                yourInput = value;
                OnPropertyChanged(nameof(YourInput));
            }
        }

        #endregion

    }
}
