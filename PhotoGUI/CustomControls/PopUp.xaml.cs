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
using System.Windows.Markup;

namespace PhotoGUI.CustomControls
{
 

    
    /// <summary>
    /// Interaction logic for PopUp.xaml
    /// </summary>
    public partial class PopUp : Canvas
    {
        public PopUp()
        {
            InitializeComponent();
        }

        static PopUp popup;
        public event Action<Object, PopUpResultEventArgs> OnResult;
        
        public static PopUp OpenPopup( string message)
        {
            popup = new PopUp();
            popup.txtErrText.Text = message;
            popup.Visibility = Visibility.Visible;
            return popup;
        }

        public static PopUp OpenPopup(string message,PopUpMessageMode messageMode,PopUpMode popupMode)
        {
            popup = new PopUp();
            popup.txtErrText.Text = message;
            popup.Visibility = Visibility.Visible;
            Button b = new Button ();
            if(popupMode== PopUpMode.Ok)
            {
                addButton(popup, "Ok");
            }
            else if (popupMode== PopUpMode.YesNo)
            {

                addButton(popup, "כן");
                addButton(popup, "לא");
                
            }
            else if(popupMode == PopUpMode.YesNoCancel)
            {
                addButton(popup, "כן");
                addButton(popup, "לא");
                addButton(popup, "ביטול");
                
            }


            return popup;
        }

        private static void addButton(PopUp p, string title)
        {
            Button b = new Button();
            b.Content = title;
            b.Margin = new Thickness(5);
            b.Width = 60;
            b.Click += new RoutedEventHandler(b_Click);
            p.pnlButtons.Children.Add(b);
        }

        static Canvas getParent(UIElement uiElement)
        {
            DependencyObject dpParent = uiElement;
            do
            {
                dpParent = LogicalTreeHelper.GetParent(dpParent);
            } while (dpParent.GetType().BaseType != typeof(Canvas));
            return dpParent as Canvas;
        }

         static void b_Click(object sender, RoutedEventArgs e)
        {
            if (popup.OnResult != null)
            {
                PopUpResults result = PopUpResults.Ok;
                switch((sender as Button).Content.ToString())
                {
                    case "Ok":
                        result = PopUpResults.Ok;
                        break;
                    case "כן":
                        result = PopUpResults.Yes;
                        break;
                    case "לא":
                        result = PopUpResults.No;
                        break;
                    case "ביטול":
                        result = PopUpResults.Cancel;
                        break;
                }
                popup.OnResult(popup, new PopUpResultEventArgs(result));
                
            }
            popup.Visibility = Visibility.Hidden;

        }

        private void Border_MouseUp(object sender, MouseButtonEventArgs e)
        {
            //Canvas dpParent = getParent(sender as Border);
            popup.Visibility = System.Windows.Visibility.Hidden;
        }
    }

    public class PopUpResultEventArgs : EventArgs
    {
        public PopUpResults PopUpResult { get; private set; }
        public PopUpResultEventArgs(PopUpResults result)
        {
            PopUpResult = result;
        }
    }
}
