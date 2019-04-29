using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Web;

namespace PhotoManip
{
    public static class ImageProcessor {

        public static Bitmap Resize(Stream SourceImage, int MaxWidth, int MaxHeight)
        {
            Bitmap b = null;

            using (System.Drawing.Image i = System.Drawing.Image.FromStream(SourceImage))
            {
                int _maxWidth = (MaxWidth > 0) ? MaxWidth : i.Width;
                int _maxHeight = (MaxHeight > 0) ? MaxHeight : i.Height;
                double _scaleWidth = (double)_maxWidth / (double)i.Width;
                double _scaleHeight = (double)_maxHeight / (double)i.Height;
                double _scale = (_scaleHeight < _scaleWidth) ? _scaleHeight : _scaleWidth;
                _scale = (_scale > 1) ? 1 : _scale;

                int _newWidth = (int)(_scale * i.Width);
                int _newHeight = (int)(_scale * i.Height);

                b = new Bitmap(_newWidth, _newHeight);

                using (Graphics g = Graphics.FromImage(b))
                {
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(i, new Rectangle(0, 0, _newWidth, _newHeight));
                    g.Save();
                }
            }

            return b;
        }

        public static Bitmap GetBitmapFromBitmapFile(string filePath)
        {
            Bitmap orig = (Bitmap)Bitmap.FromFile(filePath);
            Bitmap b = new Bitmap(orig.Width, orig.Height);

            using (Graphics g = Graphics.FromImage(b))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.DrawImage(orig, new Rectangle(0, 0, orig.Width, orig.Height));
                g.Save();
                g.Dispose();
            }
            return b;
        }

        public static Bitmap Resize(Image SourceImage, double MaxWidth, double MaxHeight)
        {
            Bitmap b = null;

            using (SourceImage)
            {
                double _maxWidth = (MaxWidth > 0) ? MaxWidth : SourceImage.Width;
                double _maxHeight = (MaxHeight > 0) ? MaxHeight : SourceImage.Height;
                double _scaleWidth = (double)_maxWidth / (double)SourceImage.Width;
                double _scaleHeight = (double)_maxHeight / (double)SourceImage.Height;
                double _scale = (_scaleHeight < _scaleWidth) ? _scaleHeight : _scaleWidth;
                _scale = (_scale > 1) ? 1 : _scale;

                double _newWidth = _scale * SourceImage.Width;
                double _newHeight = _scale * SourceImage.Height;


                b = new Bitmap((int) _newWidth,(int) _newHeight);

                using (Graphics g = Graphics.FromImage(b))
                {
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.DrawImage(SourceImage, new Rectangle(0, 0, (int)_newWidth, (int)_newHeight));
                    g.Save();
                }
            }

            return b;
        }

        public static Bitmap ResizeNoAspectRatio(Image SourceImage, int Width, int Height)
        {
            Bitmap b = null;

            using (SourceImage)
            {
                b = new Bitmap(Width, Height);

                using (Graphics g = Graphics.FromImage(b))
                {
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(SourceImage, new Rectangle(0, 0, Width,Height));
                    g.Save();
                }
            }

            return b;
        }

        public static Bitmap ResizeMin(Image SourceImage, int MinWidth, int MinHeight)
        {
            Bitmap b = null;

            using (SourceImage)
            {
                int _maxWidth = (MinWidth > 0) ? MinWidth : SourceImage.Width;
                int _maxHeight = (MinHeight > 0) ? MinHeight : SourceImage.Height;
                double _scaleWidth = (double)_maxWidth / (double)SourceImage.Width;
                double _scaleHeight = (double)_maxHeight / (double)SourceImage.Height;
                double _scale = (_scaleHeight < _scaleWidth) ? _scaleHeight : _scaleWidth;
                _scale = (_scale > 1) ? 1 : _scale;

                int _newWidth = (int)(_scale * SourceImage.Width);
                int _newHeight = (int)(_scale * SourceImage.Height);

                double widthFactor = 1.00;
                double heightFactor = 1.00;
                while(_newWidth < MinWidth || _newHeight < MinHeight)
                {
                    widthFactor+=0.01;
                    heightFactor += 0.01;
                    _newWidth = (int)(_scale * (SourceImage.Width * widthFactor));
                    _newHeight = (int)(_scale * (SourceImage.Height * heightFactor));
                }
               
                    
                
                b = new Bitmap(_newWidth, _newHeight);

                using (Graphics g = Graphics.FromImage(b))
                {
                    g.CompositingQuality = CompositingQuality.HighQuality;
                    g.SmoothingMode = SmoothingMode.HighQuality;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.DrawImage(SourceImage, new Rectangle(0, 0, _newWidth, _newHeight));
                    g.Save();
                }
            }

            return b;
        }

