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
using PhotoGUI.Configuration;
using PhotosLoader;

namespace PhotoGUI.CustomControls
{
    /// <summary>
    /// Interaction logic for TopPanel.xaml
    /// </summary>
    public partial class TopPanel : Grid
    {
        Window1 parent;
        public TopPanel()
        {
            InitializeComponent();
            this.Loaded += new RoutedEventHandler(TopPanel_Loaded);
        }

        void TopPanel_Loaded(object sender, RoutedEventArgs e)
        {
            parent = Window.GetWindow(this) as Window1;
            loadUI();
        }

        void loadUI()
        {
            txtCompanyName.Text = ConfigurationManager.CompanyName;// AppSettings["CompanyName"];
            txtCompanySlogan.Text = ConfigurationManager.CompanySlogan;// AppSettings["CompanySlogan"];
            imgCompanyLogo.Source =FilesUtils.setImageSource(ConfigurationManager.CompanyLogo);//AppSettings["CompanyLogo"]);
        }
    }
}
