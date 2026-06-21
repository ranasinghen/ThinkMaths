using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace ThinkMaths.ViewModel
{
    /// <summary>
    /// View Model to perform and validate Mathematics operations.
    /// </summary>
    public class PageViewModel : BaseViewModel
    {
        public event Action SessionOver;

        #region Private Members
        private string title;
        private int number1;
        private int number2;
        private int? input;
        private string mathOperator;
        private bool? isCorrect;
        private Random randomNumber;
        private ScoreViewModel scoreViewModel;
        private ResultsHistoryListViewModel resultsHistoryListViewModel;

        private DelegateCommand resetCommand;
        private DelegateCommand validateInputCommand;

        private SpinWait spinWait;
        #endregion

        #region Ctor
        public PageViewModel()
        {
            randomNumber = new Random();
            spinWait = new SpinWait();
            resultsHistoryListViewModel = new ResultsHistoryListViewModel();
            scoreViewModel = new ScoreViewModel();
            GetNextNumbers();
        }
        #endregion

        #region Commands       

        /// <summary>
        /// Reset Command to reset all fields when new session is created
        /// </summary>
        public DelegateCommand ResetCommand
        {
            get { return resetCommand ?? (resetCommand = new DelegateCommand(x => Reset())); }
            set { resetCommand = value; }
        }

        public DelegateCommand ValidateInputCommand
        {
            get { return validateInputCommand ?? (validateInputCommand = new DelegateCommand(x => ValidateInput())); }
            set { validateInputCommand = value; }
        }

        #endregion

        #region Public Members

        /// <summary>
        /// Number1 - Auto Generated
        /// </summary>
        public int Number1
        {
            get { return number1; }
            set
            {
                number1 = value;
                OnPropertyChanged(nameof(Number1));
            }
        }

        /// <summary>
        /// Number2 - Auto Generated
        /// </summary>
        public int Number2
        {
            get { return number2; }
            set
            {
                number2 = value;
                OnPropertyChanged(nameof(Number2));
            }
        }

        /// <summary>
        /// User Input
        /// </summary>
        public int? Input
        {
            get { return input; }
            set
            {
                input = value;
                OnPropertyChanged(nameof(Input));
            }
        }

        /// <summary>
        /// Mathematics Operation to be performed
        /// </summary>
        public string Operator
        {
            get { return mathOperator; }
            set
            {
                mathOperator = value;
                OnPropertyChanged(nameof(Operator));
            }
        }

        /// <summary>
        /// True if User input is correct
        /// </summary>
        public bool? IsCorrect
        {
            get { return isCorrect; }
            set
            {
                isCorrect = value;
                OnPropertyChanged(nameof(IsCorrect));
            }
        }

        /// <summary>
        /// ScoreViewModel Instance to keep the Score
        /// </summary>
        public ScoreViewModel ScoreViewModel
        {
            get { return scoreViewModel; }
            set { scoreViewModel = value; }
        }

        /// <summary>
        /// List of Inputs
        /// </summary>
        public ResultsHistoryListViewModel ResultsHistoryListViewModel
        {
            get { return resultsHistoryListViewModel; }
            set
            {
                resultsHistoryListViewModel = value;
                OnPropertyChanged(nameof(ResultsHistoryListViewModel));
            }
        }

        /// <summary>
        /// Title 
        /// </summary>
        public string Title
        {
            get { return title; }
            set
            {
                title = value;
                OnPropertyChanged(nameof(Title));
            }
        }

        #endregion

        #region Public Methods

        /// <summary>
        /// Reset  all fields
        /// </summary>
        public void Reset()
        {
            try
            {
                resultsHistoryListViewModel.ResultsSet.Clear();
                ScoreViewModel.Score = 0;
                Number1 = 0;
                Number2 = 0;
                Input = null;
                IsCorrect = null;
            }
            catch (Exception ex) when (ex.LogException())
            {

            }
        }

        /// <summary>
        /// Notify When current session is over
        /// </summary>
        public void NotifySessionOver() => SessionOver?.Invoke();

        #endregion

        #region Private Methods

        /// <summary>
        /// Check whether Answer is Correct
        /// </summary>
        private void ValidateInput()
        {
            try
            {
                if (Input.HasValue)
                {
                    IsCorrect = IsCorrectAnswer();

                    resultsHistoryListViewModel.ResultsSet.Add(new ResultsHistoryViewModel()
                    {
                        Number1 = Number1,
                        Number2 = Number2,
                        Operator = Operator,
                        YourInput = Input.Value,
                        IsCorrect = IsCorrect
                    });
                    if (IsCorrect.Value)
                    {
                        ScoreViewModel.Score++;
                        GetNextNumbers();
                    }
                    else
                    {
                        ScoreViewModel.Score--;
                    }
                }
            }
            catch (Exception ex) when (ex.LogException())
            {

            }
        }

        /// <summary>
        /// Validate User input over selected mathematics operation
        /// </summary>
        /// <returns></returns>
        private bool IsCorrectAnswer()
        {
            int results = 0;
            try
            {

                switch (Operator)
                {
                    case MathsOperations.Add:
                        results = Number1 + Number2;
                        break;
                    case MathsOperations.Subtract:
                        results = Number1 - Number2;
                        break;
                    case MathsOperations.Multiply:
                        results = Number1 * Number2;
                        break;
                    case MathsOperations.Divide:
                        {
                            if (Number2 != 0)
                            {
                                results = Number1 / Number2;
                            }
                        }
                        break;
                    default:
                        break;
                }

            }
            catch (Exception ex) when (ex.LogException())
            {

            }
            return (Input.HasValue && Input.Value == results);
        }

        /// <summary>
        /// Generate next numbers
        /// </summary>
        private void GetNextNumbers()
        {
            try
            {
                Number1 = randomNumber.Next(0, 12);
                Number2 = randomNumber.Next(0, 12);
                Input = null;
                IsCorrect = null;

                if (Operator == MathsOperations.Divide && Number2 == 0)
                {
                    do
                    {
                        Number2 = randomNumber.Next(0, 12);
                        spinWait.SpinOnce();
                    }
                    while (Number2 == 0);
                }
            }
            catch (Exception ex) when (ex.LogException())
            {

            }
        }

        #endregion

    }
}
