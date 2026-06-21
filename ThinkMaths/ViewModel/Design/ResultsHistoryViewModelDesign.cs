using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThinkMaths.ViewModel
{
    public class ResultsHistoryViewModelDesign : ResultsHistoryViewModel
    {
        public static ResultsHistoryViewModelDesign Instance = new ResultsHistoryViewModelDesign();

        private ResultsHistoryViewModelDesign()
        {
            Number1 = 10;
            Number2 = 6;
            Operator = "x";
            YourInput = 78;
            IsCorrect = false;
        }
    }

}
