using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

/// <summary>
/// Convert rightImage for Right Answer and wrongImage for Wrong Answer.
/// </summary>
namespace ThinkMaths.Converter
{
    public class AnswerStatusToImageConverter : BaseConverter<AnswerStatusToImageConverter>
    {
        static ImageSource rightImage = (ImageSource)Application.Current.FindResource("ImageRightAnswer");
        static ImageSource wrongImage = (ImageSource)Application.Current.FindResource("ImageWrongAnswer");

        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool isCorrect;

            if (value != null && bool.TryParse(value.ToString(), out isCorrect))
            {
                if (isCorrect)
                {
                    return rightImage;
                }
                return wrongImage;
            }
            return default(ImageSource);
        }
    }
}
