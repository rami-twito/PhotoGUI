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
using PhotosLoader;
using System.Windows.Media.Animation;
using PhotoGUI.Helpers.Misc;

namespace AdvancedEdit.CustomControls
{
    /// <summary>
    /// Interaction logic for ImageTuning.xaml
    /// </summary>
    public partial class ImageTuning : Grid
    {
        MainWindow ParentCtrl;
        //public int MoveVolume { get { if (ParentCtrl.EditImageInfo.IsPassport) return 10; else return 20; } }
        public int MoveVolume { get { return (int)(5 * (MoveTolerance.Value * 10)); } }
        public double ZoomMoveVolume { get { return (0.1 * MoveTolerance.Value); } }
        UIElement CurrentImage { get {
            var currentImage = (ParentCtrl.CurrentTuningImage == TuningImage.BaseImage ? ParentCtrl.imageUi  as UIElement: ParentCtrl.textBlock); return currentImage;
        } 
        }
        //private double ImageX = 0;
        //private double ImageY = 0;
        
        public ImageTuning()
        {
            InitializeComponent();
            exImageTuning.IsExpanded = true;
            
        }

        private void btnBorderFinished_Click(object sender, RoutedEventArgs e)
        {
            ParentCtrl.SetBorderFinished();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            ResetPosition();
            ParentCtrl.CancelBorderImage();
        }

        private void imgLeftArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_27.png");
        }

