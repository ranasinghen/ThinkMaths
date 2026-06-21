using System;
using System.Globalization;
using System.Windows.Data;
using ThinkMaths.Pages;

namespace ThinkMaths.Converter
{
    /// <summary>
    /// Return new page Instant whenever operator gets changed.
    /// </summary>
    public class OperationToPageConverter : BaseConverter<OperationToPageConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value != null)
            {
                switch (value.ToString())
                {
                    case MathsOperations.Add:
                    case MathsOperations.Subtract:
                    case MathsOperations.Divide:
                    case MathsOperations.Multiply:
                        {
                            return new MathPage();
                        }
                    case MathsOperations.Equal:
                        return new ResultsPage();
                }
            }            
            return new StartPage();
        }
    }
}
