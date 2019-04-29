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
using System.Windows.Threading;
using System.Threading;
using PhotosLoader;

namespace PhotoGUI.CustomControls
{

    public enum PopUpMode
    {
        None,
        Ok,
        OkCancel,
        YesNo,
        YesNoCancel
    }

    public enum PopUpMessageMode
    {
        Question,
        Message,
        Caution,
        Wait
    }

    public enum PopUpResults
    {
        Ok,
        Yes,
        No,
        Cancel,
        Close
    }

    
    /// <summary>
    /// Interaction logic for popupWrapper.xaml
    /// </summary>
    public partial class PopupWrapper : UserControl
    {
        private UIElement _parent;
        private bool _hideRequest = false;
        private PopUpResults _result;
        const string INFO = "exclamation1.png";
        const string CAUTION = "exclamation5.png";
        const string QUESTION = "question2.png";
        const string WAIT = "ajaxloader.gif";
        public void SetParent(UIElement parent)
        {
            _parent = parent;
        }


        #region Message

        public string Message
        {
            get { return (string)GetValue(MessageProperty); }
            set { SetValue(MessageProperty, value); }
        }

        // Using a DependencyProperty as the backing store for Message.
        // This enables animation, styling, binding, etc...
        public static readonly DependencyProperty MessageProperty =
            DependencyProperty.Register(
                "Message", typeof(string), typeof(PopupWrapper), new UIPropertyMetadata(string.Empty));

        #endregion


        public void ShowHandlerDialogWithoutResult(string message, PopUpMode popupMode, PopUpMessageMode popupMessageMode)
        {
            Message = message;
            pnlElement.Children.Clear();
            if(grdPage.RowDefinitions.Count == 3)
                
                grdPage.RowDefinitions.RemoveAt(1);
            calcHeight();
            setPopupMessageImagesSource(popupMessageMode);
            Visibility = Visibility.Visible;
            _parent.IsEnabled = false;
        }

        private void calcHeight()
        {
            Measure((Parent as Grid).DesiredSize);
            Height += 20;
            //int count = (Message.Length>15? (Message.Length/15):1);
           // int height = (pnlElement.Children.Count > 0) ? 110 : 60;
           // Height = (height + (count * 30));
        }

        public PopUpResults ShowHandlerDialog(string message)
        {
            return ShowHandlerDialog(message, PopUpMode.Ok, PopUpMessageMode.Message);
        }

        public PopUpResults ShowHandlerDialog(string message, PopUpMode popupMode, PopUpMessageMode popupMessageMode,FrameworkElement [] elements = null )
        {
            Message = message;
            pnlElement.Visibility = System.Windows.Visibility.Collapsed;
            pnlButtons.Visibility = System.Windows.Visibility.Collapsed;
            if (elements != null)
            {
                if (grdPage.RowDefinitions.Count == 2)
                    grdPage.RowDefinitions.Insert(1, new RowDefinition() {Height=new GridLength(50) });
                SetElements(elements);
            }
            else
            {
                pnlElement.Children.Clear();
                if(grdPage.RowDefinitions.Count == 3)
                    grdPage.RowDefinitions.RemoveAt(1);
            }

            calcHeight();
            setPopupMessageImagesSource(popupMessageMode);
            setButtons(popupMode);
            
            Visibility = Visibility.Visible;

            _parent.IsEnabled = false;

            _hideRequest = false;
            while (!_hideRequest)
            {
                // HACK: Stop the thread if the application is about to close
                if (this.Dispatcher.HasShutdownStarted ||
                    this.Dispatcher.HasShutdownFinished)
                {
                    break;
                }

                // HACK: Simulate "DoEvents"
                this.Dispatcher.Invoke(
                    DispatcherPriority.Background,
                    new ThreadStart(delegate { }));
                Thread.Sleep(20);
            }

            return _result;
        }

        private void setPopupMessageImagesSource(PopUpMessageMode messageMode)
        {
            switch (messageMode)
            {
                case PopUpMessageMode.Caution:
                    popupAnimIcon.Visibility = System.Windows.Visibility.Hidden;
                    popupIcon.Visibility = System.Windows.Visibility.Visible;
                    popupIcon.Source = FilesUtils.setImageSourceFromResource(String.Format("/PhotoGUI;component/resources/{0}", CAUTION));
                    break;
                case PopUpMessageMode.Message:
                    popupAnimIcon.Visibility = System.Windows.Visibility.Hidden;
                    popupIcon.Visibility = System.Windows.Visibility.Visible;
                    popupIcon.Source = FilesUtils.setImageSourceFromResource(String.Format("/PhotoGUI;component/resources/{0}", INFO));
                    break;
                case PopUpMessageMode.Question:
                    popupAnimIcon.Visibility = System.Windows.Visibility.Hidden;
                    popupIcon.Visibility = System.Windows.Visibility.Visible;
                    popupIcon.Source = FilesUtils.setImageSourceFromResource(String.Format("/PhotoGUI;component/resources/{0}", QUESTION));
                    break;
                case PopUpMessageMode.Wait:
                    popupAnimIcon.Visibility = System.Windows.Visibility.Visible;
                    popupIcon.Visibility = System.Windows.Visibility.Hidden;
                    popupAnimIcon.Uri = new Uri(String.Format("../../resources/{0}", WAIT), UriKind.Relative);
                    break;

            }
        }

        private void setButtons(PopUpMode popupMode)
        {
            pnlButtons.Children.Clear();
            pnlButtons.Visibility = System.Windows.Visibility.Visible;
            if (popupMode == PopUpMode.Ok)
            {
                addButton("Ok");
            }
            if (popupMode == PopUpMode.OkCancel)
            {
                addButton("Ok");
                addButton("ביטול");
            }
            else if (popupMode == PopUpMode.YesNo)
            {

                addButton("כן");
                addButton("לא");

            }
            else if (popupMode == PopUpMode.YesNoCancel)
            {
                addButton( "כן");
                addButton("לא");
                addButton("ביטול");

            }
        }

        private void addButton( string title)
        {
            Button b = new Button();
            b.Content = title;
            b.Margin = new Thickness(5);
            b.Width = 60;
            b.Height = 30;
            b.Margin = new Thickness(5);
            b.Click += new RoutedEventHandler(b_Click);
            pnlButtons.Children.Add(b);
        }

        void SetElements(FrameworkElement [] elements)
        {
            pnlElement.Children.Clear();
            pnlElement.Visibility = System.Windows.Visibility.Visible;
            foreach(FrameworkElement fe in elements)
                pnlElement.Children.Add(fe);
        }

         void b_Click(object sender, RoutedEventArgs e)
        {
            Button b = sender as Button;
            e.Handled = true;
            switch (b.Content.ToString())
            {
                case "Ok":
                    _result = PopUpResults.Ok;
                    break;
                case "כן":
                    _result = PopUpResults.Yes;
                    break;
                case "לא":
                    _result = PopUpResults.No;
                    break;
                case "ביטול":
                    _result = PopUpResults.Cancel;
                    break;
            }
            HideHandlerDialog();
            
        }

         public void Hide()
         {
             HideHandlerDialog();
             
         }

        private void HideHandlerDialog()
        {
            _hideRequest = true;
            Visibility = Visibility.Hidden;
            _parent.IsEnabled = true;
            pnlButtons.Children.Clear();
        }

       
        public PopupWrapper()
        {
            InitializeComponent();
            this.Visibility = System.Windows.Visibility.Hidden;
        }

        private void brdrClose_MouseUp(object sender, MouseButtonEventArgs e)
        {
            _result = PopUpResults.Close;
            HideHandlerDialog();
        }

    }
}
