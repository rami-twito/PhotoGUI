using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UIAdapter.Managers.BaseClasses;
using System.IO;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using PhotosLoader;
using PhotoGUI.Configuration;
using System.Threading;
using System.Windows;

namespace UIAdapter.Managers
{
    public class FilesActionManager :FilesActionManagerBase
    {

        
        public override void SetFiles()
        {
           
            FilesGetNormal filesFunc = new FilesGetNormal(CurrentDirectoryRecord.DirInfo.FullName, ( SearchOption.AllDirectories), ConfigurationManager.ImageExtensions.Split(','));//FilesFunc filesFunc = new FilesFunc(currentDirectoryRecord.DirInfo.FullName, !cbIsShowFolders.IsChecked.Value);
            // create PictureInf collection 
            ObservableCollection<PictureInf> files = FilesUtils.ImagesFilter(filesFunc.AllFiles, (ItemsPerPage * 2)); // ConfigurationManager.AppSettings["ImageExtensions"].Split(','));
            // add the result to main collection
            FilesColls.DirAndFiles.Add(new PicturesInf() { Dirctory = CurrentDirectoryRecord, Files = files });
            Pages.Files = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = Pages.Current, FromIndex = (ItemsPerPage * 2),Pages=Pages });
            if (SetFilesCompleted != null)
                SetFilesCompleted(Pages.Current);
            //FilesUtils.LoadImagesAsync(files, (itemsPerPage * 2),setImages);
        
        }


        public override void DirectorySelected(DirectoryRecord directory)
        {
            throw new NotImplementedException();
        }

        public override event Action DirectorySelectedCompleted;

        public override event Action<ObservableCollection<PictureInf>> SetFilesCompleted;
    }
}
