using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UIAdapter.Managers.Interfaces;
using System.Windows.Controls;
using PhotosLoader.Data;
using System.IO;
using System.Collections.ObjectModel;
using UIAdapter.Helpers;
using System.Threading;
using System.Windows;
using PhotosLoader;
using Logger;
using System.ComponentModel;
using PhotoGUI.Async;
using PhotoGUI.Configuration;

namespace UIAdapter.Managers.BaseClasses
{
    public enum ImageEffect
    {
        GrayScale,
        Sepia,
        Border
    }
    
    public abstract class FilesActionManagerBase //:IFilesManager
    {

        
        public Image CurrentImage { get; set; }
        public PictureInf CurrentPictureInf { get; set; }
        public PicturesInfCollection FilesColls { get; set; }
        public DirectoryRecord CurrentDirectoryRecord { get; set; }
        public DriveInfo CurrentDriveInfo { get; set; }
        public string SourcePath { get; set; }
        public PhotosLoader.FilesPages Pages { get; set; }

        public ObservableCollection<DirectoryRecord> DirectoriesRecord { get; set; }

        public event Action<ProgressState> CurrentState;
        //public event Action<ImageEffect> MakeEffectToAllCompleted;
        //public event Action<System.Drawing.Image> MakeBorderToAllCompleted;
        public event Action<ObservableCollection<DirectoryRecord>> SetFoldersCompleted;
        public virtual event Action<ObservableCollection<PictureInf>> SetFilesCompleted;
        public abstract event Action DirectorySelectedCompleted;

        public event RunWorkerCompletedEventHandler MakeEffectToAllCompleted;
        


        public int ItemsPerPage = 0;//ConfigurationManager.ItemsPerPage;
        private FileTransfer _fileTransferManager;
        public FileTransfer FileTransferManager
        {
            get
            {
                try
                {
                    if (_fileTransferManager == null)
                        _fileTransferManager = new FileTransfer();
                    return _fileTransferManager;
                }
                catch (Exception ex)
                {
                    Logger.Logger.Current.WriteToFile(ex);
                    return null;
                }
            }
            set{
                _fileTransferManager = value;
            }
        }
        
        public FilesActionManagerBase()
        {
            //FileTransferManager = new FileTransfer();
            bool rr = (bool)typeof(SecUtil.SecurityUtil).GetMethod("ESX").Invoke(null, null);
            if (!rr)
                Application.Current.Shutdown();
            FilesColls = new PicturesInfCollection();
            Pages = new FilesPages();
        }
        
        public virtual void setFolders(string SourcePath)
        {
            DirectoriesRecord = new ObservableCollection<DirectoryRecord>{
                    new DirectoryRecord {
                    DirInfo = new DirectoryInfo(SourcePath)
                    }
                };
            // as default point to first folder
            CurrentDirectoryRecord = DirectoriesRecord[0];
            // set itemsource to folders control
            if (SetFoldersCompleted != null)
                SetFoldersCompleted(DirectoriesRecord);
        }

        public void PicturesSizeAll(int SizeId)
        {
            ObservableCollection<PictureInf> pis = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            foreach (PictureInf pi in pis)
            {
                if (pi.IsEdited) continue;
                pi.PictureSizeIndex = SizeId;
            }
        }

        public void SetEffectToAll(ImageEffect effect)
        {
            AsyncWorkerState ast = AsyncManager.CreateASyncWorker();
            ast.AsyncWorker.DoWork += new DoWorkEventHandler(AsyncWorker_DoWork);
            ast.AsyncWorker.RunWorkerCompleted += MakeEffectToAllCompleted;
            ast.AsyncWorker.RunWorkerAsync(effect);   
           
        }

        public void AddBorderToAll(System.Drawing.Image border)
        {
            AsyncWorkerState ast = AsyncManager.CreateASyncWorker();
            ast.AsyncWorker.DoWork += new DoWorkEventHandler(AsyncWorker_DoBorder);
            ast.AsyncWorker.RunWorkerCompleted += MakeEffectToAllCompleted;
            ast.AsyncWorker.RunWorkerAsync(border);
        }

        void AsyncWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            ImageEffect effect = (ImageEffect)e.Argument;
            BackgroundWorker bw = sender as BackgroundWorker;
            ObservableCollection<PictureInf> pis = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            int imgCount = pis.Count;
            for (int i = 0; i < imgCount; i++)
            {
                try
                {
                    if (bw.CancellationPending)
                    {
                        e.Cancel = true;
                        break;
                    }
               
                    CurrentState(new ProgressState(i + 1, imgCount));
                    doEffect(pis[i], effect);
                }
                catch (Exception ex)
                {
                    Logger.Logger.Current.WriteToFile(ex);
                }
            }
        }

