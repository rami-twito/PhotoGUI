using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace PhotoGUI.Async
{
    public static class AsyncManager
    {
        static List<AsyncWorkerState> asyncWorkers = new List<AsyncWorkerState>();

        public static AsyncWorkerState CreateASyncWorker()
        {
            AsyncWorkerState asyncWorkerState = asyncWorkers.FirstOrDefault(aw => aw.IsDispose);
            if (asyncWorkerState == null)
            {
                asyncWorkerState = new AsyncWorkerState();
                asyncWorkers.Add(asyncWorkerState);
            }
            asyncWorkerState.AsyncWorker = new BackgroundWorker();
            asyncWorkerState.AsyncWorker.WorkerSupportsCancellation = true;
            asyncWorkerState.AsyncWorker.Disposed += new EventHandler(AsyncWorker_Disposed);
            asyncWorkerState.IsDispose = false;
            return asyncWorkerState;
        }

        static void AsyncWorker_Disposed(object sender, EventArgs e)
        {
            BackgroundWorker worker = sender as BackgroundWorker;
            AsyncWorkerState state = asyncWorkers.FirstOrDefault(ftp => ftp.AsyncWorker == worker);
            if (state != null)
                state.IsDispose = true;
        }

        public static void CancelAllWorkers()
        {
            foreach (AsyncWorkerState state in asyncWorkers)
            {
                state.AsyncWorker.CancelAsync();
               
            }
            asyncWorkers.Clear();
        }

        public static AsyncWorkerState GetWorkerState(Func<AsyncWorkerState,bool> criteria)
        {
            return asyncWorkers.FirstOrDefault(criteria);
        }

        public static void CancelWorker(string workerName)
        {
            AsyncWorkerState state = asyncWorkers.FirstOrDefault(ftp => ftp.AsyncWorkerName == workerName);
            if (state != null)
            {
                state.AsyncWorker.CancelAsync();
            }
        }

       
    }
}
