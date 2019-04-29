using System.Collections.Generic;
using System.Linq;
using System.IO;
using PhotosLoader.ErrorsHandler;

namespace PhotosLoader
{
    /// <summary>
    /// this class accept folder and return in recursive (option) all sub folders and files 
    /// </summary>
    public  class FilesGetNormal:IFilesGet
    {

        List<FileInfo> allFiles = new List<FileInfo>();
        List<LoadError> loadFileOrFolderError = new List<LoadError>();

        

        public FilesGetNormal(string path, SearchOption searchOption, string[] filter)
        {
            //fillFiles(path, searchOption);
            
            allFiles = getFiles(path, searchOption, filter);
        }

       
        
        public  List<FileInfo> AllFiles
        {
            get { return allFiles; }
            set { allFiles = value; }
        }



        //private void fillFiles(string path)
        //{

        //    DirectoryInfo dirInf = null;
        //    try
        //    {
        //        dirInf = new DirectoryInfo(path);
        //        if (dirInf.Attributes.ToString().Contains(FileAttributes.Hidden.ToString()))
        //        {
                   
        //        }
        //        if (!DirAuth(dirInf))
        //        {
        //            loadFileOrFolderError.Add(new LoadError(LoadErrorType.FileAccess, null, FileAccess.UserFileAccessRights(dirInf.FullName), null, dirInf.FullName));
        //            return;
        //        }
        //        FileInfo[] fileInf = dirInf.GetFiles();
        //        foreach (FileInfo fi in fileInf)
        //        {
        //            if (!fi.Exists)
        //            {
        //                loadFileOrFolderError.Add(new LoadError(LoadErrorType.CustomError, null, null, "הקובץ " + fi.FullName + " לא קיים", fi.FullName));
        //                continue;
        //            }
        //            allFiles.Add(fi);
        //        }

        //        if (incSubFolders)
        //        {
        //            foreach (DirectoryInfo item in dirInf.GetDirectories())
        //            {
        //                fillFiles(item.FullName,incSubFolders);
        //            }
        //        }

        //    }

        //    catch (Exception ex)
        //    {
        //        loadFileOrFolderError.Add(new LoadError(LoadErrorType.Exception, ex, FileAccess.UserFileAccessRights(dirInf.FullName),"אירעה שגיאה בעת קריאת הקובץ", dirInf.FullName));
        //    }


        //}

        //private static IEnumerable<string> _FillFiles(string path, SearchOption searchOption, string[] filter)
        //{
        //    string[] files = null;
        //    foreach (string filt in filter)
        //    {
        //        try
        //        {
        //            files = Directory.GetFiles(path, "*." + filt, searchOption);
        //        }
        //        catch (System.Exception ex)
        //        {
        //            Logger.Logger.Current.WriteToFile(ex);
        //            continue;
        //        }
        //        foreach (var file in files)
        //        {
        //            yield return file;
        //        }
        //    }
        //}


        private static IEnumerable<string> _GetFiles(string root, SearchOption searchOption, string[] filters)
        {
            Stack<string> pending = new Stack<string>();
            string origRoot = root;
            foreach (string filter in filters)
            {
                pending.Push(origRoot);
                while (pending.Count != 0)
                {
                    var path = pending.Pop();
                    string[] next = null;
                    try
                    {
                        next = Directory.GetFiles(path, "*." + filter, SearchOption.TopDirectoryOnly);
                    }
                    catch { }
                    if (next != null && next.Length != 0)
                        foreach (var file in next) yield return file;
                    if (searchOption == SearchOption.AllDirectories)
                    {
                        try
                        {
                            next = Directory.GetDirectories(path);
                            foreach (var subdir in next) pending.Push(subdir);
                        }
                        catch { }
                    }
                }
            }
        }

        private List<FileInfo> getFiles(string path, SearchOption searchOption, string[] filter)
        {
            List<FileInfo> result = new List<FileInfo>();
            int index = 0;
            foreach (string file in _GetFiles(path,searchOption,filter))
            {
                if (Path.GetExtension(file).Length < 1 || !filter.Contains(Path.GetExtension(file).Substring(1).ToLower())) continue; 
                result.Add(new FileInfo(file));
                index++;
            }
            return result;
        }
        

        private  bool DirAuth(DirectoryInfo dir)
        {
            if (dir.Attributes.ToString().Contains("Hidden")) return false;
            return FileAccess.UserFileAccessRights(dir.FullName).canReadData();

            //AuthorizationRuleCollection  authRole=   Directory.GetAccessControl(dir.FullName).GetAccessRules(true, false, typeof(System.Security.Principal.SecurityIdentifier));
            // foreach (AuthorizationRule item in authRole)
            // {
            //     new FileIOPermission(FileIOPermissionAccess.Read, path).
            // }
        }

    }
}
