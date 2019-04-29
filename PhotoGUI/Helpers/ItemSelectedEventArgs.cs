using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;

namespace PhotoGUI.Helpers
{
    public class ItemSelectedEventArgs : EventArgs
    {

        public EditImageInfo EditImageInfo { get; set; }
        
        public ItemSelectedEventArgs(EditImageInfo editImageInfo)
        {
            EditImageInfo = editImageInfo;
            
        }
    }
}
