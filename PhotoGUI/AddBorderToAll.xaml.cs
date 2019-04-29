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
using System.Windows.Shapes;
using IMG = System.Drawing;
using System.IO;
using PhotosLoader;
using System.Drawing.Imaging;
using PhotoGUI.Configuration;
using PhotoGUI.Helpers;


namespace PhotoGUI
{
    /// <summary>
    /// Interaction logic for AddBorderToAll.xaml
    /// </summary>
    public partial class AddBorderToAll : Window
    {
        public event ItemSelectedHandler ItemSelected;
        public AddBorderToAll()
        {
            InitializeComponent();

            IEnumerable<string> directories = Directory.GetDirectories(ConfigurationManager.BordersImages);
            //lvPicCat.ItemsSource = from d in directories
            //                       select new
            //                       {
            //                           Name = d.Substring(d.LastIndexOf('\\') + 1)
            //                       };
            //FilesFunc ff = new FilesFunc( App.Default.BordersImages, false);
            //lvPicShow.ItemsSource = ff.AllFiles;
            this.Width = (System.Windows.SystemParameters.PrimaryScreenWidth * 0.80);
            this.Height = (System.Windows.SystemParameters.PrimaryScreenHeight * 0.80);
            
        }

        //void loadUI()
        //{
        //    txtCompanyName.Text = ConfigurationManager.CompanyName;
        //    txtCompanySlogan.Text = ConfigurationManager.CompanySlogan;
        //    imgCompanyLogo.Source = FilesUtils.setImageSource(ConfigurationManager.CompanyLogo);
        //}

        private System.Windows.Media.ImageSource convertImageToImageSource(IMG.Image image)
        {
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            MemoryStream ms = new MemoryStream();
            // Save to a memory stream...
            image.Save(ms, ImageFormat.Bmp);
            // Rewind the stream...
            ms.Seek(0, SeekOrigin.Begin);
            // Tell the WPF image to use this stream...
            bi.StreamSource = ms;
            bi.EndInit();
            return bi;
        }

        private void btnCatChoose_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            FilesGetNormal ff = new FilesGetNormal(ConfigurationManager.BordersImages + "\\" + b.Content.ToString(), SearchOption.TopDirectoryOnly, ConfigurationManager.ImageExtensions.Split(','));
            //lvPicShow.ItemsSource = ff.AllFiles;
        }

        private void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            Image currentImg = getCurrentImage(b);
            if (currentImg == null) return;
            string filePath = currentImg.Source.ToString().Substring(8);
            System.Drawing.Image bdr = System.Drawing.Image.FromFile(filePath);
            ItemSelected(this, new ItemSelectedEventArgs(new EditImageInfo() { ItemSelected = bdr }));
            Close();
        }

        public void SetBorderImage(IMG.Bitmap image)
        {
            if(image!=null)
                ItemSelected(this, new ItemSelectedEventArgs(new EditImageInfo() { ItemSelected = image }));
            Close();
        }

        private Image getCurrentImage(DependencyObject element)
        {
            var parent = VisualTreeHelper.GetParent(element);
            parent = VisualTreeHelper.GetParent(parent);
            var img = VisualTreeHelper.GetChild(parent, 0);
            return img as Image;
        }
    }
}