        public static Image ResizeImage(Image SourceImage, int NewWidth, int MaxHeight, bool OnlyResizeIfWider)
        {
            System.Drawing.Image FullsizeImage = SourceImage;

            // Prevent using images internal thumbnail
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);
            FullsizeImage.RotateFlip(System.Drawing.RotateFlipType.Rotate180FlipNone);

            if (OnlyResizeIfWider)
            {
                if (FullsizeImage.Width <= NewWidth)
                {
                    NewWidth = FullsizeImage.Width;
                }
            }

            int NewHeight = FullsizeImage.Height * NewWidth / FullsizeImage.Width;
            if (NewHeight > MaxHeight)
            {
                // Resize with height instead
                NewWidth = FullsizeImage.Width * MaxHeight / FullsizeImage.Height;
                NewHeight = MaxHeight;
            }

            System.Drawing.Image NewImage = FullsizeImage.GetThumbnailImage(NewWidth, NewHeight, null, IntPtr.Zero);

            // Clear handle to original file so that we can overwrite it if necessary
            FullsizeImage.Dispose();

            // Save resized picture
            return NewImage;
        }

        public static void ToGrayscale(Image b,string saveas)
        {
            try
            {
                AForge.Imaging.Filters.Grayscale g = new AForge.Imaging.Filters.Grayscale(0.2125, 0.7154, 0.0721);
                b = g.Apply(b as Bitmap);
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
            //ColorMatrix cm = new ColorMatrix(new float[][]{
            //    new float[] {0.3086f, 0.3086f, 0.3086f, 0f, 0f},
            //    new float[] {0.6094f, 0.6094f, 0.6094f, 0f, 0f},
            //    new float[] {0.0820f, 0.0820f, 0.0820f, 0f, 0f},
            //    new float[] { 0f, 0f, 0f, 1f, 0f},
            //    new float[] { 0f, 0f, 0f, 0f, 1f}});

            //ApplyColorMatrix(b, cm, saveas);
        }

        public static Bitmap MakeGrayscale3(Bitmap original)
        {
            //create a blank bitmap the same size as original
            Bitmap newBitmap = new Bitmap(original.Width, original.Height);

            //get a graphics object from the new image
            Graphics g = Graphics.FromImage(newBitmap);

            //create the grayscale ColorMatrix
            ColorMatrix colorMatrix = new ColorMatrix(
               new float[][] 
      {
         new float[] {.3f, .3f, .3f, 0, 0},
         new float[] {.59f, .59f, .59f, 0, 0},
         new float[] {.11f, .11f, .11f, 0, 0},
         new float[] {0, 0, 0, 1, 0},
         new float[] {0, 0, 0, 0, 1}
      });

            //create some image attributes
            ImageAttributes attributes = new ImageAttributes();

            //set the color matrix attribute
            attributes.SetColorMatrix(colorMatrix);

            //draw the original image on the new image
            //using the grayscale color matrix
            g.DrawImage(original, new Rectangle(0, 0, original.Width, original.Height),
               0, 0, original.Width, original.Height, GraphicsUnit.Pixel, attributes);

            //dispose the Graphics object
            g.Dispose();
            return newBitmap;
        }

        //public static Image ConvertToSepia(Image orginalImage)
        //{
        //    Bitmap newImage = new Bitmap(orginalImage);
        //    BitmapData orginalData = (orginalImage as Bitmap).LockBits(new Rectangle(0, 0, orginalImage.Width, orginalImage.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);

        //    BitmapData newData = (newImage as Bitmap).LockBits(new Rectangle(0, 0, orginalImage.Width, orginalImage.Height), ImageLockMode.ReadWrite, PixelFormat.Format24bppRgb);
        //    int orginalstride = orginalData.Stride;
        //    System.IntPtr orginalScan0 = orginalData.Scan0;

        //    int newstride = newData.Stride;
        //    System.IntPtr newScan0 = newData.Scan0;
        //    unsafe
        //    {
        //        byte* pOrginal = (byte*)(void*)orginalScan0;
        //        byte* pNew = (byte*)(void*)newScan0;

        //        int nOffset = orginalstride - orginalImage.Width * 3;

        //        byte red, green, blue;

        //        for (int y = 0; y < orginalImage.Height; ++y)
        //        {
        //            for (int x = 0; x < orginalImage.Width; ++x)
        //            {
        //                blue = pOrginal[0];
        //                green = pOrginal[1];
        //                red = pOrginal[2];

        //                int newRed = red * 393 / 1000 + green * 769 / 1000 + blue * 189 / 1000;
        //                int newGreen = red * 349 / 1000 + green * 686 / 1000 + blue * 168 / 1000;
        //                int newBlue = red * 272 / 1000 + green * 534 / 1000 + blue * 131 / 1000;
        //                newRed = Math.Min(newRed, 255);
        //                newGreen = Math.Min(newGreen, 255);
        //                newBlue = Math.Min(newBlue, 255);

        //                pNew[0] = Convert.ToByte(newBlue);
        //                pNew[1] = Convert.ToByte(newGreen);
        //                pNew[2] = Convert.ToByte(newRed);

        //                pOrginal += 3;
        //                pNew += 3;
        //            }
        //            pOrginal += nOffset;
        //            pNew += nOffset;
        //        }
        //    }
        //    (orginalImage as Bitmap).UnlockBits(orginalData);
        //    (newImage as Bitmap).UnlockBits(newData);
        //    return newImage;
        //}

        public static void ToNegative(Image b, string saveas)
        {
            ColorMatrix cm = new ColorMatrix(new float[][]{
                new float[] {0.992f, 0f, 0f, 0f, 0f},
                new float[] { 0f, 0.992f, 0f, 0f, 0f},
                new float[] { 0f, 0f, 0.992f, 0f, 0f},
                new float[] { 0f, 0f, 0f, 1f, 0f},
                new float[] {0.004f, 0.004f, 0.004f, 0f, 1f}});

            ApplyColorMatrix(b, cm, saveas);

            cm = new ColorMatrix(new float[][]{
                new float[] {-1f, 0f, 0f, 0f, 0f},
                new float[] { 0f, -1f, 0f, 0f, 0f},
                new float[] { 0f, 0f, -1f, 0f, 0f},
                new float[] { 0f, 0f, 0f, 1f, 0f},
                new float[] { 0f, 0f, 0f, 0f, 1f}});

            ApplyColorMatrix(b, cm,saveas);
        }

        public static void ToSepia(Image b, string saveas)
        {
            try
            {
                AForge.Imaging.Filters.Sepia s = new AForge.Imaging.Filters.Sepia();
                b = s.Apply(b as Bitmap);
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
            
            //ColorMatrix cm = new ColorMatrix(new float[][]{
            //    new float[] {0.393f, 0.349f, 0.272f, 0f, 0f},
            //    new float[] {0.769f, 0.686f, 0.534f, 0f, 0f},
            //    new float[] {0.189f, 0.168f, 0.131f, 0f, 0f},
            //    new float[] { 0f, 0f, 0f, 1f, 0f},
            //    new float[] { 0f, 0f, 0f, 0f, 1f}});

            //ApplyColorMatrix(b, cm, saveas);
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

        public static void SetBrightness(Image b, float Brightness, string saveas)
        {
            //AForge.Imaging.Filters.BrightnessCorrection g = new AForge.Imaging.Filters.BrightnessCorrection(Brightness);
            //b = g.Apply(b as Bitmap);
            try
            {
                ApplyColorMatrix(b, CreateBrightnessMatrix(Brightness), saveas);
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        public static void SetContrast(Image b, float Contrast, string saveas)
        {
            //AForge.Imaging.Filters.ContrastCorrection g = new AForge.Imaging.Filters.ContrastCorrection(Contrast);
            //b = g.Apply(b as Bitmap);
            try
            {
                ApplyColorMatrix(b, CreateContrastMatrix(Contrast), saveas);
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

       
        public static Image rotateImage(Image image, float angle)
        {
            if (image == null)
                throw new ArgumentNullException("image");

            const double pi2 = Math.PI / 2.0;

            // Why can't C# allow these to be const, or at least readonly
            // *sigh*  I'm starting to talk like Christian Graus :omg:
            double oldWidth = (double)image.Width;
            double oldHeight = (double)image.Height;

            // Convert degrees to radians
            double theta = ((double)angle) * Math.PI / 180.0;
            double locked_theta = theta;

            // Ensure theta is now [0, 2pi)
            while (locked_theta < 0.0)
                locked_theta += 2 * Math.PI;

            double newWidth, newHeight;
            int nWidth, nHeight; // The newWidth/newHeight expressed as ints

            #region Explaination of the calculations
            /*
			 * The trig involved in calculating the new width and height
			 * is fairly simple; the hard part was remembering that when 
			 * PI/2 <= theta <= PI and 3PI/2 <= theta < 2PI the width and 
			 * height are switched.
			 * 
			 * When you rotate a rectangle, r, the bounding box surrounding r
			 * contains for right-triangles of empty space.  Each of the 
			 * triangles hypotenuse's are a known length, either the width or
			 * the height of r.  Because we know the length of the hypotenuse
			 * and we have a known angle of rotation, we can use the trig
			 * function identities to find the length of the other two sides.
			 * 
			 * sine = opposite/hypotenuse
			 * cosine = adjacent/hypotenuse
			 * 
			 * solving for the unknown we get
			 * 
			 * opposite = sine * hypotenuse
			 * adjacent = cosine * hypotenuse
			 * 
			 * Another interesting point about these triangles is that there
			 * are only two different triangles. The proof for which is easy
			 * to see, but its been too long since I've written a proof that
			 * I can't explain it well enough to want to publish it.  
			 * 
			 * Just trust me when I say the triangles formed by the lengths 
			 * width are always the same (for a given theta) and the same 
			 * goes for the height of r.
			 * 
			 * Rather than associate the opposite/adjacent sides with the
			 * width and height of the original bitmap, I'll associate them
			 * based on their position.
			 * 
			 * adjacent/oppositeTop will refer to the triangles making up the 
			 * upper right and lower left corners
			 * 
			 * adjacent/oppositeBottom will refer to the triangles making up 
			 * the upper left and lower right corners
			 * 
			 * The names are based on the right side corners, because thats 
			 * where I did my work on paper (the right side).
			 * 
			 * Now if you draw this out, you will see that the width of the 
			 * bounding box is calculated by adding together adjacentTop and 
			 * oppositeBottom while the height is calculate by adding 
			 * together adjacentBottom and oppositeTop.
			 */
            #endregion

            double adjacentTop, oppositeTop;
            double adjacentBottom, oppositeBottom;

            // We need to calculate the sides of the triangles based
            // on how much rotation is being done to the bitmap.
            //   Refer to the first paragraph in the explaination above for 
            //   reasons why.
            if ((locked_theta >= 0.0 && locked_theta < pi2) ||
                (locked_theta >= Math.PI && locked_theta < (Math.PI + pi2)))
            {
                adjacentTop = Math.Abs(Math.Cos(locked_theta)) * oldWidth;
                oppositeTop = Math.Abs(Math.Sin(locked_theta)) * oldWidth;

                adjacentBottom = Math.Abs(Math.Cos(locked_theta)) * oldHeight;
                oppositeBottom = Math.Abs(Math.Sin(locked_theta)) * oldHeight;
            }
            else
            {
                adjacentTop = Math.Abs(Math.Sin(locked_theta)) * oldHeight;
                oppositeTop = Math.Abs(Math.Cos(locked_theta)) * oldHeight;

                adjacentBottom = Math.Abs(Math.Sin(locked_theta)) * oldWidth;
                oppositeBottom = Math.Abs(Math.Cos(locked_theta)) * oldWidth;
            }

            newWidth = adjacentTop + oppositeBottom;
            newHeight = adjacentBottom + oppositeTop;

            nWidth = (int)Math.Ceiling(newWidth);
            nHeight = (int)Math.Ceiling(newHeight);

            Bitmap rotatedBmp = new Bitmap(nWidth, nHeight);

            using (Graphics g = Graphics.FromImage(rotatedBmp))
            {
                // This array will be used to pass in the three points that 
                // make up the rotated image
                Point[] points;

                /*
                 * The values of opposite/adjacentTop/Bottom are referring to 
                 * fixed locations instead of in relation to the
                 * rotating image so I need to change which values are used
                 * based on the how much the image is rotating.
                 * 
                 * For each point, one of the coordinates will always be 0, 
                 * nWidth, or nHeight.  This because the Bitmap we are drawing on
                 * is the bounding box for the rotated bitmap.  If both of the 
                 * corrdinates for any of the given points wasn't in the set above
                 * then the bitmap we are drawing on WOULDN'T be the bounding box
                 * as required.
                 */
                if (locked_theta >= 0.0 && locked_theta < pi2)
                {
                    points = new Point[] { 
											 new Point( (int) oppositeBottom, 0 ), 
											 new Point( nWidth, (int) oppositeTop ),
											 new Point( 0, (int) adjacentBottom )
										 };

                }
                else if (locked_theta >= pi2 && locked_theta < Math.PI)
                {
                    points = new Point[] { 
											 new Point( nWidth, (int) oppositeTop ),
											 new Point( (int) adjacentTop, nHeight ),
											 new Point( (int) oppositeBottom, 0 )						 
										 };
                }
                else if (locked_theta >= Math.PI && locked_theta < (Math.PI + pi2))
                {
                    points = new Point[] { 
											 new Point( (int) adjacentTop, nHeight ), 
											 new Point( 0, (int) adjacentBottom ),
											 new Point( nWidth, (int) oppositeTop )
										 };
                }
                else
                {
                    points = new Point[] { 
											 new Point( 0, (int) adjacentBottom ), 
											 new Point( (int) oppositeBottom, 0 ),
											 new Point( (int) adjacentTop, nHeight )		
										 };
                }

                g.DrawImage(image, points);
            }

            return (Image)rotatedBmp;
        }


        public static void DrawText(Image b, string text)
        {
            Graphics g = Graphics.FromImage(b);
            g.DrawString(text, new Font("Verdana", 20), new SolidBrush(Color.Tomato), 40, 40); 
            g.Save();
        }

        public static void SetBorder(Image image, Image border, string saveas)
        {
            Graphics g = Graphics.FromImage(image);
            g.DrawImage(border, new Rectangle(0, 0, image.Width, image.Height));
            g.Save();
            if (saveas != null)
            {
                image.Save(saveas);
                g.Dispose();
            }
        }

        public static void SetBorder1( Image image, Image border, Image container, int imageX, int imageY, int imageHeight, int imageWidth)
        {
            Graphics g = Graphics.FromImage(container);
            g.DrawImage(image, new Rectangle(imageX, imageY, imageWidth, imageHeight));
            g.DrawImage(border, new Rectangle(0, 0, container.Width, container.Height));
            g.Save();
         }

        //public static void SetStringOnImage(int origWidth, int origHeight, Image image, Image text, Image container, int x, int y, int height, int width)
        //{
        //    Graphics g = Graphics.FromImage(container);
        //    g.DrawImage(image, new Rectangle(x, y, width, height));
        //    g.DrawImage(text, new Rectangle(0, 0, origWidth, origHeight));
        //    g.Save();
        //}

        public static void SetStringOnImage(ImageProperties image, ImageProperties text, ImageProperties container)
        {
            Graphics g = Graphics.FromImage(container.Image);
            g.DrawImage(image.Image, new Rectangle(image.X, image.Y, image.Width, image.Height));
            text.X = (int)(image.Width * 0.50);
            text.Y = (int)(image.Height * 0.50);
            g.DrawImage(text.Image, new Rectangle(text.X, text.Y, text.Width, text.Height));
            g.Save();
        }

        public static Image GetStringImage(string text, Font font, Brush brush,int width,int height)
        {
            SizeF stringSize = MeasureString(text,font);
            Image image = new Bitmap((int)stringSize.Width ,(int)stringSize.Height);
            Graphics g = Graphics.FromImage(image);
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.SmoothingMode = SmoothingMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            //StringFormat format = StringFormat.GenericTypographic;
            //format.FormatFlags = StringFormatFlags.DirectionRightToLeft;
            //format.Alignment = StringAlignment.Center;
            g.DrawString(text, font, brush, 0, 0);//,format);
            g.Save();
            return image;
        }

        public static SizeF MeasureString(string s, Font font)
        {
            SizeF result;
            using (var image = new Bitmap(1, 1))
            {
                using (var g = Graphics.FromImage(image))
                {
                    //g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
                    //StringFormat format = StringFormat.GenericTypographic;
                    //format.FormatFlags = StringFormatFlags.DirectionRightToLeft;
                    //format.Alignment = StringAlignment.Center;
                    result = g.MeasureString(s, font);//,int.MaxValue,format);
                }
            }

            return result;
        }

        /// <summary>
        /// used for static height and width of border
        /// </summary>
        /// <param name="image"></param>
        /// <param name="border"></param>
        /// <param name="container"></param>
        public static void SetBorder1(Image image, Image border, Image container)
        {
            Graphics g = Graphics.FromImage(container);
            int x = (int)(image.Width - container.Width) / 2;
            int y = (int)(image.Height - container.Height) / 2;
            g.DrawImage(image, new Rectangle(-x, -y, image.Width,image.Height));
            g.DrawImage(border, new Rectangle(0, 0, container.Width,container.Height));
            g.Save();
        }

        //public static void SetZoom(int origWidth, int origHeight, Image image, Image border, Image container, int x, int y,int height,int width)
        //{
        //    Graphics g = Graphics.FromImage(container);
        //    g.DrawImage(image, new Rectangle(x, y, width, height));//, new Rectangle(x, y, origWidth, origHeight), GraphicsUnit.Pixel) ;
        //    g.DrawImage(border, new Rectangle(0, 0, origWidth, origHeight));
        //    g.Save();
        //}

        public static void  SetImageZoom(ImageProperties image1, ImageProperties image2, ImageProperties container)
        {
            Graphics g = Graphics.FromImage(container.Image);
            g.DrawImage(image1.Image, new Rectangle(image1.X, image1.Y, image1.Width, image1.Height));//, new Rectangle(x, y, origWidth, origHeight), GraphicsUnit.Pixel) ;
            if(image2 != null)
                g.DrawImage(image2.Image, new Rectangle(image2.X, image2.Y, container.Width, container.Height));
            g.Save();
        }

        public static void SetTextImageZoom(ImageProperties image1, ImageProperties image2, ImageProperties container)
        {
            Graphics g = Graphics.FromImage(container.Image);
            g.DrawImage(image1.Image, new Rectangle(image1.X, image1.Y, image1.Width, image1.Height));//, new Rectangle(x, y, origWidth, origHeight), GraphicsUnit.Pixel) ;
            if(image2 != null)
                g.DrawImage(image2.Image, new Rectangle(image2.X, image2.Y, image2.Width, image2.Height));
            g.Save();
        }

        public static void SaveImage(Image image, string saveAs)
        {
            image.Save(saveAs);
        }

        //private static Image cropImage(Image image, int width,int height)
        //{
        //    Bitmap bitmap = new Bitmap(width, height);
        //    Graphics g1 = Graphics.FromImage(bitmap);
        //    g1.DrawImage(image, 0, 0);
        //    return (Image)(bitmap);
        //}

        private static ColorMatrix CreateBrightnessMatrix(float Brightness)
        {
            if (Brightness < -1 || Brightness > 1)
                throw new ArgumentOutOfRangeException("Brightness value is out of range");

            ColorMatrix cm = new ColorMatrix(new float[][]{
                new float[] { 1f, 0, 0, 0, 0},
                new float[] { 0, 1f, 0, 0, 0},
                new float[] { 0, 0, 1f, 0, 0},
                new float[] { 0, 0, 0, 1f, 0},
                new float[] {Brightness, Brightness, Brightness, 1f, 1f}});

            return cm;
        }

        private static ColorMatrix CreateContrastMatrix(float Contrast)
        {
            if (Contrast < 0 || Contrast > 3)
                throw new ArgumentOutOfRangeException("Contrast value is out of range");

            float Trans = (1f - Contrast) / 2f;

            ColorMatrix cm = new ColorMatrix(new float[][]{
                new float[] {Contrast, 0f, 0f, 0f, 0f},
                new float[] { 0f, Contrast, 0f, 0f, 0f},
                new float[] { 0f, 0f, Contrast, 0f, 0f},
                new float[] { 0f, 0f, 0f, 1f, 0f},
                new float[] { Trans, Trans, Trans, 0f, 1f}});

            return cm;
        }

        private static void ApplyColorMatrix(Image b, ColorMatrix cm,string saveas)
        {
            using (Graphics g = Graphics.FromImage(b))
            {
                ImageAttributes ia = new ImageAttributes();
                ia.SetColorMatrix(cm);

                g.DrawImage(b, new Rectangle(0, 0, b.Width, b.Height), 0, 0, b.Width, b.Height, GraphicsUnit.Pixel, ia);
                g.Save();
                if (saveas != null)
                {
                    b.Save(saveas);
                   
                }
                g.Dispose();

            }
        }

        public static PointF ConvertCMToPixels(float xCm, float yCm)
        {
            return new PointF((float)(xCm * 37.795275591), (float)(yCm * 37.795275591));
        }

       
    }

 
}

