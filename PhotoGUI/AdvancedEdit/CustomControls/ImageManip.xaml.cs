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

using System.Windows.Media.Animation;
using IMG= System.Drawing;
using System.Windows.Threading;
using PhotoGUI.Async;
using System.Windows.Interop;
using System.Drawing.Drawing2D;
using PhotoGUI.Helpers.Misc;

namespace AdvancedEdit.CustomControls
{
    /// <summary>
    /// Interaction logic for ImageManip.xaml
    /// </summary>
    public partial class ImageManip : WrapPanel
    {

        MainWindow ParentCtrl;
        double Rotate = 0;
        public Boolean IsPassport { get; set; }
        public ImageManip()
        {
            InitializeComponent();
            IsPassport = false;
        }



        private void btnSepia_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                disabledOrEnableAllBtns(false);
                Cursor = Cursors.Wait;
                AForge.Imaging.Filters.Sepia s = new AForge.Imaging.Filters.Sepia();
                DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<IMG.Bitmap, IMG.Bitmap>(s.Apply), ParentCtrl.CurrentImage.Image);
                op.Wait();
                ParentCtrl.CurrentImage.Image = (IMG.Bitmap)op.Result;
                disabledOrEnableAllBtns(true);
                if (ParentCtrl.EditImageInfo.IsWithBorder)
                {
                    op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<IMG.Bitmap, IMG.Bitmap>(s.Apply), ParentCtrl.BorderImage.Image);
                    op.Wait();
                    ParentCtrl.BorderImage.Image = (IMG.Bitmap)op.Result;
                }
                btnSepia.IsEnabled = false;
                btnGrayScale.IsEnabled = false;
                ParentCtrl.EditImageInfo.IsSepia = true;
                ParentCtrl.SetImage();

                Cursor = Cursors.Arrow;
                disabledOrEnableAllBtns(true);
                //SepiaEffect sEffect = new SepiaEffect();
                //sEffect.LightColor = Colors.White;
                //sEffect.DarkColor = Colors.SaddleBrown;
                //sEffect.DesaturationFactor = 1;
                //sEffect.Toned = 1;
                //ParentCtrl.imageUi.Effect = sEffect;
                // AForge.Imaging.Filters.Sepia s = new AForge.Imaging.Filters.Sepia();
                //ParentCtrl.CurrentImage.Image= s.Apply(ParentCtrl.CurrentImage.Image);
                //if (ParentCtrl.EditImageInfo.IsWithBorder)
                //    ParentCtrl.BorderImage.Image = s.Apply(ParentCtrl.BorderImage.Image);
                // ImageProcessor.ImageUtils.ApplySepia(ParentCtrl.CurrentImage.Image, 10);
                //PhotoManip.ImageProcessor.ToSepia(ParentCtrl.CurrentImage.Image, null);
                //if (ParentCtrl.EditImageInfo.IsWithBorder)
                //    PhotoManip.ImageProcessor.ToSepia(ParentCtrl.BorderImage.Image, null);9
                //btnSepia.IsEnabled = false;
                //btnGrayScale.IsEnabled = false;
                //ParentCtrl.EditImageInfo.IsSepia = true;
                //ParentCtrl.SetImage();
            }
            catch (Exception ex)
            {
            }
        }

        private void btnGrayScale_Click(object sender, RoutedEventArgs e)
        {
            
            disabledOrEnableAllBtns(false);
            Cursor = Cursors.Wait;
            AForge.Imaging.Filters.Grayscale g = new AForge.Imaging.Filters.Grayscale(0.2125, 0.7154, 0.0721);
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<IMG.Bitmap,IMG.Bitmap>(g.Apply), ParentCtrl.CurrentImage.Image);
            op.Wait();
            ParentCtrl.CurrentImage.Image = (IMG.Bitmap)op.Result;
            disabledOrEnableAllBtns(false);
            if (ParentCtrl.EditImageInfo.IsWithBorder)
            {
                op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<IMG.Bitmap, IMG.Bitmap>(g.Apply), ParentCtrl.BorderImage.Image);
                op.Wait();
                IMG.Bitmap res = (IMG.Bitmap)op.Result;
                res.MakeTransparent();
                ParentCtrl.BorderImage.Image = res;
            }
            //PhotoManip.ImageProcessor.ToGrayscale(ParentCtrl.CurrentImage.Image, null);
            //if (ParentCtrl.EditImageInfo.IsWithBorder)
            //    PhotoManip.ImageProcessor.ToGrayscale(ParentCtrl.BorderImage.Image, null);
            btnGrayScale.IsEnabled = false;
            btnSepia.IsEnabled = false;
            ParentCtrl.EditImageInfo.IsGrayScale = true;
            ParentCtrl.SetImage();
           
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
            
            //GrayScaleEffect gEffect = new GrayScaleEffect();
            //gEffect.DesaturationFactor = 1;


            //ParentCtrl.imageUi.Effect = gEffect;
            //if (ParentCtrl.BorderImageUi.Source != null)
            //{
            //    ParentCtrl.BorderImageUi.Effect = new GrayScaleEffect();
            //    (ParentCtrl.BorderImageUi.Effect as GrayScaleEffect).DesaturationFactor = 1.0;
            //}
            //AForge.Imaging.Filters.Grayscale g = new AForge.Imaging.Filters.Grayscale(0.2125, 0.7154, 0.0721);
            //ParentCtrl.CurrentImage.Image = g.Apply(ParentCtrl.CurrentImage.Image);
            //if (ParentCtrl.EditImageInfo.IsWithBorder)
            //    ParentCtrl.BorderImage.Image = g.Apply(ParentCtrl.BorderImage.Image);
            ////PhotoManip.ImageProcessor.ToGrayscale(ParentCtrl.CurrentImage.Image, null);
            ////if (ParentCtrl.EditImageInfo.IsWithBorder)
            ////    PhotoManip.ImageProcessor.ToGrayscale(ParentCtrl.BorderImage.Image, null);
            //btnGrayScale.IsEnabled = false;
            //btnSepia.IsEnabled = false;
            //ParentCtrl.EditImageInfo.IsGrayScale = true;
            //ParentCtrl.SetImage();
        }

        private void disabledOrEnableAllBtns(bool state)
        {
            btnAddBorder.IsEnabled = state;
            btnAddTextImage.IsEnabled = state;
            btnDecBrightness.IsEnabled = state;
            btnDecContrast.IsEnabled = state;
            btnGrayScale.IsEnabled = state && !ParentCtrl.EditImageInfo.IsGrayScale;
            btnIncBrightness.IsEnabled = state;
            btnIncContrast.IsEnabled = state;
            btnLeftRotate.IsEnabled = state  ;
            btnRightRotate.IsEnabled = state;
            btnSepia.IsEnabled = state && !ParentCtrl.EditImageInfo.IsSepia && !ParentCtrl.EditImageInfo.IsGrayScale;
        }

        private void btnIncBrightness_Click(object sender, RoutedEventArgs e)
        {
            disabledOrEnableAllBtns(false);
            Cursor = Cursors.Wait;
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<IMG.Bitmap, float, string>(PhotoManip.ImageProcessor.SetBrightness),ParentCtrl.CurrentImage.Image, 0.05f, null);
            op.Wait();
            
            ParentCtrl.EditImageInfo.Other = true;
            ParentCtrl.SetImage();
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
        }
        private void btnDecBrightness_Click(object sender, RoutedEventArgs e)
        {
            disabledOrEnableAllBtns(false);
            Cursor = Cursors.Wait;
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<IMG.Bitmap, float, string>(PhotoManip.ImageProcessor.SetBrightness), ParentCtrl.CurrentImage.Image, -0.05f, null);
            op.Wait();
            
            ParentCtrl.EditImageInfo.Other = true;
            
            ParentCtrl.SetImage();
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
        }

        private void btnIncContrast_Click(object sender, RoutedEventArgs e)
        {
            disabledOrEnableAllBtns(false);
            Cursor = Cursors.Wait;
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<IMG.Bitmap, float, string>(PhotoManip.ImageProcessor.SetContrast), ParentCtrl.CurrentImage.Image, 1.10f, null);
            op.Wait();
            
            ParentCtrl.EditImageInfo.Other = true;
            
            ParentCtrl.SetImage();
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
        }

        private void btnDecContrast_Click(object sender, RoutedEventArgs e)
        {
            disabledOrEnableAllBtns(false);
            Cursor = Cursors.Wait;
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<IMG.Bitmap, float, string>(PhotoManip.ImageProcessor.SetContrast), ParentCtrl.CurrentImage.Image, 0.90f, null);
            op.Wait();
            ParentCtrl.EditImageInfo.Other = true;
            ParentCtrl.SetImage();
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
        }

        private void btnRightRotate_Click(object sender, RoutedEventArgs e)
        {

            disabledOrEnableAllBtns(false);
            IMG.Bitmap img;
            Cursor = Cursors.Wait;
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<IMG.Bitmap, float, IMG.Image>(PhotoManip.ImageProcessor.rotateImage), ParentCtrl.CurrentImage.Image, 90f);
            op.Wait();
            img = (IMG.Bitmap)(IMG.Image)op.Result;
            ParentCtrl.RetateContainer();
            ParentCtrl.CurrentImage.Image = img;
            ParentCtrl.CurrentImage.Height = img.Height;
            ParentCtrl.CurrentImage.Width = img.Width;
            ParentCtrl.SetImage();
            ParentCtrl.EditImageInfo.IsRotated = true;
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
            ParentCtrl.ImageTuning.SetFitZoom();

            //double tmpRotate = Rotate;
            //RotateTransform trans = (ParentCtrl.imageUi.RenderTransform as TransformGroup).Children[2] as RotateTransform;
            //DoubleAnimation anim1 = new DoubleAnimation(trans.Angle, 90, TimeSpan.FromSeconds(2));
            ////Rotate += 90;
            //anim1.AccelerationRatio = 0.3;
            //anim1.DecelerationRatio = 0.7;
            //anim1.Completed += new EventHandler(delegate(object s, EventArgs ee) { Rotate += 90; });
            ////DoubleAnimation anim2 = new DoubleAnimation(v.X, newX - v.X, TimeSpan.FromSeconds(5));
            ////trans.CenterX = (ParentCtrl.imageUi.ActualWidth * 0.5);
            ////trans.CenterY = (ParentCtrl.imageUi.ActualHeight * 0.5);
            //trans.BeginAnimation(RotateTransform.AngleProperty, anim1);

            //RotateTransform trans1 = (ParentCtrl.imageContainer.RenderTransform as TransformGroup).Children[2] as RotateTransform;
            //DoubleAnimation anim11 = new DoubleAnimation(trans1.Angle,trans1.Angle- 90, TimeSpan.FromSeconds(0));
            ////Rotate += 90;
            //anim11.AccelerationRatio = 0.3;
            //anim11.DecelerationRatio = 0.7;
            ////DoubleAnimation anim2 = new DoubleAnimation(v.X, newX - v.X, TimeSpan.FromSeconds(5));
            ////trans.CenterX = (ParentCtrl.imageUi.ActualWidth * 0.5);
            ////trans.CenterY = (ParentCtrl.imageUi.ActualHeight * 0.5);
            //trans1.BeginAnimation(RotateTransform.AngleProperty, anim11);
            //ParentCtrl.OriginalPictureSizeInCM = new IMG.SizeF(ParentCtrl.OriginalPictureSizeInCM.Height, ParentCtrl.OriginalPictureSizeInCM.Width);
           
            //if (ParentCtrl.EditImageInfo.IsWithBorder)
            //{
            //    img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage((IMG.Image)ParentCtrl.BorderImage.Image, 90f);
            //    ParentCtrl.BorderImage.Image = img;
            //    ParentCtrl.BorderImage.Height = img.Height;
            //    ParentCtrl.BorderImage.Width = img.Width;
            //}
            //img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage((IMG.Image)ParentCtrl.CurrentImage.Image, 90f);
            //ParentCtrl.CurrentImage.Image = img;
            //ParentCtrl.CurrentImage.Height = img.Height;
            //ParentCtrl.CurrentImage.Width = img.Width;
            //ParentCtrl.SetImage();
            //ParentCtrl.EditImageInfo.IsRotated = true; 
        }

        

        private void btnLeftRotate_Click(object sender, RoutedEventArgs e)
        {
            disabledOrEnableAllBtns(false);
            IMG.Bitmap img;
            Cursor = Cursors.Wait;
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<IMG.Bitmap, float, IMG.Image>(PhotoManip.ImageProcessor.rotateImage), ParentCtrl.CurrentImage.Image, -90f);
            op.Wait();
            img = (IMG.Bitmap)(IMG.Image)op.Result;
            ParentCtrl.RetateContainer();
            ParentCtrl.CurrentImage.Image = img;
            ParentCtrl.CurrentImage.Height = img.Height;
            ParentCtrl.CurrentImage.Width = img.Width;
            ParentCtrl.SetImage();
            ParentCtrl.EditImageInfo.IsRotated = true;
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
            ParentCtrl.ImageTuning.SetFitZoom();

            //RotateTransform trans = (ParentCtrl.imageUi.RenderTransform as TransformGroup).Children[2] as RotateTransform;
            //DoubleAnimation anim1 = new DoubleAnimation(Rotate, (Rotate - 90), TimeSpan.FromSeconds(2));
            //Rotate -= 90;
            //anim1.AccelerationRatio = 0.3;
            //anim1.DecelerationRatio = 0.7;
            ////DoubleAnimation anim2 = new DoubleAnimation(v.X, newX - v.X, TimeSpan.FromSeconds(5));
            //trans.CenterX = (ParentCtrl.imageUi.ActualWidth * 0.5);
            //trans.CenterY = (ParentCtrl.imageUi.ActualHeight * 0.5);
            //trans.BeginAnimation(RotateTransform.AngleProperty, anim1);

            //RotateTransform trans1 = (ParentCtrl.imageContainer.RenderTransform as TransformGroup).Children[2] as RotateTransform;
            //DoubleAnimation anim11 = new DoubleAnimation(trans1.Angle, trans1.Angle + 90, TimeSpan.FromSeconds(0));
            ////Rotate += 90;
            //anim11.AccelerationRatio = 0.3;
            //anim11.DecelerationRatio = 0.7;
            ////DoubleAnimation anim2 = new DoubleAnimation(v.X, newX - v.X, TimeSpan.FromSeconds(5));
            ////trans.CenterX = (ParentCtrl.imageUi.ActualWidth * 0.5);
            ////trans.CenterY = (ParentCtrl.imageUi.ActualHeight * 0.5);
            //trans1.BeginAnimation(RotateTransform.AngleProperty, anim11);
            //ParentCtrl.OriginalPictureSizeInCM = new IMG.SizeF(ParentCtrl.OriginalPictureSizeInCM.Height, ParentCtrl.OriginalPictureSizeInCM.Width);

            //IMG.Bitmap img;
            ////if (ParentCtrl.EditImageInfo.IsWithBorder)
            ////{
            ////    img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage((IMG.Image)ParentCtrl.BorderImage.Image, -90f);
            ////    ParentCtrl.BorderImage.Image = img;
            ////    ParentCtrl.BorderImage.Height = img.Height;
            ////    ParentCtrl.BorderImage.Width = img.Width;
            ////}
            //img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage((IMG.Image)ParentCtrl.CurrentImage.Image, -90f);
            //ParentCtrl.CurrentImage.Image = img;
            //ParentCtrl.CurrentImage.Height = img.Height;
            //ParentCtrl.CurrentImage.Width = img.Width;
            //ParentCtrl.SetImage();
            //ParentCtrl.EditImageInfo.IsRotated = true; 
        }

        private void btnAddBorder_Click(object sender, RoutedEventArgs e)
        {
            disabledOrEnableAllBtns(false);
            ParentCtrl.Cursor = Cursors.Wait;
            ParentCtrl.Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PhotoGUI.CustomControls.PopUpMode.None, PhotoGUI.CustomControls.PopUpMessageMode.Message);
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<WindowMode>(SetUIMode), WindowMode.AddBorder);
            op.Wait();
            ParentCtrl.Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
            ParentCtrl.Popup.Hide();
  
        }

        private void btnAddTextImage_Click(object sender, RoutedEventArgs e)
        {
            disabledOrEnableAllBtns(false);
            Cursor = Cursors.Wait;
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<WindowMode>(SetUIMode), WindowMode.AddText);
            op.Wait();
            Cursor = Cursors.Arrow;
            disabledOrEnableAllBtns(true);
            
  
        }

        private void SetUIMode(WindowMode mode)
        {
            ParentCtrl.SetUIMode(mode);
        }

        private void wpnlImageBorderCtrl_Loaded(object sender, RoutedEventArgs e)
        {
            ParentCtrl = Window.GetWindow(this) as MainWindow;  
        }

        private void btnDoPassport_Click(object sender, RoutedEventArgs e)
        {

            ParentCtrl.SetUIMode(WindowMode.Passport);
            
         }

       
    }
}
