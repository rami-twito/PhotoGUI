using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PhotoGUI.Helpers.Misc;
using System.Windows.Media;

namespace PhotoGUI.Helpers.Interfaces
{
    public interface ITextControl
    {
        void SetUIMode(WindowMode mode);
        void AddText(string text, FontFamily fontFamily, FontSize fontSize, Color color);
    }
}
