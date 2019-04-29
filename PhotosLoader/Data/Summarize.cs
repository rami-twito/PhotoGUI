using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace PhotosLoader.Data
{
    public class Summarize
    {
        
        public string BusinessName { get; set; }
        public string BusinessSlogan { get; set; }
        public string ProductCount { get; set; }
        public string ItemsCount { get; set; }
        public string WhiteBorder { get; set; }
        public string Shiny { get; set; }
        public string FolderName { get; set; }
        public string CustomerName { get; set; }
        public string CustomerPhone { get; set; }
        public string CustomerAddress { get; set; }
        public int PassportCount { get; set; }
        public int AlbumCount { get; set; }
        public int CalendarCount { get; set; }
        public List<SummarizeDetails> SummarizeDetails { get; set; }
        public List<PassportDetails> PassportDetails { get; set; }
        public List<AlbumDetails> AlbumDetails { get; set; }
        public List<CalendarDetails> CalendarDetails { get; set; }
        public Summarize()
        {
            PassportDetails = new List<PassportDetails>();
        }
    }

   
}
