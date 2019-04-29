using System.Windows.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using PhotosLoader;
using System.Windows.Media.Animation;

using System.Windows.Media.Effects;
using PhotoGUI.Calendar;

namespace PhotoGUI.CustomControls
{
    /// <summary>
    /// Interaction logic for ImageTuning.xaml
    /// </summary>
    public partial class ImageTuning : Grid
    {
        //bool isZoomInButtonPressing = false;
        //bool isZoomOutButtonPressing = false;
        CalendarMain ParentCtrl;
        public int MoveVolume { get { return (int)(20*(MoveTolerance.Value*10)); } }
        public double ZoomMoveVolume { get { return (0.1 * MoveTolerance.Value); } }
        UIElement CurrentImage { get {
            var currentImage = ParentCtrl.CurrentImage; return currentImage;
        } 
        }
        //private double ImageX = 0;
        //private double ImageY = 0;
        
        public ImageTuning()
        {
            InitializeComponent();
            //exImageTuning.IsExpanded = true;
            
        }

        private void btnBorderFinished_Click(object sender, RoutedEventArgs e)
        {
            //ParentCtrl.SetBorderFinished();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ParentCtrl.RemoveImage();
            //ParentCtrl.CancelBorderImage();
        }

        private void imgLeftArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_27.png");
        }

