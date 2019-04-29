using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;

namespace PhotosLoader
{
    public class FilesTransferProperties
    {
        public ObservableCollection<PictureInfo> Pictures { get; set; }
        public int ChoiceUnitsCount { get; set; }
        public int ChoiceProductsCount { get; set; }
        //public AsyncCallback CopyAllFilesOnEndingFinished { get; set; }
    }
}
