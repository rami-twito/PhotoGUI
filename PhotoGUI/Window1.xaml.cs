using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using PhotoGUI.Async;
using PhotoGUI.Configuration;
using PhotoGUI.CustomControls;
using PhotoGUI.Helpers;
using PhotosLoader;
using PhotosLoader.Data;
using UIAdapter.Helpers;
using UIAdapter.Managers;
using UIAdapter.Managers.BaseClasses;
using UIAdapter.Managers.UIInterfaces;
using WpfCustomContols;
using System.Reflection;
using PhotoGUI.Calendar;
using PortableDevices;
using IMG = System.Drawing;



namespace PhotoGUI
{


   

    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window,IDriveDetectionUI
    {
        #region Members

        public DriveDetectionManager driveDetectionManager;
        public FilesActionManagerBase FilesActionManager;
        // timer for finished message display time 
        DispatcherTimer _timer;
      //  PopUp p;
       WizardLevel wizardLevel = WizardLevel.FilesChoose;
        
        // Begin - Treat Images Size
        Grid grmImagesGrid;
        double defaultImagesSize;
        double defaultImagesFactor = 3.5;
        bool isNeedToUpdate = true;
        // End - Treat Images Size 

        bool copyAllFilesInProgress;
        // indicate if yet typing details in the virtual keyboard 
        bool typingDetailsInProgress;
        bool isPrinted;
        bool isDevice = false;
        ScrollViewer _scrollViewer;
        private ScrollViewer PicShowScrollViewer
        {
            get {
                if (_scrollViewer == null)
                {
                    Decorator border = VisualTreeHelper.GetChild(lvPicShow, 0) as Decorator;//Border is the first child of a Listview
                    _scrollViewer = border.Child as ScrollViewer;
                }
                return _scrollViewer;
            }
        }

       DriveInfo currentDriveInfo = null;
       private IMG.Bitmap LastBorder { get; set; }
        bool isLPTPrinter = ConfigurationManager.IsLPTPrinter;
        string lptName = ConfigurationManager.LPTName;
        //FilesPages pages=new FilesPages();
        
        const string START_MESSAGE = "הכנס את ההתקן שברשותך";
        const string FINISH_MESSAGE = "כעת ניתן להוציא את ההתקן";
        const string CANCEL_MESSAGE = "הזמנתך בוטלה";


        #endregion

        #region Ctor

        public Window1()
        { 
            InitializeComponent();
            Validate();
            SetFilesManager(cbIsShowFolders.IsChecked.HasValue && cbIsShowFolders.IsChecked.Value);
            Popup.SetParent(grdAllPage);
           
           // SecUtil.SecurityUtil.IsOk();
        
           //grdAllPage.Children.Add(pp);
          //  FilesActionManager.Pages.PageChange += setUIPagesInfo;
        }

        
        #endregion

        #region Validation Methods
        void Validate()
        {

            if (!ValidationManager.Validation())
            {
                Application.Current.Shutdown();
            }
           
        }

         #endregion

        #region UI Methods
        
 /// <summary>
        /// load init UI elements
        /// </summary>
        

        /// <summary>
        /// set UI as start application
        /// </summary>
        void StartUI()
        {
            if (ConfigurationManager.IsDemo != "True")
            {
                pnlAffectAll.Visibility = Visibility.Hidden;
                lvPicShow.Visibility = Visibility.Hidden;
            }
            PicShowScrollViewer.ScrollToVerticalOffset(0);
            currentDriveInfo = null;
            copyAllFilesInProgress = false;
            typingDetailsInProgress = false;
            isPrinted = false;
            
            tvDirectories.ItemsSource = null;
            lvPicShow.ItemsSource = null;
           
            if (wizardLevel == WizardLevel.Finished || wizardLevel == WizardLevel.Idle)
            {
                txtBlkStartMsg.Text = START_MESSAGE;
                btnStart.Visibility = Visibility.Visible;
            }
            wizardLevel = WizardLevel.Idle;
            txtBlkStartMsg.Visibility = Visibility.Visible;
            grdCustomerDetails.Visibility = Visibility.Hidden;
            pnlPagesInfo.Visibility = System.Windows.Visibility.Hidden;
            //grdPrint.Visibility = Visibility.Hidden;
            
            cbIsShowFolders.IsEnabled = true;
            pnlPagesInfo.Visibility = Visibility.Hidden;
            pnlPagesInfo.lblPagesInfo.Content = "";
            topPanel.txtbProductsCount.Text = "0";
            topPanel.txtbUnitsCount.Text = "0";
            btnNext1.Visibility = System.Windows.Visibility.Visible;
            FilesActionManager.Finish();
            pnlAffectAll.cbPicturesSizeAll.SelectedIndex = 0;
            pnlAffectAll.numImagesCountAll.Value = null;
            cbIsShowFolders.IsChecked = false;
            setMinimizeOrMaximizeView(pnlAffectAll.btnMaximizeAll, true);
           // FilesActionManager = null;
            //CloseAllWindows();
            
            
        }

        private void CloseAllWindows(bool includeBaseWindow=true)
        {
            try
            {
                int baseWindow = 0;
                if (!includeBaseWindow)
                    baseWindow = 1;
                for (int intCounter = Application.Current.Windows.Count - 1; intCounter >= baseWindow; intCounter--)
                {
                    if (Application.Current.Windows[intCounter] is Window1)
                        continue;
                    Application.Current.Windows[intCounter].Close();
                }
            }
            catch (Exception ex)
            {

            }
        }


        #endregion

        #region Utilities Methods
        


        #endregion
       
        
        void setUIPagesInfo()
        {
            if (Thread.CurrentThread != Application.Current.Dispatcher.Thread)
            {
                Application.Current.Dispatcher.Invoke(new Action(setUIPagesInfo), null);
                return;
            }

            pnlPagesInfo.Visibility = Visibility.Visible;
            pnlPagesInfo.lblPagesInfo.Content = String.Format("עמוד {0} מתוך {1}", FilesActionManager.Pages.CurrentPageIndex + 1, FilesActionManager.Pages.PagesCount);
            IEnumerable<int> squares = Enumerable.Range(1, FilesActionManager.Pages.PagesCount);
            pnlPagesInfo.cbPageChooser.ItemsSource = squares;
            pnlPagesInfo.cbPageChooser.SelectionChanged -= pnlPagesInfo.cbPageChooser_SelectionChanged;
            pnlPagesInfo.cbPageChooser.SelectedIndex = FilesActionManager.Pages.CurrentPageIndex;
            pnlPagesInfo.cbPageChooser.SelectionChanged += pnlPagesInfo.cbPageChooser_SelectionChanged;
            if (FilesActionManager.Pages.PagesCount > 1)
            {
               pnlPagesInfo. btnNextPage.IsEnabled = true;
                
            }
            
        }



        private void loadDriveAsync(UIAdapter.Managers.DriveDetectorEventArgs e)
        {
            Cursor = Cursors.Wait;
            //txtBlkStartMsg.Text = "אנא המתן ...";
            txtBlkStartMsg.Visibility = System.Windows.Visibility.Hidden;
            btnStart.Visibility = System.Windows.Visibility.Hidden;
            wizardLevel = WizardLevel.FilesChoose;
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background,new Action<UIAdapter.Managers.DriveDetectorEventArgs>(loadDrive),e);
            
        }

