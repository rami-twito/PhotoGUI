using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using System.Windows.Media.Imaging;
using System.Drawing;
using System.Drawing.Imaging;
using PhotoGUI.Configuration;

namespace PhotosLoader
{
    public static class FilesUtils
    {

        private const int THUMBNAIL_DATA = 0x501B;

        private static string ImageQuality = ConfigurationManager.ImageQuality;

      

        public static string GetCurrentNewDestinationDirectory()
        {
            return DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
        }

        

        public static ObservableCollection<PictureInf> ImagesFilter(List<FileInfo> files,int numOfLoadImage)
        {
            IOrderedEnumerable<FileInfo> orderFiles =  files.OrderBy(p => p.CreationTime);
            ObservableCollection<PictureInf> result = new ObservableCollection<PictureInf>();
            int index = 0;
            foreach (FileInfo fi in orderFiles)
            {
                result.Add(new PictureInf {
                    LoadImage = (index<numOfLoadImage),
                    SrcFileInf = fi,
                    PicturesCount = 0,
                    PictureSizeIndex = 0,
                    DirInfo = fi.Directory
                });
                index++;
            }
            
            return result;
        }

        public static void LoadImagesAsync(ObservableCollection<PictureInf> files, int fromIndex, Action<MemoryStream, int> setPictureInfImage)
        {
            Action<ObservableCollection<PictureInf>, int, Action<MemoryStream, int>> loadImagesAsync = new Action<ObservableCollection<PictureInf>, int, Action<MemoryStream, int>>(innerLoadImagesAsync);
            loadImagesAsync.BeginInvoke(files, fromIndex,setPictureInfImage, null, null);
        }

        public static void LoadImages(ObservableCollection<PictureInf> files, int fromIndex, Action<MemoryStream, int> setPictureInfImage)
        {
            innerLoadImagesAsync(files, fromIndex, setPictureInfImage);
        }

        private static void innerLoadImagesAsync(ObservableCollection<PictureInf> files, int fromIndex, Action<MemoryStream, int> setPictureInfImage)
        {
            for (int i = fromIndex; i < files.Count; i++)
            {
                MemoryStream image = GetImageMemory(files[i].FileInf.FullName);
                if (setPictureInfImage != null)
                    setPictureInfImage(image, i);
            }
        }

        public static BitmapImage setImageSource(MemoryStream bitmap)
        {
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            bi.DecodePixelWidth = (int.Parse(ImageQuality) * 100);
            bi.CacheOption = BitmapCacheOption.None;
            bi.StreamSource = new MemoryStream(bitmap.ToArray());
            bi.EndInit();
            return bi;
        }

        public static MemoryStream GetImageMemory(string filePath)
        {
            BitmapImage bi = new BitmapImage();
            bi.BeginInit();
            bi.DecodePixelWidth = (int.Parse(ImageQuality) * 100);
            bi.CacheOption = BitmapCacheOption.None;
            bi.UriSource = new Uri(filePath);
            bi.EndInit();
            MemoryStream mse = new MemoryStream();
            System.Windows.Media.Imaging.JpegBitmapEncoder e = new JpegBitmapEncoder();
            e.Frames.Add(BitmapFrame.Create(bi));
            e.Save(mse);
            return mse;
            
        }

        public static BitmapImage GetBitmapSourceFromUri(string filePath)
        {
            try
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.DecodePixelWidth = (int.Parse(ImageQuality) * 100);
                bi.CacheOption = BitmapCacheOption.None;
                bi.UriSource = new Uri(filePath);
                bi.EndInit();
                return bi;
            }
            catch(Exception ex) {
                Logger.Logger.Current.WriteToFile(ex);
            }
            return null;
        }

        public static BitmapImage setImageSource(string filePath)
        {
            Logger.Logger.Current.WriteToFile("Method:setImageSource,Parameters:" + filePath);
            try
            {
                BitmapImage bImg = new BitmapImage();
                bImg.BeginInit();
                bImg.UriSource = new Uri(String.Format("file:///{0}", filePath));
                bImg.EndInit();
                return bImg;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
                return null;
            }
        }

        public static BitmapImage setImageSourceFromResource(string filePath)
        {
            BitmapImage bImg = new BitmapImage(new Uri(filePath, UriKind.Relative)); ;
            return bImg;
        }

