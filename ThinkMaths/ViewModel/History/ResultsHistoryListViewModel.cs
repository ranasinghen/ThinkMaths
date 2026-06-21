using System.Collections.ObjectModel;

/// <summary>
/// Viewmodel for List of Inputs
/// </summary>
namespace ThinkMaths.ViewModel
{
    public class ResultsHistoryListViewModel : BaseViewModel
    {
        private ObservableCollection<ResultsHistoryViewModel> resultsSet;

        public ResultsHistoryListViewModel()
        {
            resultsSet = new ObservableCollection<ResultsHistoryViewModel>();
        }        

        /// <summary>
        /// Input List
        /// </summary>
        public ObservableCollection<ResultsHistoryViewModel> ResultsSet
        {
            get { return resultsSet; }
            set
            {
                resultsSet = value;
                OnPropertyChanged(nameof(ResultsSet));
            }
        }

    }
}
