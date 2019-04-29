using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace ImageProcessor
{
    public class ImageProperties
    {
        private Image _image;
        public Image Image { get { return _image; } set { _image = value; Width = _image.Width; Height = _image.Height; } }

        public int Width { get; set; }

        public int Height { get; set; }

        public int Y { get; set; }

        public int X { get; set; }

    }
}
