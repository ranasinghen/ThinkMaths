using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ThinkMaths.Converter
{
    /// <summary>
    /// Return true if false and vice versa.
    /// </summary>
    public class BoolToInverseConverter : BaseConverter<BoolToInverseConverter>
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            bool status = (bool)value;
            return !status;
        }
    }
}
