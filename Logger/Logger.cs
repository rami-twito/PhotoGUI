using System;

using System.IO;
using PhotoGUI.Configuration;

namespace Logger
{
    public class Logger
    {

        string logPath = ConfigurationManager.LogFilePath;
        static object obj = new object();
        static object loggerAsync = new object();
        static volatile Logger _logger;

        Logger() { }

        public static Logger Current{
            get
            {
                lock (loggerAsync)
                {
                    if (_logger == null)
                        _logger = new Logger();
                    return _logger;
                }
            }
            
        }
            
    
        public void WriteToFile(string message)
        {
            try
            {
                lock (obj)
                {
                    File.AppendAllText(String.Format("{0}\\{1}.log",logPath,DateTime.Now.ToString("yyyy-MM-dd")), String.Format("[{0}] {1}\r\n", DateTime.Now.ToString("dd-MM-yyyy:HH:mm:ss"), message));
                }
            }
            catch { }

        }

        public void WriteToFile(Exception ex)
        {
            try
            {
                lock (obj)
                {
                    File.AppendAllText(String.Format("{0}\\{1}.log",logPath,DateTime.Now.ToString("yyyy-MM-dd")), String.Format("[{0}] {1}\r\n", DateTime.Now.ToString("dd-MM-yyyy:HH:mm:ss"), String.Format("Message = {0} \r\n, Type = {1} \r\n, Stack = {2}", ex.Message, ex.GetType().FullName, ex.StackTrace)));
                }
            }
            catch { }

        }

        public void WriteToFile(Exception ex,string methodName)
        {
            try
            {
                lock (obj)
                {
                    File.AppendAllText(String.Format("{0}\\{1}.log", logPath, DateTime.Now.ToString("yyyy-MM-dd")), String.Format("[{0}] {1}\r\n", DateTime.Now.ToString("dd-MM-yyyy:HH:mm:ss"), String.Format("MethodName = {3} \r\n, Message = {0} \r\n, Type = {1} \r\n, Stack = {2}", ex.Message, ex.GetType().FullName, ex.StackTrace,methodName)));
                }
            }
            catch { }

        }

    }
}
