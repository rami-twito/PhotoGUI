using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace PhotoGUI.Helpers
{
    public class ImageProperties1
    {
        private Bitmap _image;
        public Bitmap Image { get { return _image; } set { _image = value; Width = _image.Width; Height = _image.Height; } }

        public int Width { get; set; }

        public int Height { get; set; }

        public int Y { get; set; }

        public int X { get; set; }

     }
}
