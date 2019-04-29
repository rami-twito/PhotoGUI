using System;
using System.Drawing; 
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PhotosLoader
{
    public abstract class ImageSource
    {
        public abstract List<Image> GetAllImages();
 
    }
}
