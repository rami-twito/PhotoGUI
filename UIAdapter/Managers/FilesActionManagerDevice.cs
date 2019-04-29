using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UIAdapter.Managers.BaseClasses;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using System.IO;

namespace UIAdapter.Managers
{
    public class FilesActionManagerDevice:FilesActionManagerBase
    {
        public override event Action DirectorySelectedCompleted;

        public override void SetFiles()
        {
            
        }

        public override void DirectorySelected(PhotosLoader.Data.DirectoryRecord directory)
        {
            throw new NotImplementedException();
        }

        public override void setFolders(string SourcePath)
        {
            DirectoriesRecord = new ObservableCollection<DirectoryRecord>{
                    new DirectoryRecord {
                                        }
            };
            // as default point to first folder
            CurrentDirectoryRecord = DirectoriesRecord[0];
            // set itemsource to folders control
            
        }
    }
}
