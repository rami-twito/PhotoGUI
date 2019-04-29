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
using System.Windows.Threading;


namespace PhotoGUI.CustomControls
{
    /// <summary>
    /// Interaction logic for PagerInfo.xaml
    /// </summary>
    public partial class PagerInfo : Grid

    {
        private Window1 parent;
        public PagerInfo()
        {
            InitializeComponent();
           
        }

        private void btnNextPage_Click(object sender, RoutedEventArgs e)
        {
            btnNextPage.IsEnabled = false;
            btnPreviousPage.IsEnabled = false;
            // txtblkDetails.Text = "אנא המתן...";
            parent.Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            //grdProgressBar.Visibility = Visibility.Visible;
            parent.lvPicShow.ItemsSource = null;
            DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action(parent.MoveNextPage));
            op.Wait();
            parent.Popup.Hide();
        }

        private void btnPreviousPage_Click(object sender, RoutedEventArgs e)
        {
            btnNextPage.IsEnabled = false;
            btnPreviousPage.IsEnabled = false;
            //txtblkDetails.Text = "אנא המתן...";
            //grdProgressBar.Visibility = Visibility.Visible;
            parent.Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            parent.lvPicShow.ItemsSource = null;
            DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action(parent.MovePreviousPage));
            op.Wait();
            parent.Popup.Hide();
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            parent = Window.GetWindow(this) as Window1;
        }

        public void cbPageChooser_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            btnNextPage.IsEnabled = false;
            btnPreviousPage.IsEnabled = false;
            //txtblkDetails.Text = "אנא המתן...";
            //grdProgressBar.Visibility = Visibility.Visible;
            parent.Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            parent.lvPicShow.ItemsSource = null;
            if (cbPageChooser.ItemsSource != null && cbPageChooser.SelectedItem != null)
            {
                DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<int>(parent.MoveToSpecificPage), ((int)cbPageChooser.SelectedItem) - 1);
                op.Wait();
            }
            parent.Popup.Hide();
            
        }
    }
}
