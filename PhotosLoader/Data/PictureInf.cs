using System;
using System.IO;
using System.Windows;
using System.Windows.Media.Imaging;
using System.ComponentModel;
using PhotoGUI.Configuration;


namespace PhotosLoader.Data
{
    public class PictureInf : DependencyObject 
    {

        public PictureInf() { }

        public PictureInf(bool loadImage) { LoadImage = loadImage; }
        //public PictureInf(FileInfo fi, int picturesCount, Size pictureSize, bool isGrayScale, bool isSepia, bool isWithBorder)
        //{

        //}
        
        /// <summary>
        /// return either : Distination File if exist , otherwise Source File
        /// </summary>
        public FileInfo FileInf
        {
            get { return DestFileInf != null ? DestFileInf : SrcFileInf; } 
        }

        public DirectoryInfo DirInfo { get; set; }
        private FileInfo _destFileInf;
        public FileInfo DestFileInf { get { return _destFileInf; } set { _destFileInf = value; if(LoadImage)setImageSource(); } }
        private FileInfo _srcFileInf;
        public FileInfo SrcFileInf { get { return _srcFileInf; } set { _srcFileInf = value; if (LoadImage)setImageSource(); } }

        //public Boolean IsPictureChoose { get; set; }

        //private BitmapImage _imageSource;
        //public BitmapImage ImageSource
        //{
        //    get
        //    {
        //        return _imageSource;
        //    }
        //}

        public bool LoadImage { get; set; }

        public void setImageSource()
        {
            try
            {
                ImageSource = PhotosLoader.FilesUtils.GetBitmapSourceFromUri(FileInf.FullName);
            }
            catch (Exception ex) { }
            
        }

        public void setImageSource(BitmapImage image)
        {
            ImageSource = image;
        }

        //public bool IsImageSourceNotNull()
        //{
            
        //    return !(ImageSource == null);
        //}




