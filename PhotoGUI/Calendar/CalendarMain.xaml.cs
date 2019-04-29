using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Globalization;
using UIAdapter.Managers.BaseClasses;
using PhotoGUI.Helpers;
using PhotosLoader.Data;
using System.Collections.ObjectModel;
using IMG = System.Drawing;
using PhotoGUI.Helpers.Misc;
using PhotoGUI.Helpers.UserControls;
using PhotosLoader;
using UIAdapter.Managers;
using System.IO;
using PhotoGUI.Configuration;
using PhotoGUI.CustomControls;
using System.Windows.Threading;
using System.Windows.Media.Animation;

using System.Xml;
using System.Windows.Markup;
using PhotoGUI.Helpers.Interfaces;


namespace PhotoGUI.Calendar
{
    /// <summary>
    /// Interaction logic for CalendarMain.xaml
    /// </summary>
    public partial class CalendarMain : Window,ITextControl
    {
       
          #region Public Properties
        public event Action<Object, CalendarDetailsEventArgs> CalendarGenerateFinish;
        #endregion

        #region Internal Properties
        internal AdornerLayer AdornerLayer { get; set; }
        internal AdornerLayer TextAdornerLayer { get; set; }
        internal int Year { get; set; }
        internal FrameworkElement CurrentImage
        {
            get { return currentImage; }
            set
            {
                if (AdornerLayer != null)
                    AdornerLayer.Remove(sca);
                currentImage = value;
                if (currentImage == null) return;
                AdornerLayer = AdornerLayer.GetAdornerLayer(CurrentImage);
                sca = new SimpleSquareAdorner(CurrentImage);
                AdornerLayer.Add(sca);
                SetFrontOrBackButtonDisability();
                SetCurrentImagesButtons();
            }
        }
        internal string FramesFolder { get; private set; }
        #endregion

        #region Private Properties
        int FontSize;
        SimpleSquareAdorner sca;
        Point origin;
        Point start;
        FrameworkElement currentImage;
        int CellHeight;
        //public PictureInf CurrentPictureInf { get; set; }
        /// <summary>
        /// collection of pages
        /// </summary>
        private List<PageImageCalendar> PageImages { get; set; }
        private PicturesInfCollection FilesColls { get; set; }
        private DirectoryRecord CurrentDirectoryRecord { get; set; }
        private FilesActionManagerBase FilesActionManager { get; set; }
        /// <summary>
        /// hold collection of frames images
        /// </summary>
        private FilesActionManagerBase FramesFilesActionManager { get; set; }
        private FilesActionManagerBase BinderFramesFilesActionManager { get; set; }
        private FilesActionManagerBase ShapesFilesActionManager { get; set; }
        private ImagesListMode ImagesMode { get; set; }
        private string YearName { get; set; }
        /// <summary>
        /// set the original and the output book size desire
        /// </summary>
        private IMG.SizeF OriginalBookSizeInCM { get; set; }
        /// <summary>
        /// calculate the actual screen size and keep ratio
        /// </summary>
        private IMG.SizeF ActualBookSize { get; set; }
        //public string SourcePath { get; set; }
        //public PhotosLoader.FilesPages Pages { get; set; }
        private string BookName { get; set; }
        private string BookFolderPath { get; set; }
        private PageImageCalendar CurrentPageImage { get; set; }
        private ObservableCollection<DirectoryRecord> DirectoriesRecord { get; set; }
        /// <summary>
        /// save copy of Empty Page to use in new page
        /// </summary>
        private Grid EmptyPage { get; set; }
        ObservableCollection<PictureInf> currentTopListImages;
        private ObservableCollection<PictureInf> CurrentTopListImages
        {
            get
            {
                if (ImagesMode == ImagesListMode.Frames)
                {
                    if ( PageImages.IndexOf(CurrentPageImage) > 0 || !IsWithBinder)
                    currentTopListImages = FramesFilesActionManager.Pages.Files;
                    else
                        currentTopListImages = BinderFramesFilesActionManager.Pages.Files;
                }
                else if (ImagesMode == ImagesListMode.UserPictures)
                {
                    currentTopListImages = FilesActionManager.Pages.Files;
                }
                return currentTopListImages;
            }
        }
        private bool IsWithBinder { get; set; }


        #endregion


        #region Ctor
        /// <summary>
        /// ctor for MainCollages
        /// </summary>
        /// <param name="size">the size of book</param>
        /// <param name="FilesActionManager">the collection of customer pictures</param>
        public CalendarMain(int year, IMG.SizeF size, FilesActionManagerBase FilesActionManager)
        {
            InitializeComponent();
            OriginalBookSizeInCM = size;
            this.FilesActionManager = FilesActionManager;
            ContentRendered += new EventHandler(MainCollage_ContentRendered);
            ImagesMode = ImagesListMode.Frames;
            BookName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            Year = year;
            
            
            PageImages = new List<PageImageCalendar>();
            //PageImages.Add(CurrentPageImage);
            Popup.SetParent(AllPageGrid);
            FramesFolder = String.Format("{0}-{1}", size.Height.ToString(), size.Width.ToString());
            
        }

        #endregion
        
        
        
        public CalendarMain()
        {
            InitializeComponent();
        }



        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            //GetDemoImages();
            
            GetFrames();
            GetShapes();
            AllImageContainer.Width = OriginalBookSizeInCM.Width * 100;
            AllImageContainer.Height = OriginalBookSizeInCM.Height * 100;
            ActualBookSize = new IMG.SizeF((float)AllImageContainer.Width, (float)AllImageContainer.Height);
            
            EmptyPage = SerializeBookPage();
            CreateAllPages();
            CurrentPageImage = PageImages[0];
            CurrentPageImage.Page = AllImageContainer;

            
            //RenderMonth(1);

        }

        private void CreateAllPages()
        {
            HebrewCalendar calendar = new HebrewCalendar();
            CultureInfo cultureJewish = CultureInfo.CreateSpecificCulture("he-IL");
            cultureJewish.DateTimeFormat.Calendar = new HebrewCalendar();
            DateTime dtAnyDateHebrew;
            bool leapYaer = calendar.IsLeapYear(Year);
            int month = (leapYaer ? 13 : 12);
            for (int i = 1; i <= month;i++ )
            {
                dtAnyDateHebrew = new DateTime(Year, i, 1, new System.Globalization.HebrewCalendar());
                PageImageCalendar ic = new PageImageCalendar();
                string[] thisDay = GetHebrewJewishDateString(dtAnyDateHebrew);
                ic.MonthName = thisDay[1];
                ic.MonthNumber = i;
                
                PageImages.Add(ic);
            }

            dgPreviousPagesImages.ItemsSource = PageImages;
            
            
        }

