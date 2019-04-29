using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;

namespace PhotoGUI.Helpers.UserControls
{
   public class ScrollViewerAnim:ScrollViewer
    {
       public static DependencyProperty SetableHorizonalOffsetProperty =
       DependencyProperty.Register("SetableHorizonalOffset",
                                           typeof(double),
                                           typeof(ScrollViewerAnim),
                                           new UIPropertyMetadata(0.0, OnHorizontalOffsetChanged));

       public double SetableHorizonalOffset
       {
           get { return (double)GetValue(SetableHorizonalOffsetProperty); }
           set { SetValue(SetableHorizonalOffsetProperty, value); }
       }

       private static void OnHorizontalOffsetChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
       {
           ScrollViewerAnim scrollViewer = target as ScrollViewerAnim;
           if (scrollViewer != null)
           {
               scrollViewer.ScrollToHorizontalOffset((double)e.NewValue);
           }
       }

       public static DependencyProperty SetableVerticalOffsetProperty =
       DependencyProperty.Register("SetableVerticalOffset",
                                           typeof(double),
                                           typeof(ScrollViewerAnim),
                                           new UIPropertyMetadata(0.0, OnVerticalOffsetChanged));

       public double SetableVerticalOffset
       {
           get { return (double)GetValue(SetableVerticalOffsetProperty); }
           set { SetValue(SetableVerticalOffsetProperty, value); }
       }

       private static void OnVerticalOffsetChanged(DependencyObject target, DependencyPropertyChangedEventArgs e)
       {
           ScrollViewerAnim scrollViewer = target as ScrollViewerAnim;
           if (scrollViewer != null)
           {
               scrollViewer.ScrollToVerticalOffset((double)e.NewValue);
           }
       }

    }
}
