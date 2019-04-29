using System;
using System.Windows;
using IMG = System.Drawing;
using PhotosLoader;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using PhotoManip;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Drawing.Imaging;
using PhotoGUI.Configuration;
using System.Windows.Markup;
using System.Globalization;
using System.Windows.Documents;
using PhotoGUI.Helpers;
using PhotoGUI.Helpers.Misc;

  

namespace PhotoGUI
{
    
    public delegate void ItemSelectedHandler(object Sender,Helpers.ItemSelectedEventArgs e);


    internal enum WindowMode
    {
        EditImage,
        AddBorder,
        AddText
    }
    /// <summary>
    /// Interaction logic for BordersCollection.xaml
    /// </summary>
    public partial class BordersCollection : Window
    {

        public event ItemSelectedHandler ItemSelected;
       
        #region Private Members
        ImageProperties originalImage = new ImageProperties();
        ImageProperties image = new ImageProperties();
        ImageProperties border = new ImageProperties();
        ImageProperties textImage = new ImageProperties();
        ImageProperties container = new ImageProperties();
        //IMG.Image image;
        //IMG.Image border;
        //IMG.Image textImage;
        //IMG.Image container;
        //int x;
        //int y;
        WindowMode currentMode;
        int origX;
        int origY;
        //int origWidth;
        //int origHeight;
        //int width;
        //int height;
        EditImageInfo editImageInfo = new EditImageInfo();
        string ImageQuality = ConfigurationManager.ImageQuality;
        int imageMoveAmount = Int32.Parse(ConfigurationManager.ImageMoveAmount);
        double imageZoomAmount = Double.Parse(ConfigurationManager.ImageZoomAmount);

      
        #endregion

        void BorderCollection()
        {
            loadUI();
            currentMode = WindowMode.EditImage;
        }

        void loadUI()
        {
            txtCompanyName.Text = ConfigurationManager.CompanyName;
            txtCompanySlogan.Text = ConfigurationManager.CompanySlogan;
            imgCompanyLogo.Source = FilesUtils.setImageSource(ConfigurationManager.CompanyLogo);
        }

        public BordersCollection(IMG.Bitmap image)
        {
            InitializeComponent();
            this.originalImage.Image = image;
            this.image.Image = image;
            IEnumerable<string> directories = Directory.GetDirectories(ConfigurationManager.BordersImages);
            lvPicCat.ItemsSource = from d in directories
                                   select new 
                                   {
                                       Name = d.Substring(d.LastIndexOf('\\')+1)  
                                   };
            //FilesFunc ff = new FilesFunc( App.Default.BordersImages, false);
            //lvPicShow.ItemsSource = ff.AllFiles;
            this.Width = (System.Windows.SystemParameters.PrimaryScreenWidth * 0.80);
            this.Height = (System.Windows.SystemParameters.PrimaryScreenHeight * 0.80);
            this.imgChoicePic.Source = convertImageToImageSource(image);
            origX = image.Width;
            origY = image.Height;
            //width = image.Width;
            //height = image.Height;
        }

        private void btnCatChoose_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            FilesGetNormal ff = new FilesGetNormal(ConfigurationManager.BordersImages + "\\" + b.Content.ToString(), SearchOption.TopDirectoryOnly, ConfigurationManager.ImageExtensions.Split(','));
            lvPicShow.ItemsSource = ff.AllFiles;
        }

        private void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            Image currentImg = getCurrentImage(b);
            if (currentImg == null) return;
            string filePath = currentImg.Source.ToString().Substring(8);
            currentMode = WindowMode.AddBorder;
            System.Drawing.Bitmap bdr = (System.Drawing.Bitmap)System.Drawing.Bitmap.FromFile(filePath);
            this.border = new ImageProperties();
            this.border.Image = bdr;
            lvPicCat.Visibility = Visibility.Hidden;
            lvPicShow.Visibility = Visibility.Hidden;   
            grdPhotoShower.Visibility = Visibility.Visible;
            grdImageBorderCtrl.Visibility = Visibility.Visible;
            wpnlImageBorderCtrl.Visibility = Visibility.Hidden;
            editImageInfo.LastBorder = bdr;
            editImageInfo.IsWithBorder = true;
            btnAddBorder.IsEnabled = false;
            origX = image.Width;
            origY = image.Height;
            //width = image.Width;
            //height = image.Height;

