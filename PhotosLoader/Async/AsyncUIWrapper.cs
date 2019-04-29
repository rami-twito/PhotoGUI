using System.Drawing;
using PhotosLoader.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using System.Windows.Threading;
using PhotosLoader;
using PhotoGUI.Async;

namespace PhotosLoader.Async
{
    public class CopyFileUIWrapper
    {
        private delegate string CopyFileDelegate(string from, string to);
        private delegate string CopyFileDelegateImage(Image source, string from, string destinationTempPath);
        public delegate void  CopyAllFilesOnEndingDelegate(PicturesInfCollection files);
        
        PictureInf _picInf;
        

        public event EventHandler OnFinish;
        
        
        public CopyFileUIWrapper(PictureInf picInf,EventHandler OnFinish)
        {
            _picInf = picInf;
            this.OnFinish = OnFinish;
        }

        public CopyFileUIWrapper(EventHandler OnFinish)
        {
           this.OnFinish = OnFinish;
        }
        
        
        //public void Start()
        //{
        //   DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background,new CopyFileDelegate(FilesUtils.copyFileToDestinationPath),_picInf.FileInf.FullName ,_destFilePath);
        //   op.Completed += op_Completed;
             
        //}

        void op_Completed(object sender, EventArgs e)
        {
            DispatcherOperation op = sender as DispatcherOperation;
            if(op !=null && _picInf !=null)
                _picInf.DestFileInf = new System.IO.FileInfo(op.Result.ToString());
            if (OnFinish != null)
                OnFinish(this, new EventArgs()); 
    
        }

        void op_CopyAllCompleted(object sender, EventArgs e)
        {
           if (OnFinish != null)
                OnFinish(this, new EventArgs());
        }

        public void CopyToTempAsync(string from, string DestinationTempPath)
        {
            DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new CopyFileDelegate(FilesUtils.CopyToTemp), from, DestinationTempPath);
            op.Completed += op_Completed;

        }

        public void CopyToTempAsync(Image source, string from, string DestinationTempPath)
        {
            DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, new CopyFileDelegateImage(FilesUtils.CopyToTemp), source, from, DestinationTempPath);
            op.Completed += op_Completed;
        }

        //public void CopyAllFilesAsync(CopyAllFilesOnEndingDelegate methodToCall,params Object [] parameters)
        //{
        //    AsyncWorkerState state = AsyncManager.getASyncWorker();
        //    state.AsyncWorker.
        //    DispatcherOperation op = Async.ThreadDispatcherUtility.Instance.BeginInvoke(DispatcherPriority.Background, methodToCall, parameters);
        //    op.Completed += op_CopyAllCompleted;
        //}
    }
}
