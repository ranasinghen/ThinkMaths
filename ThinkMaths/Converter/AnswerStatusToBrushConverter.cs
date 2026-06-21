using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

/// <summary>
/// Convert Green brush for Right Answer and Red Brush for Wrong Answer.
/// </summary>
namespace ThinkMaths.Converter
{
    public class AnswerStatusToBrushConverter : BaseConverter<AnswerStatusToBrushConverter>
    {
        static Brush greenBrush = (SolidColorBrush)Application.Current.FindResource("FontColorGreenBrush");
        static Brush redBrush = (SolidColorBrush)Application.Current.FindResource("FontColorRedBrush");

        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isCorrect;

            if (value != null && bool.TryParse(value.ToString(), out isCorrect))
            {
                if (isCorrect)
                {
                    return greenBrush;
                }
                return redBrush;
            }
            return Binding.DoNothing;
        }
    }
}