        public static readonly DependencyProperty IsSimpleImageProperty = DependencyProperty.Register("IsSimpleImage", typeof(bool), typeof(PictureInf), new PropertyMetadata(true));
        public static readonly DependencyProperty PicturesCountProperty = DependencyProperty.Register("PicturesCount", typeof(int), typeof(PictureInf), new PropertyMetadata(1));
        public static readonly DependencyProperty PictureSizeIndexProperty = DependencyProperty.Register("PictureSizeIndex", typeof(Int32), typeof(PictureInf));
        public static readonly DependencyProperty IsGrayScaleProperty = DependencyProperty.Register("IsGrayScale", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty IsSepiaProperty = DependencyProperty.Register("IsSepia", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty IsWithBorderProperty = DependencyProperty.Register("IsWithBorder", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty IsRotatedProperty = DependencyProperty.Register("IsRotated", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(BitmapImage), typeof(PictureInf), new PropertyMetadata(null));
        public static readonly DependencyProperty IsEditedProperty = DependencyProperty.Register("IsEdited", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty IsPassportProperty = DependencyProperty.Register("IsPassport", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty PassportTypeProperty = DependencyProperty.Register("PassportType", typeof(PassportType), typeof(PictureInf), new PropertyMetadata(null));
        public static readonly DependencyProperty IsBookProperty = DependencyProperty.Register("IsBook", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty IsCalendarProperty = DependencyProperty.Register("IsCalendar", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty BookDetailsProperty = DependencyProperty.Register("BookDetails", typeof(AlbumDetails), typeof(PictureInf), new PropertyMetadata(null));
        public static readonly DependencyProperty BookSizeProperty = DependencyProperty.Register("BookSize", typeof(string), typeof(PictureInf), new PropertyMetadata(null));
        public static readonly DependencyProperty CalendarDetailsProperty = DependencyProperty.Register("CalendarDetails", typeof(CalendarDetails), typeof(PictureInf), new PropertyMetadata(null));
        public static readonly DependencyProperty IsUsedImageProperty = DependencyProperty.Register("IsUsedImage", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        public static readonly DependencyProperty PictureHeightProperty = DependencyProperty.Register("PictureHeight", typeof(double), typeof(PictureInf), new PropertyMetadata((double)1000));
        public static readonly DependencyProperty PictureWidthProperty = DependencyProperty.Register("PictureWidth", typeof(double), typeof(PictureInf), new PropertyMetadata((double)1500));
        public int PicturesCount
        {
            get{return (int)GetValue(PicturesCountProperty); }
            set { SetValue(PicturesCountProperty, value); }
        }

        public int PictureSizeIndex
        {
            get { return (int)GetValue(PictureSizeIndexProperty); }
            set { SetValue(PictureSizeIndexProperty, value); }
        }

        public bool IsGrayScale
        {
            get { return (bool)GetValue(IsGrayScaleProperty); }
            set { SetValue(IsGrayScaleProperty, value); }
        }

        public bool IsSepia
        {
            get { return (bool)GetValue(IsSepiaProperty); }
            set { SetValue(IsSepiaProperty, value); }
        }

        public bool IsWithBorder
        {
            get { return (bool)GetValue(IsWithBorderProperty); }
            set { SetValue(IsWithBorderProperty, value); }
        }

        public bool IsRotated
        {
            get { return (bool)GetValue(IsRotatedProperty); }
            set { SetValue(IsRotatedProperty, value); }
        }

        public BitmapImage ImageSource
        {
            get { return (BitmapImage)GetValue(ImageSourceProperty); }
            set { SetValue(ImageSourceProperty, value); }
        }

        public bool IsEdited
        {
            get { return (bool)GetValue(IsEditedProperty); }
            set { SetValue(IsEditedProperty, value); }
        }

        public bool IsPassport
        {
            get { return (bool)GetValue(IsPassportProperty); }
            set { SetValue(IsPassportProperty, value); }
        }

        public PassportType PassportType
        {
            get { return (PassportType)GetValue(PassportTypeProperty); }
            set { SetValue(PassportTypeProperty, value); }
        }

        public bool IsBook
        {
            get { return (bool)GetValue(IsBookProperty); }
            set { SetValue(IsBookProperty, value); }
        }

        public string BookSize
        {
            get { return (string)GetValue(BookSizeProperty); }
            set { SetValue(BookSizeProperty, value); }
        }

        public AlbumDetails BookDetails
        {
            get { return (AlbumDetails)GetValue(BookDetailsProperty); }
            set { SetValue(BookDetailsProperty, value); }
        }

        public bool IsCalendar
        {
            get { return (bool)GetValue(IsCalendarProperty); }
            set { SetValue(IsCalendarProperty, value); }
        }

        public bool IsSimpleImage
        {
            get { return (bool)GetValue(IsSimpleImageProperty); }
            set { SetValue(IsSimpleImageProperty, value); }
        }
        

        public CalendarDetails CalendarDetails
        {
            get { return (CalendarDetails)GetValue(CalendarDetailsProperty); }
            set { SetValue(CalendarDetailsProperty, value); }
        }
        public bool IsUsedImage
        {
            get { return (bool)GetValue(IsUsedImageProperty); }
            set { SetValue(IsUsedImageProperty, value); }
        }
        public double PictureHeight
        {
            get { return (double)GetValue(PictureHeightProperty); }
            set { SetValue(PictureHeightProperty, value); }
        }
        public double PictureWidth
        {
            get { return (double)GetValue(PictureWidthProperty); }
            set { SetValue(PictureWidthProperty, value); }
        }
        
        
    }

    public class PictureInf1 : INotifyPropertyChanged
    {

        public PictureInf1() { }

        public PictureInf1(bool loadImage) { LoadImage = loadImage; }
        //public PictureInf(FileInfo fi, int picturesCount, Size pictureSize, bool isGrayScale, bool isSepia, bool isWithBorder)
        //{

        //}

        /// <summary>
        /// return either : Distination File if exist , otherwise Source File
        /// </summary>
        public FileInfo FileInf
        {
            get { return DestFileInf != null ? DestFileInf : SrcFileInf; }
        }

        public DirectoryInfo DirInfo { get; set; }
        private FileInfo _destFileInf;
        public FileInfo DestFileInf { get { return _destFileInf; } set { _destFileInf = value; if (LoadImage)setImageSource(); } }
        private FileInfo _srcFileInf;
        public FileInfo SrcFileInf { get { return _srcFileInf; } set { _srcFileInf = value; if (LoadImage)setImageSource(); } }

        //private BitmapImage _imageSource;
        //public BitmapImage ImageSource
        //{
        //    get
        //    {
        //        return _imageSource;
        //    }
        //}

        public bool LoadImage { get; set; }

        public void setImageSource()
        {
            try
            {
                ImageSource = PhotosLoader.FilesUtils.GetBitmapSourceFromUri(FileInf.FullName);
            }
            catch (Exception ex) { }
        }

        public void setImageSource(BitmapImage image)
        {
            ImageSource = image;
        }





        //public static readonly DependencyProperty PicturesCountProperty = DependencyProperty.Register("PicturesCount", typeof(int), typeof(PictureInf), new PropertyMetadata(1));
        //public static readonly DependencyProperty PictureSizeIndexProperty = DependencyProperty.Register("PictureSizeIndex", typeof(Int32), typeof(PictureInf));
        //public static readonly DependencyProperty IsGrayScaleProperty = DependencyProperty.Register("IsGrayScale", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        //public static readonly DependencyProperty IsSepiaProperty = DependencyProperty.Register("IsSepia", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        //public static readonly DependencyProperty IsWithBorderProperty = DependencyProperty.Register("IsWithBorder", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        //public static readonly DependencyProperty IsRotatedProperty = DependencyProperty.Register("IsRotated", typeof(bool), typeof(PictureInf), new PropertyMetadata(false));
        //public static readonly DependencyProperty ImageSourceProperty = DependencyProperty.Register("ImageSource", typeof(BitmapImage), typeof(PictureInf), new PropertyMetadata(null));


        public int PicturesCount
        {
            get { return PicturesCount; }
            set { PicturesCount = value;
            NotifyPropertyChanged("PicturesCount");
            }
        }

        public int PictureSizeIndex
        {
            get { return PictureSizeIndex; }
            set { PictureSizeIndex= value;
            NotifyPropertyChanged("PictureSizeIndex");
            }
        }

        public bool IsGrayScale
        {
            get { return IsGrayScale; }
            set { IsGrayScale= value;
            NotifyPropertyChanged("IsGrayScale");
            }
        }

        public bool IsSepia
        {
            get { return IsSepia; }
            set { IsSepia= value;
            NotifyPropertyChanged("IsSepia");
            }
        }

        public bool IsWithBorder
        {
            get { return IsWithBorder; }
            set { IsWithBorder= value;
            NotifyPropertyChanged("IsWithBorder");
            }
        }

        public bool IsRotated
        {
            get { return IsRotated; }
            set { IsRotated= value;
            NotifyPropertyChanged("IsRotated");
            }
        }

        public BitmapImage ImageSource
        {
            get { return ImageSource; }
            set { ImageSource= value;
            NotifyPropertyChanged("ImageSource");
            }
        }



        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged(String info)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}
