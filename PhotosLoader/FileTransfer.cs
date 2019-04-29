using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.IO;

using PhotosLoader.Data;
using System.Collections.ObjectModel;
using PhotoGUI.Configuration;
using PhotoGUI.Async;
using System.ComponentModel;

namespace PhotosLoader
{
    
    
    /// <summary>
    /// this class responsible on transfering files from device to the destination folder
    /// </summary>
    public class FileTransfer
    {
        public string DestinationRoot { get; set; }
        public string DestinationPath { get; set; }
        public string DestinationTempPath { get; set; }
        public string CurrentNewDestinationDirectory { get; set; }
        public string[] ImageSizesNames { get; set; }
        public StringBuilder ImagesCountInfo = new StringBuilder();  
        public Summarize summarize = new Summarize();
        public delegate void CopyFileComplatedDelegate(string destinationFileName);
        private delegate string CopyFileDelegate(string from, string to);
        private delegate string CopyFileDelegateImage(Image source, string from, string destinationTempPath);
        private AsyncCallback callbackMethod { get; set; }
        public event CopyFileComplatedDelegate CopyFileComplated;
        

        
        public FileTransfer()
        {
            DestinationRoot = ConfigurationManager.DestinationPath;
            CurrentNewDestinationDirectory = FilesUtils.GetCurrentNewDestinationDirectory();
            DestinationPath = String.Format("{0}\\{1}", DestinationRoot, CurrentNewDestinationDirectory);
            FilesUtils.CreateDirectory(DestinationPath);  
            DestinationTempPath = FilesUtils.CreateDestinationTempPath(DestinationPath);
            FilesUtils.CreateDirectory(DestinationTempPath);
            ImageSizesNames = GetImageSizeNames();
        }

        private string[] GetImageSizeNames()
        {
            return ConfigurationManager.PicturesSize.Split(','); 
        }

        public string CopyToTemp(string from)
        {
           return FilesUtils.CopyToTemp(from, DestinationTempPath);
        }

        public string CopyToTemp(Image source,string from)
        {
            return FilesUtils.CopyToTemp(source,from,DestinationTempPath);
        }

        public string CopyToTemp(Image source, string from, int colorDepth, long quality)
        {
            return FilesUtils.CopyToTemp(source, from, DestinationTempPath, colorDepth, quality);
        }

        public string CopyTo(string from,bool isBordered,string imageSize)
        {
            return FilesUtils.CopyTo(from, DestinationPath,isBordered,imageSize);
        }

        public string CopyTo(Image source,string from, bool isBordered, string imageSize)
        {
            return FilesUtils.CopyTo(source,from, DestinationPath, isBordered, imageSize);
        }

        private ObservableCollection<PictureInfo> getAllRelevantFiles(PicturesInfCollection files)
        {
            ObservableCollection<PictureInf> allImages = new ObservableCollection<PictureInf>();

            for (int i = 0; i < files.DirAndFiles.Count; i++)
            {
                allImages.AddRange(files.DirAndFiles[i].Files.Where(f => f.PicturesCount > 0).ToObservableCollection<PictureInf>());
            }
            ObservableCollection<PictureInfo> result = new ObservableCollection<PictureInfo>();
            foreach (PictureInf item in allImages)
            {
                result.Add(new PictureInfo() { 
                    DirInfo = item.DirInfo, 
                    IsGrayScale = item.IsGrayScale, 
                    IsRotated = item.IsRotated, 
                    IsSepia = item.IsSepia, 
                    IsWithBorder = item.IsWithBorder, 
                    PicturesCount = item.PicturesCount, 
                    PictureSizeIndex = item.PictureSizeIndex ,
                    FileInf = item.FileInf,
                    IsSimpleImage = item.IsSimpleImage,
                     IsPassport = item.IsPassport,
                     PassportType = item.PassportType,
                     IsBook = item.IsBook,
                     BookDetails = item.BookDetails,
                     BookSize = item.BookSize,
                     IsCalendar = item.IsCalendar,
                     CalendarDetails = item.CalendarDetails
                     
                });
            }
            return result; 
        }


        public void CopyAllFilesOnEndingAsync(PicturesInfCollection files, RunWorkerCompletedEventHandler CopyAllFilesOnEndingFinished)
        {
            ObservableCollection<PictureInfo> result = getAllRelevantFiles(files);
            FilesTransferProperties ftp = new FilesTransferProperties();
            ftp.ChoiceProductsCount = files.ChoiceProductsCount;
            ftp.ChoiceUnitsCount = files.ChoiceUnitsCount;
            ftp.Pictures = result;
            
            AsyncWorkerState state = AsyncManager.CreateASyncWorker();
            state.AsyncWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(AsyncWorker_DoWork);
            state.AsyncWorker.RunWorkerCompleted += CopyAllFilesOnEndingFinished;
            state.AsyncWorker.RunWorkerAsync(ftp);
           // Action<ObservableCollection<PictureInfo>,int,int> doItAsync = new Action<ObservableCollection<PictureInfo>,int,int>(_CopyAllFilesOnEndingAsync);
            //Thread t = new Thread(new ParameterizedThreadStart(_CopyAllFilesOnEndingAsync));
            //t.SetApartmentState(ApartmentState.STA);
            //t.Start(files);
            //doItAsync.BeginInvoke(result, files.ChoiceUnitsCount, files.ChoiceProductsCount, CopyAllFilesOnEndingFinished, null);
            //Async.CopyFileUIWrapper wrapper = new Async.CopyFileUIWrapper(onFinish);
            //wrapper.CopyAllFilesAsync(_CopyAllFilesOnEndingAsync, files);
        }

        

