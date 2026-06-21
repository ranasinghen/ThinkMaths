using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls;

namespace ThinkMaths.Controllers
{
    /// <summary>
    /// Custom Textbox which supports only Int numbers and (-) sign
    /// </summary>
    public class IntBox : TextBox
    {
        public IntBox()
        {
            TextChanged += (s, e) =>
            {
                int value;
                if (!(Text.Length == 1 && Text.Equals("-")) && !int.TryParse(this.Text, out value))
                {
                    this.Text = null;
                }
            };
        }
    }
}
