using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows;
using System.IO;

namespace PhotoGUI
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class GApp : Application
    {

        

         
        private void Application_Activated(object sender, EventArgs e)
        {
            
        }

        private void Application_DispatcherUnhandledException(object sender, System.Windows.Threading.DispatcherUnhandledExceptionEventArgs e)
        {
            //MessageBox.Show("אירעה שגיאה : טקסט= "+ e.Exception.Message +", Type = "+e.Exception.GetType().FullName + "  , מחסנית = "+ e.Exception.StackTrace);

            Logger.Logger.Current.WriteToFile("APPLICATION_DISPATCHER_UNHANDLED_EXCEPTION");
            Logger.Logger.Current.WriteToFile("אירעה שגיאה : טקסט= " + e.Exception.Message + ", Type = " + e.Exception.GetType().FullName + "  , מחסנית = " + e.Exception.StackTrace);
            if (e.Exception.InnerException != null)
            {
                Logger.Logger.Current.WriteToFile("אירעה שגיאה : טקסט פנימי= " + e.Exception.InnerException.Message + ", Type = " + e.Exception.GetType().FullName + "  , מחסנית = " + e.Exception.InnerException.StackTrace);
            }
        }

        

        private void Application_Exit(object sender, ExitEventArgs e)
        {
            Logger.Logger.Current.WriteToFile("Application Close....");
        }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            if (!SecUtil.SecurityUtil.ESX())
            {
                Application.Current.Shutdown();
                return;
            }
           

            Logger.Logger.Current.WriteToFile("Application Start....");
        }
    }
}