        void AsyncWorker_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            BackgroundWorker bw = sender as BackgroundWorker;
            FilesTransferProperties ftp = e.Argument as FilesTransferProperties;
            //PicturesInfCollection Files = files as PicturesInfCollection;
            //ObservableCollection<PictureInf> allFiles = getAllRelevantFiles(Files);
            string folder;
            summarize.ItemsCount =  ftp.ChoiceUnitsCount.ToString(); //files.ChoiceUnitsCount.ToString();
            summarize.ProductCount = ftp.ChoiceProductsCount.ToString();//files.ChoiceProductsCount.ToString();
            summarize.PassportCount = ftp.Pictures.Count(p => p.IsPassport);
            summarize.AlbumCount = ftp.Pictures.Count(p => p.IsBook);
            summarize.CalendarCount = ftp.Pictures.Count(p => p.IsCalendar);
            summarize.FolderName = CurrentNewDestinationDirectory;
            summarize.BusinessName = ConfigurationManager.CompanyName;
            summarize.BusinessSlogan = ConfigurationManager.CompanySlogan;
            
            if (summarize.PassportCount > 0)
            {
                summarize.PassportDetails = new List<PassportDetails>();
                var passports = ftp.Pictures.Count(p => p.IsPassport);
                IEnumerable<IGrouping<string, PictureInfo>> passportsTypes = ftp.Pictures.Where(p => p.IsPassport).GroupBy(p => p.PassportType.Country);
                foreach (IGrouping<string, PictureInfo> passportType in passportsTypes)
                {
                    PassportDetails pd = new PassportDetails(){ Country = passportType.Key, Count= passportType.Count().ToString()};
                    summarize.PassportDetails.Add(pd);
                    string passportFolder = FilesUtils.CreatePassportFolder(DestinationPath, passportType.Key);
                    foreach (PictureInfo pi in passportType)
                    {
                        FilesUtils.CopyTo(pi.FileInf.FullName, passportFolder);
                    }
                }
 
            }

            if (summarize.AlbumCount > 0)
            {
                summarize.AlbumDetails = new List<AlbumDetails>();
                var Albums = ftp.Pictures.Where(p => p.IsBook);
                foreach (PictureInfo pi in Albums)
                {
                    pi.BookDetails.AlbumsCount = pi.PicturesCount;
                    summarize.AlbumDetails.Add(pi.BookDetails);
                }
            }

            if (summarize.CalendarCount > 0)
            {
                summarize.CalendarDetails = new List<CalendarDetails>();
                var Calendar = ftp.Pictures.Where(p => p.IsCalendar);
                foreach (PictureInfo pi in Calendar)
                {
                    pi.CalendarDetails.CalendarsCount = pi.PicturesCount;
                    summarize.CalendarDetails.Add(pi.CalendarDetails);
                }
            }

            summarize.SummarizeDetails = new List<SummarizeDetails>();
            IEnumerable<IGrouping<int, PictureInfo>> filesSizeGroup = ftp.Pictures.Where(p=>p.IsPassport == false && p.IsSimpleImage == true).GroupBy(f => f.PictureSizeIndex);
            // Group by Files Size
            foreach (System.Linq.IGrouping<int, PictureInfo> filesSize in filesSizeGroup)
            {
                if (bw.CancellationPending == true)
                {
                    e.Cancel = true;
                    break;
                }
                else
                {
                    SummarizeDetails summDet = new SummarizeDetails() { PictureSize = ImageSizesNames[filesSize.Key] };
                    summDet.ImagesCount = new Dictionary<string, int>();
                    IEnumerable<IGrouping<bool, PictureInfo>> filesBorderedGroup = filesSize.GroupBy(f => f.IsWithBorder);
                    summDet.WithoutBorderCount = "0";
                    summDet.WithBorderCount = "0";
                    // Group by Border
                    foreach (System.Linq.IGrouping<bool, PictureInfo> filesBordered in filesBorderedGroup)
                    {
                        if (bw.CancellationPending == true)
                        {
                            e.Cancel = true;
                            break;
                        }
                        else
                        {
                            if (filesBordered.Key)
                                summDet.WithBorderCount = filesBordered.Sum( pi =>  pi.PicturesCount).ToString();//Count().ToString();
                            else
                                summDet.WithoutBorderCount = filesBordered.Sum(pi =>  pi.PicturesCount).ToString();//Count().ToString();
                            
                            folder = FilesUtils.CreateFolder(DestinationPath, ImageSizesNames[filesSize.Key], filesBordered.Key);
                            foreach (PictureInfo pi in filesBordered)
                            {
                                string fullDestPath = FilesUtils.CopyTo(pi.FileInf.FullName, folder);
                                if (pi.PicturesCount > 1)
                                {
                                    for (int i = 1; i < pi.PicturesCount; i++)
                                    {
                                        FilesUtils.CopyTo(pi.FileInf.FullName, folder);
                                    }
                                    ImagesCountInfo.AppendFormat(@"{0} כמות {1} \r\n", fullDestPath, pi.PicturesCount.ToString());
                                    summDet.ImagesCount.Add(pi.FileInf.Name, pi.PicturesCount);
                                }
                            }
                        }
                    }
                    summarize.SummarizeDetails.Add(summDet);
                }
            }
        }

