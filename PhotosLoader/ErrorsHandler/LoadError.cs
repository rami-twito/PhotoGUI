using System;
using System.Collections.Generic;
using System.Text;

namespace PhotosLoader.ErrorsHandler
{
    public enum LoadErrorType
    {
        Exception,
        FileAccess,
        CustomError
    }
    
    public class LoadError
    {

        public LoadError(LoadErrorType loadErrorType, Exception ex, FileAccess fileAccessInfo, string hebErrorMsg, string fileOrFolderPath)
        {
            LoadFileErrorType = loadErrorType;
            ExceptionObject = ex;
            FileAccessInfo = fileAccessInfo;
            HebErrMsg = hebErrorMsg;
            ErrFileOrFolderPath = fileOrFolderPath; 
        }
        Exception exceptionObject;

        FileAccess fileAccessInfo;

        public FileAccess FileAccessInfo
        {
            get { return fileAccessInfo; }
            set { fileAccessInfo = value; }
        }
        
        public Exception ExceptionObject
        {
            get { return exceptionObject; }
            set { exceptionObject = value; }
        }
      

        LoadErrorType loadFileErrorType;

        public LoadErrorType LoadFileErrorType
        {
            get { return loadFileErrorType; }
            set { loadFileErrorType = value; }
        }

        String hebErrMsg;

        public String HebErrMsg
        {
            get { return hebErrMsg; }
            set { hebErrMsg = value; }
        }

        string errFileOrFolderPath;

        public string ErrFileOrFolderPath
        {
            get { return errFileOrFolderPath; }
            set { errFileOrFolderPath = value; }
        }

    }
}