            setImage();
            
        }

        private void setImage()
        {
            if (currentMode == WindowMode.AddBorder)
            {
                container = new ImageProperties();
                container.Image = new IMG.Bitmap(origX, origY);
                //ImageProcessor.SetBorder1(image.Image, border.Image, container.Image, image.X, image.Y,image.Height , image.Width);
                PhotoManip.ImageProcessor.SetImageZoom(image, border, container);
                imgChoicePic.Source = convertImageToImageSource(container.Image);
            }
            else if (currentMode == WindowMode.AddText)
            {
                container = new ImageProperties();
                container.Image = new IMG.Bitmap(origX, origY);
                //ImageProcessor.SetBorder1(image.Image, textImage.Image, container.Image, image.X, image.Y, image.Height, image.Width);
                PhotoManip.ImageProcessor.SetTextImageZoom(image, textImage, container);
                imgChoicePic.Source = convertImageToImageSource(container.Image);
            }
            else
            {
                imgChoicePic.Source = convertImageToImageSource(image.Image);
            }
               
        }

        private void setImageZoom()
        {
            container.Image = new IMG.Bitmap(origX, origY);
            if (currentMode == WindowMode.AddBorder)
                PhotoManip.ImageProcessor.SetImageZoom(image, border, container);
            else if(currentMode == WindowMode.AddText)
                PhotoManip.ImageProcessor.SetTextImageZoom(image, textImage, container);
            imgChoicePic.Source = convertImageToImageSource(container.Image);

        }

        private System.Windows.Media.ImageSource convertImageToImageSource(IMG.Image image)
        {
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            MemoryStream ms = new MemoryStream();
            // Save to a memory stream...
            image.Save(ms, ImageFormat.Jpeg);
            // Rewind the stream...
            ms.Seek(0, SeekOrigin.Begin);
            bi.DecodePixelWidth = (int.Parse(ImageQuality)*200);
            // Tell the WPF image to use this stream...
            bi.StreamSource = ms;
            bi.EndInit();
            return bi;
        }
        
        private System.Windows.Controls.Image getCurrentImage(DependencyObject element)
        {
            var parent = VisualTreeHelper.GetParent(element);
            parent = VisualTreeHelper.GetParent(parent);
            var img = VisualTreeHelper.GetChild(parent, 0);
            return img as Image;
        }

       

        private void imgLeftArrow_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (currentMode == WindowMode.AddBorder)
                    image.X -= imageMoveAmount;
                else if (currentMode == WindowMode.AddText)
                    textImage.X -= imageMoveAmount;
                
                setImage();
                Image i = sender as Image;
                i.Source = FilesUtils.setImageSourceFromResource("resources/001_27g.png");
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        private void imgUpArrow_Click(object sender, RoutedEventArgs e)
        {
            if (currentMode == WindowMode.AddBorder)
                image.Y -= imageMoveAmount;
            else if (currentMode == WindowMode.AddText)
                textImage.Y -= imageMoveAmount;
            setImage();
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("resources/001_28g.png");  
        }

        private void imgRightArrow_Click(object sender, RoutedEventArgs e)
        {
            if (currentMode == WindowMode.AddBorder)
                image.X += imageMoveAmount;
            else if (currentMode == WindowMode.AddText)
                textImage.X += imageMoveAmount;
            setImage();
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("resources/001_25g.png");  
        }

        private void imgDownArrow_Click(object sender, RoutedEventArgs e)
        {
           if(currentMode == WindowMode.AddBorder) 
                image.Y += imageMoveAmount;
           else if(currentMode == WindowMode.AddText)
               textImage.Y += imageMoveAmount;
            setImage();
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("resources/001_26g.png");  
        }

        internal App Settings
        {
            get { return App.Default; }
        }

        private void imgLeftArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("resources/001_27.png");  
        }

        private void imgUpArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("resources/001_28.png");  
        }

        private void imgRightArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("resources/001_25.png");  
        }

        private void imgDownArrow_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Source = FilesUtils.setImageSourceFromResource("resources/001_26.png");  
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            if (currentMode == WindowMode.AddBorder)
                editImageInfo.IsWithBorder = false;
            else if (currentMode == WindowMode.AddText)
                editImageInfo.IsWithText = false;
            btnAddBorder.IsEnabled = true;
            SetUIMode(WindowMode.EditImage);
            ResetBorder();
            currentMode = WindowMode.EditImage; 
            setImage();
        }

        private void ResetBorder()
        {
            border = null;
            container = null;
            image.X = 0;
            image.Y = 0;
            //origX = 0;
            //origY = 0;
        }

       
        private void imgZoomIn_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Height = 20;
        }

        private void imgZoomIn_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Height = 25;
            if (currentMode == WindowMode.AddBorder)
            {
                image.Width += (int)((image.Width * imageZoomAmount) - image.Width);
                image.Height += (int)((image.Height * imageZoomAmount) - image.Height);
            }
            else if (currentMode == WindowMode.AddText)
            {
                textImage.Width += (int)((textImage.Width * imageZoomAmount) - textImage.Width);
                textImage.Height += (int)((textImage.Height * imageZoomAmount) - textImage.Height);
            }
            setImageZoom();

        }

        private void imgZoomOut_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Height = 20;
        }

        private void imgZoomOut_MouseUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            Image i = sender as Image;
            i.Height = 25;

            if (currentMode == WindowMode.AddBorder)
            {
                image.Width -= (int)(image.Width - (image.Width / imageZoomAmount));
                image.Height -= (int)(image.Height - (image.Height / imageZoomAmount));
            }
            else if (currentMode == WindowMode.AddText)
            {
                textImage.Width -= (int)(textImage.Width - (textImage.Width / imageZoomAmount));
                textImage.Height -= (int)(textImage.Height - (textImage.Height / imageZoomAmount));
            }
            //width -= (int)(width - (width / imageZoomAmount));
            //height -= (int)(height - (height / imageZoomAmount));
            setImageZoom();
        }




        #region ImageControlEvents
        private void btnSepia_Click(object sender, RoutedEventArgs e)
        {
            PhotoManip.ImageProcessor.ToSepia(image.Image, null);
            btnSepia.IsEnabled = false;
            editImageInfo.IsSepia = true;
            setImage();
         }

        private void btnGrayScale_Click(object sender, RoutedEventArgs e)
        {
            PhotoManip.ImageProcessor.ToGrayscale(image.Image, null);
            btnGrayScale.IsEnabled = false;
            editImageInfo.IsGrayScale = true;
            setImage();
        }

        private void btnIncBrightness_Click(object sender, RoutedEventArgs e)
        {
            PhotoManip.ImageProcessor.SetBrightness(image.Image, 0.15f, null);
            editImageInfo.Other = true;
            setImage();
        }

        private void btnDecBrightness_Click(object sender, RoutedEventArgs e)
        {
            PhotoManip.ImageProcessor.SetBrightness(image.Image, -0.15f, null);
            editImageInfo.Other = true;
            setImage();
        }

        private void btnIncContrast_Click(object sender, RoutedEventArgs e)
        {
            PhotoManip.ImageProcessor.SetContrast(image.Image, 1.10f, null);
            editImageInfo.Other = true;
            setImage();
        }

        private void btnDecContrast_Click(object sender, RoutedEventArgs e)
        {

            PhotoManip.ImageProcessor.SetContrast(image.Image, 0.90f, null);
            editImageInfo.Other = true;
            setImage();
        }

        private void btnRightRotate_Click(object sender, RoutedEventArgs e)
        {
            IMG.Bitmap img;
            if (editImageInfo.IsWithBorder)
            {
                img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage(container.Image, -90f);
                container.Image = img;
                container.Height = img.Height;
                container.Width = img.Width;
            }
            img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage(image.Image, 90f);
            image.Image = img;
            image.Height = img.Height;
            image.Width = img.Width;
            setImage();
            editImageInfo.IsRotated = true; 
        }


        private void btnLeftRotate_Click(object sender, RoutedEventArgs e)
        {
            IMG.Bitmap img;
            if (editImageInfo.IsWithBorder)
            {
                img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage(container.Image, -90f);
                container.Image = img;
                container.Height = img.Height;
                container.Width = img.Width;
            }
            img = (IMG.Bitmap)PhotoManip.ImageProcessor.rotateImage(image.Image, -90f);
            image.Image = img;
            image.Height = img.Height;
            image.Width = img.Width;
            setImage();
            editImageInfo.IsRotated = true; 
        }
        
        #endregion

        private void btnAddBorder_Click(object sender, RoutedEventArgs e)
        {
            ResetBorder();
            SetUIMode(WindowMode.AddBorder);  
        }

        private void btnEditFinished_Click(object sender, RoutedEventArgs e)
        {
            
            if (ItemSelected != null && (editImageInfo.IsGrayScale==true || editImageInfo.IsSepia==true || editImageInfo.IsWithText || editImageInfo.IsWithBorder==true || editImageInfo.IsRotated == true || editImageInfo.Other))
            {
                
                if (editImageInfo.IsWithBorder || editImageInfo.IsWithText)
                {
                    editImageInfo.ItemSelected = container.Image;
                    editImageInfo.LastBorder = container.Image;
                    ItemSelected(sender, new ItemSelectedEventArgs(editImageInfo));
                }
                else
                {
                    editImageInfo.ItemSelected = image.Image;
                    ItemSelected(sender, new ItemSelectedEventArgs(editImageInfo));
                }
            }
            this.Close(); 
        }

        private void btnBorderFinished_Click(object sender, RoutedEventArgs e)
        {
            currentMode = WindowMode.EditImage;
            image.Image = container.Image;
            editImageInfo.LastBorder = container.Image;
            SetUIMode(WindowMode.EditImage);
        }

        private void SetUIMode(WindowMode mode)
        {
            if (mode == WindowMode.AddBorder )
            {
                lvPicCat.Visibility = Visibility.Visible;
                lvPicShow.Visibility = Visibility.Visible;
                grdPhotoShower.Visibility = Visibility.Hidden;
                btnEditFinished.Visibility = Visibility.Hidden;
            }
            else if (mode == WindowMode.EditImage)
            {
                grdImageBorderCtrl.Visibility = Visibility.Hidden;
                wpnlImageBorderCtrl.Visibility = Visibility.Visible;
                btnLeftRotate.IsEnabled = false;
                btnRightRotate.IsEnabled = false;
                btnEditFinished.Visibility = Visibility.Visible;  
            }
            
        }

        private void btnEditCanceled_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void btnAddTextImage_Click(object sender, RoutedEventArgs e)
        {
            InitializeFontFamilyList();
            InitializeColorsList();
            InitializeFontSizeList();
            rtbTextImage.Document.FontSize = 20;
            rtbTextImage.Document.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
            rtbTextImage.Document.Focus();
            grdAddTextImage.Visibility = Visibility.Visible;
        }

        private void InitializeFontFamilyList()
        {
            ICollection<FontFamily> familyCollection = Fonts.SystemFontFamilies;
            if (familyCollection != null)
            {
                FontFamilyListItem[] items = new FontFamilyListItem[familyCollection.Count];

                int i = 0;

                foreach (FontFamily family in familyCollection)
                {
                    items[i++] = new FontFamilyListItem(family);
                }

                Array.Sort<FontFamilyListItem>(items);

                foreach (FontFamilyListItem item in items)
                {
                    lbFontsList.Items.Add(item);
                }
            }
        }

        private void InitializeColorsList()
        {
            lbColorsList.ItemsSource = typeof(Colors).GetProperties();
        }

        private void InitializeFontSizeList()
        {
            FontSize[] size = new FontSize[200];
           for(int i=0;i<size.Count();i++)
            {
                size[i] = new FontSize();
               size[i].Size = (i + 20);
            }
            lbFontSizeList.ItemsSource = size;
            
        }

        private void lbFontsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            rtbTextImage.Document.FontFamily = (lbFontsList.SelectedItem as FontFamilyListItem).FontFamily;
        }

        
        private void btnAddTextImageCancel_Click(object sender, RoutedEventArgs e)
        {
            grdAddTextImage.Visibility = Visibility.Hidden;
        }

        private void btnAddTextImageOK_Click(object sender, RoutedEventArgs e)
        {
            grdAddTextImage.Visibility = Visibility.Hidden;
            TextRange textRange = new TextRange(rtbTextImage.Document.ContentStart, rtbTextImage.Document.ContentEnd);
            string colorName = (lbColorsList.SelectedItem != null ? (lbColorsList.SelectedItem as System.Reflection.PropertyInfo).Name : "Black");
            currentMode = WindowMode.AddText; 
            origX = image.Width;
            origY = image.Height;
           // width = image.Width;
            //height = image.Height;
            //if (container == null)
            if (container == null) container = new ImageProperties();
            container.Image = new IMG.Bitmap(origX, origY);
            textImage.Image = (IMG.Bitmap)PhotoManip.ImageProcessor.GetStringImage(textRange.Text, new IMG.Font(rtbTextImage.Document.FontFamily.Source, (float)(rtbTextImage.Document.FontSize+20),System.Drawing.FontStyle.Bold), new IMG.SolidBrush(IMG.Color.FromName(colorName)), (int)(image.Width * 0.50), (int)(image.Height * 0.50));
           //textImage.Save("c:\\pics\\ttttt.jpg");
            PhotoManip.ImageProcessor.SetStringOnImage(image, textImage, container);
           // PhotoManip.ImageProcessor.SetStringOnImage(origX, origY, image.Image, textImage.Image, container.Image, textImage.X, textImage.Y, textImage.Height, textImage.Width);
             imgChoicePic.Source = convertImageToImageSource(container.Image);
             editImageInfo.IsWithText = true;
             lvPicCat.Visibility = Visibility.Hidden;
             lvPicShow.Visibility = Visibility.Hidden;
             grdPhotoShower.Visibility = Visibility.Visible;
             grdImageBorderCtrl.Visibility = Visibility.Visible;
             wpnlImageBorderCtrl.Visibility = Visibility.Hidden;
        }

        
        private void lbColorsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbColorsList.SelectedItem == null) return;
            string colorName = (lbColorsList.SelectedItem as System.Reflection.PropertyInfo).Name;
            if (colorName == null) return;
            rtbTextImage.Document.Foreground = new SolidColorBrush( (Color)ColorConverter.ConvertFromString((colorName)));
        }

        private void lbFontSizeList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbFontSizeList.SelectedItem == null) return;
            FontSize fs = lbFontSizeList.SelectedItem as FontSize;
            if (fs == null) return;
            rtbTextImage.Document.FontSize = fs.Size;
        }

        
       
    }

    //internal class FontSize
    //{
    //    public int Size { get; set; }
    //}
    

    //public class ItemSelectedEventArgs:EventArgs 
    //{

    //    public EditImageInfo EditImageInfo { get; set; }
    //    public ItemSelectedEventArgs(EditImageInfo editImageInfo)
    //    {
    //        EditImageInfo = editImageInfo;
    //    }
    //}

    //public class EditImageInfo
    //{
    //    public IMG.Image ItemSelected { get; set; }
    //    public bool IsSepia { get; set; }
    //    public bool IsGrayScale { get; set; }
    //    public bool IsWithBorder { get; set; }
    //    public bool IsWithText { get; set; }
    //    public bool IsRotated { get; set; }
    //    public bool Other { get; set; }
    //}
}
