using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using System.Windows;
using System.IO;


namespace PhotoGUI.Helpers
{
    public class ValidationManager
    {
        public static bool Validation()
        {
              string config = PhotoGUI.Properties.Resources.ResourceManager.GetString("ValidationConfig");
              XDocument validConfig = XDocument.Parse(config);
              XElement xEl = validConfig.Element("Validations").Element("AppConfig");
              foreach (XElement item in xEl.Elements("config"))
              {
                  object value = "";
                  if (item.Attribute("Req").Value == "2")
                  {
                       value = (object)typeof(Configuration.ConfigurationManager).GetProperty(item.Attribute("key").Value).GetValue(null, null);
                      if (String.IsNullOrEmpty(value.ToString()))
                      {
                          MessageBox.Show(String.Format("ההגדרה {0} חסרה , שם מפתח {1 , אנא תקן את ההגדרה} ", item.Attribute("HebDesc").Value, item.Attribute("key").Value));
                          return false;
                      }
                      if (item.Attribute("ValidType") != null && item.Attribute("ValidType").Value == "FileExist")
                      {
                          if(!File.Exists(value.ToString()))
                          {
                              MessageBox.Show(string.Format("ההגדרה {0} מכילה נתיב לא קיים לקובץ , אנא תקן את ההגדרה . שם מפתח {1} ",item.Attribute("HebDesc").Value,item.Attribute("key").Value));
                              return false;
                          }
                      }
                      if (item.Attribute("ValidType") != null && item.Attribute("ValidType").Value == "FolderExist")
                      {
                          if(!Directory.Exists(value.ToString()))
                          {
                              MessageBox.Show(string.Format(" ההגדרה {0} מכילה נתיב לא קיים לתיקייה , אנא תקן את ההגדרה . שם מפתח {1}",item.Attribute("HebDesc").Value,item.Attribute("key").Value));
                              return false;
                          }
                      }
                  }
              }
              return true;
        }
    }
}
