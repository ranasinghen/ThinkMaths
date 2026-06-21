using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Markup;

/// <summary>
/// Base Value Converter
/// </summary>
namespace ThinkMaths.Converter
{
    public abstract class BaseConverter<T> : MarkupExtension, IValueConverter
        where T : IValueConverter, new()
    {
        private IValueConverter Instant = null;

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Instant ?? (Instant = new T());
        }

        public abstract object Convert(object value, Type targetType, object parameter, CultureInfo culture);

        public virtual object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return Binding.DoNothing;
        }
    }
}
