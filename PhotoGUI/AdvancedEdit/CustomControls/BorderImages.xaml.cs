using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.IO;
using PhotosLoader;
using PhotoGUI.Configuration;
using PhotoGUI;
using System.Windows.Threading;
using IMG=System.Drawing;
using System.Windows.Media.Imaging;
using System.Windows.Interop;

namespace AdvancedEdit.CustomControls
{
    /// <summary>
    /// Interaction logic for BorderImages.xaml
    /// </summary>
    public partial class BorderImages : Grid
    {
        MainWindow ParentCtrl;
        AddBorderToAll ParentControl;
        Button currentSelectedCat;
        public IMG.SizeF OriginalPictureSizeInCM { get; set; }
        public string BorderFilePath { get; set; }
        
        public BorderImages()
        {
            InitializeComponent();
            this.IsVisibleChanged += new DependencyPropertyChangedEventHandler(BorderImages_IsVisibleChanged);
            
        }

        void BorderImages_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if((Boolean)e.NewValue ==  true)
                setBordersFromChoosenCategory(ConfigurationManager.DefaultBorderFolder);
        }

        public void SetImage(BitmapSource image, IMG.SizeF size)
        {
           OriginalPictureSizeInCM=size;
           ImageUi.Source = image;
        }

        private void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Button b = sender as Button;
                Image currentImg = getCurrentImage(b);
                if (currentImg == null) return;
                BorderFilePath = currentImg.Source.ToString().Substring(8);
                // currentMode = WindowMode.AddBorder;
                System.Drawing.Bitmap bdr = (System.Drawing.Bitmap)System.Drawing.Bitmap.FromFile(BorderFilePath);
                BorderImageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(bdr.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                //if (ParentCtrl != null)
                //    ParentCtrl.SetBorderImage(bdr);
                //else
                //    ParentControl.SetBorderImage(bdr);
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "BorderImages.btnChoose_Click");

            }
        }

        private void btnCatChoose_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Cursor = Cursors.Wait;
                Button b = sender as Button;
                ParentCtrl.Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PhotoGUI.CustomControls.PopUpMode.None, PhotoGUI.CustomControls.PopUpMessageMode.Message);
                DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<string>(setBordersFromChoosenCategory), b.Content.ToString());
                op.Wait();
                Cursor = Cursors.Arrow;
                ParentCtrl.Popup.Hide();
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        private void setBordersFromChoosenCategory(string folderName)
        {
            FilesGetNormalEx ff = new FilesGetNormalEx(Environment.CurrentDirectory + "\\Borders" + "\\" + folderName, SearchOption.TopDirectoryOnly, ConfigurationManager.ImageExtensions.Split(','));
            lvPicShow.ItemsSource = ff.AllFiles;
        }

        private System.Windows.Controls.Image getCurrentImage(DependencyObject element)
        {
            var parent = VisualTreeHelper.GetParent(element);
            parent = VisualTreeHelper.GetParent(parent);
            var img = VisualTreeHelper.GetChild(parent, 0);
            return img as Image;
        }

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            ParentCtrl = Window.GetWindow(this) as MainWindow;
            if (ParentCtrl == null)
                ParentControl = (AddBorderToAll)GetTopParent();
            IEnumerable<string> directories = Directory.GetDirectories(Environment.CurrentDirectory+"\\Borders");// ConfigurationManager.BordersImages);
            lvPicCat.ItemsSource = from d in directories
                                   select new
                                   {
                                       Name = d.Substring(d.LastIndexOf('\\') + 1)
                                   };
        }



        private Window GetTopParent()
        {
            DependencyObject dpParent = this.Parent;
            do
            {
                dpParent = LogicalTreeHelper.GetParent(dpParent);
            } while (dpParent.GetType().BaseType != typeof(Window));
            return dpParent as Window;
        }

        

        private void btnSelectBorder_Click(object sender, RoutedEventArgs e)
        {
            System.Drawing.Bitmap bdr=null;
            if (BorderFilePath != null)
            {
                bdr = (System.Drawing.Bitmap)System.Drawing.Bitmap.FromFile(BorderFilePath);
                //BorderImageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(bdr.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            }
            if (ParentCtrl != null)
                ParentCtrl.SetBorderImage(bdr);
            else
                ParentControl.SetBorderImage(bdr);
        }

        private void btnCancelSelectBorder_Click(object sender, RoutedEventArgs e)
        {
            if (ParentCtrl != null)
                ParentCtrl.SetBorderImage(null);
            else
                ParentControl.SetBorderImage(null);
        }
    }
}

