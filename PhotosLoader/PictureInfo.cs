using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using PhotoGUI.Configuration;
using PhotosLoader.Data;

namespace PhotosLoader
{
    public class PictureInfo
    {
        public FileInfo FileInf { get; set; }
        public DirectoryInfo DirInfo { get; set; }
        public int PicturesCount{get;set;}
        public int PictureSizeIndex{get;set;}
        public bool IsSimpleImage { get; set; }
        public bool IsGrayScale{get;set;}
        public bool IsSepia{get;set;}
        public bool IsWithBorder{get;set;}
        public bool IsRotated{get;set;}
        public bool IsPassport { get; set; }
        public PassportType PassportType { get; set; }
        public bool IsBook { get; set; }
        public AlbumDetails BookDetails { get; set; }
        public string BookSize { get; set; }
        public bool IsCalendar { get; set; }
        public CalendarDetails CalendarDetails { get; set; }
    }
}
