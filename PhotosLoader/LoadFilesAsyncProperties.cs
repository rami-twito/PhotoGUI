using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using System.IO;

namespace PhotosLoader
{
    public class LoadFilesAsyncProperties
    {
        public ObservableCollection<PictureInf> Files{get;set;}
        /// <summary>
        /// for picture viewer that use FilesPages  
        /// </summary>
        public FilesPages Pages { get; set; }
        /// <summary>
        /// indicate load picture from picture index 
        /// </summary>
        public int FromIndex{get;set;}
        /// <summary>
        /// page size to unload pictures counter
        /// </summary>
        public int PageSize { get; set; }
        //public MemoryStream ImageStream {get; set;}
        public Action<MemoryStream, int> SetPictureInfImage { get; set; }
        /// <summary>
        /// for picture viewer that not use FilesPages 
        /// </summary>
        public ObservableCollection<PictureInf> AllFiles { get; set; }

        public bool ImagePreview { get; set; }
    }

    
}
