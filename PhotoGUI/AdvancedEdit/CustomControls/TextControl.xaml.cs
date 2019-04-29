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
using System.Windows.Markup;
using System.Globalization;
using PhotoGUI.Helpers;
using PhotoGUI.Helpers.Misc;
using PhotoGUI.Helpers.Interfaces;


namespace AdvancedEdit.CustomControls
{
    /// <summary>
    /// Interaction logic for TextControl.xaml
    /// </summary>
    public partial class TextControl : Grid
    {
        ITextControl ParentCtrl;
        public TextControl()
        {
            InitializeComponent();
        }

        private void btnAddTextImageCancel_Click(object sender, RoutedEventArgs e)
        {
            ParentCtrl.SetUIMode(WindowMode.EditImage);
        }

        private void btnAddTextImageOK_Click(object sender, RoutedEventArgs e)
        {
            TextRange textRange = new TextRange(rtbTextImage.Document.ContentStart, rtbTextImage.Document.ContentEnd);
            string colorName = (lbColorsList.SelectedItem != null ? (lbColorsList.SelectedItem as System.Reflection.PropertyInfo).Name : "Black");
            ParentCtrl.AddText(textRange.Text, rtbTextImage.Document.FontFamily,
                 new FontSize() { Size = (int)(rtbTextImage.Document.FontSize) }, (Color)ColorConverter.ConvertFromString(colorName));
        }

        private void lbColorsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (lbColorsList.SelectedItem == null) return;
            string colorName = (lbColorsList.SelectedItem as System.Reflection.PropertyInfo).Name;
            if (colorName == null) return;
            rtbTextImage.Document.Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString((colorName)));
        }

        //private void lbFontSizeList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        //{
        //    if (lbFontSizeList.SelectedItem == null) return;
        //    FontSize fs = lbFontSizeList.SelectedItem as FontSize;
        //    if (fs == null) return;
        //    rtbTextImage.Document.FontSize = fs.Size;
        //}

        private void lbFontsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            rtbTextImage.Document.FontFamily = (lbFontsList.SelectedItem as FontFamilyListItem).FontFamily;
        }

        private void grdAddTextImage_Loaded(object sender, RoutedEventArgs e)
        {
            InitializeFontFamilyList();
            InitializeColorsList();
            //InitializeFontSizeList();
            rtbTextImage.Document.FontSize = 20;
            rtbTextImage.Document.Language = XmlLanguage.GetLanguage(CultureInfo.CurrentCulture.IetfLanguageTag);
            rtbTextImage.Document.Focus();
            ParentCtrl = Window.GetWindow(this) as ITextControl;
         }

        private void InitializeFontFamilyList()
        {
            ICollection<FontFamily> familyCollection = Fonts.SystemFontFamilies;
            if (familyCollection != null)
            {
                FontFamilyListItem[] items = new FontFamilyListItem[familyCollection.Count];

                int i = 0;

                foreach (FontFamily family in familyCollection)
                {
                    items[i++] = new FontFamilyListItem(family);
                }

                Array.Sort<FontFamilyListItem>(items);

                foreach (FontFamilyListItem item in items)
                {
                    lbFontsList.Items.Add(item);
                }
            }
        }

        private void InitializeColorsList()
        {
            lbColorsList.ItemsSource = typeof(Colors).GetProperties();
        }

        //private void InitializeFontSizeList()
        //{
        //    FontSize[] size = new FontSize[200];
        //    for (int i = 0; i < size.Count(); i++)
        //    {
        //        size[i] = new FontSize();
        //        size[i].Size = (i + 20);
        //    }
        //    lbFontSizeList.ItemsSource = size;

        //}

       
    }
}
