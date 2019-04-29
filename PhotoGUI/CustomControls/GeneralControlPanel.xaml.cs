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
using System.Windows.Navigation;
using System.Windows.Shapes;
using UIAdapter.Managers.BaseClasses;
using WpfCustomContols;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using PhotoGUI.Configuration;
using System.Collections;
using PhotoGUI.Helpers;

namespace PhotoGUI.CustomControls
{
    /// <summary>
    /// Interaction logic for GeneralControlPanel.xaml
    /// </summary>
    public partial class GeneralControlPanel : WrapPanel
    {
        private Window1 parent;
        private static List<PictureSize> _picturersSize;

        public GeneralControlPanel()
        {
            InitializeComponent();
            numImagesCountAll.Value = null;
            setPicturesSizeAllSource();
            this.Loaded += new RoutedEventHandler(GeneralControlPanel_Loaded);
            
        }

        void GeneralControlPanel_Loaded(object sender, RoutedEventArgs e)
        {
            parent = Window.GetWindow(this) as Window1;
        }

        void setPicturesSizeAllSource()
        {
            List<PictureSize> ps = PicturesSize.ToList();
            ps.Insert(0, new PictureSize() { Id = "-1", Name = "" });
            cbPicturesSizeAll.ItemsSource = ps;
        }

        public static List<PictureSize> PicturesSize
        {
            get
            {
                if (_picturersSize == null)
                {
                    IEnumerable coll = ConfigurationManager.PicturesSize.Split(',');
                    var x = coll.OfType<String>().Select(((s, index) => new PictureSize { Id = index.ToString(), Name = s })).ToList();
                    _picturersSize = x;
                }
                return _picturersSize;
            }

        }
        

        private void cbPicturesSizeAll_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (((e.Source as ComboBox).SelectedValue as PictureSize).Id.ToString() == "-1") return;
            parent.FilesActionManager.PicturesSizeAll(int.Parse(((e.Source as ComboBox).SelectedValue as PictureSize).Id.ToString()));
        }

        private void btnGrayScaleAll_Click(object sender, RoutedEventArgs e)
        {
            PopUpResults result = parent.Popup.ShowHandlerDialog("פעולה זו עשויה להמשך מספר דקות בהתאם למספר התמונות , האם ברצונך להמשיך ?", PopUpMode.YesNo, PopUpMessageMode.Question);
            if (result == PopUpResults.Yes)
            {
                parent.grdProgressBar.Visibility = Visibility.Visible;
                parent.txtblkDetails.Text = String.Format("{0} מתוך {1}", "0", parent.FilesActionManager.FilesColls[parent.FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.Count.ToString());
                parent.FilesActionManager.SetEffectToAll(ImageEffect.GrayScale);
            }
        }

        private void numImagesCountAll_ValueChange(object sender, EventArgs e)
        {
            NumericEntryControl nec = sender as NumericEntryControl;
            if (nec == null) return;
            if (nec.Value == null) return;

            var differences = new List<Int32>();
            
            var pisRes = from pics in parent.FilesActionManager.FilesColls.DirAndFiles
                         from pi in pics.Files
                         where pi.PicturesCount > 0
                         select pi;
            
            foreach (PictureInf pi in pisRes)
            {
                if (!differences.Contains(pi.PicturesCount))
                    differences.Add(pi.PicturesCount);
            }

            if (differences.Count() >= 5)
            {
                var result = parent.Popup.ShowHandlerDialog("את/ה הולך לבטל את כל הבחירה הקודמת, האם ברצונך לבחור את כל התמונות ?", PopUpMode.YesNo, PopUpMessageMode.Caution);
                if (result == PopUpResults.No)
                    return;
            }
            
            ObservableCollection<PictureInf> pis = parent.FilesActionManager.FilesColls[parent.FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files;
            foreach (PictureInf pi in pis)
            {
                pi.PicturesCount = nec.Value.Value;
            }
            parent.setImagesCounts();
            
            
        }

        private void btnMaximizeAll_Click(object sender, RoutedEventArgs e)
        {
            parent.btnMaximizeAll_Click(sender, e);
        }

        private void btnAddBorderAll_Click(object sender, RoutedEventArgs e)
        {
            PopUpResults result = parent.Popup.ShowHandlerDialog("פעולה זו עשויה להמשך מספר דקות בהתאם למספר התמונות , האם ברצונך להמשיך ?", PopUpMode.YesNo, PopUpMessageMode.Question);
            if (result == PopUpResults.Yes)
            {
                AddBorderToAll borderColl = new AddBorderToAll();
                borderColl.ItemSelected += AddBorderToAll_ItemSelected;
                borderColl.ShowDialog();
            }
        }


        void AddBorderToAll_ItemSelected(object Sender, ItemSelectedEventArgs e)
        {
            parent.grdProgressBar.Visibility = Visibility.Visible;

            parent.txtblkDetails.Text = String.Format("{0} מתוך {1}", "0", parent.FilesActionManager.FilesColls[parent.FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.Count.ToString());
            parent.FilesActionManager.AddBorderToAll(e.EditImageInfo.ItemSelected);
        }

        private void btnSepiaAll_Click(object sender, RoutedEventArgs e)
        {
            PopUpResults result = parent.Popup.ShowHandlerDialog("פעולה זו עשויה להמשך מספר דקות בהתאם למספר התמונות , האם ברצונך להמשיך ?", PopUpMode.YesNo, PopUpMessageMode.Question);
            if (result == PopUpResults.Yes)
            {
                parent.grdProgressBar.Visibility = Visibility.Visible;
                //lvPicShow.ItemsSource = null;
                parent.txtblkDetails.Text = String.Format("{0} מתוך {1}", "0", parent.FilesActionManager.FilesColls[parent.FilesActionManager.CurrentDirectoryRecord.DirInfo.FullName].Files.Count.ToString());
                parent.FilesActionManager.SetEffectToAll(ImageEffect.Sepia);
                // Action<ImageEffect> action = new Action<ImageEffect>(SetEffectToAll);
                //action.BeginInvoke(ImageEffect.Sepia,new AsyncCallback(AddBorderToAll_Completed), null);
            }
        }

        private void btnAddBook_Click(object sender, RoutedEventArgs e)
        {
            parent.OpenCollageGenerator();
        }

        private void btnAddCalendar_Click(object sender, RoutedEventArgs e)
        {
            parent.OpenCalendarGenerator();
        }

    }
}