        void AsyncWorker_DoBorder(object sender, DoWorkEventArgs e)
        {
            System.Drawing.Image border = e.Argument as System.Drawing.Image;
            BackgroundWorker bw = sender as BackgroundWorker;
            ObservableCollection<PictureInf> pis = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;

            int imgCount = pis.Count;


            for (int i = 0; i < imgCount; i++)
            {
                try
                {
                    if (bw.CancellationPending)
                    {
                        e.Cancel = true;
                        break;
                    }
                    CurrentState(new ProgressState(i + 1, imgCount));
                    string filePath = pis[i].FileInf.FullName;
                    System.Drawing.Image img = System.Drawing.Image.FromFile(filePath);
                    PhotoManip.ImageProcessor.SetBorder(img, border, null);
                    string outputFile = FileTransferManager.CopyToTemp(img, filePath);
                    AddImgFileToFilesColls(outputFile, ImageEffect.Border, pis[i]);
                }
                catch (Exception ex)
                {
                    Logger.Logger.Current.WriteToFile(ex);
                }
            }
        }

        protected void SetFiles_Completed(IAsyncResult result)
        {
            if (SetFilesCompleted != null)
                SetFilesCompleted(Pages.Current);
        }

        protected void SetFolders_Completed(IAsyncResult result)
        {
            if (SetFoldersCompleted != null)
                SetFoldersCompleted(DirectoriesRecord);
        }

        //void SetEffectToAll_Completed(IAsyncResult result)
        //{
        //    if (CancelAsyncOperation)
        //        return;
        //    if(result.IsCompleted)
        //        if (MakeEffectToAllCompleted != null)
        //        {
        //            if (result.AsyncState is ImageEffect)
        //                MakeEffectToAllCompleted((ImageEffect)result.AsyncState);
        //            else
        //                MakeBorderToAllCompleted(result.AsyncState as System.Drawing.Image);
        //        }
                    
        //}

        /// <summary>
        /// SetEffectToAll Iterate This Method
        /// </summary>
        /// <param name="pictureInf">the PictureInf Object Associated with original file</param>
        /// <param name="effect">the effect to do to the new file</param>
        private void doEffect(PictureInf pictureInf, ImageEffect effect)
        {
            string filePath = pictureInf.FileInf.FullName;
            System.Drawing.Image img = System.Drawing.Image.FromFile(filePath);
            if (effect == ImageEffect.GrayScale)
                PhotoManip.ImageProcessor.ToGrayscale(img, null);
            else if (effect == ImageEffect.Sepia)
                PhotoManip.ImageProcessor.ToSepia(img, null);
            string outputFile = FileTransferManager.CopyToTemp(img, filePath);
            AddImgFileToFilesColls(outputFile, effect, pictureInf);
        }

        /// <summary>
        /// doEffect method call this method to add effected file to the FilesColls
        /// </summary>
        /// <param name="outputFile">the path of output file</param>
        /// <param name="effect">the effect associated with output file</param>
        /// <param name="pictureInf">the PictureInf Object Associated with original file</param>
        void AddImgFileToFilesColls(string outputFile, ImageEffect effect, PictureInf pictureInf)
        {
            if (Thread.CurrentThread != Application.Current.Dispatcher.Thread)
            {
                Application.Current.Dispatcher.Invoke(new Action<string, ImageEffect, PictureInf>(AddImgFileToFilesColls), outputFile, effect, pictureInf);
                return;
            }
            ObservableCollection<PictureInf> pis = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            PictureInf pi = new PictureInf
            {
                LoadImage = true,
                DestFileInf = new FileInfo(outputFile),
                IsWithBorder = (effect == ImageEffect.Border || pictureInf.IsWithBorder),
                IsSepia = (effect == ImageEffect.Sepia || pictureInf.IsSepia),
                IsGrayScale = (effect == ImageEffect.GrayScale || pictureInf.IsGrayScale),
                PicturesCount = 1,
                PictureSizeIndex = 0,
                DirInfo = CurrentDirectoryRecord.DirInfo
            };
            pis.Add(pi);
           // lvPicShow.Items.Refresh();
        }

       

        public void Finish()
        {
            FilesColls = new PicturesInfCollection();
            FileTransferManager = null;
            Pages = new FilesPages();
            bool rr = (bool)typeof(SecUtil.SecurityUtil).GetMethod("ESX").Invoke(null, null);
            if (!rr) 
                Application.Current.Shutdown();
        }


        public abstract void SetFiles();

        public abstract void DirectorySelected(DirectoryRecord directory);
    }
}