        private void loadDrive_complated(object sender, EventArgs e)
        {

        }

        private void loadDrive(UIAdapter.Managers.DriveDetectorEventArgs e)
        {
            try
            {
                if (e.IsDevice)
                {
                    isDevice = true;
                    e.PortableDevice.Connect();

                    if (ConfigurationManager.IsDemo == "True")
                        FilesActionManager.setFolders(FilesActionManager.SourcePath);
                    else
                        FilesActionManager.setFolders(driveDetectionManager.SourcePath);


                    FilesActionManager.SetFiles();
                    int count = 0;
                    AsyncWorkerState asWorker = Async.AsyncManager.CreateASyncWorker();
                    asWorker.AsyncWorkerName = "PortableDevice" + Guid.NewGuid().ToString();
                    asWorker.AsyncWorker.DoWork += new DoWorkEventHandler(PortableDevice_DoWork);
                    //asWorker.AsyncWorker.RunWorkerCompleted += new RunWorkerCompletedEventHandler(AsyncWorker_RunWorkerCompleted);
                    asWorker.AsyncWorker.RunWorkerAsync(e);
                    tvDirectories.Visibility =Visibility.Hidden;
                    //Cursor = Cursors.Arrow;
                    //Popup.Hide();

                }
                else
                {
                    if (ConfigurationManager.IsDemo == "True")
                        FilesActionManager.setFolders(FilesActionManager.SourcePath);
                    else
                        FilesActionManager.setFolders(driveDetectionManager.SourcePath);


                    FilesActionManager.SetFiles();
                    tvDirectories.Visibility = (cbIsShowFolders.IsChecked.Value ? Visibility.Visible : Visibility.Hidden);
                    Cursor = Cursors.Arrow;
                    Popup.Hide();
                }
               
                setUIPagesInfo();

                pnlAffectAll.Visibility = Visibility.Visible;
                lvPicShow.Visibility = Visibility.Visible;

                // this.txtBlkStartMsg.Visibility = Visibility.Hidden;
                // fTransfer = new FileTransfer();
                cbIsShowFolders.IsEnabled = false;
                
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        void AsyncWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.Dispatcher.Invoke(new Action(()=>{
            if (FilesActionManager.Pages.Current.Count == 0)
            {
                txtBlkStartMsg.Text = "לא נמצאו תמונות בהתקן זה";
                txtBlkStartMsg.Visibility = System.Windows.Visibility.Visible;
                lvPicShow.Visibility = System.Windows.Visibility.Hidden;
                Popup.Hide();
            }
            }));
        }

        public void PortableDevice_DoWork(Object sender, DoWorkEventArgs e)
        {
            DriveDetectorEventArgs dde = e.Argument as DriveDetectorEventArgs;
            PortableDeviceFolder folder = dde.PortableDevice.GetContents();
            //var tempFolder = "c:\\" + new Random().Next().ToString();
            Directory.CreateDirectory(dde.Drive);
            int count = 0;
            int PicturesPerPage = Configuration.ConfigurationManager.ItemsPerPage;
            BackgroundWorker worker = sender as BackgroundWorker;
            PortableDeviceCollection.SetFoldersAndFiles(dde.PortableDevice, dde.Drive, folder, PhotoGUI.Configuration.ConfigurationManager.ImageExtensions.Split(','), (filePath) =>
            {
                if (worker.CancellationPending)
                {
                    e.Cancel = true;

                }
                else
                {
                    lvPicShow.Dispatcher.Invoke(new Action(() =>
                    {
                        count++;
                        PictureInf pi;
                        if (count < 10)
                            pi = new PictureInf(true);
                        else
                            pi = new PictureInf();
                        pi.DirInfo = new DirectoryInfo(Path.GetDirectoryName(filePath));
                        pi.DestFileInf = new FileInfo(filePath);
                        pi.PicturesCount = 0;
                        FilesActionManager.FilesColls[FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.Add(pi);
                        if (count == PicturesPerPage)
                        {
                            PicturesPerPage += Configuration.ConfigurationManager.ItemsPerPage;
                            FilesActionManager.Pages.Refresh();
                             lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
                            setUIPagesInfo();
                            //lvPicShow.Items.Refresh();

                            setImagesCounts();
                        }
                        //setPictureSize(pi);
                        //temp.Insert(temp.IndexOf(_currentPictureInf), pi);
                        //pages. = new FilesPages(filesColls[currentDirectoryRecord.DirInfo.FullName].Files);

                        Popup.Hide();
                        this.Cursor = Cursors.Arrow;
                    }), DispatcherPriority.Normal, null);
                }
            });

            if (count < PicturesPerPage)
            {
                lvPicShow.Dispatcher.Invoke(new Action(() =>
                {
                    FilesActionManager.Pages.Refresh();
                    lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
                    setUIPagesInfo();
                    setImagesCounts();
                }));
            }
           
        }

        private Image getCurrentWpfImageElement(DependencyObject element)
        {
            var parent = VisualTreeHelper.GetParent(element);
            parent = VisualTreeHelper.GetParent(parent);
            parent = VisualTreeHelper.GetParent(parent);
            parent = VisualTreeHelper.GetParent(parent);
            parent = VisualTreeHelper.GetParent(parent);
            parent = VisualTreeHelper.GetParent(parent);
            var grdParent = VisualTreeHelper.GetChild(parent, 0);
            var img = VisualTreeHelper.GetChild(grdParent, 0);
            return img as Image;
        }

        public void setImagesCounts()
        {
            if (Thread.CurrentThread != Application.Current.Dispatcher.Thread)
            {
                Application.Current.Dispatcher.Invoke(new Action(setImagesCounts), null);
                return;
            }
            topPanel.txtbProductsCount.Text =FilesActionManager.FilesColls.ChoiceProductsCount.ToString();
            topPanel.txtbUnitsCount.Text = FilesActionManager.FilesColls.ChoiceUnitsCount.ToString();
        }

        private void setGrdImagesSize()
        {
            if (isNeedToUpdate)
            {
                defaultImagesSize = (grdAllPage.ColumnDefinitions[1].ActualWidth / defaultImagesFactor);
                isNeedToUpdate = false;
            }
            grmImagesGrid.Width = defaultImagesSize;
            grmImagesGrid.RowDefinitions[0].Height = new GridLength(defaultImagesSize * 0.66);
            //grmImagesGrid.Height = (defaultImagesSize / 2) + 100;
        }
        
        
        #region Events

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            driveDetectionManager = new DriveDetectionManager(this);
            driveDetectionManager.BeforeDriveRemove += new Func<DriveDetectorEventArgs, bool>(driveDetectionManager_BeforeDriveRemove);
            if (ConfigurationManager.IsDemo == "True")
            {
                FilesActionManager.SourcePath = ConfigurationManager.DemoSourcePath;
                loadDrive(new UIAdapter.Managers.DriveDetectorEventArgs()); 
            }
            
            
            StartUI();

        }

        bool driveDetectionManager_BeforeDriveRemove(DriveDetectorEventArgs arg)
        {
           if (wizardLevel != WizardLevel.Finished && wizardLevel != WizardLevel.Idle)
            {
               CloseAllWindows(includeBaseWindow:false);
                PopUpResults result =  Popup.ShowHandlerDialog(" האם אתה בטוח שברצונך לבטל את ההזמנה ?", PopUpMode.YesNo, PopUpMessageMode.Question);
                if (result == PopUpResults.Yes)
                    return true;
                else
                    return false;
           }
           return true;
            
        }

        public void OpenCollageGenerator()
        {
            ComboBox cb = new ComboBox();
          
            cb.ItemsSource = ConfigurationManager.BooksSize.Split(',');
            cb.Height = 35;
            cb.Width = 120;
            cb.FontSize = 15;
            TextBlock tb = new TextBlock();
            tb.Text = "כולל כריכה";
            tb.Margin = new Thickness(4);
            CheckBox chBox = new CheckBox();
            chBox.IsChecked = false;
           PopUpResults result =  Popup.ShowHandlerDialog("אנא בחר גודל", PopUpMode.OkCancel, PopUpMessageMode.Question, new FrameworkElement[]{cb,tb,chBox});
           if (cb.SelectedValue == null) return;
           if (result == PopUpResults.Cancel) return;
           string[] sSize = cb.SelectedValue.ToString().Split('*');
            Collages.MainCollage collage = new Collages.MainCollage(new System.Drawing.SizeF(int.Parse(sSize[1]), int.Parse(sSize[0])), FilesActionManager,chBox.IsChecked.Value);
            collage.BookGenerateFinish += BookGenerateFinish;
            collage.Show();
        }
        [Obfuscation(Exclude = true)]
        private string[] CalendarYearsConfig = ConfigurationManager.CalendarYears.Split(',');
        [Obfuscation(Exclude = true)]
        private string YearHebName = "YearHebName";
        [Obfuscation(Exclude = true)]
        private string YearValue = "YearValue";
        [Obfuscation(Exclude = true)]
        private List<CalendarYear> _calendarYears;
        [Obfuscation(Exclude = true)]
        public List<CalendarYear> CalendarYears
        {
            get
            {
                if (_calendarYears == null)
                {
                    _calendarYears = (from y in CalendarYearsConfig
                                      let thisYear = GetHebrewYearName(int.Parse(y))
                                      select new CalendarYear { YearHebName = thisYear[0] + " - " + thisYear[1], YearValue = y }).ToList();
                }
                return _calendarYears;
            }
        }
        public void OpenCalendarGenerator()
        {
            ComboBox cb = new ComboBox();

            cb.ItemsSource = ConfigurationManager.CalendarSize.Split(',');
            cb.Height = 35;
            cb.Width = 120;
            cb.FontSize = 15;

            ComboBox cbYears = new ComboBox();
            cbYears.DisplayMemberPath = YearHebName;
            cbYears.SelectedValuePath = YearValue;
            cbYears.ItemsSource = CalendarYears;
            cbYears.Height = 35;
            cbYears.Width = 120;
            cbYears.FontSize = 15;
            PopUpResults result = Popup.ShowHandlerDialog("אנא בחר גודל ושנה", PopUpMode.OkCancel, PopUpMessageMode.Question, new FrameworkElement[] { cb,cbYears });
            if (cb.SelectedValue == null) return;
            if (cbYears.SelectedValue == null) return;
            if (result == PopUpResults.Cancel) return;
            string[] sSize = cb.SelectedValue.ToString().Split('*');
            CalendarMain calendar = new CalendarMain(int.Parse(cbYears.SelectedValue.ToString()),new System.Drawing.SizeF(int.Parse(sSize[1]), int.Parse(sSize[0])), FilesActionManager);
            calendar.CalendarGenerateFinish += CalendarGenerateFinish;
            calendar.Show();
        }
        private String[] GetHebrewYearName(int year)
        {
            string[] result = new string[2];
            DateTime dtAnyDateHebrew = new DateTime(year, 1, 1, new System.Globalization.HebrewCalendar());
            result[0] = Calendar.CalendarMain.GetHebrewJewishDateString(dtAnyDateHebrew)[2];
            result[1] = (dtAnyDateHebrew.Year +1).ToString();
            return result;
        }
        private void CalendarGenerateFinish(object sender, CalendarDetailsEventArgs e)
        {
            if (e.CalendarDetails != null)
            {
                string binderImagePath = String.Format("{0}\\{1}", e.CalendarDetails.CalendarFolderPath, e.CalendarDetails.FirstImageFileName);
                PictureInf pi = new PictureInf
                {
                    LoadImage = true,
                    IsEdited = true,
                    DestFileInf = new FileInfo(binderImagePath),
                    PicturesCount = 1,
                    DirInfo = FilesActionManager.CurrentDirectoryRecord.DirInfo,
                    IsCalendar = true,
                    IsSimpleImage = false,
                    CalendarDetails = e.CalendarDetails,

                };

                pi.PictureHeight = pi.ImageSource.Height;
                pi.PictureWidth = pi.ImageSource.Width;
                pi.PictureSizeIndex = -1;

                FilesActionManager.FilesColls[FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.Insert(0, pi);
                // Ami Ask me to do that
                //if (ConfigurationManager.ZeroCurrentPictureCountOnEdit)
                //    FilesActionManager.CurrentPictureInf.PicturesCount = 0;
                //temp.Insert(temp.IndexOf(_currentPictureInf), pi);
                //pages. = new FilesPages(filesColls[currentDirectoryRecord.DirInfo.FullName].Files);
            }
            FilesActionManager.Pages.Refresh();
            lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
            cancelCurrentAsyncAndCreateNewAsyncLoadFiles();
            setUIPagesInfo();
            lvPicShow.Items.Refresh();
            setImagesCounts();
        }

        private void BookGenerateFinish(object sender, Collage.UserControls.BookDetailsEventArgs e)
        {
            if (e.BookDetails != null)
            {
                string binderImagePath = String.Format("{0}\\page_0.jpg", e.BookDetails.AlbumFolderPath);
                PictureInf pi = new PictureInf
                {
                    LoadImage = true,
                    IsEdited = true,
                    DestFileInf = new FileInfo(binderImagePath),
                    PicturesCount = 1,
                    DirInfo = FilesActionManager.CurrentDirectoryRecord.DirInfo,
                    IsBook = true,
                    IsSimpleImage = false,
                    BookDetails = e.BookDetails,
                    BookSize = e.BookDetails.AlbumSize
                };

                pi.PictureHeight = pi.ImageSource.Height;
                pi.PictureWidth = pi.ImageSource.Width;
                pi.PictureSizeIndex = -1;

                FilesActionManager.FilesColls[FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.Insert(0, pi);
                // Ami Ask me to do that
                //if (ConfigurationManager.ZeroCurrentPictureCountOnEdit)
                //    FilesActionManager.CurrentPictureInf.PicturesCount = 0;
                //temp.Insert(temp.IndexOf(_currentPictureInf), pi);
                //pages. = new FilesPages(filesColls[currentDirectoryRecord.DirInfo.FullName].Files);
            }
            FilesActionManager.Pages.Refresh();
            lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
            cancelCurrentAsyncAndCreateNewAsyncLoadFiles();
            setUIPagesInfo();
            lvPicShow.Items.Refresh();
            setImagesCounts();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void btnMaximize_Click(object sender, RoutedEventArgs e)
        {
            lvPicShow.ItemTemplate = FindResource("oneImagePerPage") as DataTemplate;
        }

       [Obfuscation(Exclude = true)]
        private static List<PictureSize> _picturersSize;
        [Obfuscation(Exclude=true)]
        public static List<PictureSize> PicturesSize
        {
            get
            {
                if (_picturersSize == null)
                {
                    IEnumerable coll = ConfigurationManager.PicturesSize.Split((char)44);
                    var x = coll.OfType<String>().Select(((s, index) => new PictureSize { Id = index.ToString(), Name = s })).ToList();
                    _picturersSize = x;
                }
                return _picturersSize;
            }

        }

        private void cbPicturesSizeAll_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (((e.Source as ComboBox).SelectedValue as PictureSize).Id.ToString() == "-1") return;
            var pisRes = from pis in FilesActionManager.FilesColls.DirAndFiles
                         from pi in pis.Files
                         where pi.PicturesCount > 1
                         select pi;

            if (pisRes.Count() >= 5)
            {
                var result = Popup.ShowHandlerDialog("את/ה הולך לבטל את כל הבחירה הקודמת, האם ברצונך לבחור את כל התמונות ?", PopUpMode.YesNo, PopUpMessageMode.Caution);
                if (result == PopUpResults.No)
                    return;
            }
            FilesActionManager.PicturesSizeAll(int.Parse(((e.Source as ComboBox).SelectedValue as PictureSize).Id.ToString()));
        }

       

        private void numImagesCountAll_ValueChange(object sender, EventArgs e)
        {
            NumericEntryControl nec = sender as NumericEntryControl;
            if (nec.Value == null) return;

            if (nec == null) return;
            ObservableCollection<PictureInf> pis = FilesActionManager.FilesColls[FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files;
            foreach (PictureInf pi in pis)
            {
                pi.PicturesCount = nec.Value.Value;
            }
            setImagesCounts();
        }

        public void btnMaximizeAll_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;

            if (((btn.Content as DockPanel).Children[1] as TextBlock).Text == "הגדל")
            {
                setMinimizeOrMaximizeView(btn, false);
            }
            else if (((btn.Content as DockPanel).Children[1] as TextBlock).Text == "הקטן")
            {
                setMinimizeOrMaximizeView(btn, true);
            }

        }

        private void setMinimizeOrMaximizeView(Button btn, bool doMinimize)
        {
            if (doMinimize)
            {
                ((btn.Content as DockPanel).Children[1] as TextBlock).Text = "הגדל";
                ((btn.Content as DockPanel).Children[0] as Image).Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/1328101984_Zoom-in.png");
                defaultImagesFactor = 3.5;
                isNeedToUpdate = true;
                lvPicShow.ItemTemplate = null;
                lvPicShow.ItemTemplate = Resources["iconTemplate"] as DataTemplate;
               
            }
            else
            {
                ((btn.Content as DockPanel).Children[1] as TextBlock).Text = "הקטן";
                ((btn.Content as DockPanel).Children[0] as Image).Source = FilesUtils.setImageSourceFromResource("/PhotoGUI;component/resources/1328101985_Zoom-out.png");
                defaultImagesFactor = 1.1;
                isNeedToUpdate = true;
                lvPicShow.ItemTemplate = null;
                lvPicShow.ItemTemplate = Resources["iconTemplate"] as DataTemplate;
            }
            PicShowScrollViewer.ScrollToVerticalOffset(0);
        }

        private void tvDirectories_ItemSelected(object sender, RoutedEventArgs e)
        {
            if (tvDirectories.ItemsSource == null)
                return;
            TreeViewItem tvi = e.OriginalSource as TreeViewItem;
            
            if (cbIsShowFolders.IsChecked.HasValue && !cbIsShowFolders.IsChecked.Value && FilesActionManager.SourcePath != (tvi.Header as DirectoryRecord).DirInfo.Name) return;
            FilesActionManager.CurrentDirectoryRecord = (tvi.Header as DirectoryRecord);
            tvDirectories.IsEnabled = false; 
            
            pnlAffectAll.cbPicturesSizeAll.SelectedIndex = 0;
            pnlAffectAll.numImagesCountAll.Value = null;
           // grdProgressBar.Visibility = Visibility.Visible;
            txtBlkStartMsg.Visibility = System.Windows.Visibility.Hidden;
            
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            FilesActionManager.DirectorySelected(FilesActionManager.CurrentDirectoryRecord);
            //DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new Func<object>(SetAsyncImages));
            //op.Completed += new EventHandler(op_Completed);
        }

       
        private void DirectorySelectedCompleted()
        {
            if (FilesActionManager.Pages.Current.Count == 0)
            {
                txtBlkStartMsg.Text = "לא נמצאו תמונות בתיקיה המבוקשת";
                txtBlkStartMsg.Visibility = System.Windows.Visibility.Visible;
                lvPicShow.Visibility = System.Windows.Visibility.Hidden;
            }
            else
            {
                txtBlkStartMsg.Visibility = System.Windows.Visibility.Hidden;
                lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
                cancelCurrentAsyncAndCreateNewAsyncLoadFiles();
                lvPicShow.Visibility = System.Windows.Visibility.Visible;
                PicShowScrollViewer.ScrollToVerticalOffset(0);
            }
            setUIPagesInfo();
            //lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
            //lvPicShow.Visibility = Visibility.Visible;
            //txtBlkStartMsg.Visibility = Visibility.Hidden;
            //grdProgressBar.Visibility = Visibility.Hidden;
            Popup.Hide();
            tvDirectories.IsEnabled = true;
            //if (tvDirectories.Items.Count > 0)
            //{
            //    FilesActionManager.DirectorySelected(tvDirectories.Items[0] as DirectoryRecord);
            //}
        }

        protected void numImagesCount_ValueChange(object sender, EventArgs e)
        {
            this.setImagesCounts();
            NumericEntryControl enCtrl = sender as NumericEntryControl;
            if (enCtrl == null) return;
            PictureInf picInf = enCtrl.DataContext as PictureInf;
            if (picInf == null) return;
            if (picInf.PicturesCount > 0 && picInf.DestFileInf == null)
            {
                FilesActionManager.FileTransferManager.CopyToTempAsync(picInf.FileInf.FullName, picInf, fTransfer_onFinish);
            }
        }

        void fTransfer_onFinish(object sender,EventArgs e){}

       
        void CopyAllFiles_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            BackgroundWorker bw = sender as BackgroundWorker;
            if (!bw.CancellationPending)
            {
                copyAllFilesInProgress = false;
                if (wizardLevel == WizardLevel.Finished)
                    Print();
            }
            bw.Dispose();
        }
        

        private void btnNext1_Click(object sender, RoutedEventArgs e)
        {
            if (FilesActionManager.FilesColls.ChoiceProductsCount == 0 && FilesActionManager.FilesColls.AlbumsProductCount == 0 && FilesActionManager.FilesColls.CalendarProductCount==0)
            {
                return;
            }

            if (wizardLevel == WizardLevel.FilesChoose)
            {
                PopUpResults result = Popup.ShowHandlerDialog("האם אתה בטוח שברצונך לסיים את ההזמנה ?", PopUpMode.YesNo, PopUpMessageMode.Question);
                if (result == PopUpResults.No) return;

                AsyncManager.CancelWorker("LoadImageFiles");
                grdCustomerDetails.Visibility = Visibility.Visible;
                txtCustomerName.Focus();
                lvPicShow.Visibility = Visibility.Hidden;
                pnlAffectAll.Visibility = Visibility.Hidden;
                btnNext1.Content = "סיום הזמנה";
                copyAllFilesInProgress = true;
                Async.AsyncManager.CancelAllWorkers();
                FilesActionManager.FileTransferManager.CopyAllFilesOnEndingAsync(FilesActionManager.FilesColls, CopyAllFiles_RunWorkerCompleted);
                wizardLevel++;
            }
            else if (wizardLevel == WizardLevel.FillDetails)
            {
                FilesActionManager.FileTransferManager.summarize.CustomerName = txtCustomerName.Text;
                FilesActionManager.FileTransferManager.summarize.CustomerPhone = txtCustomerPhone.Text;
                FilesActionManager.FileTransferManager.summarize.CustomerAddress = txtCustomerAddress.Text;
                btnNext1.Visibility = Visibility.Hidden;
                if (!copyAllFilesInProgress)
                {
                    wizardLevel++;
                    Print();
                }
                else
                {
                    tvDirectories.ItemsSource = null;
                    grdCustomerDetails.Visibility = Visibility.Hidden;
                    txtBlkStartMsg.Visibility = Visibility.Visible;
                    txtBlkStartMsg.Text = "אנא המתן להשלמת הפעולה";
                    wizardLevel++;
                }
                
                
            }
       }

        //void p_OnResult(object sender, PopUpResultEventArgs arg2)
        //{
        //    PopUpResults result = arg2.PopUpResult;

        //}

        private void Print()
        {
            if (Thread.CurrentThread != Application.Current.Dispatcher.Thread)
            {
                Application.Current.Dispatcher.Invoke(new Action(Print));
                return;
            }
            if (isPrinted == true) return;
            isPrinted = true;
            FilesActionManager.FileTransferManager.summarize.Shiny = (rbShiny.IsChecked.Value ? "מבריק" : "מט");
            FilesActionManager.FileTransferManager.summarize.WhiteBorder = (cbWhiteBorder.IsChecked.Value ? "כן" : "לא");
            string filePath = WriteCustomerInfo();

                LptPrint(filePath);
                Finish();
                return;
           
/*
            lvPrintSummarize.ItemsSource = new Summarize[] { FilesActionManager.FileTransferManager.summarize };
            lvPrintCustomerDetails.ItemsSource = new Summarize[] { FilesActionManager.FileTransferManager.summarize };
            lvPrintSummarizeDetails.ItemsSource = FilesActionManager.FileTransferManager.summarize.SummarizeDetails;
           // ListView lv = VisualTreeHelper.GetChild(lvPrintSummarizeDetails, 0) as ListView;
           //lv.ItemsSource = fTransfer.summarize.SummarizeDetails.    
            PrintDialog dialog = new PrintDialog();
            grdPrint.Visibility = Visibility.Visible;
            FlowDocument fd = new FlowDocument();
            fd.FlowDirection = FlowDirection.RightToLeft;
            Grid parent = grdPrint.Parent as Grid;
            if (parent != null)
                parent.Children.Remove(grdPrint);
            BlockUIContainer ui = new BlockUIContainer(grdPrint);
            fd.Blocks.Add(ui);
            DocumentPaginator paginator = (fd as IDocumentPaginatorSource).DocumentPaginator;
             dialog.PrintDocument(paginator, "נתוני הזמנה");
            if(grdPrint.Parent != null)
                (grdPrint.Parent as BlockUIContainer).Child = null;
            Finish();
  */
        }

        private void LptPrint(string filePath)
        {
            ProcessStartInfo si = new ProcessStartInfo();
            si.CreateNoWindow = true;
            si.WindowStyle = ProcessWindowStyle.Hidden;
            si.FileName = "notepad";
            si.Arguments = " /p " + filePath;
            Process p = Process.Start(si);
            p.Close();
            
        }

        private string WriteCustomerInfo()
        {
            string content =
            String.Format("שם לקוח : {0} \r\n טלפון : {1} \r\n כתובת : {2} \r\n",txtCustomerName.Text,txtCustomerPhone.Text,txtCustomerAddress.Text);
            return FilesActionManager.FileTransferManager.WriteCustomerInfo(content);
        }

        private void Finish()
        {
            txtBlkStartMsg.Text = FINISH_MESSAGE;
            PicShowScrollViewer.ScrollToVerticalOffset(0);
            tvDirectories.ItemsSource = null;
            grdCustomerDetails.Visibility = Visibility.Hidden;
            pnlPagesInfo.Visibility = System.Windows.Visibility.Hidden;
            grdProgressBar.Visibility = Visibility.Hidden;
            btnNext1.Content = "המשך";
            txtBlkStartMsg.Visibility = Visibility.Visible;
            FilesActionManager.Finish();
            resetPagesInfo();
            //filesColls = new PicturesInfCollection();
            isPrinted = false;
            txtCustomerName.Text = String.Empty;
            txtCustomerPhone.Text = String.Empty;
            txtCustomerAddress.Text = String.Empty;
            copyAllFilesInProgress = false;
            pnlAffectAll.cbPicturesSizeAll.SelectedIndex = 0;
            pnlAffectAll.numImagesCountAll.Value = null;
            cbIsShowFolders.IsChecked = false;
            setMinimizeOrMaximizeView(pnlAffectAll.btnMaximizeAll, true);
            wizardLevel = WizardLevel.Idle;

        }

        void _timer_Tick(object sender, EventArgs e)
        {
           if(_timer != null)
                _timer.Stop();
            _timer = null;
            if(wizardLevel == WizardLevel.Idle)
                btnStart.Visibility = System.Windows.Visibility.Visible;
            txtBlkStartMsg.Text = START_MESSAGE;
            
            if(driveDetectionManager!=null)
                driveDetectionManager.Finish();// dd_DeviceRemoved(this, new DriveDetectorEventArgs() { Drive = sourcePath });
        }

        #endregion

        private void grdIconTemplate_Loaded(object sender, RoutedEventArgs e)
        {
            grmImagesGrid = sender as Grid;
            setGrdImagesSize();
        }


        
        
        private void btnEditImage_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            //Popup = new PopupWrapper();
            Popup.ShowHandlerDialogWithoutResult("אנא המתן...", PopUpMode.None, PopUpMessageMode.Message);
            DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background,new Action<Button>(openEditMode),b);
            op.Wait();
            Popup.Hide();
            //BordersCollection borderColl = new BordersCollection(image);
            //borderColl.ItemSelected += borderColl_ItemSelected;
            //borderColl.ShowDialog();
        }

