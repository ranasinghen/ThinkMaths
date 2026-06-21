using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThinkMaths.ViewModel
{
    /// <summary>
    /// ThinkMaths Application ViewModel 
    /// </summary>
    public class MainViewModel : BaseViewModel
    {
        #region Private Members

        private string selectedOperator;
        private PageViewModel pageViewModel;
        private DelegateCommand changeOperationCommand;

        #endregion

        #region Events
        public event Action<string> MessageReady;
        #endregion

        #region Public Members

        /// <summary>
        /// Selected MathematicsOperation
        /// </summary>
        public string SelectedOperator
        {
            get
            {
                return selectedOperator;
            }
            set
            {
                selectedOperator = value;
                OnPropertyChanged(nameof(SelectedOperator));
            }
        }

        /// <summary>
        /// View model for selected MathematicsOperation
        /// </summary>
        public PageViewModel PageViewModel
        {
            get { return pageViewModel; }
            set
            {
                pageViewModel = value;
                OnPropertyChanged(nameof(PageViewModel));
            }
        }

        /// <summary>
        /// Change mathematics operation based on the Selection
        /// </summary>
        public DelegateCommand ChangeOperationCommand
        {
            get { return changeOperationCommand ?? (changeOperationCommand = new DelegateCommand(x => ChangeMathsOperation(x))); }
            set
            {
                changeOperationCommand = value;
                OnPropertyChanged(nameof(ChangeOperationCommand));
            }
        }

        #endregion

        #region Private Methods
        /// <summary>
        /// Assigned new PageViewModel instance based on the selected operator
        /// </summary>
        /// <param name="mathOperator"></param>
        private void ChangeMathsOperation(object mathOperator)
        {
            try
            {
                SelectedOperator = mathOperator.ToString();

                if (PageViewModel != null)
                {
                    PageViewModel.SessionOver -= PageViewModel_SessionOver;
                    PageViewModel = null;
                }
                PageViewModel = new PageViewModel();
                PageViewModel.Operator = SelectedOperator;

                switch (SelectedOperator)
                {
                    case MathsOperations.Add:
                        PageViewModel.Title = MathsOperations.AddTitle;
                        break;
                    case MathsOperations.Subtract:
                        PageViewModel.Title = MathsOperations.SubtractTitle;
                        break;
                    case MathsOperations.Multiply:
                        PageViewModel.Title = MathsOperations.MultiplyTitle;
                        break;
                    case MathsOperations.Divide:
                        PageViewModel.Title = MathsOperations.DivideTitle;
                        break;
                }

                PageViewModel.SessionOver += PageViewModel_SessionOver;
            }
            catch (Exception ex) when (ex.LogException())
            {
                InvokeMessanger("Ooops... Something went wrong.!! ");
            }
        }

        /// <summary>
        /// Will be notified when timeout occurs
        /// </summary>
        private void PageViewModel_SessionOver() => SelectedOperator = MathsOperations.Equal;

        /// <summary>
        /// Invoke Messanger with Custom Message
        /// </summary>
        /// <param name="message"></param>
        private void InvokeMessanger(string message) => MessageReady?.Invoke(message);

        #endregion
    }
}
