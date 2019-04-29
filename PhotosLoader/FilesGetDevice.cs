using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace PhotosLoader
{
    class FilesGetDevice:IFilesGet
    {
        List<FileInfo> allFiles = new List<FileInfo>();
        
        public List<FileInfo> AllFiles
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }
    }
}
