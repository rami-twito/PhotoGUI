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
using System.Drawing.Imaging;

namespace PhotoGUI
{
    /// <summary>
    /// Interaction logic for EditImage.xaml
    /// </summary>
    public partial class EditImage : Window
    {
       

        public event ItemSelectedHandler ItemSelected;
        
        float _contrast = 1f;
        float _rotationAngle;
        
        float _brightness = 0.0f;
        IMG.Image _image;

        public EditImage(IMG.Image image)
        {
            InitializeComponent();
            _image = image;
            imgCurrentImg.Source = convertImageToImageSource(_image);
        }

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

        private void btnSepia_Click(object sender, RoutedEventArgs e)
        {
            PhotoManip.ImageProcessor.ToSepia(_image, null);
            imgCurrentImg.Source = convertImageToImageSource(_image);
        }

        private void btnGrayScale_Click(object sender, RoutedEventArgs e)
        {
            PhotoManip.ImageProcessor.ToGrayscale(_image, null);
            imgCurrentImg.Source = convertImageToImageSource(_image);
        }

        private void btnIncBrightness_Click(object sender, RoutedEventArgs e)
        {
             
             _brightness = 0.01f;
            PhotoManip.ImageProcessor.SetBrightness(_image,_brightness, null);
            imgCurrentImg.Source = convertImageToImageSource(_image);
        }

        private void btnDecBrightness_Click(object sender, RoutedEventArgs e)
        {
            _brightness = -0.01f;
            PhotoManip.ImageProcessor.SetBrightness(_image, _brightness, null);
            imgCurrentImg.Source = convertImageToImageSource(_image);
        }

        private void btnIncContrast_Click(object sender, RoutedEventArgs e)
        {
            _contrast = 1.10f;
            PhotoManip.ImageProcessor.SetContrast(_image, _contrast, null);
            imgCurrentImg.Source = convertImageToImageSource(_image);
        }

        private void btnDecContrast_Click(object sender, RoutedEventArgs e)
        {
            _contrast = 0.90f;
            PhotoManip.ImageProcessor.SetContrast(_image, _contrast, null);
            imgCurrentImg.Source = convertImageToImageSource(_image);
        }

        private void btnRightRotate_Click(object sender, RoutedEventArgs e)
        {
            _rotationAngle = 90f;
            IMG.Image img = PhotoManip.ImageProcessor.rotateImage(_image, _rotationAngle);
                imgCurrentImg.Source = convertImageToImageSource(img);
                _image = img;
           
        }

        private void btnLeftRotate_Click(object sender, RoutedEventArgs e)
        {
            _rotationAngle = -90f;
            IMG.Image img = PhotoManip.ImageProcessor.rotateImage(_image, _rotationAngle);
            imgCurrentImg.Source = convertImageToImageSource(img);
            _image = img;
        } 
        
    }
}
