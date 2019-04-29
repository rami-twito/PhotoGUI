using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Windows;
using PhotoGUI.Configuration;

namespace PhotosLoader.Data
{
    public class DirectoryRecord : DependencyObject
    {
        public DirectoryInfo DirInfo { get; set; }
        
        private string[] FilesExtensions = ConfigurationManager.ImageExtensions.Split(',');
        private string SearchPatternString = null;
        public static readonly DependencyProperty IsCheckedProperty = DependencyProperty.Register("IsChecked", typeof(bool), typeof(DirectoryRecord), new PropertyMetadata(true));
        public bool IsChecked 
        {
            get { return (bool)GetValue(IsCheckedProperty); }
            set { SetValue(IsCheckedProperty, value); }
        }

        public DirectoryRecord()
        {
            FilesExtensions.ToList().ForEach(d => SearchPatternString += "*." + d.ToString() + '|');
        }

        public IEnumerable<DirectoryRecord> Childrens
        {
            get
            {
                try
                {
                    return from di in DirInfo.GetDirectories("*", SearchOption.AllDirectories)
                           // let count = FindFiles(di.FullName, SearchPatternString, true)
                           //where count>0
                           select new DirectoryRecord { DirInfo = di };
                }

                catch (Exception ex)
                {
                    Logger.Logger.Current.WriteToFile(ex);
                    return null;
                }

            }
        }

        /// <summary>
        /// not in use
        /// </summary>
        /// <param name="dir_name"></param>
        /// <param name="patterns"></param>
        /// <param name="search_subdirectories"></param>
        /// <returns></returns>
        private int FindFiles(string dir_name, string patterns, bool search_subdirectories)
        {
            // Make the result list.
            //List<String> files = new List<string>();
            int count = 0;
            // Get the patterns.
            string[] pattern_array = patterns.Split('|');

            // Search.
            SearchOption search_option = SearchOption.TopDirectoryOnly;
            if (search_subdirectories) search_option = SearchOption.AllDirectories;
            foreach (string pattern in pattern_array)
            {
                if (pattern == string.Empty) continue;
                count += Directory.GetFiles(dir_name, pattern, search_option).Length ;
                //foreach (string filename in Directory.GetFiles(dir_name, pattern, search_option))
                //{
                //    if (!files.Contains(filename)) files.Add(filename);
                //}
            }

            // Return the result.
            return count ;
        }
        
    }
}