        /// <summary>
        /// set legall destination file path 
        /// </summary>
        /// <param name="destinationPath">the destination directory</param>
        /// <param name="filePath">the source directory and file name</param>
        /// <param name="action">the action </param>
        /// <returns></returns>
        public static string getOutputFileName(string destinationPath, string filePath, string action)
        {
            //string dirName = System.IO.Path.GetDirectoryName(filePath);
            string fileName = System.IO.Path.GetFileNameWithoutExtension(filePath);
            string fileExt = System.IO.Path.GetExtension(filePath);
            int count = 1;
            string outputFN = String.Format("{0}\\{1}_{2}_{3}{4}", destinationPath, fileName, action, count, fileExt);
            while (File.Exists(outputFN))
                outputFN = String.Format("{0}\\{1}_{2}_{3}{4}", destinationPath, fileName, action, ++count, fileExt);
            return outputFN;
        }


        /// <summary>
        /// set legall destination file path 
        /// </summary>
        /// <param name="destinationPath">the destination directory</param>
        /// <param name="filePath">the source directory and file name</param>
        /// <param name="action">the action </param>
        /// <returns></returns>
        public static string getTempOutputFileName(string destinationTempPath,string from)
        {
            string fileExt = System.IO.Path.GetExtension(from);
            string fileName = System.IO.Path.GetFileNameWithoutExtension(from);
            int count = 1;
            string outputFN = String.Format("{0}\\{1}_{2}{3}", destinationTempPath, fileName, count, fileExt);
            while (File.Exists(outputFN))
                outputFN = String.Format("{0}\\{1}_{2}{3}", destinationTempPath, fileName, ++count, fileExt);
            return outputFN;
        }

        public static string CreateFolder(string destinationPath, string imageSizeName,bool isBordered)
        {
            string folder = String.Format("{0}\\{1}\\{2}", destinationPath, imageSizeName.Replace("*", "-"), ((isBordered && ConfigurationManager.BorderSeparateFolder) ? "WithBorder" : "WithoutBorder"));
            CreateDirectory(folder);
            return folder;
        }

        public static string CreatePassportFolder(string destinationPath,string passportTypeName)
        {
            string folder = String.Format("{0}\\{1}\\{2}", destinationPath, "Passports", passportTypeName.Replace("\"",""));
            CreateDirectory(folder);
            return folder;
        }

        public static string CreateBookFolder(string destinationPath, string BookName)
        {
            string folder = String.Format("{0}\\{1}\\{2}", destinationPath, "Books", BookName.Replace("\"", ""));
            CreateDirectory(folder);
            return folder;
        }

        public static string CreateCalendarFolder(string destinationPath, string CalendarName)
        {
            string folder = String.Format("{0}\\{1}\\{2}", destinationPath, "Calendars", CalendarName.Replace("\"", ""));
            CreateDirectory(folder);
            return folder;
        }

        public static void DeleteCalendarImage(string destinationPath, string CalendarName, string outputFileIndex)
        {
            string folder = String.Format("{0}\\{1}\\{2}", destinationPath, "Calendars", CalendarName.Replace("\"", ""));
            string fullPath = String.Format("{0}\\Page_{1}.jpg", folder, outputFileIndex);
            if(File.Exists(fullPath))
                File.Delete(fullPath);
        }

        public static void DeleteBookImage(string destinationPath, string BookName, string outputFileIndex)
        {
            string folder = String.Format("{0}\\{1}\\{2}", destinationPath, "Books", BookName.Replace("\"", ""));
            string fullPath = String.Format("{0}\\Page_{1}.jpg", folder, outputFileIndex);
            if (File.Exists(fullPath))
                File.Delete(fullPath);
        }

