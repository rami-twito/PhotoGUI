using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Windows;

namespace PhotoGUI.Helpers
{
    public class ListBoxVisibleInfo
    {
        public int VisibleItemsCount { get; set; }
        public int FirstVisibleItem { get; set; }
    }

    public enum AxisOffset
    {
        X,
        Y
    }

    public static class VisibleInfoFiller
    {
        public static ListBoxVisibleInfo GetListBoxVisibleInfo(ListBox listBox,ScrollViewer scrollViewer)
        {
            try
            {
                int count = 0;
                int? firstItemIndex = null;
                for (int i = 0; i < listBox.Items.Count; i++)
                {
                    ListBoxItem item = listBox.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
                    if (IsItemVisible(item, scrollViewer))
                    {
                        if (firstItemIndex == null)
                            firstItemIndex = i;
                        count++;
                    }
                }
                return new ListBoxVisibleInfo() { VisibleItemsCount = count +10, FirstVisibleItem = (firstItemIndex.HasValue ? firstItemIndex.Value : 0) };
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
                return null;
            }
        }

        private static bool IsItemVisible(FrameworkElement element, ScrollViewer container)
        {
            if (!element.IsVisible)
                return false;

            Rect bounds = element.TransformToAncestor(container).TransformBounds(new Rect(0.0, 0.0, element.ActualWidth, element.ActualHeight));
            Rect rect = new Rect(0.0, 0.0, container.ViewportWidth, container.ViewportHeight);
            return rect.Contains(bounds.TopLeft) || rect.Contains(bounds.BottomRight);
        }

        public static bool IsItemVisible(FrameworkElement element, ScrollViewer container, int pageOffset,AxisOffset axisOffset)
        {
            if (!element.IsVisible)
                return false;

            Rect bounds = element.TransformToAncestor(container).TransformBounds(new Rect(0.0, 0.0, element.ActualWidth, element.ActualHeight));
            Rect rect = new Rect(0.0, 0.0, container.ViewportWidth, container.ViewportHeight);
            if(axisOffset == AxisOffset.X)
                return rect.Contains(new Point(bounds.TopLeft.X+pageOffset, bounds.TopLeft.Y )) || rect.Contains(new Point(bounds.BottomRight.X+ pageOffset, bounds.BottomRight.Y ));
            else
                return rect.Contains( new Point( bounds.TopLeft.X,bounds.TopLeft.Y+pageOffset)) || rect.Contains(new Point(bounds.BottomRight.X,bounds.BottomRight.Y+pageOffset));
        }

        public static int GetFirstFutureVisibleItem(ListBox listBox, ScrollViewer container, int pageOffset,AxisOffset axisOffset)
        {
            try
            {
                for (int i = 0; i < listBox.Items.Count; i++)
                {
                    ListBoxItem item = listBox.ItemContainerGenerator.ContainerFromIndex(i) as ListBoxItem;
                    if (IsItemVisible(item, container, pageOffset, axisOffset))
                        return i;
                }
                return 0;
            }
            catch (Exception ex)
            {
                Logger.Logger.Current.WriteToFile(ex);
                return 0;
            }
        }

    }
}
