using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using IMG = System.Drawing;
using System.IO;
using PhotosLoader;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using PhotoGUI.Configuration;
using System.Windows.Media.Animation;
using Collage.UserControls;
using UIAdapter.Managers.BaseClasses;
using UIAdapter.Managers;
using System.Collections.Generic;
using System.Xml;
using System.Windows.Markup;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Collage.Adorners;
using PhotoGUI.Helpers;
using PhotoGUI.Helpers.UserControls;



namespace Collages
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    /// 

    enum ImagesListMode
    {
        UserPictures,
        Frames
    }
    public partial class MainCollage : Window
    {

        #region Public Properties
        public event Action<Object, BookDetailsEventArgs> BookGenerateFinish;
        #endregion

        #region Internal Properties
        internal AdornerLayer AdornerLayer { get; set; }
        internal AdornerLayer TextAdornerLayer { get; set; }
        internal Image CurrentImage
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

        SimpleSquareAdorner sca;
        Point origin;
        Point start;
        Image currentImage;
        double imagesHorizonalOffset;
        double framesHorizonalOffset;
        //public PictureInf CurrentPictureInf { get; set; }
        /// <summary>
        /// collection of pages
        /// </summary>
        private List<BookPage> BookPages { get; set; }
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
        private BookPage CurrentBookPage { get; set; }
        private ObservableCollection<DirectoryRecord> DirectoriesRecord { get; set; }
        /// <summary>
        /// save copy of Empty Page to use in new page
        /// </summary>
        private Grid EmptyPage { get; set; }
        private List<PictureInf> UsedImages { get; set; }
        ObservableCollection<PictureInf> currentTopListImages;
        private ObservableCollection<PictureInf> CurrentTopListImages
        {
            get
            {
                if (ImagesMode == ImagesListMode.Frames)
                {
                    if ( BookPages.IndexOf(CurrentBookPage) > 0 || !IsWithBinder)
                    currentTopListImages = FramesFilesActionManager.Pages.Files;
                    else
                        currentTopListImages = BinderFramesFilesActionManager.Pages.Files;
                }
                else if (ImagesMode == ImagesListMode.UserPictures)
                {
                    currentTopListImages = FilesActionManager.Pages.Files;
                    SetUsedImagesSign();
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
        public MainCollage(IMG.SizeF size, FilesActionManagerBase FilesActionManager,bool isWithBinder)
        {
            InitializeComponent();
            OriginalBookSizeInCM = size;
            this.FilesActionManager = FilesActionManager;
            ContentRendered += new EventHandler(MainCollage_ContentRendered);
            ImagesMode = ImagesListMode.Frames;
            BookName = DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");
            CurrentBookPage = new BookPage();
            CurrentBookPage.IsBinder = isWithBinder;
            CurrentBookPage.Page = imageContainer;
            BookPages = new List<BookPage>();
            BookPages.Add(CurrentBookPage);
            Popup.SetParent(AllPageGrid);
            FramesFolder = String.Format("{0}-{1}", size.Height.ToString(), size.Width.ToString());
            IsWithBinder = isWithBinder;
        }

        #endregion

        #region Events

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

            imageContainer.Width = OriginalBookSizeInCM.Width * 100;
            imageContainer.Height = OriginalBookSizeInCM.Height * 100;
            ActualBookSize = new IMG.SizeF((float)imageContainer.Width, (float)imageContainer.Height);
            EmptyPage = SerializeBookPage();
            UsedImages = new List<PictureInf>();

            if (IsWithBinder)
            {
                imageContainer.Width += 80; // 2 cm
                imageContainer.Height += 80; // 2 cm
            }
            //increase size for binder
            
            SetAdornerText();

            
            GetFrames();

            if (IsWithBinder)
                GetBinderFrames();

            //GetDemoImages();
            GetShapes();
        }
        //void SetContainerSize(

        void MainCollage_ContentRendered(object sender, EventArgs e)
        {
            SetTopListOfImages();
        }
        private void btnPrevious_Click(object sender, RoutedEventArgs e)
        {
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
            try
            {
                ListBoxItem lbi = sender as ListBoxItem;
                if (lbi == null) return;
                PictureInf pi = lbi.DataContext as PictureInf;

                Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
                DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<PictureInf>(AsyncAddImageToCanvas), pi);
                op.Wait();
                Popup.Hide();
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }

        }
        void newImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            try
            {
                if (e == null) return;
                // Point p = e.GetPosition(imageContainer);
                //IInputElement ie = imageContainer.InputHitTest(p);
                var images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
                images = images.Reverse();
                bool isFound = false;
                foreach (Image i in images)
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


                if (e != null && e.LeftButton == MouseButtonState.Pressed)
                {

                    var tt = (TranslateTransform)((TransformGroup)CurrentImage.RenderTransform).Children.First(tr => tr is TranslateTransform);
                    start = e.GetPosition(imageContainer);
                    origin = new Point(tt.X, tt.Y);
                    CurrentImage.CaptureMouse();
                }
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }


        }

        private void btnSetTopListSourceToFrames_Click(object sender, RoutedEventArgs e)
        {
            //Image border = new Image();
            //border.Height = imageContainer.Height;
            //border.Width = imageContainer.Width;
            //border.Source = PhotosLoader.FilesUtils.setImageSource(Environment.CurrentDirectory + "\\Borders\\Collages\\Frames");
            //imageContainer.Children.Add(border);

            imagesHorizonalOffset = svListWrap.HorizontalOffset;
            
            ImagesMode = ImagesListMode.Frames;
            dgImages.ItemsSource = CurrentTopListImages;
            
               svListWrap.ScrollToHorizontalOffset( framesHorizonalOffset);
               svListWrap.UpdateLayout();
            loadPageImages(dgImages, svListWrap, SweepDirection.Clockwise,true);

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
            try
            {
                Image currentClickedImage = sender as Image;
                if (currentClickedImage == null) return;
                CurrentImage = currentClickedImage;
                CurrentImage.CaptureMouse();
                var tt = (TranslateTransform)((TransformGroup)CurrentImage.RenderTransform).Children.First(tr => tr is TranslateTransform);
                start = e.GetPosition(null);
                origin = new Point(tt.X, tt.Y);
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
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
            ImagesMode = ImagesListMode.UserPictures;
            SetTopListOfImages();

        }

        private void btnElementPrevious_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgElementImages, svElementListWrap, SweepDirection.Counterclockwise);
            animScrollViewer(svElementListWrap, SweepDirection.Counterclockwise);
        }

        private void btnElementNext_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgElementImages, svElementListWrap, SweepDirection.Clockwise);
            animScrollViewer(svElementListWrap, SweepDirection.Clockwise);
            
        }

        private void btnPreviousPagesNext_Click(object sender, RoutedEventArgs e)
        {
            loadPageImages(dgPreviousPagesImages, svPreviousPagesListWrap, SweepDirection.Clockwise);
            animScrollViewer(svPreviousPagesListWrap, SweepDirection.Clockwise);
            
        }

        private void btnPreviousPagesPrevious_Click(object sender, RoutedEventArgs e)
        {
            //loadPageImages(dgElementImages, svElementListWrap, SweepDirection.Clockwise);
            animScrollViewer(svPreviousPagesListWrap, SweepDirection.Counterclockwise);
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

            try
            {
                ListBoxItem lbi = sender as ListBoxItem;
                Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
                DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action<ListBoxItem>(AsyncSetPreviousPage), lbi);
                op.Wait();
                Popup.Hide();
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        private void btnFinish_Click(object sender, RoutedEventArgs e)
        {
            RemoveTextAdorner();
            if (!IsValidatePagesOnFinish())
            {

                PopUpResults popupResult = Popup.ShowHandlerDialog("בעמוד אחד או יותר לא נמצאו תמונות האם ברצונך לסיים את האלבום בכל זאת ?", PopUpMode.YesNo, PopUpMessageMode.Question);
                if (popupResult != PopUpResults.Yes)
                {
                    Popup.Hide();
                    SetAdornerText();
                    return;
                }
            }
            else
            {
                PopUpResults popupResult = Popup.ShowHandlerDialog("האם ברצונך לסיים את האלבום ?", PopUpMode.YesNo, PopUpMessageMode.Question);
                if (popupResult != PopUpResults.Yes)
                {
                    Popup.Hide();
                    SetAdornerText();
                    return;
                }

            }
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Collage.Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Action(AsyncAlbumFinish), null);
            op.Wait();
            Popup.Hide();
            if (BookGenerateFinish != null)
                BookGenerateFinish(this, new BookDetailsEventArgs(new AlbumDetails() { AlbumFolderPath = BookFolderPath, BookName = BookName, AlbumSize = OriginalBookSizeInCM.Height.ToString() + "*" + OriginalBookSizeInCM.Width.ToString(), PagesCount = BookPages.Count.ToString(),IsWithBinder = IsWithBinder
                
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
            if (CurrentBookPage == null) return;
            BookPages.Remove(CurrentBookPage);
            if (BookPages.Count > 0)
                CurrentBookPage = BookPages[BookPages.Count-1];
            else
            {
                CurrentBookPage = new BookPage();
                CurrentBookPage.Page = SerializeBookPage(EmptyPage);
                BookPages.Add(CurrentBookPage);
                ImagesMode = ImagesListMode.Frames;
                SetTopListOfImages();
            }
            SetCurrentPageUI();
            dgPreviousPagesImages.ItemsSource = null;
            dgPreviousPagesImages.ItemsSource = BookPages;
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
            new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = files, FromIndex = 0, Pages=Pages });
            FilesActionManager = new FilesActionManager();
            FilesActionManager.Pages = Pages;
            //dgImages.ItemsSource = FilesActionManager.Pages.Files;
        }

        private void GetFrames()
        {
            try
            {
                string SourcePath = String.Format("{0}\\Borders\\Collages\\Frames\\{1}", Environment.CurrentDirectory, FramesFolder);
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
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        private void GetBinderFrames()
        {
            try
            {
                string SourcePath = String.Format("{0}\\Borders\\Collages\\BinderFrames\\{1}", Environment.CurrentDirectory, FramesFolder);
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
                BinderFramesFilesActionManager = new FilesActionManager();
                BinderFramesFilesActionManager.Pages = Pages;
                //dgImages.ItemsSource = FramesFilesActionManager.Pages.Files;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        private void GetShapes()
        {
            try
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
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        private void SetUsedImagesSign()
        {
            //foreach (var pi in CurrentTopListImages)
            //{
            //    pi.IsWithBorder = UsedImages.Contains(pi);
            //}
        }


        void SetTopListOfImages()
        {
            //imageContainer.Width = imageContainer.ActualWidth;
            //imageContainer.Height = imageContainer.ActualHeight;
            //int imagesVisibleEnd = (int)svListWrap.ViewportWidth / 130;
            //svListWrap.ScrollToHome();

            framesHorizonalOffset = svListWrap.HorizontalOffset;

            //new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = CurrentListImages.ToObservableCollection(), FromIndex = 0 });
            dgImages.ItemsSource = CurrentTopListImages;

            svListWrap.ScrollToHorizontalOffset(imagesHorizonalOffset);
            svListWrap.UpdateLayout();
            loadPageImages(dgImages, svListWrap, SweepDirection.Clockwise,true);
        }





        private void loadPageImages(ListBox listBox, ScrollViewerAnim sva, SweepDirection direction,bool? currentPage=false)
        {
            try
            {

                if (listBox.Tag == null)
                    listBox.Tag = VisibleInfoFiller.GetListBoxVisibleInfo(listBox, sva);
                ListBoxVisibleInfo visibleInfo = listBox.Tag as ListBoxVisibleInfo;
                int imagesVisibleStart;
               
               
                    if (direction == SweepDirection.Counterclockwise)
                        imagesVisibleStart = VisibleInfoFiller.GetFirstFutureVisibleItem(listBox, sva,(currentPage.HasValue && currentPage.Value ?0: (int)sva.ViewportWidth), AxisOffset.X);
                    else
                        imagesVisibleStart = VisibleInfoFiller.GetFirstFutureVisibleItem(listBox, sva, (currentPage.HasValue && currentPage.Value ? 0 : (int)-sva.ViewportWidth), AxisOffset.X);

                    visibleInfo.FirstVisibleItem = imagesVisibleStart;
                if(imagesVisibleStart==0)
                    imagesVisibleStart = Math.Abs((int)sva.HorizontalOffset / 130);


                var files = listBox.ItemsSource as ObservableCollection<PictureInf>;
                if (files != null)
                {
                    var visibleImages = files.Skip(imagesVisibleStart).Take(visibleInfo.VisibleItemsCount);
                    new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = visibleImages.ToObservableCollection(), FromIndex = 0, AllFiles = files, PageSize = visibleInfo.VisibleItemsCount });
                }
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }

        }



        private void AsyncAddImageToCanvas(PictureInf pi)
        {
            Image newImage = new Image();
            if (ImagesMode == ImagesListMode.UserPictures)
            {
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
                //if (indexOfFrame == 0)
                    imageContainer.Children.Insert(indexOfFrame, newImage);
               // else
               //     imageContainer.Children.Insert(indexOfFrame - 1, newImage);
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
                btnNewPage.IsEnabled = true;

                AdornerLayer al = AdornerLayer.GetAdornerLayer(border);
                MiddleLineAdorner mla = new MiddleLineAdorner(border);
                al.Add(mla);
                RemoveTextAdorner();
                btnSetTopListSourceToPictures.IsEnabled = true;
            }
            SetCurrentImagesButtons();
            SetFrontOrBackButtonDisability();
            
            //pi.IsWithBorder = true;
            //UsedImages.Add(pi);
        }

        public void SetCurrentImagesButtons()
        {
            var images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            int currentIndex = images.IndexOf(CurrentImage);
            ImageTuning.btnPictureSelectLeft.IsEnabled = (images.Count() > 0 && (currentIndex + 1) < images.Count());
            ImageTuning.btnPictureSelectRight.IsEnabled = (images.Count() > 0 && (currentIndex > 0));
        }

        public void RemoveImage()
        {
            if (CurrentImage == null) return;
            PictureInf pi = CurrentImage.GetValue(PictureInfAttach.PictureInfAttachProperty) as PictureInf;
            
            var images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            int currentIndex = images.IndexOf(CurrentImage);
            imageContainer.Children.Remove(CurrentImage);
            images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            if (images.Count() == 0) CurrentImage = null;
            else
                CurrentImage = images.Last();
            if (pi != null)
            {
                if (GetIfExist(pi, false) == null)
                    pi.IsUsedImage = false;
            }
           
        }








        private void animScrollViewer(ScrollViewerAnim sva, SweepDirection direction)
        {
            DoubleAnimation horizonalAnimation = new DoubleAnimation();
            horizonalAnimation.From = sva.HorizontalOffset;
            double value = (direction == SweepDirection.Clockwise ? sva.HorizontalOffset + (sva.ViewportWidth - 100) : sva.HorizontalOffset - (sva.ViewportWidth - 100));
            horizonalAnimation.To = value;
            horizonalAnimation.AccelerationRatio = 0.0;
            horizonalAnimation.DecelerationRatio = 0.5;
            horizonalAnimation.Duration = new Duration(TimeSpan.FromMilliseconds(2000));
            Storyboard storyboard = new Storyboard();
            storyboard.Children.Add(horizonalAnimation);
            Storyboard.SetTarget(horizonalAnimation, sva);
            //storyboard.Completed += new EventHandler(storyboard_Completed);
            Storyboard.SetTargetProperty(horizonalAnimation, new PropertyPath(ScrollViewerAnim.SetableHorizonalOffsetProperty));
            storyboard.Begin();
        }




        public void SetCurrentImage(ExpandDirection direction)
        {

            var images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
            int currentImageIndex = images.IndexOf(CurrentImage);
            if (direction == ExpandDirection.Right)
            {
                if (currentImageIndex == 0) return;
                Image img = images.ElementAt(currentImageIndex - 1);
                CurrentImage = img;

            }
            else if (direction == ExpandDirection.Left)
            {
                if (currentImageIndex + 1 >= images.Count()) return;
                Image img = images.ElementAt(currentImageIndex + 1);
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
            try
            {
                if (imageContainer.Children.OfType<Image>().Count(i => i.Source != null) <= 0)
                {
                    RemoveTextAdorner();
                    Popup.ShowHandlerDialog("אין אפשרות להוסיף עמוד כעת");
                    SetAdornerText();
                    return;
                }
                if (BookPages == null)
                    BookPages = new List<BookPage>();

                IMG.Bitmap imgs = GetJpgImage(imageContainer, 1, 100);
                BookPage bp;
                if (!BookPages.Contains(CurrentBookPage))
                {
                    bp = new BookPage() { Page = SerializeBookPage(), CurrentImage = currentImage };
                    BookPages.Add(bp);
                }
                else
                {
                    bp = CurrentBookPage;
                    bp.CurrentImage = CurrentImage;
                }
                dgPreviousPagesImages.ItemsSource = null;
                dgPreviousPagesImages.ItemsSource = BookPages;

                int index = BookPages.IndexOf(bp);
                string entirePagePath = CreateUpdatePageImage(imgs, index.ToString());
                MemoryStream image = FilesUtils.GetImageMemory(entirePagePath);
                bp.BookImage = FilesUtils.setImageSource(image);

                ImagesMode = ImagesListMode.Frames;


                CurrentBookPage = new BookPage();
                CurrentBookPage.Page = SerializeBookPage(EmptyPage);
                BookPages.Add(CurrentBookPage);
                SetCurrentPageUI();
                dgImages.ItemsSource = CurrentTopListImages;
                //imageContainerWrapper.Children.Clear();
                //imageContainer = CurrentBookPage.Page;
                //BookPages.Add(CurrentBookPage);
                //imageContainerWrapper.Children.Add(imageContainer);

                btnSetTopListSourceToPictures.IsEnabled = false;
                btnNewPage.IsEnabled = false;


                SetCurrentImagesButtons();
                SetAdornerText();
                btnFinish.IsEnabled = BookPages.Count >= 2;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "MainCollage.AsyncNewPageCreate");
            }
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

            int currentImageIndex = imageContainer.Children.IndexOf(CurrentImage);
            imageContainer.Children.Remove(CurrentImage);
            imageContainer.Children.Insert(currentImageIndex + factor, CurrentImage);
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
                if (currentImageIndex + 1 == (images.Count() - 1) || (currentImageIndex + 1) == indexOfFrame)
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
                var images = imageContainer.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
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

        /// <summary>
        /// get PictureInf if image with related PictureInf exist in any page
        /// </summary>
        /// <param name="Pages"></param>
        /// <param name="pi">PictureInf to check if exist</param>
        /// <returns></returns>
        private PictureInf GetIfExist(PictureInf pi, bool skipCurrentPage)
        {
            foreach (PageImage p in BookPages)
            {
                if (p.Page == null) continue;
                
                if (skipCurrentPage && p.Page == imageContainer) continue;
                if (p.Page.Children.OfType<Image>().Count() > 0)
                {
                    if (p.Page.Children.OfType<Image>().Any(i => i.GetValue(PictureInfAttach.PictureInfAttachProperty) == pi))
                        return pi;
                }
            }
            return null;
        }

        private string CreateUpdatePageImage(IMG.Bitmap page, string outputFileIndex)
        {
            if (BookFolderPath == null)
                BookFolderPath = FilesUtils.CreateBookFolder(FilesActionManager.FileTransferManager.DestinationPath, BookName);
            string entirePagePath = FilesUtils.SaveBookPage(page, BookFolderPath, outputFileIndex);
            return entirePagePath;
            //page.Save(String.Format("{0}\\Page_{1}.jpg", BookFolderPath , outputFileIndex));
        }
        private Grid SerializeBookPage(Grid toSerialize = null)
        {

            string savedImageContainer = XamlWriter.Save(((toSerialize != null) ? toSerialize : imageContainer));

            // Load the button
            StringReader stringReader = new StringReader(savedImageContainer);
            XmlReader xmlReader = XmlReader.Create(stringReader);
            Grid ImageContainer = (Grid)XamlReader.Load(xmlReader);
            return ImageContainer;
        }

        public IMG.Bitmap GetJpgImage(Grid source, double scale, int quality)
        {
            try
            {
                // System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(OriginalBookSizeInCM.Height, OriginalBookSizeInCM.Width);
                RenderOptions.SetBitmapScalingMode(source, BitmapScalingMode.Fant);
                double actualHeight = source.Height;// (BorderImage != null ? BorderImage.Height : CurrentImage.Height);// source.RenderSize.Height;
                double actualWidth = source.Width;// (BorderImage != null ? BorderImage.Width : CurrentImage.Width); //source.RenderSize.Width;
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
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "MainCollage.GetJpgImage");
                return null;
            }
        }



        void SetAdornerText()
        {
            // if thia page already include frame do no show the adorner text
            if (imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame")) return;
            string value = "";
            if (IsWithBinder && CurrentBookPage.IsBinder)
            {
                value = "כריכה";
            }
            else
            {
                int index = BookPages.IndexOf(CurrentBookPage);
                value = String.Format("עמוד {0}", (IsWithBinder?index:index+1));

            }

            TextAdornerLayer = AdornerLayer.GetAdornerLayer(imageContainer);
            TextBlock tb = new TextBlock();
            tb.Text = value;
            tb.FontSize = 100;
            tb.Opacity = 0.3;
            tb.Foreground = Brushes.IndianRed;
            TextBlockAdorner tba = new TextBlockAdorner(imageContainer, tb);
            TextAdornerLayer.Add(tba);
            TxtPageInfo.Text = value;
        }

        void AsyncSetPreviousPage(ListBoxItem lbi)
        {
            try
            {
                if (lbi == null) return;
                // take the clicked page to be restore
                AdornerLayer al1 = AdornerLayer.GetAdornerLayer(lbi);
                SimpleSquareAdorner sca = new SimpleSquareAdorner(lbi);
                al1.Add(sca);
                BookPage clickedBookPage = lbi.DataContext as BookPage;
                // if current page contain frames we save the page in BookPages otherwise remove this page from BookPages
                if (imageContainer.Children.Count > 0 && imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame"))
                {
                    IMG.Bitmap imgs = GetJpgImage(imageContainer, 1, 100);
                    CurrentBookPage.CurrentImage = CurrentImage;
                    if (!BookPages.Contains(CurrentBookPage))
                        BookPages.Add(CurrentBookPage);
                    int index = BookPages.IndexOf(CurrentBookPage);
                    string entirePagePath = CreateUpdatePageImage(imgs, index.ToString());
                    MemoryStream image = FilesUtils.GetImageMemory(entirePagePath);
                    CurrentBookPage.BookImage = FilesUtils.setImageSource(image);
                    // CurrentBookPage.Page = SerializeBookPage();
                    dgPreviousPagesImages.ItemsSource = null;
                    dgPreviousPagesImages.ItemsSource = BookPages;
                }
                else
                {
                    if (BookPages.Contains(CurrentBookPage))
                        BookPages.Remove(CurrentBookPage);
                }
                //imageContainer.Children.Clear();
                CurrentBookPage = clickedBookPage;
                SetCurrentPageUI();
                btnSetTopListSourceToPictures.IsEnabled = true;
                btnNewPage.IsEnabled = true;
                SetCurrentImagesButtons();
                //SetAdornerText();
                // set middle line on border frame 
                Image border = imageContainer.Children.OfType<Image>().SingleOrDefault(i => i.Tag as string == "frame");
                if (border != null)
                {
                    AdornerLayer al = AdornerLayer.GetAdornerLayer(border);
                    MiddleLineAdorner mla = new MiddleLineAdorner(border);
                    al.Add(mla);
                }

                btnFinish.IsEnabled = BookPages.Count >= 2;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "MainCollage.AsyncSetPreviousPage");
            }
        }

        private void SetCurrentPageUI()
        {
            imageContainerWrapper.Children.Clear();
            imageContainer = CurrentBookPage.Page;
            imageContainerWrapper.Children.Add(imageContainer);
            imageContainer.InvalidateVisual();

            //CurrentImage = clickedBookPage.CurrentImage;
            if (CurrentBookPage.CurrentImage != null)
                CurrentImage = imageContainer.Children.OfType<Image>().FirstOrDefault(i => i.Source != null && i.Source.ToString() == (CurrentBookPage.CurrentImage as Image).Source.ToString());
            else
                CurrentImage = null;
            var index = BookPages.IndexOf(CurrentBookPage);
            if (IsWithBinder && index == 0)
                TxtPageInfo.Text = "כריכה";
            else
                TxtPageInfo.Text = String.Format("עמוד  {0}", (IsWithBinder?index:index+1));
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

            imageContainer.Children.Add(newImage);
            CurrentImage = newImage;
            newImage_MouseDown(newImage, null);
            SetFrontOrBackButtonDisability();
            SetCurrentImagesButtons();
        }

        private void btnAddbinder_Click(object sender, RoutedEventArgs e)
        {

        }

        private void RemoveTextAdorner()
        {
            Adorner[] ad = TextAdornerLayer.GetAdorners(imageContainer);
            if (ad == null) return;
            if (ad.Length > 0)
                TextAdornerLayer.Remove(ad[0]);
        }



        private void AsyncAlbumFinish()
        {
            try
            {
                if (imageContainer.Children.Count > 0 && imageContainer.Children.OfType<Image>().Any(i => i.Tag as string == "frame"))
                {
                    IMG.Bitmap imgs = GetJpgImage(imageContainer, 1, 100);
                    CurrentBookPage.CurrentImage = CurrentImage;
                    if (!BookPages.Contains(CurrentBookPage))
                        BookPages.Add(CurrentBookPage);
                    int index = BookPages.IndexOf(CurrentBookPage);
                    string entirePagePath = CreateUpdatePageImage(imgs, index.ToString());
                    MemoryStream image = FilesUtils.GetImageMemory(entirePagePath);
                    CurrentBookPage.BookImage = FilesUtils.setImageSource(image);
                    //CurrentBookPage.Page = SerializeBookPage();
                    dgPreviousPagesImages.ItemsSource = null;
                    dgPreviousPagesImages.ItemsSource = BookPages;
                }
                else
                {
                    BookPages.Remove(CurrentBookPage);
                }
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "MainCollage.AsyncAlbumFinish");
            }
        }

        private bool IsValidatePagesOnFinish()
        {
            foreach (BookPage bp in BookPages)
            {
                var images = bp.Page.Children.OfType<Image>().Where(i => i.Tag as string != "frame" && i.Source != null);
                if (images.Count() == 0) return false;
            }
            return true;
        }



        private void AsyncRemovePage()
        {
            if (CurrentBookPage == null) return;
            if (BookPages.IndexOf(CurrentBookPage) == 0)
            {
                RemoveTextAdorner();
                Popup.ShowHandlerDialog("אין אפשרות להסיר את העמוד הראשון");
                SetAdornerText();
                return;
            }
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
                int index = BookPages.IndexOf(CurrentBookPage);
                FilesUtils.DeleteBookImage(FilesActionManager.FileTransferManager.DestinationPath, BookName, index.ToString());
                BookPages.Remove(CurrentBookPage);
                if (BookPages.Count > 0)
                    CurrentBookPage = BookPages[BookPages.Count - 1];
                else
                {
                    CurrentBookPage = new BookPage();
                    CurrentBookPage.Page = SerializeBookPage(EmptyPage);
                    BookPages.Add(CurrentBookPage);
                    ImagesMode = ImagesListMode.Frames;
                    SetTopListOfImages();
                }
                SetCurrentPageUI();
                dgPreviousPagesImages.ItemsSource = null;
                dgPreviousPagesImages.ItemsSource = BookPages;
            }
        }

        private void btnCancelAlbum_Click(object sender, RoutedEventArgs e)
        {
            RemoveTextAdorner();
            PopUpResults result = Popup.ShowHandlerDialog("האם אתה בטוח שברצונך להפסיק את יצירת האלבום ?", PopUpMode.YesNo, PopUpMessageMode.Caution);
            if (result == PopUpResults.Yes)
            {
                foreach (PictureInf pi in FilesActionManager.Pages.Files)
                    pi.IsUsedImage = false;

                if (BookGenerateFinish != null)
                    BookGenerateFinish(this, new BookDetailsEventArgs(null));
                this.Close();
            }
            SetAdornerText();
        }

        public HitTestResultCallback MyHitTestResult { get; set; }
    }


    


    public class FileNames
    {
        public string FileName { get; set; }
    }

    // Adorners must subclass the abstract base class Adorner.
    //public class SimpleSquareAdorner : Adorner
    //{
    //    // Be sure to call the base class constructor.
    //    public SimpleSquareAdorner(UIElement adornedElement)
    //        : base(adornedElement)
    //    {
    //    }
        

       

    //    // A common way to implement an adorner's rendering behavior is to override the OnRender
    //    // method, which is called by the layout system as part of a rendering pass.
    //    protected override void OnRender(DrawingContext drawingContext)
    //    {

    //        FrameworkElement image = AdornedElement as FrameworkElement;
            
    //        Rect rectAroundImage = new Rect(new Size(image.ActualWidth, image.ActualHeight));

            
    //        // Some arbitrary drawing implements.
    //        SolidColorBrush renderBrush = new SolidColorBrush(Colors.Green);
    //        renderBrush.Opacity = 0.5;
    //        Pen renderPen = new Pen(new SolidColorBrush(Colors.Navy), 5);
    //        //double renderRadius = 5.0;

    //        // Draw a circle at each corner.
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.TopLeft, renderRadius, renderRadius);
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.TopRight, renderRadius, renderRadius);
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.BottomLeft, renderRadius, renderRadius);
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.BottomRight, renderRadius, renderRadius);

            
    //        drawingContext.DrawRectangle(null, renderPen, rectAroundImage);
    //    }



        
    //}

    //// Adorners must subclass the abstract base class Adorner.
    //public class MiddleLineAdorner : Adorner
    //{
    //    // Be sure to call the base class constructor.
    //    public MiddleLineAdorner(UIElement adornedElement)
    //        : base(adornedElement)
    //    {
    //    }




    //    // A common way to implement an adorner's rendering behavior is to override the OnRender
    //    // method, which is called by the layout system as part of a rendering pass.
    //    protected override void OnRender(DrawingContext drawingContext)
    //    {

    //        Image image = AdornedElement as Image;

    //        Rect rectAroundImage = new Rect(new Size(image.ActualWidth, image.ActualHeight));


    //        // Some arbitrary drawing implements.
    //        SolidColorBrush renderBrush = new SolidColorBrush(Colors.Green);
    //        renderBrush.Opacity = 0.8;
    //        Pen renderPen = new Pen(new SolidColorBrush(Colors.Navy), 10);
    //        renderPen.DashStyle = DashStyles.Dash;
    //        //double renderRadius = 5.0;

    //        // Draw a circle at each corner.
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.TopLeft, renderRadius, renderRadius);
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.TopRight, renderRadius, renderRadius);
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.BottomLeft, renderRadius, renderRadius);
    //        //drawingContext.DrawEllipse(renderBrush, renderPen, rectAroundImage.BottomRight, renderRadius, renderRadius);

    //        drawingContext.DrawLine(renderPen, new Point(image.ActualWidth / 2, 0), new Point(image.ActualWidth / 2, image.ActualHeight));

    //    }




    //}

    // Adorners must subclass the abstract base class Adorner.
    public class GeneralTextAdorner : Adorner
    {
        // Be sure to call the base class constructor.
        public GeneralTextAdorner(UIElement adornedElement)
            : base(adornedElement)
        {
        }




        // A common way to implement an adorner's rendering behavior is to override the OnRender
        // method, which is called by the layout system as part of a rendering pass.
        protected override void OnRender(DrawingContext drawingContext)
        {

           FrameworkElement element = AdornedElement as FrameworkElement;
            if(element != null)
            {
                FormattedText ft =  new FormattedText(element.Tag.ToString(),System.Globalization.CultureInfo.GetCultureInfo("he-IL"),FlowDirection.LeftToRight,new Typeface("Verdana"),500, Brushes.IndianRed);
                    ft.MaxTextHeight = element.Height /2;
                ft.MaxTextWidth = element.Width-200;
                
                drawingContext.DrawText(ft, new Point(200, (element.Height / 2) + (ft.Height / 2)));
            }
            

        }




    }

    internal class BookPage: PageImage
    {
       public bool IsBinder { get; set; }
    }

    public static class EnumerableExtensions
    {
        public static int IndexOf<T>(this IEnumerable<T> source, T value)
        {
            int index = 0;
            var comparer = EqualityComparer<T>.Default; // or pass in as a parameter
            foreach (T item in source)
            {
                if (comparer.Equals(item, value)) return index;
                index++;
            }
            return -1;
        }

        //public static int IndexOf<T>(this IEnumerable<T> obj, T value, IEqualityComparer<T> comparer)
        //{
        //    comparer = comparer ?? EqualityComparer<T>.Default;
        //    var found = obj
        //        .Select((a, i) => new { a, i })
        //        .FirstOrDefault(x => comparer.Equals(x.a, value));
        //    return found == null ? -1 : found.i;
        //}
    }
}


