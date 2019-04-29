using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CM = System.Configuration;
using System.Xml.Linq;

namespace PhotoGUI.Configuration
{
    
    public static class ConfigurationManager
    {
        public static string DestinationPath{get;set;}
        public static int ItemsPerPage{get;set;} 
        public static bool IsLPTPrinter{get;set;}
        public static string LPTName { get; set; }
        public static string DriversToGrab { get; set; }
        public static string ImageExtensions { get; set; }
        public static string IsDemo { get; set; }
        public static string DemoSourcePath { get; set; }
        public static string LogFilePath { get; set; }
        public static string CompanyName { get; set; }
        public static string CompanySlogan { get; set; }
        public static string CompanyLogo { get; set; }
        public static string PicturesSize { get; set; }
        public static string BooksSize { get; set; }
        public static string CalendarSize { get; set; }
        public static string CalendarYears { get; set; }
        public static string BordersImages{get;set;}
        public static string ImageQuality { get; set; }
        public static string ImageMoveAmount { get; set; }
        public static string ImageZoomAmount { get; set; }
        public static string CustomerInfoFileName  { get; set; }
        public static string DefaultBorderFolder { get; set; }
        public static bool SemiAutoDriveDetective { get; set; }
        public static string PhotoGui { get; set; }
        public static List<PassportType> Passports { get; set; }
        public static bool ZeroCurrentPictureCountOnEdit { get; set; }
        public static bool BorderSeparateFolder { get; set; }
        public static bool ImagePreview { get; set; }
        static string fileName = string.Format("{0}\\PhotoGUI.Config.xml", Environment.CurrentDirectory);
        private static XDocument xConfigDoc = XDocument.Load(fileName);
        
        static ConfigurationManager()
        {
            IEnumerable<XElement> keyValues = xConfigDoc.Root.Element("KeyValues").Elements();
            
            foreach(XElement xEl in keyValues)
            {
               object value = null;
               if (xEl.Attribute("type").Value == "string")
                   value = xEl.Attribute("value").Value;
               else if (xEl.Attribute("type").Value == "bool")
                   value = (xEl.Attribute("value").Value.ToLower() == "true" ? true : false);
               else if (xEl.Attribute("type").Value == "int")
                   value = int.Parse(xEl.Attribute("value").Value);
                    typeof( ConfigurationManager).GetProperty(xEl.Attribute("key").Value).SetValue(null,value,null);
            }
            Passports = new List<PassportType>();
            IEnumerable<XElement> passportEl = xConfigDoc.Root.Element("Passports").Elements();
            foreach(XElement xEl in passportEl)
            {
                Passports.Add(new PassportType(){ Country = xEl.Attribute("country").Value,
                     Size = xEl.Attribute("size").Value, Images=int.Parse(xEl.Attribute("images").Value)});
            }
            
           // DestinationPath = keyValues.Single(k=>k."DestinationPath"));
           //ItemsPerPage = int.Parse(CM.ConfigurationManager.AppSettings["ItemsPerPage"]);
           //IsLPTPrinter = (CM.ConfigurationManager.AppSettings["LPTPrinter"].ToLower() == "true" ? true : false);
           //LptName = CM.ConfigurationManager.AppSettings["LPTName"];
           //DriversToGrab = CM.ConfigurationManager.AppSettings["Drivers"];
           //ImageExtensions = CM.ConfigurationManager.AppSettings["ImageExtensions"];
           //IsDemo = CM.ConfigurationManager.AppSettings["IsDemo"];
           //DemoSourcePath = CM.ConfigurationManager.AppSettings["DemoSourcePath"];

           //CompanyName = CM.ConfigurationManager.AppSettings["CompanyName"];
           //CompanySlogan = CM.ConfigurationManager.AppSettings["CompanySlogan"];
           //CompanyLogo = CM.ConfigurationManager.AppSettings["CompanyLogo"];
           //PicturesSize = CM.ConfigurationManager.AppSettings["PicturesSize"];
           //BordersImages = CM.ConfigurationManager.AppSettings["BordersImages"];

           //ImageQuality = CM.ConfigurationManager.AppSettings["ImageQuality"];
           //ImageMoveAmount = CM.ConfigurationManager.AppSettings["ImageMoveAmount"];
           //ImageZoomAmount = CM.ConfigurationManager.AppSettings["ImageZoomAmount"];
           //CustomerInfoFileName = CM.ConfigurationManager.AppSettings["CustomerInfoFileName"];
           //DefaultBorderFolder = CM.ConfigurationManager.AppSettings["DefaultBorderFolder"];
           //SemiAutoDriveDetective = CM.ConfigurationManager.AppSettings["SemiAutoDriveDetective"];
           //PhotoGui = CM.ConfigurationManager.AppSettings["PhotoGui"];
           //Passports = CM.ConfigurationManager.AppSettings["Passports"];
           //ZeroCurrentPictureCountOnEdit = (CM.ConfigurationManager.AppSettings["ZeroCurrentPictureCountOnEdit"].ToLower() == "true" ? true : false);
        }
    }

    public class PassportType
    {
        public string Country { get; set; }
        public string Size { get; set; }
        public int Images { get; set; }
    }
}
