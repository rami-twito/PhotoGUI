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
using IMG=System.Drawing;
using System.Windows.Markup;

using System.Windows.Interop;
using System.Windows.Media.Animation;
using System.IO;
using System.Globalization;
using AdvancedEdit.CustomControls;
using AdvancedEdit;
using PhotoGUI.Helpers;
using PhotoManip;
using PhotoGUI.CustomControls;
using System.Windows.Threading;
using PhotoGUI.Helpers.Misc;
using PhotoGUI.Helpers.Interfaces;




namespace AdvancedEdit
{


     public delegate void ItemSelectedHandler(object Sender, ItemSelectedEventArgs e);
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window,ITextControl
    {
        public event ItemSelectedHandler ItemSelected;
       // private int imageTop = 0;
        DrawingGroup dGroup = new DrawingGroup();
        public ImageProperties   CurrentImage{get;set;}
        public ImageProperties BorderImage{get;set;}
        public EditImageInfo EditImageInfo = new EditImageInfo();
        public WindowMode CurrentUIMode { get; set; }
        public TuningImage CurrentTuningImage { get; set; }
        public IMG.SizeF OriginalPictureSizeInCM { get; set; }
        public IMG.SizeF ActualPictureSize { get; set; }
        public IMG.Bitmap OriginalImage { get; set; }
        public IMG.Bitmap LastBorder { get; set; }
        //public MainWindow()
        //{
        //    InitializeComponent();
        //    CurrentImage = new ImageProperties();
        //    //BorderImage = new ImageProperties();
        //}

        public MainWindow(IMG.Bitmap originalImage, IMG.Bitmap image, IMG.SizeF size,IMG.Bitmap lastBorder)
        {
            InitializeComponent();
            OriginalPictureSizeInCM = size;
            CurrentImage = new ImageProperties();
            CurrentImage.Image = image;
            OriginalImage = originalImage;
            Popup.SetParent(grdAllPage);
            LastBorder = lastBorder;
            if(LastBorder!=null)
            imgLastBorder.Source = Imaging.CreateBitmapSourceFromHBitmap(lastBorder.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            this.ContentRendered += new EventHandler(MainWindow_ContentRendered);
        }

        void MainWindow_ContentRendered(object sender, EventArgs e)
        {
            
            ImageTuning.SetFitZoom();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                
                //float pRatio = ImageProcessor.ImageUtils.GetPercentageRatio(OriginalPictureSizeInCM.Height, OriginalPictureSizeInCM.Width);
                //float value = ImageProcessor.ImageUtils.GetValueByPercent(pRatio, (float)imageContainer.ActualHeight);
                //ActualPictureSize = new IMG.SizeF(value, (float)imageContainer.ActualHeight);

                //if (OriginalPictureSizeInCM.Width > OriginalPictureSizeInCM.Height)
                //{
                //    imageContainer.Width = ActualPictureSize.Height;
                //    imageContainer.Height = ActualPictureSize.Width;
                //}
                //else
                //{
                //    imageContainer.Width = ActualPictureSize.Width;
                //    imageContainer.Height = ActualPictureSize.Height;
                //}

                imageContainer.Width = OriginalPictureSizeInCM.Width * 100;
                imageContainer.Height = OriginalPictureSizeInCM.Height * 100;
               
                // TODO : Remove Remark If Zoom By Size
                //imageUi.Width = imageContainer.Width;
                //imageUi.Height = imageContainer.Height;
               
                ActualPictureSize = new IMG.SizeF((float)imageContainer.Width, (float)imageContainer.Height);
                CurrentTuningImage = TuningImage.BaseImage;
                imageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(CurrentImage.Image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                
                ExpImageManip.Collapsed += Expander_Collapsed;
                ExpImageManip.Expanded += Expander_Expanded;
                ExpImageTuning.Collapsed += Expander_Collapsed;
                ExpImageTuning.Expanded += Expander_Expanded;
                ExpImageManip.IsEnabled = false;
                
            }
            catch (Exception ex)
            {
            }



        }

        

        public void CancelBorderImage()
        {
            if (CurrentTuningImage == TuningImage.BaseImage)
            {
                this.BorderImageUi.Source = null;
                this.BorderImage = null;
                EditImageInfo.IsWithBorder = false;
            }
            else
            {
                this.textBlock.Text = null;
                EditImageInfo.IsWithText = false;
            }

            SetUIMode(WindowMode.EditImage);
        }

        public void SetBorderFinished()
        {
            SetUIMode(WindowMode.EditImage);
        }
            

        public void SetBorderImage(IMG.Bitmap image)
        {
            //this.BorderImage = image;
            //System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(OriginalPictureSizeInCM.Height, OriginalPictureSizeInCM.Width);
            if (image != null)
            {
                this.BorderImage = new ImageProperties();
                // this.BorderImage.Image = ImageProcessor.ImageUtils.SetBorderSizeAsImageSize(image, pf.Y, pf.X);
                this.BorderImage.Image = image;
                //BorderImage.Image.MakeTransparent();
                BorderImageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(BorderImage.Image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                CurrentTuningImage = TuningImage.BaseImage;
                EditImageInfo.IsWithBorder = true;
                SetUIMode(WindowMode.ImageTuning);
                imgLastBorder.Source = Imaging.CreateBitmapSourceFromHBitmap(BorderImage.Image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
                LastBorder = image;
                EditImageInfo.LastBorder = image;
            }
            else
                SetUIMode(WindowMode.EditImage);
          // ImageManip.btnLeftRotate.IsEnabled = false;
          //  ImageManip.btnRightRotate.IsEnabled = false;
            
        }

        public void RetateContainer()
        {
           
                OriginalPictureSizeInCM = new IMG.SizeF(OriginalPictureSizeInCM.Height, OriginalPictureSizeInCM.Width);

                ActualPictureSize = new IMG.SizeF(ActualPictureSize.Height, ActualPictureSize.Width);
            
            //ActualPictureSize.X = ActualPictureSize.Y;
            //ActualPictureSize.Y = tmp;
            //imageContainer.MaxHeight = ActualPictureSize.X;
            //imageContainer.MaxWidth = ActualPictureSize.Y;
                if (OriginalPictureSizeInCM.Width > OriginalPictureSizeInCM.Height)
                {
                    imageContainer.Width = (ActualPictureSize.Width > ActualPictureSize.Height ? ActualPictureSize.Width : ActualPictureSize.Height);
                    imageContainer.Height = (ActualPictureSize.Width > ActualPictureSize.Height ? ActualPictureSize.Height : ActualPictureSize.Width);

                }
                else
                {
                    imageContainer.Width = (ActualPictureSize.Width > ActualPictureSize.Height ? ActualPictureSize.Height : ActualPictureSize.Width);
                    imageContainer.Height = (ActualPictureSize.Width > ActualPictureSize.Height ? ActualPictureSize.Width : ActualPictureSize.Height);
                }
             // TODO : Remove Remark If Zoom By Size
            //imageUi.Width = imageContainer.Width;
            //imageUi.Height = imageContainer.Height;

        }

        //private void Button_Click(object sender, RoutedEventArgs e)
        //{
        //    //imageTop += 3;
        //    MoveTo(imageUi,0,imageTop);
        //    //ImageDrawing idImage = new ImageDrawing(Imaging.CreateBitmapSourceFromHBitmap(image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions()), new Rect(new System.Windows.Point(imageTop, 0), new System.Windows.Size(image.Width, image.Height)));
        //    //dGroup.Children[0] = idImage;
        //}

        public void SetImage()
        {
            //ImageDrawing idBorderImage = new ImageDrawing( Imaging.CreateBitmapSourceFromHBitmap(BorderImage.GetHbitmap() , IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions()), new Rect(new System.Windows.Size(image.Width, image.Height)));
            imageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(CurrentImage.Image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            if(this.BorderImage!=null)
                BorderImageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(BorderImage.Image.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
        }

        public void AddText(string text, FontFamily fontFamily, FontSize fontSize, Color color)
        {
            textBlock.Text = text;
            textBlock.FontFamily = fontFamily;
            textBlock.FontSize = fontSize.Size+30;
            textBlock.Foreground = new SolidColorBrush(color);
            CurrentTuningImage = TuningImage.Text;
            EditImageInfo.IsWithText = true;
            ImageTuning.ToggleTuningElement(TuningImage.Text);
            //ImageTuning.btnTuningTextFinish.Visibility = System.Windows.Visibility.Visible;
            ImageTuning.btnToggleTuningElementWrap.Visibility = System.Windows.Visibility.Visible;
            //ImageTuning.btnAutoFitWrap.IsEnabled = false;
            SetUIMode(WindowMode.ImageTuning);
           // textBlock.Foreground = Brushes. color.;
        }



        private IMG.Bitmap CaptureScreen(Visual target, double scale, int quality)
        {
            if (target == null)
            {
                return null;
            }
            System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(OriginalPictureSizeInCM.Height, OriginalPictureSizeInCM.Width);

            Rect bounds = VisualTreeHelper.GetDescendantBounds(target);
            RenderTargetBitmap rtb = new RenderTargetBitmap((int)(bounds.Width ),
                                                            (int)(bounds.Height),
                                                            96,
                                                            96,
                                                            PixelFormats.Pbgra32);
            DrawingVisual dv = new DrawingVisual();
            using (DrawingContext ctx = dv.RenderOpen())
            {
                VisualBrush vb = new VisualBrush(target);
                ctx.DrawRectangle(vb, null, new Rect(new Point(),bounds.Size));
            }
            rtb.Render(dv);
            JpegBitmapEncoder jpgEncoder = new JpegBitmapEncoder();

            jpgEncoder.QualityLevel = quality;
            jpgEncoder.Frames.Add(BitmapFrame.Create(rtb));

            jpgEncoder.FlipHorizontal = true;
            IMG.Bitmap returnValue;
            using (MemoryStream outputStream = new MemoryStream())
            {
                jpgEncoder.Save(outputStream);
                returnValue = new IMG.Bitmap(outputStream,true);//.FromStream(outputStream,true,true);
                outputStream.Flush();
                outputStream.Close();

            }

           

            return returnValue;

        }


        public  IMG.Image GetJpgImage( Grid source, double scale, int quality)
        {
           // Size size = new Size(source.Width, source.Height);
            // Measure and arrange the surface
            // VERY IMPORTANT
            //source.Measure(size);
            //source.Arrange(new Rect(size));
            //System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(OriginalPictureSizeInCM.Height, OriginalPictureSizeInCM.Width);
            RenderOptions.SetBitmapScalingMode(source, BitmapScalingMode.Fant);
            double actualHeight = source.Height;// pf.X;// (BorderImage != null ? BorderImage.Height : CurrentImage.Height);// source.RenderSize.Height;
            double actualWidth = source.Width;// pf.Y;// (BorderImage != null ? BorderImage.Width : CurrentImage.Width); //source.RenderSize.Width;
            double renderHeight = actualHeight * scale;
            double renderWidth = actualWidth * scale;
            RenderTargetBitmap renderTarget = new RenderTargetBitmap((int)renderWidth,
            (int)actualHeight, 96, 96, PixelFormats.Pbgra32);
            //imageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(OriginalImage.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            VisualBrush sourceBrush = new VisualBrush(source);
             
            DrawingVisual drawingVisual = new DrawingVisual();
            
            DrawingContext drawingContext = drawingVisual.RenderOpen();
            using (drawingContext)
            {
                //drawingContext.PushTransform(new ScaleTransform(scale, scale));
                drawingContext.DrawRectangle(sourceBrush, null, new Rect(new Point(0, 0), new Point(renderWidth, renderHeight)));
            }

            renderTarget.Render(drawingVisual);

            //BitmapFrame frame = BitmapFrame.Create(renderTarget);
            //BmpBitmapEncoder bmpEncoder = new BmpBitmapEncoder();
            //bmpEncoder.QualityLevel = quality;
            //bmpEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            //bmpEncoder.FlipHorizontal = true;


            JpegBitmapEncoder jpgEncoder = new JpegBitmapEncoder();
            
            jpgEncoder.QualityLevel = quality;
            jpgEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            jpgEncoder.FlipHorizontal = true;
            IMG.Image returnValue;
            using (MemoryStream outputStream = new MemoryStream())
            {
                jpgEncoder.Save(outputStream);
                returnValue = new IMG.Bitmap(outputStream);//.FromStream(outputStream,true,true);
                outputStream.Flush();
                outputStream.Close();
                
            }

            //PngBitmapEncoder pngEncoder = new PngBitmapEncoder();

            //pngEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            //using (MemoryStream outputStream = new MemoryStream())
            //{
            //    pngEncoder.Save(outputStream);
            //    FileStream pageOutStream = new FileStream(@"C:\destinationPhotos\ggtt1.jpg", FileMode.Create, System.IO.FileAccess.Write);
            //    outputStream.WriteTo(pageOutStream);
            //    pageOutStream.Close();
            //   // returnValue = new IMG.Bitmap(outputStream, true);//.FromStream(outputStream,true,true);
            //    outputStream.Flush();
            //    outputStream.Close();
            //}
            ////PhotoManip.ImageProcessor.SetContrast(returnValue, 1.20f, null);
            ////Byte[] _imageArray;
            //jpgEncoder = new JpegBitmapEncoder();

            //jpgEncoder.QualityLevel = quality;
            //jpgEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            //jpgEncoder.FlipHorizontal = true;
            //using (FileStream fileStream = new FileStream(@"c:\destinationPhotos\dddd.jpg", FileMode.Create))
            //{
            //    jpgEncoder.Save(fileStream);
            //    fileStream.Flush();
            //    fileStream.Close();
            //}

            //using (MemoryStream outputStream = new MemoryStream())
            //{

            //    jpgEncoder.Save(outputStream);

            //    _imageArray = outputStream.ToArray();

            //}

            return returnValue ;

        }

        
        public IMG.Image GetJpgImage1(UIElement source, double scale, int quality)
        {
            System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(OriginalPictureSizeInCM.Height, OriginalPictureSizeInCM.Width);
            RenderOptions.SetBitmapScalingMode(source, BitmapScalingMode.Fant);
            double actualHeight = pf.X;// (BorderImage != null ? BorderImage.Height : CurrentImage.Height);// source.RenderSize.Height;
            double actualWidth = pf.Y;// (BorderImage != null ? BorderImage.Width : CurrentImage.Width); //source.RenderSize.Width;
            double renderHeight = actualHeight * scale;
            double renderWidth = actualWidth * scale;
            RenderTargetBitmap renderTarget = new RenderTargetBitmap((int)renderWidth, (int)renderHeight, 96, 96, PixelFormats.Pbgra32);

            VisualBrush sourceBrush = new VisualBrush(source);

            DrawingVisual drawingVisual = new DrawingVisual();

            DrawingContext drawingContext = drawingVisual.RenderOpen();
            using (drawingContext)
            {
                drawingContext.PushTransform(new ScaleTransform(scale, scale));
               // var sg = (TransformGroup)imageUi.RenderTransform;
                //var st = sg.Children[0] as ScaleTransform;
                //drawingContext.DrawImage(imageUi.Source, new Rect(new Point(st.ScaleX, st.ScaleY), new Size(actualWidth, actualHeight)));
                drawingContext.DrawRectangle(sourceBrush, null, new Rect(new Point(0, 0), new Point(actualWidth, actualHeight)));
            }

            renderTarget.Render(drawingVisual);

            //BitmapFrame frame = BitmapFrame.Create(renderTarget);
            //BmpBitmapEncoder bmpEncoder = new BmpBitmapEncoder();
            //bmpEncoder.QualityLevel = quality;
            //bmpEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            //bmpEncoder.FlipHorizontal = true;


            JpegBitmapEncoder jpgEncoder = new JpegBitmapEncoder();

            jpgEncoder.QualityLevel = quality;
            jpgEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            jpgEncoder.FlipHorizontal = true;
            IMG.Image returnValue;
            using (MemoryStream outputStream = new MemoryStream())
            {
                jpgEncoder.Save(outputStream);
                returnValue = new IMG.Bitmap(outputStream);//.FromStream(outputStream,true,true);
                outputStream.Flush();
                outputStream.Close();

            }
            //AForge.Imaging.Filters.ContrastCorrection g = new AForge.Imaging.Filters.ContrastCorrection(1.10d);
            //returnValue = g.Apply(returnValue as IMG.Bitmap);
            //IMG.Graphics g = IMG.Graphics.FromImage(returnValue);
            //PhotoManip.ImageProcessor.SetContrast(returnValue, 1.40f, null);
            //Byte[] _imageArray;

            //using (FileStream fileStream = new FileStream(@"c:\destinationPhotos\dddd.jpg", FileMode.Create))
            //{
            //    jpgEncoder.Save(fileStream);
            //    fileStream.Flush();
            //    fileStream.Close();
            //}

            //using (MemoryStream outputStream = new MemoryStream())
            //{

            //    jpgEncoder.Save(outputStream);

            //    _imageArray = outputStream.ToArray();

            //}

            return returnValue;

        }

        private IMG.Bitmap setPassport()
        {
            IMG.Image image =  GetJpgImage(imageContainer, 1, 100);//CaptureScreen(imageContainer, 1, 100);
            System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels((float)15, (float)10);
            IMG.Bitmap b = new IMG.Bitmap((int)pf.X, (int)pf.Y);
            IMG.Graphics g = IMG.Graphics.FromImage((IMG.Image)b);
            g.FillRectangle(IMG.Brushes.White, 0, 0, b.Width, b.Height);
            g.InterpolationMode = IMG.Drawing2D.InterpolationMode.HighQualityBicubic;
            int images = EditImageInfo.PassportType.Images;
            int rows = (images > 3 ? 2 : 1);
            int imagesPerRow = (images > 3 ? images / 2 : images);
            int currentImageInRow = 0;
            int currentRow = 0;
            for(int i=0;i<images;i++)
            {
                
               // if(i==0)
                
                    g.DrawImage(image, ((b.Width - ((image.Width * imagesPerRow) + (20 * imagesPerRow))) / imagesPerRow) + ((image.Width + 20) * currentImageInRow), ((b.Height - image.Height * rows) / 2) + (currentRow>0?image.Height+10:0), image.Width, image.Height);
               // else
                //    g.DrawImage(image, ((b.Width - ((image.Width * imagesPerRow) + (20 * imagesPerRow))) / imagesPerRow) + ((image.Width + 20) * i), ((b.Height - image.Height) / 2), image.Width, image.Height);
                if (currentImageInRow >= (imagesPerRow - 1))
                {
                    currentImageInRow = 0;
                    currentRow++;
                }
                else
                    currentImageInRow++;

            }
            //if (EditImageInfo.PassportType OriginalPictureSizeInCM.Width == 3.5)
            //{

            //    g.DrawImage(image, 8, 8, image.Width, image.Height);
            //    g.DrawImage(image, image.Width + 16, 8, image.Width, image.Height);
            //    g.DrawImage(image, (image.Width * 2) + 24, 8, image.Width, image.Height);
            //    g.DrawImage(image, (image.Width * 3) + 32, 8, image.Width, image.Height);

            //    g.DrawImage(image, 8, image.Height + 16, image.Width, image.Height);
            //    g.DrawImage(image, image.Width + 16, image.Height + 16, image.Width, image.Height);
            //    g.DrawImage(image, (image.Width * 2) + 24, image.Height + 16, image.Width, image.Height);
            //    g.DrawImage(image, (image.Width * 3) + 32, image.Height + 16, image.Width, image.Height);




            //}
            //else if (OriginalPictureSizeInCM.Width == 5.0)
            //{
            //    g.DrawImage(image,((b.Width - ((image.Width*2)+20)) / 2), ((b.Height - image.Height) / 2) , image.Width, image.Height);
            //    g.DrawImage(image, ((b.Width - ((image.Width * 2) + 20)) / 2) +image.Width+ 20, ((b.Height - image.Height) / 2), image.Width, image.Height);
                
            //}
            g.Dispose();
            return b;
        }

        public void SetUIMode(WindowMode mode)
        {
            CurrentUIMode = mode;
            if (mode == WindowMode.AddBorder)
            {
                BorderImages.Visibility = System.Windows.Visibility.Visible;
                BorderImages.SetImage(imageUi.Source as BitmapSource, OriginalPictureSizeInCM);
                bGeneralContainer.Visibility = System.Windows.Visibility.Hidden;
                ImageManip.Visibility = System.Windows.Visibility.Hidden;
                ImageTuning.Visibility = System.Windows.Visibility.Hidden;
                grdAddTextImage.Visibility = System.Windows.Visibility.Hidden;
            }
            else if (mode == WindowMode.EditImage)
            {
                ToggleEditPosImage(null, VisibleTool.EditImage);
                //ImageManip.Visibility = System.Windows.Visibility.Visible;
                //ImageTuning.Visibility = System.Windows.Visibility.Hidden;
                grdAddTextImage.Visibility = System.Windows.Visibility.Hidden;
                bGeneralContainer.Visibility = System.Windows.Visibility.Visible;
            }
            else if (mode == WindowMode.ImageTuning)
            {
                BorderImages.Visibility = System.Windows.Visibility.Hidden;
                bGeneralContainer.Visibility = System.Windows.Visibility.Visible;
                ToggleEditPosImage(null, VisibleTool.TuningImage);
                //ImageManip.Visibility = System.Windows.Visibility.Hidden;
                //ImageTuning.Visibility = System.Windows.Visibility.Visible;
                grdAddTextImage.Visibility = System.Windows.Visibility.Hidden;
                
            }
            else if (mode == WindowMode.AddText)
            {
                grdAddTextImage.Visibility = System.Windows.Visibility.Visible;
                BorderImages.Visibility = System.Windows.Visibility.Hidden;
                bGeneralContainer.Visibility = System.Windows.Visibility.Hidden;
                ImageManip.Visibility = System.Windows.Visibility.Hidden;
                ImageTuning.Visibility = System.Windows.Visibility.Hidden;
                grdAddTextImage.rtbTextImage.Document.Blocks.Clear();
                grdAddTextImage.rtbTextImage.Focus();
            }
            else if (mode == WindowMode.Passport)
            {
                grdAddTextImage.Visibility = System.Windows.Visibility.Hidden;
                BorderImages.Visibility = System.Windows.Visibility.Hidden;
                
                ImageManip.Visibility = System.Windows.Visibility.Hidden;
                ImageTuning.Visibility = System.Windows.Visibility.Hidden;
                Passports.Visibility = System.Windows.Visibility.Visible;
                ExpImageManip.IsEnabled = false;
                ExpImageTuning.IsEnabled = false;
                
            }

        }

        private void btnEditCanceled_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnEditFinished_Click(object sender, RoutedEventArgs e)
        {
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = PhotoGUI.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action(editFinished), null);
            op.Wait();
            Popup.Hide();
            this.Close(); 
        }

        private void editFinished()
        {
            if (ItemSelected != null && (EditImageInfo.IsGrayScale == true || EditImageInfo.IsSepia == true || EditImageInfo.IsWithText || EditImageInfo.IsWithBorder == true || EditImageInfo.IsRotated == true || EditImageInfo.Other || EditImageInfo.IsMove))
            {
                if (EditImageInfo.IsPassport == true)
                {
                    EditImageInfo.ItemSelected = setPassport();

                }
                else
                    EditImageInfo.ItemSelected = GetJpgImage(imageContainer, 1, 100);// CaptureScreen(imageContainer, 1.1, 100);
                ItemSelected(this, new ItemSelectedEventArgs(EditImageInfo));
            }
            
        }

       
        private void Expander_Collapsed(object sender, RoutedEventArgs e)
        {
            ToggleEditPosImage(sender);
        }

        private void Expander_Expanded(object sender, RoutedEventArgs e)
        {
            ToggleEditPosImage(sender);
        }

        public void ToggleEditPosImage(object sender,VisibleTool tool= VisibleTool.BySender)
        {
            
            Expander ex = null;
            if (tool != VisibleTool.BySender)
            {
                ex = (tool == VisibleTool.EditImage ? ExpImageManip : ExpImageTuning);
            }
            else
            {
                ex = sender as Expander;
            }
            ex.IsEnabled = false;
           
            if (ex.Name == "ExpImageManip")
            {
                ImageManip.Visibility = System.Windows.Visibility.Visible;
                ImageTuning.Visibility = System.Windows.Visibility.Hidden;
                ExpImageTuning.Collapsed -= Expander_Collapsed;
                ExpImageTuning.IsExpanded = false;
                ExpImageTuning.IsEnabled = true;
                ExpImageTuning.Collapsed -= Expander_Collapsed;

            }
            else
            {
                ImageManip.Visibility = System.Windows.Visibility.Hidden;
                ExpImageManip.Collapsed -= Expander_Collapsed;
                ExpImageManip.IsExpanded = false;
                ExpImageManip.IsEnabled = true;
                ExpImageManip.Collapsed -= Expander_Collapsed;
                ImageTuning.Visibility = System.Windows.Visibility.Visible;
            }
        }

        private void Image_MouseUp(object sender, MouseButtonEventArgs e)
        {
            SetBorderImage(LastBorder);
        }

        




    }

   

}
