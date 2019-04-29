using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UIAdapter.Managers.BaseClasses;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using PhotosLoader;
using System.IO;
using PhotoGUI.Configuration;
using System.Windows.Threading;

namespace UIAdapter.Managers
{
    public class FilesActionManagerFolders : FilesActionManagerBase
    {

        public override void SetFiles()
        {

            // instacing FilersFunc Object and passed current folder as parameter (no recursive)
            FilesGetNormal filesFunc = new FilesGetNormal(CurrentDirectoryRecord.DirInfo.FullName, (SearchOption.TopDirectoryOnly), ConfigurationManager.ImageExtensions.Split(','));//FilesFunc filesFunc = new FilesFunc(currentDirectoryRecord.DirInfo.FullName, !cbIsShowFolders.IsChecked.Value);
            // create PictureInf collection 
            ObservableCollection<PictureInf> files = FilesUtils.ImagesFilter(filesFunc.AllFiles, (ItemsPerPage * 2)); // ConfigurationManager.AppSettings["ImageExtensions"].Split(','));
            // add the result to main collection
            FilesColls.DirAndFiles.Add(new PicturesInf() { Dirctory = CurrentDirectoryRecord, Files = files });
            Pages.Files = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = files, FromIndex = (ItemsPerPage * 2),Pages=Pages });
            if(SetFilesCompleted!=null)
                SetFilesCompleted(Pages.Current);
            //FilesUtils.LoadImagesAsync(files, (itemsPerPage * 2),setImages);

        }


        public override void DirectorySelected(DirectoryRecord directory)
        {
            CurrentDirectoryRecord = directory;
            DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<object>(SetAsyncImages));
            op.Completed += new EventHandler(op_Completed);
        }

        private object SetAsyncImages()
        {
            // check if we already collect this directory
            if (FilesColls[CurrentDirectoryRecord.DirInfo.FullName] == null)
            {
                FilesGetNormal filesFunc = new FilesGetNormal(CurrentDirectoryRecord.DirInfo.FullName, SearchOption.TopDirectoryOnly, ConfigurationManager.ImageExtensions.Split(','));
                ObservableCollection<PictureInf> temp = FilesUtils.ImagesFilter(filesFunc.AllFiles, 0);
                FilesColls.DirAndFiles.Add(new PicturesInf() { Dirctory = CurrentDirectoryRecord, Files = temp });
                new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = temp, FromIndex = 0,Pages = Pages });
            }
            return FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
        }

        protected void op_Completed(object sender, EventArgs e)
        {
            DispatcherOperation op = sender as DispatcherOperation;
            ObservableCollection<PictureInf> temp = op.Result as ObservableCollection<PictureInf>;
            if (temp == null) return;
            Async.ThreadDispatcherUtility.Instance.Invoke(DispatcherPriority.Background, SetImageSource, temp);
        }

        private void SetImageSource(object value)
        {
            Pages.Files = (value as ObservableCollection<PictureInf>);
            if (DirectorySelectedCompleted != null)
                DirectorySelectedCompleted();
            //lvPicShow.ItemsSource = pages.Current;
            //lvPicShow.Visibility = Visibility.Visible;
            //txtBlkStartMsg.Visibility = Visibility.Hidden;
            //tvDirectories.IsEnabled = true;
        }

        public override event Action DirectorySelectedCompleted;



        public override event Action<ObservableCollection<PictureInf>> SetFilesCompleted;
    }
}