        private void imgUpArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_28.png");
        }

        private void imgRightArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_25.png");
        }

        private void imgDownArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_26.png");
        }
        private void imgLeftArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveXTo(i, CurrentImage, MoveVolume);

            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_27g.png");
        }

        private void imgUpArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveYTo(i, CurrentImage, -MoveVolume);

            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_28g.png");
        }

        private void imgRightArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveXTo(i, CurrentImage, -MoveVolume);
            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_25g.png");
        }

        private void imgDownArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveYTo(i, CurrentImage, MoveVolume);
            i.Source = FilesUtils.setImageSourceFromResource("/Collage;component/resources/001_26g.png");
        }

        private void imgZoomIn_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //isZoomInButtonPressing = true;
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Height = 20;
           
           // i.IsEnabled = false;
            SetZoom(i, CurrentImage as FrameworkElement, ZoomMoveVolume, ZoomMoveVolume);
            
        }

        private void imgZoomOut_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Height = 20;
        }

        private void imgZoomIn_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Height = 25;
            //var sg = (TransformGroup)ParentCtrl.imageUi.RenderTransform;
            //var st = sg.Children[0] as ScaleTransform;
            //st.ScaleX += 0.01 ; //(int)((ParentCtrl.BorderImage.Width * 0.7) - ParentCtrl.BorderImage.Width);
            //st.ScaleY += 0.01; //(int)((ParentCtrl.BorderImage.Height * 0.7) - ParentCtrl.BorderImage.Height);
        }

        private void imgZoomOut_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
           // i.IsEnabled = false;
            SetZoom(i, CurrentImage as FrameworkElement, -ZoomMoveVolume, -ZoomMoveVolume);
            i.Height = 25;
            //var sg = (TransformGroup)ParentCtrl.imageUi.RenderTransform;
            //var st = sg.Children[0] as ScaleTransform;
            //st.ScaleX -= 0.01; //(int)((ParentCtrl.BorderImage.Width * 0.7) - ParentCtrl.BorderImage.Width);
            //st.ScaleY -= 0.01; //
        }

       

        private void SetZoom(UIElement button, FrameworkElement target, double newX, double newY)
        {
            //if (!isZoomInButtonPressing) return;
            if (target is TextBlock)
            {
                var sg = (TransformGroup)target.RenderTransform;

                var st = sg.Children[0] as ScaleTransform;
                DoubleAnimation anim1 = new DoubleAnimation(st.ScaleX, (st.ScaleX + newX), TimeSpan.FromMilliseconds(500));
                DoubleAnimation anim2 = new DoubleAnimation(st.ScaleY, (st.ScaleY + newY), TimeSpan.FromMilliseconds(500));
                anim1.AccelerationRatio = 0.0;
                
                anim1.DecelerationRatio = 0.5;
                anim2.AccelerationRatio = 0.0;
                anim2.DecelerationRatio = 0.5;
                anim1.FillBehavior = FillBehavior.Stop;
                anim1.CurrentTimeInvalidated += (sender, e) =>
                {
                    ParentCtrl.AdornerLayer.Update();

                };
                anim2.FillBehavior = FillBehavior.Stop;
                anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { st.ScaleX = (st.ScaleX + newX); button.IsEnabled = true; });
                anim2.Completed += new EventHandler(delegate(object sender, EventArgs e) { st.ScaleY = (st.ScaleY + newY); button.IsEnabled = true; });
                st.BeginAnimation(ScaleTransform.ScaleXProperty, anim1);
                st.BeginAnimation(ScaleTransform.ScaleYProperty, anim2);
            }
            else
            {

                DoubleAnimation anim1 = new DoubleAnimation(target.Width, (target.Width + target.Width * newX), TimeSpan.FromMilliseconds(500));
                DoubleAnimation anim2 = new DoubleAnimation(target.Height, (target.Height + target.Height * newY), TimeSpan.FromMilliseconds(500));
                anim1.AccelerationRatio = 0.0;
                anim1.DecelerationRatio = 0.5;
                anim2.AccelerationRatio = 0.0;
                anim2.DecelerationRatio = 0.5;
                anim1.FillBehavior = FillBehavior.Stop;
                anim2.FillBehavior = FillBehavior.Stop;
                anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { target.Width += (target.Width * newX); button.IsEnabled = true; });
                anim2.Completed += new EventHandler(delegate(object sender, EventArgs e) { target.Height += (target.Height * newY); button.IsEnabled = true; });
                //DoubleAnimation anim2 = new DoubleAnimation(v.X, newX - v.X, TimeSpan.FromSeconds(5));
                target.BeginAnimation(FrameworkElement.WidthProperty, anim1);
                target.BeginAnimation(FrameworkElement.HeightProperty, anim2);

            }        
        }

        private void grdImageBorderCtrl_Loaded(object sender, RoutedEventArgs e)
        {
            ParentCtrl = Window.GetWindow(this) as CalendarMain;
            btnPictureSelectLeft.IsEnabled = false;
            btnPictureSelectRight.IsEnabled = false;
           
        }

        public void MoveXTo(UIElement button, UIElement target, double newX)
        {
           
            TranslateTransform trans = (target.RenderTransform as TransformGroup).Children[3] as TranslateTransform;

            DoubleAnimation anim1 = new DoubleAnimation(trans.X, (trans.X + newX), TimeSpan.FromMilliseconds(500));
          //ImageX += newX; 
            anim1.AccelerationRatio = 0.0;
            anim1.DecelerationRatio = 0.5;
            anim1.FillBehavior = FillBehavior.Stop;
            anim1.CurrentTimeInvalidated += (sender, e) =>
            {
                ParentCtrl.AdornerLayer.Update();
            };
            anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { trans.X = (trans.X + newX); button.IsEnabled = true; });
            trans.BeginAnimation(TranslateTransform.XProperty, anim1);
           // ParentCtrl.EditImageInfo.IsMove = true;
            //trans.BeginAnimation(TranslateTransform.YProperty, anim2);
        }

        public void MoveYTo(UIElement button, UIElement target, double newY)
        {
           
            TranslateTransform trans = (target.RenderTransform as TransformGroup).Children[3] as  TranslateTransform;
            DoubleAnimation anim1 = new DoubleAnimation(trans.Y, (trans.Y + newY), TimeSpan.FromMilliseconds(500));
            //ImageY +=newY;
            anim1.AccelerationRatio = 0.0;
            anim1.DecelerationRatio = 0.5;
            anim1.FillBehavior = FillBehavior.Stop;
            anim1.CurrentTimeInvalidated += (sender, e) =>
            {
                ParentCtrl.AdornerLayer.Update();
                
            };
            anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { trans.Y = (trans.Y + newY); button.IsEnabled = true; });
            trans.BeginAnimation(TranslateTransform.YProperty, anim1);

            //trans.BeginAnimation(TranslateTransform.YProperty, anim2);
        }

        public void ResetPosition()
        {
           

            var renderGroup = (TransformGroup)CurrentImage.RenderTransform;
            var translateTransform = renderGroup.Children[3] as TranslateTransform;
            var scaleTransform = renderGroup.Children[0] as ScaleTransform;
            translateTransform.Y = 0;
            translateTransform.X = 0;
            scaleTransform.ScaleX = 1;
            scaleTransform.ScaleY = 1;

        }
           

        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            //ParentCtrl.imageUi.Stretch = Stretch.Uniform;
            ResetPosition();
        }

     

        private void imgBringBack_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Height = 20;
        }

        private void imgBringBack_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Height = 25;
            ParentCtrl.AsyncBringFrontOrBack(false);
            //int currentImageIndex = ParentCtrl.imageContainer.Children.IndexOf(ParentCtrl.CurrentImage);

            //ParentCtrl.imageContainer.Children.Remove(ParentCtrl.CurrentImage);
            //ParentCtrl.imageContainer.Children.Insert(currentImageIndex - 1, ParentCtrl.CurrentImage);
            //if (currentImageIndex + 1 == ParentCtrl.imageContainer.Children.Count)
            //    imgBringFront.IsEnabled = false;
            //ParentCtrl.SetCurrentImagesButtons();
        }

        private void imgBringFront_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Height = 20;
        }

        

        private void imgBringFront_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            Image i = sender as Image;
            i.Height = 25;
            ParentCtrl.AsyncBringFrontOrBack(true);

            //int currentImageIndex = ParentCtrl.imageContainer.Children.IndexOf(ParentCtrl.CurrentImage);

            //ParentCtrl.imageContainer.Children.Remove(CurrentImage);
            //ParentCtrl.imageContainer.Children.Insert(currentImageIndex + 1,ParentCtrl.CurrentImage);
            //if (currentImageIndex + 1 == ParentCtrl.imageContainer.Children.Count)
            //    imgBringFront.IsEnabled = false;
            //ParentCtrl.SetCurrentImagesButtons();
        }

        private void imgRightTend_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void imgRightTend_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            RotateTransform trans = (ParentCtrl.CurrentImage.RenderTransform as TransformGroup).Children[2] as RotateTransform;
            DoubleAnimation anim1 = new DoubleAnimation(trans.Angle, (trans.Angle + 10), TimeSpan.FromMilliseconds(0));
            anim1.AccelerationRatio = 0.3;
            anim1.DecelerationRatio = 0.7;
            anim1.CurrentStateInvalidated += (s, ea) =>
            {
                ParentCtrl.AdornerLayer.Update();

            };
            trans.BeginAnimation(RotateTransform.AngleProperty, anim1);
        }

        private void imgLeftTend_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void imgLeftTend_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            RotateTransform trans = (ParentCtrl.CurrentImage.RenderTransform as TransformGroup).Children[2] as RotateTransform;
            DoubleAnimation anim1 = new DoubleAnimation(trans.Angle, (trans.Angle - 10), TimeSpan.FromMilliseconds(0));
            anim1.AccelerationRatio = 0.3;
            anim1.DecelerationRatio = 0.7;
            anim1.CurrentStateInvalidated += (s, ea) =>
            {
                ParentCtrl.AdornerLayer.Update();

            };
            trans.BeginAnimation(RotateTransform.AngleProperty, anim1);
        }

       
        private void cbDropShadow_Checked(object sender, RoutedEventArgs e)
        {
            DropShadowBitmapEffect d = new DropShadowBitmapEffect();
            d.Color = Colors.Black;
            d.Direction = 315;
            d.Softness = 10;
            CurrentImage.BitmapEffect = d;
        }

        private void cbDropShadow_Unchecked(object sender, RoutedEventArgs e)
        {
            CurrentImage.BitmapEffect = null;
        }

        private void btnPictureSelectLeft_Click(object sender, RoutedEventArgs e)
        {
            ParentCtrl.SetCurrentImage(System.Windows.Controls.ExpandDirection.Left);
        }

        private void btnPictureSelectRight_Click(object sender, RoutedEventArgs e)
        {
            ParentCtrl.SetCurrentImage(System.Windows.Controls.ExpandDirection.Right);
        }

       

        

        

       

       

       
        

        
    }
}