        private void openEditMode(Button b)
        {
            try
            {
                FilesActionManager.CurrentPictureInf = b.DataContext as PictureInf;
                if (FilesActionManager.CurrentPictureInf == null) return;

                //Image currentImg = getCurrentWpfImageElement(b);
                PictureInf current = b.DataContext as PictureInf;
                //FilesActionManager.CurrentImage = currentImg;
                //if (currentImg == null || currentImg.Source == null) return;
                string filePath = FilesActionManager.CurrentPictureInf.FileInf.FullName;// currentImg.Source.ToString().Substring(8);
                PictureSize ps = _picturersSize.ElementAt(FilesActionManager.CurrentPictureInf.PictureSizeIndex);
                string[] size = ps.Name.Split('*');
                int height = 0, width = 1;
                if (current.ImageSource.Height > current.ImageSource.Width)//(currentImg.Source.Height > currentImg.Source.Width)
                {
                    height = 1;
                    width = 0;
                }
                System.Drawing.PointF pf = PhotoManip.ImageProcessor.ConvertCMToPixels(float.Parse(size[height]), float.Parse(size[width]));
                System.Drawing.Bitmap image = (System.Drawing.Bitmap)PhotoManip.ImageProcessor.Resize(System.Drawing.Bitmap.FromFile(filePath), pf.X * 2, pf.Y * 2); //(System.Drawing.Bitmap)System.Drawing.Bitmap.FromFile(filePath);
                AdvancedEdit.MainWindow mainWin = new AdvancedEdit.MainWindow((System.Drawing.Bitmap)System.Drawing.Bitmap.FromFile(filePath), (System.Drawing.Bitmap)System.Drawing.Bitmap.FromFile(filePath), new System.Drawing.SizeF(float.Parse(size[width]), float.Parse(size[height])),LastBorder);
                mainWin.ItemSelected += new AdvancedEdit.ItemSelectedHandler(mainWin_ItemSelected);

                mainWin.ShowDialog();
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
            }
        }