        public static string SaveBookPage(Bitmap page, string BookFolderPath, string outputFileIndex)
        {
            try
            {
                string result;
                EncoderParameters parameters = new EncoderParameters(2);
                EncoderParameter depthParameter = new EncoderParameter(Encoder.ColorDepth, 32);
                EncoderParameter compParameter = new EncoderParameter(Encoder.Quality, 100L);
                parameters.Param[0] = depthParameter;
                parameters.Param[1] = compParameter;
                ImageCodecInfo imageCodec = ImageCodecInfo.GetImageEncoders().First(c => c.MimeType == "image/jpeg");
                result = String.Format("{0}\\Page_{1}.jpg", BookFolderPath, outputFileIndex);
                using (Bitmap tempBitmap = new Bitmap(page))
                {
                    Graphics g = Graphics.FromImage(tempBitmap);
                    g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                    tempBitmap.SetResolution(300, 300);
                    // tempBitmap.in
                    tempBitmap.Save(result, imageCodec, parameters);
                }
                return result;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "FilesUtil.SaveBookPage");
                return null;
            }
        }

        public static void CopyFileToDestinationPath(string from, string to)
        {
            //string path = getOutputFileName(destinationPath, file, String.Empty);
            File.Copy(from, to);   
        }

        public static void copyFileToDestinationPath(string destinationPath, Image file)
        {
            file.Save(destinationPath);
        }

        private static string CreateDestinationPath(string destinationPath, bool isBordered, string imageSize)
        {
            return String.Format("{0}\\{1}{2}", destinationPath, imageSize, (isBordered ? "-Bordered" : "")); 
        }

        public static string CreateDestinationTempPath(string destinationPath)
        {
            return String.Format("{0}\\{1}",destinationPath, "TempDir");
        }

        public static void CreateDirectory(string path)
        {
            if(!Directory.Exists(path)) 
                Directory.CreateDirectory(path);  
        }

        public static string CopyToTemp(string from, string destinationTempPath)
        {
            try
            {
                string fullName = getTempOutputFileName(destinationTempPath, from);
                File.Copy(from, fullName);
                return fullName;
            }
            catch {return null; }
           
        }

        public static string CopyToTemp(Image source, string from,string destinationTempPath, int colorDepth, long quality)
        {
            string fullName = getTempOutputFileName(destinationTempPath, from);
            EncoderParameters parameters = new EncoderParameters(2);
            
            EncoderParameter depthParameter = new EncoderParameter(Encoder.ColorDepth, colorDepth);
            EncoderParameter compParameter = new EncoderParameter(Encoder.Quality, quality);
            parameters.Param[0] = depthParameter;
            parameters.Param[1] = compParameter;
            ImageCodecInfo imageCodec = ImageCodecInfo.GetImageEncoders().First(c => c.MimeType == "image/jpeg");
            using (Bitmap tempBitmap = new Bitmap(source))
            {
                Graphics g = Graphics.FromImage(tempBitmap);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                tempBitmap.SetResolution(300, 300);
                // tempBitmap.in
                tempBitmap.Save(fullName, imageCodec, parameters);
            }
            return fullName;
        }

        public static string CopyToTemp(MemoryStream ms, string from, string destinationTempPath)
        {
            string fullName = getTempOutputFileName(destinationTempPath, from);
            FileStream pageOutStream = new FileStream(fullName, FileMode.Create, System.IO.FileAccess.Write);
            ms.WriteTo(pageOutStream);
            pageOutStream.Close();
            ms.Dispose();
            return fullName;
        }

        public static string  CopyToTemp(Image source,string from, string destinationTempPath)
        {
            try
            {
                string fullName = getTempOutputFileName(destinationTempPath, from);
                using (Bitmap b = new Bitmap(source))
                {
                    b.Save(fullName);
                    return fullName;
                }
                
            }
            catch (Exception e)
            {
                
                return null;
            
            }
           
        }

        public static string CopyTo(string from, string destinationPath, bool isBordered, string imageSize)
        {
            try
            {
                string destPath = CreateDestinationPath(destinationPath, isBordered, imageSize);
                string fullName = getOutputFileName(destPath, from, "");
                File.Copy(from, fullName);
                return fullName;
            }
            catch {return null; }
            
        }

        public static string GetDestinationFullPath(string from, string to)
        {
            string fileExt = System.IO.Path.GetExtension(from);
            string fileName = System.IO.Path.GetFileNameWithoutExtension(from);
            int count = 0;
            string outputFN = String.Format("{0}\\{1}{2}", to,fileName,fileExt);
            while (File.Exists(outputFN))
                outputFN = String.Format("{0}\\{1}({2}){3}", to, fileName,++count,fileExt);
            return outputFN;
        }
        public static string CopyTo(string from, string to)
        {
            try
            {
                string fullDest = GetDestinationFullPath(from, to);
                File.Copy(from, fullDest);
                return fullDest;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
                return null;
            }
        }

        public static string CopyTo(Image source,string from, string destinationPath, bool isBordered, string imageSize)
        {
            try
            {
                string destPath = CreateDestinationPath(destinationPath, isBordered, imageSize);
                string fullName = getOutputFileName(destPath, from, "");
                source.Save(fullName);
                return fullName;
            }
            catch {return null; }
            
        }

        



    }
}
