using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;

namespace PhotosLoader
{
    interface IFilesGet
    {
        List<FileInfo> AllFiles { get; set; }
        
    }
}
