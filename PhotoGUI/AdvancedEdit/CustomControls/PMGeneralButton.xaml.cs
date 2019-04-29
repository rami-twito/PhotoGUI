using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.ComponentModel;

namespace AdvancedEdit.CustomControls
{
    /// <summary>
    /// Interaction logic for PMGeneralButton.xaml
    /// </summary>
    public partial class PMGeneralButton : PMButtonBase
    {
        public PMGeneralButton()
        {
            InitializeComponent();
        }

        public static DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(string), typeof(PMGeneralButton));

        [Bindable(true)]
        [Category("Common")]
        public string ImageSource
        {
            get { return (string)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }
    }
}
