using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace PhotoGUI.Async
{
    public class AsyncWorkerState
    {
        public BackgroundWorker AsyncWorker { get; set; }
        public string AsyncWorkerName { get; set; }
        public bool IsDispose { get; set; }
    }
}
