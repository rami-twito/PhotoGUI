using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PhotosLoader.Data;

namespace PhotoGUI.Calendar
{
    public class CalendarDetailsEventArgs : EventArgs
    {

        public CalendarDetails CalendarDetails { get; set; }
        public CalendarDetailsEventArgs(CalendarDetails CalendarDetails)
        {
            this.CalendarDetails = CalendarDetails;
        }
    }

}