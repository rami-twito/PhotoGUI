using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PhotoGUI.Helpers.Misc
{
    public enum ImagesListMode
    {
        UserPictures,
        Frames
    }

    public enum WindowMode
    {
        EditImage,
        AddBorder,
        ImageTuning,
        AddText,
        Passport
    }

    public enum TuningImage
    {
        BaseImage,
        Text,
        Auto
    }

    public enum VisibleTool
    {
        EditImage,
        TuningImage,
        BySender
    }

    public class FontSize
    {
        public int Size { get; set; }
    }
}