        private void RenderMonth(int month)
        {
            HebrewCalendar calendar = new HebrewCalendar();
            CultureInfo cultureJewish = CultureInfo.CreateSpecificCulture("he-IL");
            cultureJewish.DateTimeFormat.Calendar = new HebrewCalendar();
            //int year = calendar.GetYear(DateTime.Now);
            DateTime dtAnyDateHebrew = new DateTime(Year, month, 1, new System.Globalization.HebrewCalendar());
            int row = 2;
            bool monthFinish = false;
            
            FontSize = (int)(CellHeight / 8);
            var daysSize = (int)(CellHeight / 5);
            txtSunday.FontSize = 45;
            txtMonday.FontSize = 45;
            txtTusday.FontSize = 45;
            txtWednesday.FontSize = 45;
            txtThursday.FontSize = 45;
            txtFriday.FontSize = 45;
            txtSaturday.FontSize = 45;
            string [] currentDate = GetHebrewJewishDateString(dtAnyDateHebrew);
            if(YearName == null)
                YearName = currentDate[2];
            txtMonthName1.Text = currentDate[1] + " - " + currentDate[2];
            bool georgNextMonthAppear = false;
            string georgMonthNames = dtAnyDateHebrew.ToString("Y"); 
            txtMonthName1.FontSize = FontSize + 60;
            txtMonthName2.FontSize = FontSize + 20;
            //FontSize = (int)(ActualBookSize.Height * 0.015);
            do
            {
                string[] thisDay = GetHebrewJewishDateString(dtAnyDateHebrew);
                hebDate.civilHebDay[] hebHoliday = hebDate.hebDate.getDaysByCivilRange(dtAnyDateHebrew, dtAnyDateHebrew);
                if (!georgNextMonthAppear && georgMonthNames != dtAnyDateHebrew.ToString("Y"))
                {
                    georgMonthNames += " - " + dtAnyDateHebrew.ToString("Y");
                    georgNextMonthAppear = true;
                }
                Border border = new Border();
                border.Margin = new Thickness(2);
                border.BorderBrush = Brushes.Black;
                border.CornerRadius = new CornerRadius(5);
                border.BorderThickness = new Thickness(1);
                Grid.SetColumn(border, (int)dtAnyDateHebrew.DayOfWeek);
                Grid.SetRow(border, row);

                DockPanel dockPanel = new DockPanel();
                dockPanel.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
                // dp.Width = 79;
                // dp.Height = 49;
                dockPanel.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
                dockPanel.VerticalAlignment = System.Windows.VerticalAlignment.Stretch;
                // Hebrew Date
                TextBlock textBox = new TextBlock();
                //tb.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
                textBox.Text = thisDay[0];
                textBox.FontSize = FontSize;
                textBox.VerticalAlignment = System.Windows.VerticalAlignment.Bottom;
                textBox.HorizontalAlignment = System.Windows.HorizontalAlignment.Left;
                DockPanel.SetDock(textBox, Dock.Left);
                dockPanel.Children.Add(textBox);
                // Geor Date
                textBox = new TextBlock();
                textBox.FontSize = FontSize;
                textBox.VerticalAlignment = System.Windows.VerticalAlignment.Bottom;
                textBox.HorizontalAlignment = System.Windows.HorizontalAlignment.Right;
                textBox.Margin = new Thickness(2, 0, 0, 0);
                textBox.Text = dtAnyDateHebrew.Day.ToString();
                DockPanel.SetDock(textBox, Dock.Right);
                dockPanel.Children.Add(textBox);

                border.Child = dockPanel;

                if (!String.IsNullOrEmpty(hebHoliday[0].HebHoliday))
                {
                    textBox = new TextBlock();
                    textBox.VerticalAlignment = System.Windows.VerticalAlignment.Top;
                    textBox.HorizontalAlignment = System.Windows.HorizontalAlignment.Center;
                    textBox.Margin = new Thickness(2, 0, 0, 0);
                    textBox.Text = hebHoliday[0].HebHoliday;
                    textBox.TextWrapping = TextWrapping.WrapWithOverflow;
                    textBox.FontSize = FontSize;
                    DockPanel.SetDock(textBox, Dock.Top);
                    dockPanel.Children.Add(textBox);
                }
                row = (((int)dtAnyDateHebrew.DayOfWeek) == 6 ? ++row : row);
                dtAnyDateHebrew = dtAnyDateHebrew.AddDays(1);
                if (GetHebrewJewishDateString(dtAnyDateHebrew)[1] != currentDate[1])
                    monthFinish = true;

                GrdCalendar.Children.Add(border);
            } while (!monthFinish);
            txtMonthName2.Text = georgMonthNames; 
        }

        public static string[] GetHebrewJewishDateString(DateTime anyDate)
        {
            string[] hebrewFormatedString = new string[3];
            // Create the hebrew culture to use hebrew (Jewish) calendar 
            CultureInfo jewishCulture = CultureInfo.CreateSpecificCulture("he-IL");
            jewishCulture.DateTimeFormat.Calendar = new HebrewCalendar();

            // Day of the week in the format " " 
            //hebrewFormatedString.Append(anyDate.ToString("dddd", jewishCulture) + " ");
            // Day of the month in the format "'" 
            hebrewFormatedString[0] = (anyDate.ToString("dd", jewishCulture) + " ");
            hebrewFormatedString[1] = (anyDate.ToString("MMM", jewishCulture) + " ");
            // Month and year in the format " " 
            hebrewFormatedString[2] = ("" + anyDate.ToString("yyy", jewishCulture));

            return hebrewFormatedString;
        }

        private int getInt(int a)
        {
            return Math.Abs((-6) + (a));
        }
    


       #region Events

        //private void Window_Loaded(object sender, RoutedEventArgs e)
        //{

        //    imageContainer.Width = OriginalBookSizeInCM.Width * 100;
        //    imageContainer.Height = OriginalBookSizeInCM.Height * 100;
        //    ActualBookSize = new IMG.SizeF((float)imageContainer.Width, (float)imageContainer.Height);
        //    EmptyPage = SerializeBookPage();

        //    if (IsWithBinder)
        //    {
        //        imageContainer.Width += 80; // 2 cm
        //        imageContainer.Height += 80; // 2 cm
        //    }
        //    //increase size for binder
            
        //    SetAdornerText();

            
        //    GetFrames();

        //    if (IsWithBinder)
        //        GetBinderFrames();

        //    //GetDemoImages();
        //    GetShapes();
        //}
        //void SetContainerSize(