        void CopyAllFilesOnEnding_Completed(IAsyncResult ar)
        {

        }

      

        public void CopyToTempAsync(string from,PictureInf pi,EventHandler onFinish)
        {
            Async.CopyFileUIWrapper wrapper = new Async.CopyFileUIWrapper(pi, onFinish);
            wrapper.CopyToTempAsync(from,DestinationTempPath);
        }

        public void CopyToTempAsync(Image source, string from, PictureInf pi, EventHandler onFinish)
        {
            Async.CopyFileUIWrapper wrapper = new Async.CopyFileUIWrapper(pi, onFinish);
            wrapper.CopyToTempAsync(source,from,DestinationTempPath);
        }


        public string WriteCustomerInfo(string customerInfo)
        {
            StringBuilder printInfo = new StringBuilder();
            printInfo.AppendFormat("---------------------------------\r\n"
            + "{0} \r\n"
            + "{1} \r\n"
            + "---------------------------------\r\n"
            + "מס' פריטים לפיתוח : {2}\r\n"
            + "מס' תמונות לפיתוח : {3}\r\n"
            + "מסגרת לבנה : {4}\r\n"
            + "מט/מבריק : {5}\r\n", summarize.BusinessName, summarize.BusinessSlogan, summarize.ItemsCount, summarize.ProductCount, summarize.WhiteBorder, summarize.Shiny);
            foreach (PassportDetails details in summarize.PassportDetails)
            {
                printInfo.AppendLine("---------------------------------");
                printInfo.AppendFormat("סוג פספורט : {0}\r\n", details.Country);
                printInfo.AppendFormat("כמות : {0}\r\n", details.Count);


            }
            if (summarize.AlbumDetails != null)
            {
                foreach (AlbumDetails details in summarize.AlbumDetails)
                {
                    printInfo.AppendLine("---------------------------------");
                    printInfo.AppendFormat("שם אלבום : {0}\r\n", details.BookName);
                    printInfo.AppendFormat("כולל כריכה : {0}\r\n", (details.IsWithBinder?"כן":"לא"));
                    printInfo.AppendFormat("גודל אלבום : {0}\r\n", details.AlbumSize);
                    printInfo.AppendFormat("כמות אלבומים : {0}\r\n", details.AlbumsCount);
                    printInfo.AppendFormat("כמות עמודים : {0}\r\n", details.PagesCount);

                }
            }
            if (summarize.CalendarDetails != null)
            {
                foreach (CalendarDetails details in summarize.CalendarDetails)
                {
                    printInfo.AppendLine("---------------------------------");
                    printInfo.AppendFormat("שם לוח שנה : {0}\r\n", details.CalendarName);
                    printInfo.AppendFormat("שנה : {0}\r\n", details.YearName);
                    printInfo.AppendFormat("גודל לוח שנה : {0}\r\n", details.CalendarSize);
                    printInfo.AppendFormat("כמות לוחות שנה : {0}\r\n", details.CalendarsCount);
                    printInfo.AppendFormat("כמות עמודים : {0}\r\n", details.PagesCount);

                }
            }
            foreach (SummarizeDetails details in summarize.SummarizeDetails)
            {
                printInfo.AppendLine("---------------------------------");
                printInfo.AppendFormat("גודל תמונה : {0}\r\n", details.PictureSize);
                printInfo.AppendFormat("בלי מסגרת : {0}\r\n", details.WithoutBorderCount);
                printInfo.AppendFormat("עם מסגרת : {0}\r\n", details.WithBorderCount);

            }
            printInfo.AppendLine("---------------------------------");
            printInfo.AppendFormat("מזהה הזמנה : {0}\r\n", CurrentNewDestinationDirectory);
            printInfo.AppendLine("---------------------------------");
            printInfo.AppendLine(String.Format("שם מחשב - {0}", Environment.MachineName));
            printInfo.AppendLine("---------------------------------");
            printInfo.Append(customerInfo);
            string filePath = String.Format("{0}\\{1}", DestinationPath, ConfigurationManager.CustomerInfoFileName);
            
            File.AppendAllText(filePath, printInfo.ToString());
            return filePath;
        }

        


        
    }

}