        private void imgUpArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_28.png");
        }

        private void imgRightArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_25.png");
        }

        private void imgDownArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_26.png");
        }
        private void imgLeftArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveXTo(i, CurrentImage, MoveVolume);
            
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_27g.png");
        }

        private void imgUpArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveYTo(i, CurrentImage, -MoveVolume);
           
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_28g.png");
        }

        private void imgRightArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveXTo(i, CurrentImage, -MoveVolume);
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_25g.png");
        }

        private void imgDownArrow_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.IsEnabled = false;
            MoveYTo(i, CurrentImage, MoveVolume);
            i.Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/001_26g.png");
        }

        private void imgZoomIn_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Height = 20;
        }

        private void imgZoomOut_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Height = 20;
        }

        private void imgZoomIn_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.IsEnabled = false;
            SetZoom(i, CurrentImage as FrameworkElement, ZoomMoveVolume, ZoomMoveVolume);
             i.Height = 25;
            //var sg = (TransformGroup)ParentCtrl.imageUi.RenderTransform;
            //var st = sg.Children[0] as ScaleTransform;
            //st.ScaleX += 0.01 ; //(int)((ParentCtrl.BorderImage.Width * 0.7) - ParentCtrl.BorderImage.Width);
            //st.ScaleY += 0.01; //(int)((ParentCtrl.BorderImage.Height * 0.7) - ParentCtrl.BorderImage.Height);
        }

        private void imgZoomOut_MouseUp(object sender, MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.IsEnabled = false;

            SetZoom(i, CurrentImage as FrameworkElement, -ZoomMoveVolume, -ZoomMoveVolume);
            i.Height = 25;
            //var sg = (TransformGroup)ParentCtrl.imageUi.RenderTransform;
            //var st = sg.Children[0] as ScaleTransform;
            //st.ScaleX -= 0.01; //(int)((ParentCtrl.BorderImage.Width * 0.7) - ParentCtrl.BorderImage.Width);
            //st.ScaleY -= 0.01; //
        }

        private void SetImageContainerSize()
        {
            //if (ParentCtrl.EditImageInfo.IsWithBorder)
            //{
            //    ParentCtrl.imageContainer.Height = ParentCtrl.BorderImageUi.ActualHeight;
            //    ParentCtrl.imageContainer.Width = ParentCtrl.BorderImageUi.ActualWidth;
            //}
            //else
            //{
            //    ParentCtrl.imageContainer.Height = ParentCtrl.imageUi.ActualHeight;
            //    ParentCtrl.imageContainer.Width = ParentCtrl.imageUi.ActualWidth;
            //}
        }

        private void SetZoom(UIElement button, FrameworkElement target, double newX, double newY)
        {
            SetImageContainerSize();
            var sg = (TransformGroup)target.RenderTransform;

            var st = sg.Children[0] as ScaleTransform;
            DoubleAnimation anim1 = new DoubleAnimation(st.ScaleX, (st.ScaleX + newX), TimeSpan.FromMilliseconds(500));
            DoubleAnimation anim2 = new DoubleAnimation(st.ScaleY, (st.ScaleY + newY), TimeSpan.FromMilliseconds(500));
            anim1.AccelerationRatio = 0.0;
            anim1.DecelerationRatio = 0.5;
            anim2.AccelerationRatio = 0.0;
            anim2.DecelerationRatio = 0.5;
            anim1.FillBehavior = FillBehavior.Stop;
            anim2.FillBehavior = FillBehavior.Stop;
            anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { st.ScaleX = (st.ScaleX + newX); button.IsEnabled = true; });
            anim2.Completed += new EventHandler(delegate(object sender, EventArgs e) { st.ScaleY = (st.ScaleY + newY); button.IsEnabled = true; });
            //DoubleAnimation anim2 = new DoubleAnimation(v.X, newX - v.X, TimeSpan.FromSeconds(5));
            st.BeginAnimation(ScaleTransform.ScaleXProperty, anim1);
            st.BeginAnimation(ScaleTransform.ScaleYProperty, anim2);

            // TODO : Remove Remark If Zoom By Size
            //DoubleAnimation anim1 = new DoubleAnimation(target.Width, (target.Width + target.Width * newX), TimeSpan.FromMilliseconds(500));
            //DoubleAnimation anim2 = new DoubleAnimation(target.Height, (target.Height + target.Height * newY), TimeSpan.FromMilliseconds(500));
            //anim1.AccelerationRatio = 0.0;
            //anim1.DecelerationRatio = 0.5;
            //anim2.AccelerationRatio = 0.0;
            //anim2.DecelerationRatio = 0.5;
            //anim1.FillBehavior = FillBehavior.Stop;
            //anim2.FillBehavior = FillBehavior.Stop;
            //anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { target.Width += (target.Width * newX); button.IsEnabled = true; });
            //anim2.Completed += new EventHandler(delegate(object sender, EventArgs e) { target.Height += (target.Height * newY); button.IsEnabled = true; });
            ////DoubleAnimation anim2 = new DoubleAnimation(v.X, newX - v.X, TimeSpan.FromSeconds(5));
            //target.BeginAnimation(Image.WidthProperty, anim1);
            //target.BeginAnimation(Image.HeightProperty, anim2);
           

           
                       
        }

        private void grdImageBorderCtrl_Loaded(object sender, RoutedEventArgs e)
        {
            ParentCtrl = Window.GetWindow(this) as MainWindow;
            exImageTuning.Expanded += ImageTextTuning_Expanded;
            exImageTuning.Collapsed += ImageTextTuning_Collapsed;
            exTextTuning.Expanded += ImageTextTuning_Expanded;
            exTextTuning.Collapsed += ImageTextTuning_Collapsed;
           
        }

        public void MoveXTo(UIElement button, UIElement target, double newX)
        {
            SetImageContainerSize();
            TranslateTransform trans = (target.RenderTransform as TransformGroup).Children[3] as TranslateTransform;

            DoubleAnimation anim1 = new DoubleAnimation(trans.X, (trans.X + newX), TimeSpan.FromMilliseconds(500));
          //ImageX += newX; 
            anim1.AccelerationRatio = 0.0;
            anim1.DecelerationRatio = 0.5;
            anim1.FillBehavior = FillBehavior.Stop;
            anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { trans.X = (trans.X + newX); button.IsEnabled = true; });
            trans.BeginAnimation(TranslateTransform.XProperty, anim1);
            ParentCtrl.EditImageInfo.IsMove = true;
            //trans.BeginAnimation(TranslateTransform.YProperty, anim2);
        }

        public void MoveYTo(UIElement button, UIElement target, double newY)
        {
            SetImageContainerSize();
            TranslateTransform trans = (target.RenderTransform as TransformGroup).Children[3] as  TranslateTransform;
            DoubleAnimation anim1 = new DoubleAnimation(trans.Y, (trans.Y + newY), TimeSpan.FromMilliseconds(500));
            //ImageY +=newY;
            anim1.AccelerationRatio = 0.0;
            anim1.DecelerationRatio = 0.5;
            anim1.FillBehavior = FillBehavior.Stop;
            anim1.Completed += new EventHandler(delegate(object sender, EventArgs e) { trans.Y = (trans.Y + newY); button.IsEnabled = true; });
            trans.BeginAnimation(TranslateTransform.YProperty, anim1);

            //trans.BeginAnimation(TranslateTransform.YProperty, anim2);
        }

        public void ResetPosition()
        {
            UIElement currentUiElement = null;
            if (ParentCtrl.CurrentTuningImage == TuningImage.BaseImage)
                currentUiElement = ParentCtrl.imageUi;
            else if (ParentCtrl.CurrentTuningImage == TuningImage.Text)
                currentUiElement = ParentCtrl.textBlock;

            var renderGroup = (TransformGroup)currentUiElement.RenderTransform;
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

        private void btnAutoFit_Click(object sender, RoutedEventArgs e)
        {
            //ParentCtrl.imageUi.Stretch = Stretch.UniformToFill;
            SetFitZoom();
        }

        public void SetFitZoom()
        {
            if (ParentCtrl.imageUi.ActualHeight < ParentCtrl.imageContainer.ActualHeight)
            {
                float res = (float)(ParentCtrl.imageContainer.ActualHeight / ParentCtrl.imageUi.ActualHeight);
                //res = (res -1);
                res = (float)(res + 0.01);
                SetFitZoom(ParentCtrl.imageUi, res, res);

            }

            if (ParentCtrl.imageUi.ActualWidth < ParentCtrl.imageContainer.ActualWidth)
            {
                float res = (float)(ParentCtrl.imageContainer.ActualWidth / ParentCtrl.imageUi.ActualWidth);
                //res = (res - 1);
                res = (float)(res + 0.01);
                SetFitZoom(ParentCtrl.imageUi, res, res);
            }
        }

        private void SetFitZoom(UIElement target, double newX, double newY)
        {
            SetImageContainerSize();
            var sg = (TransformGroup)target.RenderTransform;
            var st = sg.Children[0] as ScaleTransform;
            st.ScaleX = newX;
            st.ScaleY = newY;
            ParentCtrl.EditImageInfo.IsMove = true;
        }

        public void ToggleTuningElement(TuningImage tuningImage=TuningImage.Auto)
        {
            if (tuningImage == TuningImage.Auto)
                ParentCtrl.CurrentTuningImage = (ParentCtrl.CurrentTuningImage == TuningImage.BaseImage ? TuningImage.Text : TuningImage.BaseImage);
            else
                ParentCtrl.CurrentTuningImage = tuningImage;
            exImageTuning.IsEnabled = (ParentCtrl.CurrentTuningImage == TuningImage.Text);// Content = (ParentCtrl.CurrentTuningImage == TuningImage.BaseImage ? "הזז טקסט" : "הזז תמונה");
            exTextTuning.IsEnabled = (ParentCtrl.CurrentTuningImage == TuningImage.BaseImage);
            btnAutoFitWrap.IsEnabled = (ParentCtrl.CurrentTuningImage == TuningImage.BaseImage);
        }

        private void btnToggleTuningElement_Click(object sender, RoutedEventArgs e)
        {
            //if((sender as Expander).
            ToggleTuningElement();
        }

       

        private void ImageTextTuning_Collapsed(object sender, RoutedEventArgs e)
        {
            ToggleTuningElement();
        }

        private void ImageTextTuning_Expanded(object sender, RoutedEventArgs e)
        {
            ToggleTuningElement();
        }

        
        

        
    }
}
