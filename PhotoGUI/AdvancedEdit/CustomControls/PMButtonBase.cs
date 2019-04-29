using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;
using System.ComponentModel;

namespace AdvancedEdit.CustomControls
{
    public partial class PMButtonBase:Button
    {
        public static DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(PMButtonBase));

        [Bindable(true)]
        [Category("Common")]
        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }
    }
}
