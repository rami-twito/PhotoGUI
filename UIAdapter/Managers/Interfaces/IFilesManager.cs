using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using PhotosLoader.Data;
using PhotosLoader;


namespace UIAdapter.Managers.Interfaces
{
    
    interface IFilesManager
    {
            Image CurrentImage{get;set;}
            PictureInf CurrentPictureInf { get; set; }
            PicturesInfCollection FilesColls { get; set; }
            DirectoryRecord CurrentDirectoryRecord { get; set; }
            FilesPages Pages { get; set; }
            int ItemsPerPage { get; set; }
            
    }
}
