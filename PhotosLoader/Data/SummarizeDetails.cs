using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PhotosLoader.Data
{
    public class SummarizeDetails
    {
        public string PictureSize { get; set; }
        public string WithBorderCount { get; set; }
        public string WithoutBorderCount { get; set; }
        public Dictionary<String, Int32> ImagesCount { get; set; }
    }

    public class PassportDetails
    {
        public string Country { get; set; }
        public string Count { get; set; }
    }

    public class AlbumDetails
    {
        public string AlbumSize { get; set; }
        public string AlbumFolderPath { get; set; }
        public string BookName { get; set; }
        public string PagesCount { get; set; }
        public int AlbumsCount { get; set; }
        public bool IsWithBinder { get; set; }
    }

    public class CalendarDetails
    {
        public string CalendarSize { get; set; }
        public string CalendarFolderPath { get; set; }
        public string CalendarName { get; set; }
        public string PagesCount { get; set; }
        public int CalendarsCount { get; set; }
        public string YearName { get; set; }
        public string FirstImageFileName { get; set; }
    }

    
}
