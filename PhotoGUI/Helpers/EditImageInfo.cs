using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using IMG = System.Drawing;
using PhotoGUI.Configuration;
using System.IO;

namespace PhotoGUI.Helpers
{
    public class EditImageInfo
    {
        public IMG.Image ItemSelected { get; set; }
        public IMG.Bitmap LastBorder { get; set; }
        public MemoryStream ItemSelectedStream { get; set; }
        public bool IsSepia { get; set; }
        public bool IsGrayScale { get; set; }
        public bool IsWithBorder { get; set; }
        public bool IsWithText { get; set; }
        public bool IsRotated { get; set; }
        public bool Other { get; set; }
        public bool IsMove { get; set; }
        public bool IsPassport { get; set; }
        public PassportType PassportType { get; set; }
    }
}
