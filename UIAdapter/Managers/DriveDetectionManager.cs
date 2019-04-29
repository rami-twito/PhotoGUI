using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Interop;
using UIAdapter.Managers.UIInterfaces;
using System.IO;
using System.Threading;
using PhotoGUI.Configuration;

namespace UIAdapter.Managers
{
    public class DriveDetectionManager
    {
        DriveDetector driveDetector;
        IDriveDetectionUI driveDetectionUI;
        public event Func<DriveDetectorEventArgs, bool> BeforeDriveRemove;
        Window window;
        static bool asyncLock=false;
        static object asyncAutoObj = new object();
        static object asyncObj = new object();
        static object asyncDriveRemove = new object();
        DispatcherTimer _removeDeviceTimer;
        DispatcherTimer _enterDeviceTimer;
        public DriveInfo CurrentDriveInfo { get; set; }
        public string SourcePath { get; set; }
        



        public DriveDetectionManager(Window window)
        {
            this.driveDetectionUI = window as IDriveDetectionUI;
            this.window = window;
            Init();
        }

        private void Init()
        {
            HwndSource source = HwndSource.FromHwnd(new WindowInteropHelper(window).Handle);
            source.AddHook(new HwndSourceHook(WndProc));
            driveDetector = new DriveDetector();
            driveDetector.DeviceArrived += dd_DeviceArrived;
            driveDetector.DeviceRemoved += dd_DeviceRemoved;
            if (ConfigurationManager.SemiAutoDriveDetective)
            {
                initSemiAutoDriveDetective();
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            return driveDetector.WndProc(hwnd, msg, wParam, lParam, ref handled);
        }

       private void dd_DeviceArrived(object sender, DriveDetectorEventArgs e)
        {
            lock (asyncAutoObj)
            {
                if (asyncLock)
                    return;
                
                if (SourcePath != null) return;
                try
                {
                    if (!e.IsDevice)
                    {
                        CurrentDriveInfo = DriversToGrab.Find(d => d.Name.ToLower().StartsWith(e.Drive.ToLower()));
                        if (CurrentDriveInfo == null) return;
                        int tryNumber = 0;
                        while (!CurrentDriveInfo.IsReady)
                        {
                            if (tryNumber > 30) return;
                            tryNumber++;
                            System.Threading.Thread.Sleep(100);

                        }
                        if (CurrentDriveInfo.VolumeLabel == "U3 System" && CurrentDriveInfo.DriveType == DriveType.CDRom)
                            return;
                        SourcePath = e.Drive;
                        asyncLock = true;
                        if (_enterDeviceTimer != null)
                        {
                            _enterDeviceTimer.Stop();
                            _enterDeviceTimer = null;
                        }
                        driveDetectionUI.OnDriveArraived(sender, e);
                    }
                    else if (e.IsDevice)
                    {
                        SourcePath = e.Drive;
                        asyncLock = true;
                        if (_enterDeviceTimer != null)
                        {
                            _enterDeviceTimer.Stop();
                            _enterDeviceTimer = null;
                        }
                        driveDetectionUI.OnDriveArraived(sender, e);
                    }

                }
                catch (Exception ex)
                {

                }
            }
        }

       private void initSemiAutoDriveDetective()
       {
           _enterDeviceTimer = new DispatcherTimer();
           _enterDeviceTimer.Tick += new EventHandler(_enterDeviceTimer_Tick);
           _enterDeviceTimer.Interval = new TimeSpan(0, 0, 2);
           _enterDeviceTimer.Start();
       }

       private void _enterDeviceTimer_Tick(object sender, EventArgs e)
       {
           try
           {
               if (asyncLock)
                   return;
               foreach (DriveInfo di in DriversToGrab)
               {
                   if (di.IsReady && !(di.VolumeLabel == "U3 System" && di.DriveType == DriveType.CDRom))
                   {
                       CurrentDriveInfo = di;
                       break;
                   }
               }
               if(_enterDeviceTimer==null) return;
               if (CurrentDriveInfo == null) return ;
               if (!CurrentDriveInfo.IsReady) return ;
               if (CurrentDriveInfo.VolumeLabel == "U3 System" && CurrentDriveInfo.DriveType == DriveType.CDRom)
                   return ;
               SourcePath = CurrentDriveInfo.Name;// e.Drive;
               asyncLock = true;
               _enterDeviceTimer.Stop();
               _enterDeviceTimer = null;
               _removeDeviceTimer = new DispatcherTimer();
               _removeDeviceTimer.Tick += new EventHandler(_removeDeviceTimer_Tick);
               _removeDeviceTimer.Interval = new TimeSpan(0, 0, 1);
               _removeDeviceTimer.Start();
               driveDetectionUI.OnDriveArraived(sender, new DriveDetectorEventArgs() { Drive = CurrentDriveInfo.Name });
           }
           catch (Exception ex)
           {
               throw ex;
           }
                   
       }

       private void dd_DeviceRemoved(object sender, DriveDetectorEventArgs e)
       {
           WhenDriveRemove(sender);
           return;
           if (SourcePath == null) return;
           if (BeforeDriveRemove != null)
           {
               if (_removeDeviceTimer != null)
               {
                   _removeDeviceTimer.Stop();
                   _removeDeviceTimer = null;
               }
               if (BeforeDriveRemove != null)
               {
                   if (!BeforeDriveRemove(e))
                   {
                       return;
                   }
               }

              

           }
           if (_removeDeviceTimer != null)
           {
               _removeDeviceTimer.Stop();
               _removeDeviceTimer = null;
           }
           if (e.Drive.ToLower() == SourcePath.ToLower())
           {
               driveDetectionUI.OnDriveRemoved(sender, e);// StartUI();
               SourcePath = null;
               asyncLock = false;
               if (ConfigurationManager.SemiAutoDriveDetective)
                   initSemiAutoDriveDetective();
           }

       }

        void _removeDeviceTimer_Tick(object sender, EventArgs e)
        {
            WhenDriveRemove(sender);
            return;
            if (CurrentDriveInfo == null || CurrentDriveInfo.IsReady) return;
            if (SourcePath == null) return;
            if (CurrentDriveInfo.Name.ToLower() == SourcePath.ToLower())
            {
                if (BeforeDriveRemove != null)
                {
                    if (!BeforeDriveRemove(new DriveDetectorEventArgs() { Drive = SourcePath.ToLower() }))
                    {
                        return;
                    }
                }
                if (_removeDeviceTimer != null)
                {
                    _removeDeviceTimer.Stop();
                    _removeDeviceTimer = null;
                }

                driveDetectionUI.OnDriveRemoved(sender, new DriveDetectorEventArgs() { Drive=SourcePath });
                SourcePath = null;
                asyncLock = false;
                //StartUI();
                if (ConfigurationManager.SemiAutoDriveDetective)
                    initSemiAutoDriveDetective();
            }
            
        }

        private void WhenDriveRemove(object sender)
        {
            lock (asyncDriveRemove)
            {
                if (CurrentDriveInfo == null || CurrentDriveInfo.IsReady) return;
                if (SourcePath == null) return;
                if (CurrentDriveInfo.Name.ToLower() == SourcePath.ToLower())
                {
                    if (BeforeDriveRemove != null)
                    {
                        if (!BeforeDriveRemove(new DriveDetectorEventArgs() { Drive = SourcePath.ToLower() }))
                        {
                            return;
                        }
                    }
                    if (_removeDeviceTimer != null)
                    {
                        _removeDeviceTimer.Stop();
                        _removeDeviceTimer = null;
                    }

                    driveDetectionUI.OnDriveRemoved(sender, new DriveDetectorEventArgs() { Drive = SourcePath });
                    SourcePath = null;
                    asyncLock = false;
                    //StartUI();
                    if (ConfigurationManager.SemiAutoDriveDetective)
                        initSemiAutoDriveDetective();
                }
            }
        }

        private DriveInfo getDriverInf(string name)
        {
            return new DriveInfo(name);

        }

        private List<DriveInfo> _driversToGrab;

        public List<DriveInfo> DriversToGrab
        {
            get
            {
                if (_driversToGrab == null)
                {
                    _driversToGrab = new List<DriveInfo>();
                    string drivers = PhotoGUI.Configuration.ConfigurationManager.DriversToGrab;
                    if (!String.IsNullOrEmpty(drivers))
                        foreach (string drive in drivers.Trim().Split(','))
                        {
                            _driversToGrab.Add(new DriveInfo(drive));
                        }

                }
                return _driversToGrab;
            }
        }

        public bool ManualDriveDetective()
        {
            lock (asyncObj)
            {
                try
                {
                    if (asyncLock)
                        return false ;
                    int i = 0;
                    do
                    {
                        foreach (DriveInfo di in DriversToGrab)
                        {
                            if (di.IsReady && !(di.VolumeLabel == "U3 System" && di.DriveType == DriveType.CDRom))
                            {
                                CurrentDriveInfo = di;
                                break;
                            }
                        }
                        if (CurrentDriveInfo != null)
                            break;
                        Thread.Sleep(100);
                    }
                    while ((++i) < 3);
                    if (CurrentDriveInfo == null) return false;
                    if (!CurrentDriveInfo.IsReady) return false;
                    if (CurrentDriveInfo.VolumeLabel == "U3 System" && CurrentDriveInfo.DriveType == DriveType.CDRom)
                        return false;
                    SourcePath = CurrentDriveInfo.Name;// e.Drive;
                    asyncLock = true;
                    if (_enterDeviceTimer != null)
                    {
                        _enterDeviceTimer.Stop();
                        _enterDeviceTimer = null;
                    }
                    _removeDeviceTimer = new DispatcherTimer();
                    _removeDeviceTimer.Tick += new EventHandler(_removeDeviceTimer_Tick);
                    _removeDeviceTimer.Interval = new TimeSpan(0, 0, 1);
                    _removeDeviceTimer.Start();
                    return true;

                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }


        public void Finish()
        {
            
        }

        
    }
}
