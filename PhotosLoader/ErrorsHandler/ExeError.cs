using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace PhotosLoader.ErrorsHandler
{
   
    
    public class ExeError
    {

        public ExeError(Exception ex,string hebErrorMsg,FileInfo fi)
        {
            ExceptionObject = ex;
           
            HebErrMsg = hebErrorMsg;
            ErrFileInfo = fi; 
        }
        Exception exceptionObject;

        public Exception ExceptionObject
        {
            get { return exceptionObject; }
            set { exceptionObject = value; }
        }
       
        String hebErrMsg;

        public String HebErrMsg
        {
            get { return hebErrMsg; }
            set { hebErrMsg = value; }
        }

        FileInfo errFileInfo;

        public FileInfo ErrFileInfo
        {
            get { return errFileInfo; }
            set { errFileInfo = value; }
        }

        

    }
}