        /// <summary>
        /// new AdvancedEditor
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="e"></param>
        void mainWin_ItemSelected(object Sender, Helpers.ItemSelectedEventArgs e)
        {
            SetImageReturnFromAdvancedEdit(e);
        }

        /// <summary>
        /// old AdvancedEditor
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="e"></param>
        void borderColl_ItemSelected(object Sender, Helpers.ItemSelectedEventArgs e)
        {
            SetImageReturnFromAdvancedEdit(e);
        }

        private void SetImageReturnFromAdvancedEdit(Helpers.ItemSelectedEventArgs e)
        {
            if (e.EditImageInfo.ItemSelected == null /*|| FilesActionManager.CurrentImage == null*/) return;
            string filePath = FilesActionManager.CurrentPictureInf.FileInf.FullName;
            string outputFile = FilesActionManager.FileTransferManager.CopyToTemp(e.EditImageInfo.ItemSelected, filePath,32,100L);
            //FilesActionManager.CurrentImage.Source = FilesUtils.setImageSource(outputFile);
            LastBorder = e.EditImageInfo.LastBorder;
            //ObservableCollection<PictureInf> temp = lvPicShow.ItemsSource as ObservableCollection<PictureInf>;
            PictureInf pi = new PictureInf(true)
            {
                LoadImage = true,
                IsEdited=true,
                DestFileInf = new FileInfo(outputFile),
                PicturesCount = 1,
                DirInfo = FilesActionManager.CurrentDirectoryRecord.DirInfo,
                
            };
            pi.IsWithBorder = (e.EditImageInfo.IsWithBorder || FilesActionManager.CurrentPictureInf.IsWithBorder);
            if (e.EditImageInfo.IsPassport)
            {
                pi.PictureSizeIndex = int.Parse(PicturesSize.SingleOrDefault(ps => ps.Name.Contains("15") && ps.Name.Contains("10")).Id);
                pi.PassportType = e.EditImageInfo.PassportType;
            }
            else
                pi.PictureSizeIndex = FilesActionManager.CurrentPictureInf.PictureSizeIndex;
            pi.IsGrayScale = e.EditImageInfo.IsGrayScale;
            pi.IsSepia = e.EditImageInfo.IsSepia;
            pi.IsRotated = e.EditImageInfo.IsRotated;
            pi.IsPassport = e.EditImageInfo.IsPassport;
            FilesActionManager.FilesColls[FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.Insert(
                 FilesActionManager.FilesColls[FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.IndexOf(FilesActionManager.CurrentPictureInf), pi);
            // Ami Ask me to do that
            if(ConfigurationManager.ZeroCurrentPictureCountOnEdit )
                FilesActionManager.CurrentPictureInf.PicturesCount = 0;
            setPictureSize(pi);
            //temp.Insert(temp.IndexOf(_currentPictureInf), pi);
            //pages. = new FilesPages(filesColls[currentDirectoryRecord.DirInfo.FullName].Files);
            FilesActionManager.Pages.Refresh();
            lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
            setUIPagesInfo();
            lvPicShow.Items.Refresh();
            setImagesCounts();
        }

        private void lvPicShow_SourceUpdated(object sender, System.Windows.Data.DataTransferEventArgs e)
        {
           
        }

        private void cbIsShowFolders_Checked(object sender, RoutedEventArgs e)
        {
            grdAllPage.ColumnDefinitions[0].Width = new GridLength(140);
            tvDirectories.Visibility = Visibility.Visible;
            SetFilesManager(true);
          
        }

        private void cbIsShowFolders_Unchecked(object sender, RoutedEventArgs e)
        {
            grdAllPage.ColumnDefinitions[0].Width = new GridLength(0);
            tvDirectories.Visibility = Visibility.Hidden;
            SetFilesManager(false);
        }

        private void SetFilesManager(bool IsDirectoryDriven)
        {
            if (IsDirectoryDriven)
                FilesActionManager = new FilesActionManagerFolders();
            else
                FilesActionManager = new FilesActionManager();
            FilesActionManager.DirectorySelectedCompleted += DirectorySelectedCompleted;
            FilesActionManager.CurrentState += CurrentState;
            FilesActionManager.SetFilesCompleted += SetFilesCompleted;
            FilesActionManager.SetFoldersCompleted += SetFoldersCompleted;
           // FilesActionManager.MakeBorderToAllCompleted += MakeBorderToAllCompleted;
            FilesActionManager.MakeEffectToAllCompleted += AddEffectToAll_RunWorkerCompleted;
            FilesActionManager.Pages.PageChange += setUIPagesInfo;
        }

        public void CurrentState(ProgressState state)
        {
            if (Thread.CurrentThread != Application.Current.Dispatcher.Thread)
            {
                Application.Current.Dispatcher.Invoke(new Action<ProgressState>(CurrentState), state);
                return;
            }
            txtblkDetails.Text = String.Format("{0} מתוך {1}",state.CurrentItemIndex.ToString(),state.ItemsCount.ToString());
            lvPicShow.Items.Refresh();
        }

        private void SetFoldersCompleted(ObservableCollection<DirectoryRecord> directories)
        {
            if (cbIsShowFolders.IsChecked.Value)
            {
                if (Thread.CurrentThread != Application.Current.Dispatcher.Thread)
                {
                    Application.Current.Dispatcher.Invoke(new Action<ObservableCollection<DirectoryRecord>>(SetFoldersCompleted), directories);
                    return;
                }
                tvDirectories.ItemsSource = directories;
                TreeViewItem tvi = tvDirectories.Items[0] as TreeViewItem;
                if (tvi != null)
                    tvi.IsExpanded = true;
            }
            
        }

        private void SetFilesCompleted(ObservableCollection<PictureInf> files)
        {
            if (Thread.CurrentThread != Application.Current.Dispatcher.Thread)
            {
                Application.Current.Dispatcher.Invoke(new Action<ObservableCollection<PictureInf>>(SetFilesCompleted), files);
                return;
            }
            if (files.Count == 0 && isDevice==false)
            {
                Logger.Logger.Current.WriteToFile("not found files in " + driveDetectionManager.SourcePath);
                txtBlkStartMsg.Text = "לא נמצאו תמונות בהתקן זה";
                txtBlkStartMsg.Visibility = System.Windows.Visibility.Visible;
                lvPicShow.Visibility = System.Windows.Visibility.Hidden;
            }
            else
            {
               txtBlkStartMsg.Visibility = System.Windows.Visibility.Hidden ;
                if(!isDevice)
                lvPicShow.ItemsSource = files;
                lvPicShow.Visibility = System.Windows.Visibility.Visible;
            }
        }

        void AddEffectToAll_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            if (worker != null && !worker.CancellationPending)
            {
                if (FilesActionManager != null && FilesActionManager.Pages != null)
                {
                    FilesActionManager.Pages.Refresh();
                    lvPicShow.ItemsSource = FilesActionManager.Pages.Current;
                }
                setUIPagesInfo();
                lvPicShow.Items.Refresh();
                grdProgressBar.Visibility = Visibility.Hidden;
                setImagesCounts();
            }
            if(worker != null)
                worker.Dispose();
        }

 

      public void MoveNextPage()
      {
          if (!FilesActionManager.Pages.isLastPage)
          {
              lvPicShow.ItemsSource = FilesActionManager.Pages.MoveNext;
              cancelCurrentAsyncAndCreateNewAsyncLoadFiles();
              pnlPagesInfo.cbPageChooser.SelectionChanged -= pnlPagesInfo.cbPageChooser_SelectionChanged;
              pnlPagesInfo.cbPageChooser.SelectedIndex = FilesActionManager.Pages.CurrentPageIndex;
              pnlPagesInfo.cbPageChooser.SelectionChanged += pnlPagesInfo.cbPageChooser_SelectionChanged;
              PicShowScrollViewer.ScrollToVerticalOffset(0);
             // grdProgressBar.Visibility = Visibility.Hidden;
              pnlPagesInfo.btnPreviousPage.IsEnabled = true;
              pnlPagesInfo.btnNextPage.IsEnabled = true;
              setUIPagesInfo();
          }
          if (FilesActionManager.Pages.isLastPage)
          {
              pnlPagesInfo.btnNextPage.IsEnabled = false;
          }
          
      }

      public void MoveToSpecificPage(int pageIndex)
      {

          lvPicShow.ItemsSource = FilesActionManager.Pages.MoveTo(pageIndex);
          PicShowScrollViewer.ScrollToVerticalOffset(0);
          // grdProgressBar.Visibility = Visibility.Hidden;
          pnlPagesInfo.btnPreviousPage.IsEnabled = true;
          pnlPagesInfo.btnNextPage.IsEnabled = true;
          setUIPagesInfo();
          pnlPagesInfo.btnPreviousPage.IsEnabled = (!FilesActionManager.Pages.isFirstPage);
          pnlPagesInfo.btnNextPage.IsEnabled = (!FilesActionManager.Pages.isLastPage);
          cancelCurrentAsyncAndCreateNewAsyncLoadFiles();
      }

      

      private void cancelCurrentAsyncAndCreateNewAsyncLoadFiles()
      {

          if (FilesActionManager.Pages.Current[FilesActionManager.Pages.Current.Count-1].ImageSource == null)
          {
              AsyncWorkerState result = Async.AsyncManager.GetWorkerState(w => w.AsyncWorkerName.StartsWith("LoadImageFiles") && !w.IsDispose);
              if (result != null)
              {
                  result.AsyncWorker.CancelAsync();
              }
              new LoadImagesFiles().LoadFilesAsync(new LoadFilesAsyncProperties() { Files = FilesActionManager.Pages.Current, FromIndex = 0, Pages = FilesActionManager.Pages });
              
          }
      }

        public void MovePreviousPage()
        {
            if (!FilesActionManager.Pages.isFirstPage)
            {
                lvPicShow.ItemsSource = FilesActionManager.Pages.MovePrevious;
                cancelCurrentAsyncAndCreateNewAsyncLoadFiles();
                pnlPagesInfo.cbPageChooser.SelectionChanged -= pnlPagesInfo.cbPageChooser_SelectionChanged;
                pnlPagesInfo.cbPageChooser.SelectedIndex = FilesActionManager.Pages.CurrentPageIndex;
                pnlPagesInfo.cbPageChooser.SelectionChanged += pnlPagesInfo.cbPageChooser_SelectionChanged;
                PicShowScrollViewer.ScrollToVerticalOffset(0);
                //grdProgressBar.Visibility = Visibility.Hidden;
                pnlPagesInfo.btnNextPage.IsEnabled = true;
                pnlPagesInfo.btnPreviousPage.IsEnabled = true;
                setUIPagesInfo();

            }
            if (FilesActionManager.Pages.isFirstPage)
            {
                pnlPagesInfo.btnPreviousPage.IsEnabled = false;
            }
            
        }

        private void resetPagesInfo()
        {
            pnlPagesInfo.cbPageChooser.ItemsSource = null;
        }

        private void btnStart_Click(object sender, RoutedEventArgs e)
        {
            if (driveDetectionManager.ManualDriveDetective())
            {
                OnDriveArraived(sender, new UIAdapter.Managers.DriveDetectorEventArgs());
            }
        }

        public void OnDriveArraived(object sender, UIAdapter.Managers.DriveDetectorEventArgs e)
        {
            btnStart.Visibility = Visibility.Hidden;
            Thread.Sleep(10);
            FilesActionManager.Finish();
            loadDriveAsync(e);
        }


        public void OnDriveRemoved(object sender, UIAdapter.Managers.DriveDetectorEventArgs e)
        {
            if (wizardLevel != WizardLevel.Finished && wizardLevel != WizardLevel.Idle)
            {
                
                txtBlkStartMsg.Text = CANCEL_MESSAGE;
                btnStart.Visibility = System.Windows.Visibility.Hidden;
                _timer = new DispatcherTimer();
                _timer.Interval = new TimeSpan(0, 0, 5);
                _timer.Tick += new EventHandler(_timer_Tick);
                _timer.Start();

            }
            if (e.IsDevice)
            {
                var action = new Action(() => Process.Start("cmd.exe", "/c " + @"rmdir /s/q " + e.Drive));
                action.BeginInvoke(null, null);
            }
            AsyncManager.CancelAllWorkers();
            isDevice = false;
            Popup.Hide();
            CloseAllWindows();
            resetPagesInfo();
            StartUI();
        }

        private void grdIconTemplate_MouseUp(object sender, MouseButtonEventArgs e)
        {
            var elem = sender as Grid;
            PictureInf CurrentPictureInf = elem.DataContext as PictureInf;
            if (CurrentPictureInf == null) return;
              
           //NumericEntryControl nec = getPictureNumericEntryControl(elem);
           
           if (CurrentPictureInf.PicturesCount > 1)
           {
               PopUpResults result = Popup.ShowHandlerDialog("לתמונה זו נבחר יותר מעותק אחד להדפסה, האם אתה בטוח שברצונך לבטל את הדפסת התמונה", PopUpMode.YesNo, PopUpMessageMode.Caution);
               if (result != PopUpResults.Yes) return;
               CurrentPictureInf.PicturesCount = 0;
           }
           else if (CurrentPictureInf.PicturesCount == 1)
               CurrentPictureInf.PicturesCount = 0;
           else
               CurrentPictureInf.PicturesCount = 1;


           setImagesCounts();

        }

        private NumericEntryControl getPictureNumericEntryControl(Grid element)
        {
            var elem = VisualTreeHelper.GetChild(element,1);
            elem = VisualTreeHelper.GetChild(elem, 0);
            elem = VisualTreeHelper.GetChild(elem, 0);
            elem = VisualTreeHelper.GetChild(elem, 0);
            NumericEntryControl nec = VisualTreeHelper.GetChild(elem, 2) as NumericEntryControl;
            return nec;
        }

        private void cbPicturesSize_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ComboBox cbPicturesSize = sender as ComboBox;
            PictureSize size = cbPicturesSize.SelectedItem as PictureSize;
            PictureInf pi = cbPicturesSize.DataContext as PictureInf;
            string[] sizeArray = size.Name.Split('*');
            if (pi.ImageSource.Height > pi.ImageSource.Width)
            {
                pi.PictureHeight = int.Parse(sizeArray[1]) * 10;
                pi.PictureWidth = int.Parse(sizeArray[0]) * 10;
            }
            else
            {
                pi.PictureHeight = int.Parse(sizeArray[0]) * 10;
                pi.PictureWidth = int.Parse(sizeArray[1]) * 10;
            }
               
        }

        private void setPictureSize(PictureInf pi)
        {
            try
            {
                if (pi == null) return;
                if (pi.PictureSizeIndex < 0) return;
                PictureSize size = PicturesSize[pi.PictureSizeIndex];
                if (size == null) return;
                string[] sizeArray = size.Name.Split('*');
                if (pi.ImageSource.Height > pi.ImageSource.Width)
                {
                    pi.PictureHeight = int.Parse(sizeArray[1]) * 10;
                    pi.PictureWidth = int.Parse(sizeArray[0]) * 10;
                }
                else
                {
                    pi.PictureHeight = int.Parse(sizeArray[0]) * 10;
                    pi.PictureWidth = int.Parse(sizeArray[1]) * 10;
                }
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex, "Window1.setPictureSize");
            }
        }

        private void btnCancelOrder_Click(object sender, RoutedEventArgs e)
        {
            OnDriveRemoved(this, new DriveDetectorEventArgs());

        }

        
    }



}

