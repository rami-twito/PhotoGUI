using System;
using IMG = System.Drawing;
using System.Windows.Media.Imaging;
using System.IO;
using System.Drawing.Imaging;
using System.Windows;
using System.Drawing;

namespace ImageProcessor
{
    public static class ImageUtils
    {
        public static IMG.Bitmap SetBorderSizeAsImageSize(IMG.Bitmap border,float imageWidth,float imageHeight )
        {
            IMG.Bitmap newImage = new IMG.Bitmap((int)imageWidth, (int)imageHeight);
            IMG.Graphics g = IMG.Graphics.FromImage(newImage);
            g.DrawImage(border, new IMG.RectangleF(0, 0, imageWidth, imageHeight));
            g.Save();
            //newImage.Save(@"c:\destinationPhotos\hhh.jpg");
            return newImage;
        }

        public static System.Windows.Media.ImageSource convertImageToImageSource(IMG.Image image)
        {
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            MemoryStream ms = new MemoryStream();
            
                // Save to a memory stream...
                image.Save(ms, ImageFormat.Jpeg);
                // Rewind the stream...
                ms.Seek(0, SeekOrigin.Begin);
               // bi.DecodePixelWidth = (int.Parse(ImageQuality) * 200);
                // Tell the WPF image to use this stream...
                bi.StreamSource = ms;
                bi.EndInit();
            
            return bi;
        }

        public static System.Drawing.Bitmap GetBitmap(Uri uri)
        {
            // Use the helper methods on WPF's application
            // class to create an image.
            
            using (Stream resourceStream = Application.GetResourceStream(uri).Stream)
            {
                return new System.Drawing.Bitmap(resourceStream);
            }
        }

        public static Uri GetUri(string imageName)
        {
            System.Uri imageLocation = new
               System.Uri("/WpfApplication1;component/"+imageName,
           System.UriKind.Relative);
            return imageLocation;
        }

        public static float GetPercentageRatio(float height, float width)
        {
            if(width>height)
                return ((height * 100) / width);
            else
                return ((width * 100) / height);
        }

        public static float GetValueByPercent(float percent, float number)
        {
            return (number * float.Parse("0." + percent.ToString().Replace(".","")));
        }

        public static void ApplySepia(Bitmap image, int depth)
        {
            int A, R, G, B;
            Color pixelColor;

            for (int y = 0; y < image.Height; y++)
            {
                for (int x = 0; x < image.Width; x++)
                {
                    pixelColor = image.GetPixel(x, y);
                    A = pixelColor.A;
                    R = (int)((0.299 * pixelColor.R) + (0.587 * pixelColor.G) + (0.114 * pixelColor.B));
                    G = B = R;

                    R += (depth * 2);
                    if (R > 255)
                    {
                        R = 255;
                    }
                    G += depth;
                    if (G > 255)
                    {
                        G = 255;
                    }

                    image.SetPixel(x, y, Color.FromArgb(A, R, G, B));
                }
            }
        }
    }
}