        void MainCollage_ContentRendered(object sender, EventArgs e)
        {
            CellHeight = (int)GrdCalendar.RowDefinitions[2].ActualHeight;
            RenderMonth(1);
            SetTopListOfImages();
            //dgElementImages.Tag = VisibleInfoFiller.GetListBoxVisibleInfo(dgElementImages);
            //dgImages.Tag = VisibleInfoFiller.GetListBoxVisibleInfo(dgImages);
            //dgPreviousPagesImages.Tag = VisibleInfoFiller.GetListBoxVisibleInfo(dgPreviousPagesImages);
        }
        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
            //btnPrevious.IsEnabled = false;
            loadPageImages(dgImages, svListWrap, SweepDirection.Counterclockwise);
            animScrollViewer(svListWrap, SweepDirection.Counterclockwise);
        }

        private void btnNext_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgImages, svListWrap, SweepDirection.Clockwise);
            animScrollViewer(svListWrap, SweepDirection.Clockwise);
         }

        private void ListBoxItem_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ListBoxItem lbi = sender as ListBoxItem;
            if (lbi == null) return;
            PictureInf pi = lbi.DataContext as PictureInf;

            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<PictureInf>(AsyncAddImageToCanvas), pi);
            op.Wait();
            Popup.Hide();

        }

        List<FrameworkElement> GetAllGragableImages()
        {
            var images = AllImageContainer.Children.OfType<FrameworkElement>().Where(i => i.Tag as string != "frame" && i.GetType() != typeof(Grid) );
            List<FrameworkElement> imagesList = images.ToList();
            imagesList.Reverse();
            images = imageContainer.Children.OfType<FrameworkElement>().Where(i => i.Tag as string != "frame" && i.GetType() != typeof(Grid));
            images = images.Reverse();
            imagesList.AddRange(images);
            return imagesList;
        }

        List<FrameworkElement> GetImageContainerGragableImages()
        {
            var images = imageContainer.Children.OfType<FrameworkElement>().Where(i => i.Tag as string != "frame" && i.GetType() != typeof(Grid));
            images = images.Reverse();
            return images.ToList();
        }

        void newImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            //if (AdornerLayer != null)
            //    AdornerLayer.Remove(sca);
            if (e == null) return;
            // Point p = e.GetPosition(imageContainer);
            //IInputElement ie = imageContainer.InputHitTest(p);
            var images = GetAllGragableImages();          
                bool isFound = false;
            foreach (FrameworkElement i in images)
            {
                Point pp = e.GetPosition(i);
                if (i.InputHitTest(pp) != null)
                {
                    CurrentImage = i;
                    isFound = true;
                    break;
                }

            }
            if (!isFound) return;
            //CurrentImage = sender as Image;
            //AdornerLayer = AdornerLayer.GetAdornerLayer(CurrentImage);
            //sca = new SimpleCircleAdorner(CurrentImage);
            //AdornerLayer.Add(sca);
            //ImageTuning.cbDropShadow.IsChecked = (CurrentImage.BitmapEffect != null);
            //if (imageContainer.Children.IndexOf(CurrentImage) == imageContainer.Children.Count)
            //    ImageTuning.imgBringFront.IsEnabled = false;
            //else
            //    ImageTuning.imgBringFront.IsEnabled = true;

            if (e != null && e.LeftButton == MouseButtonState.Pressed)
            {

                var tt = (TranslateTransform)((TransformGroup)CurrentImage.RenderTransform).Children.First(tr => tr is TranslateTransform);
                start = e.GetPosition(imageContainer);
                origin = new Point(tt.X, tt.Y);
                CurrentImage.CaptureMouse();
            }



        }

        private void btnSetTopListSourceToFrames_Click(object sender, RoutedEventArgs e)
        {
            //Image border = new Image();
            //border.Height = imageContainer.Height;
            //border.Width = imageContainer.Width;
            //border.Source = PhotosLoader.FilesUtils.setImageSource(Environment.CurrentDirectory + "\\Borders\\Collages\\Frames");
            //imageContainer.Children.Add(border);
            ImagesMode = ImagesListMode.Frames;
            dgImages.ItemsSource = CurrentTopListImages;

        }

        private void image_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (CurrentImage == null) return;
            CurrentImage.ReleaseMouseCapture();
        }

        private void image_MouseMove(object sender, MouseEventArgs e)
        {
            if (CurrentImage == null) return;
            if (!CurrentImage.IsMouseCaptured) return;

            if (e.LeftButton != MouseButtonState.Pressed) return;

            TranslateTransform trans = (CurrentImage.RenderTransform as TransformGroup).Children[3] as TranslateTransform;
            Vector v = start - e.GetPosition(imageContainer);
            trans.X = origin.X - v.X;
            trans.Y = origin.Y - v.Y;
            AdornerLayer.Update();
        }

        private void image_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            Image currentClickedImage = sender as Image;
            if (currentClickedImage == null) return;
            CurrentImage = currentClickedImage;
            CurrentImage.CaptureMouse();
            var tt = (TranslateTransform)((TransformGroup)CurrentImage.RenderTransform).Children.First(tr => tr is TranslateTransform);
            start = e.GetPosition(null);
            origin = new Point(tt.X, tt.Y);
        }

        private void image_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            //TransformGroup transformGroup = (TransformGroup)image.RenderTransform;
            //ScaleTransform transform = (ScaleTransform)transformGroup.Children[0];

            //double zoom = e.Delta > 0 ? .2 : -.2;
            //transform.ScaleX += zoom;
            //transform.ScaleY += zoom;
        }

        private void btnSetTopListSourceToPictures_Click(object sender, RoutedEventArgs e)
        {
            if (!imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame"))
                return;
            ImagesMode = ImagesListMode.UserPictures;
            SetTopListOfImages();

        }

        private void btnElementPrevious_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgElementImages, svElementListWrap, SweepDirection.Clockwise);
            animScrollViewer(svElementListWrap, SweepDirection.Clockwise);
            
        }

        private void btnElementNext_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgElementImages, svElementListWrap, SweepDirection.Counterclockwise);
            animScrollViewer(svElementListWrap, SweepDirection.Counterclockwise);
            
        }

        private void btnPreviousPagesNext_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgPreviousPagesImages, svPreviousPagesListWrap, SweepDirection.Counterclockwise);
            animScrollViewer(svPreviousPagesListWrap, SweepDirection.Counterclockwise);
            
        }

        private void btnPreviousPagesPrevious_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgPreviousPagesImages, svPreviousPagesListWrap, SweepDirection.Clockwise);
            animScrollViewer(svPreviousPagesListWrap, SweepDirection.Clockwise);
            
        }

        private void btnNewPage_Click(object sender, RoutedEventArgs e)
        {
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action(AsyncNewPageCreate), null);
            op.Wait();
            Popup.Hide();
        }

        private void ListBoxItemPreviousPages_MouseUp(object sender, MouseButtonEventArgs e)
        {
            ListBoxItem lbi = sender as ListBoxItem;
            
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<PageImageCalendar>(AsyncSetPreviousPage), lbi.DataContext as PageImageCalendar);
            op.Wait();
            Popup.Hide();
        }

        private void btnFinish_Click(object sender, RoutedEventArgs e)
        {
            //RemoveTextAdorner();
            if (!IsValidatePagesOnFinish())
            {

                PopUpResults popupResult = Popup.ShowHandlerDialog("בעמוד אחד או יותר לא נמצאו תמונות האם ברצונך לסיים את האלבום בכל זאת ?", PopUpMode.YesNo, PopUpMessageMode.Question);
                if (popupResult != PopUpResults.Yes)
                {
                    Popup.Hide();
                    //SetAdornerText();
                    return;
                }
            }
            else
            {
                PopUpResults popupResult = Popup.ShowHandlerDialog("האם ברצונך לסיים את האלבום ?", PopUpMode.YesNo, PopUpMessageMode.Question);
                if (popupResult != PopUpResults.Yes)
                {
                    Popup.Hide();
                    //SetAdornerText();
                    return;
                }

            }
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action(AsyncAlbumFinish), null);
            op.Wait();
            Popup.Hide();
            var count = PageImages.Count(p => p.Page != null && p.BookImage != null);
            var firstPage = PageImages.First(p => p.Page != null && p.BookImage != null);
            var index = PageImages.IndexOf(firstPage);
            var firstImageFileName = String.Format("page_{0}.jpg", index);
            if (CalendarGenerateFinish != null)
                CalendarGenerateFinish(this, new CalendarDetailsEventArgs(new CalendarDetails() { CalendarFolderPath = BookFolderPath, 
                    CalendarName = BookName, 
                    CalendarSize = OriginalBookSizeInCM.Height.ToString() + "*" + OriginalBookSizeInCM.Width.ToString(), 
                    PagesCount = count.ToString(),
                    FirstImageFileName = firstImageFileName,
                    YearName=YearName
                
                }));
            foreach (PictureInf pi in FilesActionManager.Pages.Files)
                pi.IsUsedImage = false;
            this.Close();
        }

        private void btnRemovePage_Click(object sender, RoutedEventArgs e)
        {
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action(AsyncRemovePage), null);
            op.Wait();
            Popup.Hide();
            /*
            if (CurrentPageImage == null) return;
            PageImages.Remove(CurrentPageImage);
            if (PageImages.Count > 0)
                CurrentPageImage = PageImages[PageImages.Count-1];
            else
            {
                CurrentPageImage = new PageImage();
                CurrentPageImage.Page = SerializeBookPage(EmptyPage);
                PageImages.Add(CurrentPageImage);
                ImagesMode = ImagesListMode.Frames;
                SetTopListOfImages();
            }
            SetCurrentPageUI();
            dgPreviousPagesImages.ItemsSource = null;
            dgPreviousPagesImages.ItemsSource = PageImages;
             */
        }



        #endregion

  private void GetDemoImages()
        {
            string SourcePath = @"c:\destinationPhotos";
            FilesColls = new PicturesInfCollection();
            FilesPages Pages = new FilesPages();
            DirectoriesRecord = new ObservableCollection<DirectoryRecord>{
                    new DirectoryRecord {
                    DirInfo = new DirectoryInfo(SourcePath)
                    }
                };
            // as default point to first folder
            CurrentDirectoryRecord = DirectoriesRecord[0];
            // set itemsource to folders control
            FilesGetNormal filesFunc = new FilesGetNormal(CurrentDirectoryRecord.DirInfo.FullName, (SearchOption.AllDirectories), ConfigurationManager.ImageExtensions.Split(','));//FilesFunc filesFunc = new FilesFunc(currentDirectoryRecord.DirInfo.FullName, !cbIsShowFolders.IsChecked.Value);
            // create PictureInf collection 
            ObservableCollection<PictureInf> files = FilesUtils.ImagesFilter(filesFunc.AllFiles, 0); // ConfigurationManager.AppSettings["ImageExtensions"].Split(','));
            // add the result to main collection
            FilesColls.DirAndFiles.Add(new PicturesInf() { Dirctory = CurrentDirectoryRecord, Files = files });
            Pages.Files = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = files, FromIndex = 0, Pages = Pages });
            FilesActionManager = new FilesActionManager();
            FilesActionManager.Pages = Pages;
            //dgImages.ItemsSource = FilesActionManager.Pages.Files;
        }

        private void GetFrames()
        {
            string SourcePath = String.Format("{0}\\Calendar\\Frames\\{1}", Environment.CurrentDirectory, FramesFolder);
            FilesColls = new PicturesInfCollection();
            FilesPages Pages = new FilesPages();
            DirectoriesRecord = new ObservableCollection<DirectoryRecord>{
                    new DirectoryRecord {
                    DirInfo = new DirectoryInfo(SourcePath)
                    }
                };
            // as default point to first folder
            CurrentDirectoryRecord = DirectoriesRecord[0];
            // set itemsource to folders control
            FilesGetNormal filesFunc = new FilesGetNormal(CurrentDirectoryRecord.DirInfo.FullName, (SearchOption.AllDirectories), ConfigurationManager.ImageExtensions.Split(','));//FilesFunc filesFunc = new FilesFunc(currentDirectoryRecord.DirInfo.FullName, !cbIsShowFolders.IsChecked.Value);
            // create PictureInf collection 
            ObservableCollection<PictureInf> files = FilesUtils.ImagesFilter(filesFunc.AllFiles, 0); // ConfigurationManager.AppSettings["ImageExtensions"].Split(','));
            // add the result to main collection
            FilesColls.DirAndFiles.Add(new PicturesInf() { Dirctory = CurrentDirectoryRecord, Files = files });
            Pages.Files = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = files, FromIndex = 0, Pages = Pages });
            FramesFilesActionManager = new FilesActionManager();
            FramesFilesActionManager.Pages = Pages;
            //dgImages.ItemsSource = FramesFilesActionManager.Pages.Files;
        }

        //private void GetBinderFrames()
        //{
        //    string SourcePath = String.Format("{0}\\Borders\\Collages\\BinderFrames\\{1}", Environment.CurrentDirectory, FramesFolder);
        //    FilesColls = new PicturesInfCollection();
        //    FilesPages Pages = new FilesPages();
        //    DirectoriesRecord = new ObservableCollection<DirectoryRecord>{
        //            new DirectoryRecord {
        //            DirInfo = new DirectoryInfo(SourcePath)
        //            }
        //        };
        //    // as default point to first folder
        //    CurrentDirectoryRecord = DirectoriesRecord[0];
        //    // set itemsource to folders control
        //    FilesFunc filesFunc = new FilesFunc(CurrentDirectoryRecord.DirInfo.FullName, (SearchOption.AllDirectories), ConfigurationManager.ImageExtensions.Split(','));//FilesFunc filesFunc = new FilesFunc(currentDirectoryRecord.DirInfo.FullName, !cbIsShowFolders.IsChecked.Value);
        //    // create PictureInf collection 
        //    ObservableCollection<PictureInf> files = FilesUtils.ImagesFilter(filesFunc.AllFiles, 0); // ConfigurationManager.AppSettings["ImageExtensions"].Split(','));
        //    // add the result to main collection
        //    FilesColls.DirAndFiles.Add(new PicturesInf() { Dirctory = CurrentDirectoryRecord, Files = files });
        //    Pages.Files = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
        //    new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = files, FromIndex = 0 });
        //    BinderFramesFilesActionManager = new FilesActionManager();
        //    BinderFramesFilesActionManager.Pages = Pages;
        //    //dgImages.ItemsSource = FramesFilesActionManager.Pages.Files;
        //}

        private void GetShapes()
        {
            string SourcePath = Environment.CurrentDirectory + "\\Borders\\Collages\\Shapes";
            FilesColls = new PicturesInfCollection();
            FilesPages Pages = new FilesPages();
            ObservableCollection<DirectoryRecord> DirectoriesRecord = new ObservableCollection<DirectoryRecord>{
                    new DirectoryRecord {
                    DirInfo = new DirectoryInfo(SourcePath)
                    }
                };
            // as default point to first folder
            DirectoryRecord CurrentDirectoryRecord = DirectoriesRecord[0];
            // set itemsource to folders control
            FilesGetNormal filesFunc = new FilesGetNormal(CurrentDirectoryRecord.DirInfo.FullName, (SearchOption.AllDirectories), ConfigurationManager.ImageExtensions.Split(','));//FilesFunc filesFunc = new FilesFunc(currentDirectoryRecord.DirInfo.FullName, !cbIsShowFolders.IsChecked.Value);
            // create PictureInf collection 
            ObservableCollection<PictureInf> files = FilesUtils.ImagesFilter(filesFunc.AllFiles, 0); // ConfigurationManager.AppSettings["ImageExtensions"].Split(','));
            // add the result to main collection
            FilesColls.DirAndFiles.Add(new PicturesInf() { Dirctory = CurrentDirectoryRecord, Files = files });
            Pages.Files = FilesColls[CurrentDirectoryRecord.DirInfo.FullName].Files;
            new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = files, FromIndex = 0, Pages = Pages });
            ShapesFilesActionManager = new FilesActionManager();
            ShapesFilesActionManager.Pages = Pages;
            dgElementImages.ItemsSource = ShapesFilesActionManager.Pages.Files;
        }




        void SetTopListOfImages()
        {
            imageContainer.Width = imageContainer.ActualWidth;
            imageContainer.Height = imageContainer.ActualHeight;
            svListWrap.ScrollToHome();
            if (dgImages.Tag != null)
            {
                ListBoxVisibleInfo visibleInfo = dgImages.Tag as ListBoxVisibleInfo;
                visibleInfo.FirstVisibleItem = 0;
            }
            //new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = CurrentListImages.ToObservableCollection(), FromIndex = 0 });
            //loadPageImages(dgImages, svListWrap, SweepDirection.Clockwise);
            dgImages.ItemsSource = CurrentTopListImages;
            loadPageImages(dgImages, svListWrap, SweepDirection.Clockwise);
        }



        //private object GetFirstViewerItem(ListBox listBox)
        //{
        //    VirtualizingStackPanel panel = FindVisualChild<VirtualizingStackPanel>(listBox);
        //    if (listBox.Items.Count > 0 && panel != null)
        //    {
        //        int offset =
        //          (panel.Orientation == Orientation.Horizontal) ? (int)panel.HorizontalOffset : (int)panel.VerticalOffset;
        //        return listBox.Items[offset];
        //    }
        //    return null;
        //}

        

        private static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);

                if (child is T)
                {
                    return (T)child;
                }
                else
                {
                    child = FindVisualChild<T>(child);
                    if (child != null)
                    {
                        return (T)child;
                    }
                }
            }
            return null;
        }



        //public bool IsItemVisible(ScrollViewerAnim scroll,ListBox lb, int Index)
        //{

          

        //    ListBoxItem lbi = lb.ItemContainerGenerator.ContainerFromIndex(Index) as ListBoxItem;

            
            
        //    //StackPanel vsp = VisualTreeHelper.GetParent(lbi) as StackPanel;
        //    return IsUserVisible(lbi, scroll);
        //   // int FirstVisibleItem = (int)vsp.VerticalOffset;

        //    //int VisibleItemCount = (int)vsp.ViewportHeight;

        //    //if (Index >= FirstVisibleItem && Index <= FirstVisibleItem + VisibleItemCount)

        //     //   return true;

        //   // return false;

        //}

      
        private void loadPageImages(ListBox listBox, ScrollViewerAnim sva,SweepDirection direction)
        {
            //double offset = sva.VerticalOffset + sva.ViewportHeight;
            //int? index = null;
            //int all = 0;
            //for (int i = 0; i < listBox.Items.Count; i++)
            //{
            //    if (IsItemVisible(sva,listBox, i))
            //    {
            //        if (index == null)
            //            index = i;
                    
            //        all++;
            //    }
            //}
            if(listBox.Tag ==null)
                listBox.Tag = VisibleInfoFiller.GetListBoxVisibleInfo(listBox,sva);
            ListBoxVisibleInfo visibleInfo = listBox.Tag as ListBoxVisibleInfo;

            if (direction == SweepDirection.Clockwise && visibleInfo.FirstVisibleItem + visibleInfo.VisibleItemsCount >= listBox.Items.Count)
                return;
            
            int imagesVisibleStart;
            if (direction == SweepDirection.Counterclockwise)
                imagesVisibleStart = VisibleInfoFiller.GetFirstFutureVisibleItem(listBox, sva, (int)sva.ViewportHeight, AxisOffset.Y);
            else
                imagesVisibleStart = VisibleInfoFiller.GetFirstFutureVisibleItem(listBox, sva, -(int)sva.ViewportHeight, AxisOffset.Y);

              
            //int imagesVisibleStart;
            //if (direction == SweepDirection.Counterclockwise)
            //    imagesVisibleStart = ((visibleInfo.FirstVisibleItem - visibleInfo.VisibleItemsCount)>0?(visibleInfo.FirstVisibleItem - visibleInfo.VisibleItemsCount):0);
            //else
            //    imagesVisibleStart = ((visibleInfo.FirstVisibleItem + visibleInfo.VisibleItemsCount)<listBox.Items.Count?(visibleInfo.FirstVisibleItem + visibleInfo.VisibleItemsCount):listBox.Items.Count-visibleInfo.VisibleItemsCount);

            visibleInfo.FirstVisibleItem = imagesVisibleStart;
            
            //int imagesVisibleEnd = (int)sva.ViewportHeight / picSize;
            //if (direction == SweepDirection.Counterclockwise)
            //    imagesVisibleStart = (imagesVisibleStart - (imagesVisibleEnd+1));
            //if (imagesVisibleStart - (imagesVisibleEnd + 1) < imagesVisibleEnd)
            //    imagesVisibleStart = 0;
            var files = listBox.ItemsSource as ObservableCollection<PictureInf>;
            if (files != null)
            {
                var visibleImages = files.Skip(imagesVisibleStart).Take(visibleInfo.VisibleItemsCount);
                new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = visibleImages.ToObservableCollection(), FromIndex = 0, AllFiles = files, PageSize=visibleInfo.VisibleItemsCount });
            }

        }

       

        private void AsyncAddImageToCanvas(PictureInf pi)
        {
            Image newImage = new Image();
            if (ImagesMode == ImagesListMode.UserPictures)
            {
                
                //int shapesCount = imageContainer.Children.OfType<Image>().Count(i => i.Tag as string == "shape");
                if(!imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame"))
                    return;
                
                newImage.Height = imageContainer.ActualHeight / 3;
                newImage.Width = imageContainer.ActualWidth / 3;
                TransformGroup tg = new TransformGroup();
                tg.Children.Add(new ScaleTransform());
                tg.Children.Add(new SkewTransform(0.0, 0.0));

                tg.Children.Add(new RotateTransform());
                tg.Children.Add(new TranslateTransform(0.0, 0.0));
                newImage.RenderTransform = tg;
                newImage.RenderTransformOrigin = new Point(0.5, 0.5);
                //newImage.PreviewMouseLeftButtonDown += image_MouseLeftButtonDown;
                newImage.MouseLeftButtonUp += image_MouseLeftButtonUp;
                newImage.MouseMove += image_MouseMove;
                //newImage.IsMouseCapturedChanged += new DependencyPropertyChangedEventHandler(newImage_IsMouseCapturedChanged);
                newImage.Tag = "picture";
                RenderOptions.SetBitmapScalingMode(newImage, BitmapScalingMode.Fant);
                newImage.PreviewMouseDown += newImage_MouseDown;
                newImage.Source = PhotosLoader.FilesUtils.setImageSource((pi.SrcFileInf != null?pi.SrcFileInf.FullName:pi.DestFileInf.FullName));

                Image border = null;
                //int shapesCount = imageContainer.Children.OfType<Image>().Count(i => i.Tag as string == "shape");
                border = imageContainer.Children.OfType<Image>().FirstOrDefault(i => i.Tag as string == "frame");
                int indexOfFrame = imageContainer.Children.IndexOf(border);
                //if(indexOfFrame==0)
                    imageContainer.Children.Insert(indexOfFrame, newImage);
               // else
               //     imageContainer.Children.Insert(indexOfFrame-1, newImage);
                CurrentImage = newImage;
                newImage_MouseDown(newImage, null);
                pi.IsUsedImage = true;
                newImage.SetValue(PictureInfAttach.PictureInfAttachProperty, pi); 
            }
            else if (ImagesMode == ImagesListMode.Frames)
            {
                Image border = null;
                int? borderIndex = null;
                border = imageContainer.Children.OfType<Image>().FirstOrDefault(i => i.Tag as string == "frame");
                if (border != null) // frame already exist
                {
                    borderIndex = imageContainer.Children.IndexOf(border);
                    imageContainer.Children.Remove(border);
                }
                border = new Image();



                TransformGroup tg = new TransformGroup();
                tg.Children.Add(new ScaleTransform());
                tg.Children.Add(new SkewTransform(0.0, 0.0));

                tg.Children.Add(new RotateTransform());
                tg.Children.Add(new TranslateTransform(0.0, 0.0));
                border.RenderTransform = tg;
                border.RenderTransformOrigin = new Point(0.5, 0.5);
                //newImage.PreviewMouseLeftButtonDown += image_MouseLeftButtonDown;
                border.MouseLeftButtonUp += image_MouseLeftButtonUp;
                border.MouseMove += image_MouseMove;
                //border.IsMouseCapturedChanged += new DependencyPropertyChangedEventHandler(newImage_IsMouseCapturedChanged);
                border.PreviewMouseDown += newImage_MouseDown;


                border.Stretch = Stretch.Fill;
                border.Tag = "frame";
                border.Height = imageContainer.Height;
                border.Width = imageContainer.Width;
                border.Source = PhotosLoader.FilesUtils.setImageSource(pi.SrcFileInf.FullName);
                if (borderIndex == null)
                    imageContainer.Children.Add(border);
                else
                    imageContainer.Children.Insert(borderIndex.Value, border);
                btnSetTopListSourceToPictures.IsEnabled = true;
               

                //AdornerLayer al = AdornerLayer.GetAdornerLayer(border);
                //MiddleLineAdorner mla = new MiddleLineAdorner(border);
                //al.Add(mla);
                //RemoveTextAdorner();
                btnSetTopListSourceToPictures.IsEnabled = true;
            }
            SetCurrentImagesButtons();
            SetFrontOrBackButtonDisability();
        }

        public void SetCurrentImagesButtons()
        {
            var images = GetAllGragableImages(); //imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            int currentIndex = images.IndexOf(CurrentImage);
            ImageTuning.btnPictureSelectLeft.IsEnabled = (images.Count() > 0 && (currentIndex + 1) < images.Count());
            ImageTuning.btnPictureSelectRight.IsEnabled = (images.Count() > 0 && (currentIndex > 0));
        }

        public void RemoveImage()
        {
            if (CurrentImage == null) return;
            PictureInf pi = CurrentImage.GetValue(PictureInfAttach.PictureInfAttachProperty) as PictureInf;
            var images = GetAllGragableImages(); //imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            //int currentIndex = images.IndexOf(CurrentImage);
            if(AllImageContainer.Children.Contains(CurrentImage))
                AllImageContainer.Children.Remove(CurrentImage);
            else
                imageContainer.Children.Remove(CurrentImage);
            images = GetAllGragableImages();// imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            if (images.Count() == 0) CurrentImage = null;
            else
                CurrentImage = images.Last();
            if (pi != null)
            {
                if (GetIfExist(pi, false) == null)
                    pi.IsUsedImage = false;
            }
        }

        

        /// <summary>
        /// get PictureInf if image with related PictureInf exist in any page
        /// </summary>
        /// <param name="Pages"></param>
        /// <param name="pi">PictureInf to check if exist</param>
        /// <returns></returns>
        private PictureInf GetIfExist(PictureInf pi,bool skipCurrentPage)
        {
            foreach (PageImageCalendar p in PageImages)
            {
                if (p.Page == null) continue;
                Grid g = p.Page.Children[0] as Grid;
                if (g == null) continue;
                if (skipCurrentPage && p.Page == AllImageContainer) continue;
                if (g.Children.OfType<Image>().Count() > 0)
                {
                   if (g.Children.OfType<Image>().Any(i => i.GetValue(PictureInfAttach.PictureInfAttachProperty) == pi))
                            return pi;
                }
            }
            return null;
        }







        private void animScrollViewer(ScrollViewerAnim sva, SweepDirection direction)
        {
            DoubleAnimation verticalAnimation = new DoubleAnimation();
            verticalAnimation.From = sva.VerticalOffset;
            double value = (direction == SweepDirection.Clockwise ? sva.VerticalOffset + (sva.ViewportHeight - 100) : sva.VerticalOffset - (sva.ViewportHeight - 100));
            verticalAnimation.To = value;
            verticalAnimation.AccelerationRatio = 0.0;
            verticalAnimation.DecelerationRatio = 0.5;
            verticalAnimation.Duration = new Duration(TimeSpan.FromMilliseconds(2000));
            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(verticalAnimation);
            Storyboard.SetTarget(verticalAnimation, sva);
            //storyboard.Completed += new EventHandler(storyboard_Completed);
            Storyboard.SetTargetProperty(verticalAnimation, new PropertyPath(ScrollViewerAnim.SetableVerticalOffsetProperty));
            storyboard.Completed += ScrollViewerStoryboard_Completed;
            storyboard.Begin();
        }

        void ScrollViewerStoryboard_Completed(object sender, EventArgs e)
        {
            
        }




        public void SetCurrentImage(ExpandDirection direction)
        {

            var images = GetAllGragableImages();//imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            int currentImageIndex = images.IndexOf(CurrentImage);
            if (direction == ExpandDirection.Right)
            {
                if (currentImageIndex == 0) return;
                FrameworkElement img = images.ElementAt(currentImageIndex - 1);
                CurrentImage = img;

            }
            else if (direction == ExpandDirection.Left)
            {
                if (currentImageIndex + 1 >= images.Count()) return;
                FrameworkElement img = images.ElementAt(currentImageIndex + 1);
                CurrentImage = img;

            }

            SetCurrentImagesButtons();
            SetFrontOrBackButtonDisability();

            //if (direction == ExpandDirection.Right)
            //{
            //   if(currentImageIndex==0) return;
            //    Image img = imageContainer.Children[currentImageIndex - 1] as Image;
            //    if (img != null && img.Tag as string == "frame" && currentImageIndex != 0)
            //    {
            //        currentImageIndex--;
            //        img = imageContainer.Children[currentImageIndex - 1] as Image;
            //    }
            //   if (img != null && img.Tag as string != "frame")
            //   {
            //       CurrentImage = img;
            //   }
            //}
            //else if (direction == ExpandDirection.Left)
            //{
            //    if (currentImageIndex+1 == imageContainer.Children.Count) return;
            //    Image img = imageContainer.Children[currentImageIndex + 1] as Image;
            //    if (img != null && img.Tag as string == "frame" && currentImageIndex != imageContainer.Children.Count)
            //    {
            //        currentImageIndex++;
            //        img = imageContainer.Children[currentImageIndex + 1] as Image;
            //    }
            //    if (img != null && img.Tag as string != "frame")
            //    {
            //        CurrentImage = img;
            //    }
            // }
        }



        void AsyncNewPageCreate()
        {
            if (imageContainer.Children.OfType<Image>().Count(i => i.Source != null) <= 0)
            {
                //RemoveTextAdorner();
                Popup.ShowHandlerDialog("אין אפשרות להוסיף עמוד כעת");
                //SetAdornerText();
                return;
            }
            if (PageImages == null)
                PageImages = new List<PageImageCalendar>();

            IMG.Bitmap imgs = GetJpgImage(AllImageContainer, 1, 100);
            PageImageCalendar bp;
            if (!PageImages.Contains(CurrentPageImage))
            {
                bp = new PageImageCalendar() { Page = SerializeBookPage(), CurrentImage = currentImage };
                PageImages.Add(bp);
            }
            else
            {
                bp = CurrentPageImage;
                bp.CurrentImage = CurrentImage;
            }
            dgPreviousPagesImages.ItemsSource = null;
            dgPreviousPagesImages.ItemsSource = PageImages;

            int index = PageImages.IndexOf(bp);
            string entirePagePath = CreateUpdatePageImage(imgs, index.ToString());
            MemoryStream image = FilesUtils.GetImageMemory(entirePagePath);
            bp.BookImage = FilesUtils.setImageSource(image);

            ImagesMode = ImagesListMode.Frames;
           

            CurrentPageImage = new PageImageCalendar();
            CurrentPageImage.Page = SerializeBookPage(EmptyPage);
            PageImages.Add(CurrentPageImage);
            SetCurrentPageUI();
            dgImages.ItemsSource = CurrentTopListImages;
            //imageContainerWrapper.Children.Clear();
            //imageContainer = CurrentPageImage.Page;
            //PageImages.Add(CurrentPageImage);
            //imageContainerWrapper.Children.Add(imageContainer);

            btnSetTopListSourceToPictures.IsEnabled = false;
           


            SetCurrentImagesButtons();
            //SetAdornerText();
            btnFinish.IsEnabled = PageImages.Count >= 1;

        }

        internal void AsyncBringFrontOrBack(bool isFront)
        {
            int factor = (isFront ? 1 : -1);

            //var images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            //int currentImageIndex = images.IndexOf(CurrentImage);
            //if (isFront && CurrentImage.Tag.ToString() == "picture" && images.ElementAt(currentImageIndex+1).Tag.ToString() == "frame")
            //{
            //    return;
            //}
            //imageContainer.Children.Remove(CurrentImage);
            //imageContainer.Children.Insert(imageContainer.Children.IndexOf(images currentImageIndex + factor, CurrentImage);
            Grid imagesGrid=null;
             bool isPicture = CurrentImage.Tag.ToString() == "picture";
             if (isPicture)
                 imagesGrid = imageContainer;
             else
                 imagesGrid = AllImageContainer;

             int currentImageIndex = imagesGrid.Children.IndexOf(CurrentImage);
             imagesGrid.Children.Remove(CurrentImage);
             imagesGrid.Children.Insert(currentImageIndex + factor, CurrentImage);
            SetFrontOrBackButtonDisability();
            SetCurrentImagesButtons();
        }

        private void SetFrontOrBackButtonDisability()
        {
            if (CurrentImage == null) return;
            bool isPicture = CurrentImage.Tag.ToString() == "picture";
            if (isPicture)
            {
                var images = imageContainer.Children.OfType<Image>().Where(i => i.Source != null);
                int indexOfFrame = images.IndexOf(images.First(i => i.Tag as string == "frame"));
                var currentImageIndex = images.IndexOf(CurrentImage);
                if (currentImageIndex + 1 == (images.Count() - 1) || (currentImageIndex + 1) == indexOfFrame )
                    ImageTuning.imgBringFront.IsEnabled = false;
                else
                    ImageTuning.imgBringFront.IsEnabled = true;
                if (currentImageIndex == 0)
                    ImageTuning.imgBringBack.IsEnabled = false;
                else
                    ImageTuning.imgBringBack.IsEnabled = true;
            }
            else
            {
                var images = AllImageContainer.Children.OfType<FrameworkElement>().Where(i => i.Tag as string == "shape" || i.Tag as string == "text");
                var currentImageIndex = images.IndexOf(CurrentImage);
                if (currentImageIndex + 1 == images.Count())
                    ImageTuning.imgBringFront.IsEnabled = false;
                else
                    ImageTuning.imgBringFront.IsEnabled = true;
                if (currentImageIndex == 0)
                    ImageTuning.imgBringBack.IsEnabled = false;
                else
                    ImageTuning.imgBringBack.IsEnabled = true;
            }


        }

        private string CreateUpdatePageImage(IMG.Bitmap page, string outputFileIndex)
        {
            if (BookFolderPath == null)
                BookFolderPath = FilesUtils.CreateCalendarFolder(FilesActionManager.FileTransferManager.DestinationPath, BookName);
            string entirePagePath = FilesUtils.SaveBookPage(page, BookFolderPath, outputFileIndex);
            return entirePagePath;
            //page.Save(String.Format("{0}\\Page_{1}.jpg", BookFolderPath , outputFileIndex));
        }

        
        private Grid SerializeBookPage(Grid toSerialize = null)
        {

            string savedImageContainer = XamlWriter.Save(((toSerialize != null) ? toSerialize : AllImageContainer));

            // Load the button
            StringReader stringReader = new StringReader(savedImageContainer);
            XmlReader xmlReader = XmlReader.Create(stringReader);
            Grid ImageContainer = (Grid)XamlReader.Load(xmlReader);
            return ImageContainer;
        }

        public IMG.Bitmap GetJpgImage(Grid source, double scale, int quality)
        {
            // System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(OriginalBookSizeInCM.Height, OriginalBookSizeInCM.Width);
            Rect bounds = VisualTreeHelper.GetDescendantBounds(source);
            RenderOptions.SetBitmapScalingMode(source, BitmapScalingMode.Fant);
            double actualHeight = bounds.Height;// (BorderImage != null ? BorderImage.Height : CurrentImage.Height);// source.RenderSize.Height;
            double actualWidth = bounds.Width;// (BorderImage != null ? BorderImage.Width : CurrentImage.Width); //source.RenderSize.Width;
            double renderHeight = actualHeight * scale;
            double renderWidth = actualWidth * scale;
            //double scale1 = 300 / 96;
            RenderTargetBitmap renderTarget = new RenderTargetBitmap((int)renderWidth,
            (int)renderHeight,
             96,
            96, PixelFormats.Pbgra32);
            //imageUi.Source = Imaging.CreateBitmapSourceFromHBitmap(OriginalImage.GetHbitmap(), IntPtr.Zero, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions());
            VisualBrush sourceBrush = new VisualBrush(source);

            // DrawingBrush b = new DrawingBrush(source);
            DrawingVisual drawingVisual = new DrawingVisual();
            DrawingContext drawingContext = drawingVisual.RenderOpen();
            using (drawingContext)
            {

                drawingContext.DrawRectangle(sourceBrush, null, new Rect(new Point(0, 0), new Point(renderWidth, renderHeight)));
            }
            renderTarget.Render(drawingVisual);
            JpegBitmapEncoder jpgEncoder = new JpegBitmapEncoder();
            jpgEncoder.QualityLevel = quality;
            jpgEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            jpgEncoder.FlipHorizontal = true;
            IMG.Bitmap returnValue;
            using (MemoryStream outputStream = new MemoryStream())
            {
                jpgEncoder.Save(outputStream);
                returnValue = new IMG.Bitmap(outputStream, true);//.FromStream(outputStream,true,true);
                outputStream.Flush();
                outputStream.Close();
            }

            //PngBitmapEncoder pngEncoder = new PngBitmapEncoder();

            //pngEncoder.Frames.Add(BitmapFrame.Create(renderTarget));
            //using (MemoryStream outputStream = new MemoryStream())
            //{
            //    pngEncoder.Save(outputStream);
            //    returnValue = new IMG.Bitmap(outputStream, true);//.FromStream(outputStream,true,true);
            //    outputStream.Flush();
            //    outputStream.Close();
            //}
            //FileStream pageOutStream = new FileStream(@"C:\destinationPhotos\gggg.png", FileMode.Create, System.IO.FileAccess.Write);
            //pngEncoder.Save(pageOutStream);
            //pageOutStream.Close();
            return returnValue;
        }



        //void SetAdornerText()
        //{
        //    // if thia page already include frame do no show the adorner text
        //    if (imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame")) return;
        //    string value = "";

        //    int index = PageImages.IndexOf(CurrentPageImage);
        //        value = String.Format("עמוד {0}", (IsWithBinder?index:index+1));

           

        //    TextAdornerLayer = AdornerLayer.GetAdornerLayer(imageContainer);
        //    TextBlock tb = new TextBlock();
        //    tb.Text = value;
        //    tb.FontSize = 100;
        //    tb.Opacity = 0.3;
        //    tb.Foreground = Brushes.IndianRed;
        //    //TextBlockAdorner tba = new TextBlockAdorner(imageContainer, tb);
        //    //TextAdornerLayer.Add(tba);
        //}

        void AsyncSetPreviousPage(PageImageCalendar lbi)
        {

            if (lbi == null) return;
            // take the clicked page to be restore
           // AdornerLayer al1 = AdornerLayer.GetAdornerLayer(lbi);
           // SimpleSquareAdorner sca = new SimpleSquareAdorner(lbi);
           // al1.Add(sca);
            PageImageCalendar clickedBookPage = lbi;
            // if current page contain frames we save the page in PageImages otherwise remove this page from PageImages
            if (imageContainer.Children.Count > 0 && imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame"))
            {
                IMG.Bitmap imgs = GetJpgImage(AllImageContainer, 1, 100);
                CurrentPageImage.CurrentImage = CurrentImage;
                //if (!PageImages.Contains(CurrentPageImage))
                //    PageImages.Add(CurrentPageImage);
                int index = PageImages.IndexOf(CurrentPageImage);
                string entirePagePath = CreateUpdatePageImage(imgs, index.ToString());
                MemoryStream image = FilesUtils.GetImageMemory(entirePagePath);
                CurrentPageImage.BookImage = FilesUtils.setImageSource(image);
                // CurrentPageImage.Page = SerializeBookPage();
                dgPreviousPagesImages.ItemsSource = null;
                dgPreviousPagesImages.ItemsSource = PageImages;
            }
            //else
            //{
            //    if (PageImages.Contains(CurrentPageImage))
            //        PageImages.Remove(CurrentPageImage);
            //}
            //imageContainer.Children.Clear();
           CurrentPageImage = clickedBookPage;
           if (CurrentPageImage.Page == null)
           {
               CurrentPageImage.Page = SerializeBookPage(EmptyPage);
               SetCurrentPageUI();
               RenderMonth(CurrentPageImage.MonthNumber);
           }
           else
               SetCurrentPageUI();
            btnSetTopListSourceToPictures.IsEnabled = true;
           
            SetCurrentImagesButtons();
            //SetAdornerText();
            // set middle line on border frame 
            Image border = imageContainer.Children.OfType<Image>().SingleOrDefault(i => i.Tag as string == "frame");
            //if (border != null)
            //{
            //    AdornerLayer al = AdornerLayer.GetAdornerLayer(border);
            //    MiddleLineAdorner mla = new MiddleLineAdorner(border);
            //    al.Add(mla);
            //}
            ImagesMode = ImagesListMode.Frames;
            dgImages.ItemsSource = CurrentTopListImages;
            btnFinish.IsEnabled = PageImages.Count >= 2;
        }

        private void SetCurrentPageUI()
        {
            imageContainerWrapper.Children.Clear();
            AllImageContainer = CurrentPageImage.Page;
            imageContainer = AllImageContainer.Children[0] as Grid;
            GrdCalendar = AllImageContainer.Children[1] as Grid;
            txtSunday = GrdCalendar.FindName("txtSunday") as TextBlock;
            txtMonday = GrdCalendar.FindName("txtMonday") as TextBlock;
            txtTusday = GrdCalendar.FindName("txtTusday") as TextBlock;
            txtWednesday = GrdCalendar.FindName("txtWednesday") as TextBlock;
            txtThursday = GrdCalendar.FindName("txtThursday") as TextBlock;
            txtFriday = GrdCalendar.FindName("txtFriday") as TextBlock;
            txtSaturday = GrdCalendar.FindName("txtSaturday") as TextBlock;
            txtMonthName1 = GrdCalendar.FindName("txtMonthName1") as TextBlock;
            txtMonthName2 = GrdCalendar.FindName("txtMonthName2") as TextBlock;
            imageContainerWrapper.Children.Add(AllImageContainer);
            AllImageContainer.InvalidateVisual();

           
            if (CurrentPageImage.CurrentImage != null)
                CurrentImage = GetAllGragableImages().OfType<FrameworkElement>().FirstOrDefault(i =>  i== CurrentPageImage.CurrentImage);
            else
                CurrentImage = null;
        }

        private void ListBoxItemElementImages_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (!imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame")) return;
            ListBoxItem lbi = sender as ListBoxItem;
            if (lbi == null) return;
            PictureInf pi = lbi.DataContext as PictureInf;


            Image newImage = new Image();

            newImage.Height = imageContainer.ActualHeight / 3;
            newImage.Width = imageContainer.ActualWidth / 3;
            TransformGroup tg = new TransformGroup();
            tg.Children.Add(new ScaleTransform());
            tg.Children.Add(new SkewTransform(0.0, 0.0));

            tg.Children.Add(new RotateTransform());
            tg.Children.Add(new TranslateTransform(0.0, 0.0));
            newImage.RenderTransform = tg;
            newImage.RenderTransformOrigin = new Point(0.5, 0.5);
            //newImage.PreviewMouseLeftButtonDown += image_MouseLeftButtonDown;
            newImage.MouseLeftButtonUp += image_MouseLeftButtonUp;
            newImage.MouseMove += image_MouseMove;
            //newImage.IsMouseCapturedChanged += new DependencyPropertyChangedEventHandler(newImage_IsMouseCapturedChanged);
            newImage.Tag = "shape";
            RenderOptions.SetBitmapScalingMode(newImage, BitmapScalingMode.Fant);
            newImage.PreviewMouseDown += newImage_MouseDown;
            newImage.Source = PhotosLoader.FilesUtils.setImageSource(pi.SrcFileInf.FullName);

            //Image border = null;
            //border = imageContainer.Children.OfType<Image>().FirstOrDefault(i => i.Tag as string == "frame");
            var grid = AllImageContainer.Children.OfType<Grid>().First(i => i.Name == "GrdCalendar");
           //var indexOfGrid = imageContainer.Children.IndexOf(grid);
           AllImageContainer.Children.Add(newImage);
            CurrentImage = newImage;
            newImage_MouseDown(newImage, null);
            SetFrontOrBackButtonDisability();
            SetCurrentImagesButtons();
        }

        //private void btnAddbinder_Click(object sender, RoutedEventArgs e)
        //{

        //}

        //private void RemoveTextAdorner()
        //{
        //    Adorner[] ad = TextAdornerLayer.GetAdorners(imageContainer);
        //    if (ad == null) return;
        //    if (ad.Length > 0)
        //        TextAdornerLayer.Remove(ad[0]);
        //}



        private void AsyncAlbumFinish()
        {
            if (imageContainer.Children.Count > 0 && imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame"))
            {
                IMG.Bitmap imgs = GetJpgImage(AllImageContainer, 1, 100);
                CurrentPageImage.CurrentImage = CurrentImage;
                if (!PageImages.Contains(CurrentPageImage))
                    PageImages.Add(CurrentPageImage);
                int index = PageImages.IndexOf(CurrentPageImage);
                string entirePagePath = CreateUpdatePageImage(imgs, index.ToString());
                MemoryStream image = FilesUtils.GetImageMemory(entirePagePath);
                CurrentPageImage.BookImage = FilesUtils.setImageSource(image);
                //CurrentPageImage.Page = SerializeBookPage();
                dgPreviousPagesImages.ItemsSource = null;
                dgPreviousPagesImages.ItemsSource = PageImages;
            }
            else
            {
                PageImages.Remove(CurrentPageImage);
            }
        }

        private bool IsValidatePagesOnFinish()
        {
            foreach (PageImage bp in PageImages)
            {
                if (bp.Page == null) continue;
                var images = bp.Page.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
                if (images.Count() == 0) return false;
            }
            return true;
        }



        private void AsyncRemovePage()
        {
            if (CurrentPageImage == null) return;
            PopUpResults result = Popup.ShowHandlerDialog("האם אתה בטוח שברצונך להסיר את העמוד הנוכחי ?", PopUpMode.YesNo, PopUpMessageMode.Question);
            if (result == PopUpResults.Yes)
            {
                var images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string == "picture");
                foreach (Image i in images)
                {
                    PictureInf pi = i.GetValue(PictureInfAttach.PictureInfAttachProperty) as PictureInf;
                    if (pi == null) continue;
                    if (GetIfExist(pi, true) == null)
                        pi.IsUsedImage = false;

                }
                imageContainer.Children.Clear();
                var shapesAndText = AllImageContainer.Children.OfType<FrameworkElement>().Where(fe => fe.Tag as string == "shape" || fe.Tag as string == "text");
                int c = shapesAndText.Count();
                for (int i = 0; i <c ; i++)
                {
                    AllImageContainer.Children.Remove(shapesAndText.First());
                }
                //shapesAndText.ToList().ForEach(sot=> GrdCalendar.Children.Remove(sot));
                //GrdCalendar.Children.Remove(
                CurrentPageImage.BookImage = null;
                CurrentPageImage.CurrentImage = null;
                int index = PageImages.IndexOf(CurrentPageImage);
                FilesUtils.DeleteCalendarImage(FilesActionManager.FileTransferManager.DestinationPath, BookName,index.ToString());
                if (PageImages.Count(p => p.Page != null && (p.Page.Children[0] as Grid).Children.Count>0) > 0)
                {
                    CurrentPageImage = PageImages.First(p => p.Page != null && (p.Page.Children[0] as Grid).Children.Count > 0);
                    SetCurrentPageUI();
                }
                else
                {
                    CurrentPageImage = PageImages.First();
                    SetCurrentPageUI();
                    //RenderMonth(CurrentPageImage.MonthNumber);
                    ImagesMode = ImagesListMode.Frames;
                    SetTopListOfImages();
                }
                //    CurrentPageImage = new PageImageCalendar();
                //    CurrentPageImage.Page = SerializeBookPage(EmptyPage);
                //    PageImages.Add(CurrentPageImage);
                //    ImagesMode = ImagesListMode.Frames;
                //    SetTopListOfImages();
                //}
                //if(CurrentPageImage !=null && CurrentPageImage.Page != null)
                   
                dgPreviousPagesImages.ItemsSource = null;
                dgPreviousPagesImages.ItemsSource = PageImages;
                SetCurrentImagesButtons();
            }
        }

        private void btnCancelAlbum_Click(object sender, RoutedEventArgs e)
        {
            //RemoveTextAdorner();
            PopUpResults result = Popup.ShowHandlerDialog("האם אתה בטוח שברצונך להפסיק את יצירת האלבום ?", PopUpMode.YesNo, PopUpMessageMode.Caution);
            if (result == PopUpResults.Yes)
            {

                if (CalendarGenerateFinish != null)
                    CalendarGenerateFinish(this, new CalendarDetailsEventArgs(null)); 
                foreach (PictureInf pi in FilesActionManager.Pages.Files)
                    pi.IsUsedImage = false;
                this.Close();
            }
            //SetAdornerText();
        }

        public HitTestResultCallback MyHitTestResult { get; set; }

        private void btnAddText_Click(object sender, RoutedEventArgs e)
        {
            grdAddTextImage.rtbTextImage.Document.Blocks.Clear();
            grdAddTextImage.Visibility = Visibility.Visible;
            grdAddTextImage.rtbTextImage.Focus();
        }

        public void SetUIMode(Helpers.Misc.WindowMode mode)
        {
            if(mode == Helpers.Misc.WindowMode.EditImage)
                grdAddTextImage.Visibility = System.Windows.Visibility.Hidden;
        }

        public void AddText(string text, FontFamily fontFamily, FontSize fontSize, Color color)
        {
            TextBlock textBlock = new TextBlock();
            textBlock.Text = text;
            textBlock.FontFamily = fontFamily;
            textBlock.FontSize = fontSize.Size + (int)(ActualBookSize.Height * 0.02); 
            textBlock.Foreground = new SolidColorBrush(color);
            TransformGroup tg = new TransformGroup();
            tg.Children.Add(new ScaleTransform());
            tg.Children.Add(new SkewTransform(0.0, 0.0));

            tg.Children.Add(new RotateTransform());
            tg.Children.Add(new TranslateTransform(0.0, 0.0));
            textBlock.RenderTransform = tg;
            textBlock.RenderTransformOrigin = new Point(0.5, 0.5);
            textBlock.ClipToBounds = true;
            //newImage.PreviewMouseLeftButtonDown += image_MouseLeftButtonDown;
            textBlock.MouseLeftButtonUp += image_MouseLeftButtonUp;
            textBlock.MouseMove += image_MouseMove;
            //newImage.IsMouseCapturedChanged += new DependencyPropertyChangedEventHandler(newImage_IsMouseCapturedChanged);
            textBlock.Tag = "text";
            AllImageContainer.Children.Add(textBlock);
            textBlock.Measure(textBlock.DesiredSize);
            textBlock.Arrange(new Rect(textBlock.DesiredSize));
            textBlock.Height = textBlock.ActualHeight;
            textBlock.Width = textBlock.ActualWidth;
            RenderOptions.SetBitmapScalingMode(textBlock, BitmapScalingMode.Fant);
            textBlock.PreviewMouseDown += newImage_MouseDown;
            CurrentImage = textBlock;
            grdAddTextImage.Visibility = System.Windows.Visibility.Hidden;
        }

        private void Btn_MonthButton_Click(object sender, RoutedEventArgs e)
        {
            PageImageCalendar lbi = (sender as Button).DataContext as PageImageCalendar;
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<PageImageCalendar>(AsyncSetPreviousPage), lbi);
            op.Wait();
            Popup.Hide();
        }
    }

    internal class PageImageCalendar : PageImage
    {
        public string MonthName { get; set; }
        public int MonthNumber { get; set; }
    }
}
