using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using PhotoGUI.Configuration;
using System.Windows.Interop;
using IMG = System.Drawing;
using System.Collections;
using System.Linq;
using System.Collections.Generic;

namespace AdvancedEdit.CustomControls
{
    /// <summary>
    /// Interaction logic for Passports.xaml
    /// </summary>
    public partial class Passports : Grid
    {
        MainWindow ParentCtrl;
        
        public Passports()
        {
            InitializeComponent();
        }

        

        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            ParentCtrl = Window.GetWindow(this) as MainWindow;
            //var passports = ConfigurationManager.Passports.Split('|');
            cbPassportsTypes.ItemsSource = PassportTypes;
        }

        private   List<PassportType> passportTypes;
        public   List<PassportType> PassportTypes
        {
            get
            {
                //if (passportTypes == null)
                //{
                //     coll = ConfigurationManager.Passports.Split('|');
                //    var x = ConfigurationManager.Passports
                //    var x = coll.OfType<String>().Select(((s, index) => new PassportType{ Id = index.ToString(), Name = s })).ToList();
                //    passportTypes = x;
                //}
                return ConfigurationManager.Passports;
            }

        }

        private void cbPassportsTypes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string sSize = (cbPassportsTypes.SelectedItem as PassportType).Size;
           
            string[] size = sSize.Split('*');
            System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(float.Parse(size[0]), float.Parse(size[1]));
            //System.Drawing.Bitmap image = (System.Drawing.Bitmap)PhotoManip.ImageProcessor.Resize(ParentCtrl.CurrentImage.Image,pf.X*1.2, pf.Y*1.2);
            // ParentCtrl.CurrentImage.Image = image;
            ParentCtrl.imageContainer.Width = pf.Y;
            ParentCtrl.imageContainer.Height = pf.X;
            ParentCtrl.imageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(ParentCtrl.CurrentImage.Image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            ParentCtrl.OriginalPictureSizeInCM = new IMG.SizeF(float.Parse(size[1]), float.Parse(size[0]));
            ParentCtrl.EditImageInfo.IsPassport = true;
            ParentCtrl.EditImageInfo.PassportType = cbPassportsTypes.SelectedItem as PassportType;
            //ParentCtrl.ToggleEditPosImage(null, VisibleTool.TuningImage);
            ParentCtrl.ImageTuning.Visibility = System.Windows.Visibility.Visible;
        }
    }



    //public class PassportType
    //{
    //    public string Id { get; set; }
    //    public string Name { get; set; }
    //}


}

