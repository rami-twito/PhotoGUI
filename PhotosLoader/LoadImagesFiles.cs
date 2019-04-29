using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;
using System.IO;
using System.Windows.Media.Imaging;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using System.Configuration;
using PhotoGUI.Configuration;
using PhotoGUI.Async;
using System.Reflection;
using System.Collections;
using System.Windows.Threading;


namespace PhotosLoader
{
    public class LoadImagesFiles
    {
        #region Private Members

        AsyncWorkerState aws;
        BackgroundWorker bw;
        private string ImageQuality = ConfigurationManager.ImageQuality;
        ObservableCollection<PictureInf> Files;
        bool ImagePreview;

        #endregion

        #region Public Properties

        public bool CancelAsyncOperation { get; set; }

        #endregion

        #region Ctor

        public void LoadFilesAsync(LoadFilesAsyncProperties properties)
        {
            CancelAsyncOperation = false;
            ImagePreview = properties.ImagePreview;
            Files = properties.Files;
            aws = PhotoGUI.Async.AsyncManager.CreateASyncWorker();
            aws.AsyncWorkerName = "LoadImageFiles" + Guid.NewGuid();
            bw = aws.AsyncWorker;
            bw.DoWork += new DoWorkEventHandler(bw_DoWork);
            bw.ProgressChanged += new ProgressChangedEventHandler(bw_ProgressChanged);
            //bw.CancellationPending = true;
            bw.WorkerReportsProgress = true;
            bw.WorkerSupportsCancellation = true;
            bw.RunWorkerCompleted += new RunWorkerCompletedEventHandler(bw_RunWorkerCompleted);
            bw.RunWorkerAsync(properties);
            DoAfterWork(properties);

        }

        #endregion

        /// <summary>
        /// called when async worker complated
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bw_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            aws.AsyncWorker.Dispose();
            aws.IsDispose = true;
        }

        /// <summary>
        /// set current progress percent
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bw_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            if (Files.Count < e.ProgressPercentage + 1) return;
            Files[e.ProgressPercentage].setImageSource(setImageSource(e.UserState as string));
            //if(ImagePreview)
                setPictureSize(Files[e.ProgressPercentage]);
        }

        /// <summary>
        /// main async method that load the images
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void bw_DoWork(object sender, DoWorkEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            LoadFilesAsyncProperties properties = e.Argument as LoadFilesAsyncProperties;


            for (int i = properties.FromIndex; i < properties.Files.Count; i++)
            {
                if (worker.CancellationPending == true)
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                   
                    int index = i;
                    Files[i].Dispatcher.BeginInvoke(new Action(() => { try { BitmapImage bmi = setImageSource(properties.Files[index].FileInf.FullName); Files[index].setImageSource(bmi); setPictureSize(Files[index]); } catch (Exception ex) { } }), DispatcherPriority.Background);
                   
                }

            }
        }

        

        /// <summary>
        /// operation that happen after load images complated
        /// </summary>
        /// <param name="properties"></param>
        void DoAfterWork(LoadFilesAsyncProperties properties)
        {
            // pages that use FilesPages send Pages as parameter
            if (properties.Pages != null)
            {
                FilesPages fp = properties.Pages;
                if (fp.CurrentPageIndex >= 2)
                {
                    for (int i = fp.CurrentPageIndex - 2; i >= 0; i--)
                    {
                        var files = fp.GetFilesByPageIndex(i);
                        files.ToList().ForEach(f => f.ImageSource = null);
                    }
                }
                if (fp.CurrentPageIndex + 2 < fp.PagesCount)
                {
                    for (int i = fp.CurrentPageIndex + 2; i < fp.PagesCount; i++)
                    {
                        var files = fp.GetFilesByPageIndex(i);
                        files.ToList().ForEach(f => f.ImageSource = null);
                    }
                }
            }
            else // pages that not use FilesPages send PageSize instead
            {
                var count = properties.PageSize;
                if (count == 0) return;
                if (properties.AllFiles.Count == 0) return;
                var indexOfFirstFile = properties.AllFiles.IndexOf(properties.Files[0]);
                if ((indexOfFirstFile - (count * 2)) > 0)
                {
                    for (int i = (indexOfFirstFile - (count * 2)); i >= 0; i--)
                    {
                        properties.AllFiles[i].ImageSource = null;
                    }
                }
                if ((indexOfFirstFile + (count * 2)) < properties.AllFiles.Count)
                {
                    for (int i = (indexOfFirstFile + (count * 2)); i < properties.AllFiles.Count; i++)
                    {
                        properties.AllFiles[i].ImageSource = null;
                    }
                }

            }


        }

        public MemoryStream GetImageMemory(string filePath)
        {
            try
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
            catch
            {
                return null;
            }
        }

        public BitmapImage setImageSource(MemoryStream bitmap)
        {
            if (bitmap == null) return null;
            try
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.DecodePixelWidth = (int.Parse(ImageQuality) * 100);
                bi.CacheOption = BitmapCacheOption.None;
                bi.StreamSource = new MemoryStream(bitmap.ToArray());
                bi.EndInit();
                return bi;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
                return null;
            }
        }

        public BitmapImage setImageSource(string imageFullPath)
        {
            if (imageFullPath == null) return null;
            try
            {
                BitmapImage bi = new BitmapImage();
                bi.BeginInit();
                bi.DecodePixelWidth = (int.Parse(ImageQuality) * 100);
                
                bi.CacheOption = BitmapCacheOption.None;
                bi.UriSource = new Uri(imageFullPath);
                bi.EndInit();
                return bi;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
                return null;
            }
        }

        [Obfuscation(Exclude = true)]
        private static List<PictureSize> _picturersSize;
        [Obfuscation(Exclude = true)]
        private static List<PictureSize> PicturesSize
        {
            get
            {
                if (_picturersSize == null)
                {
                    IEnumerable coll = ConfigurationManager.PicturesSize.Split((char)44);
                    var x = coll.OfType<String>().Select(((s, index) => new PictureSize { Id = index.ToString(), Name = s })).ToList();
                    _picturersSize = x;
                }
                return _picturersSize;
            }

        }

        private void setPictureSize(PictureInf pi)
        {
            try
            {
                if (pi == null) return;
                if (pi.PictureSizeIndex < 0) return;
                PictureSize size = PicturesSize[pi.PictureSizeIndex];
                if (size == null) return;
                string[] sizeArray = size.Name.Split('*');
                if (pi.ImageSource.Height > pi.ImageSource.Width)
                {
                    pi.PictureHeight = int.Parse(sizeArray[1]) * 10;
                    pi.PictureWidth = int.Parse(sizeArray[0]) * 10;
                }
                else
                {
                    pi.PictureHeight = int.Parse(sizeArray[0]) * 10;
                    pi.PictureWidth = int.Parse(sizeArray[1]) * 10;
                }
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "LoadImagesFiles.setPictureSize");
            }
        }
    }
}
