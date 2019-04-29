using System.Collections.ObjectModel;
using PortableDeviceApiLib;
using System.Management;
using System;
using System.IO;
using System.Linq;

namespace PortableDevices
{
    public class PortableDeviceCollection : Collection<PortableDevice>
    {
        private readonly PortableDeviceManager _deviceManager;

        public PortableDeviceCollection()
        {
            this._deviceManager = new PortableDeviceManager();
        }

        public void query()
        {
            ManagementScope sc =
            new ManagementScope(@"\\RAMI-PC\root\cimv2");

            ObjectQuery query =
                new ObjectQuery("Select * from Win32_USBHub");

            ManagementObjectSearcher searcher = new ManagementObjectSearcher(sc, query);
            ManagementObjectCollection result = searcher.Get();

            foreach (ManagementObject obj in result)
            {
                if (obj["Description"] != null) Console.WriteLine("Description:\t" + obj["Description"].ToString());
                if (obj["DeviceID"] != null) Console.WriteLine("DeviceID:\t" + obj["DeviceID"].ToString());
                if (obj["PNPDeviceID"] != null) Console.WriteLine("PNPDeviceID:\t" + obj["PNPDeviceID"].ToString());
            }
            
            
        }

        public void Refresh()
        {
            this._deviceManager.RefreshDeviceList();

            // Determine how many WPD devices are connected
            var deviceIds = new string[1];
            uint count = 1;
            this._deviceManager.GetDevices(ref deviceIds[0], ref count);

            // Retrieve the device id for each connected device
            if (count == 0) return;
            deviceIds = new string[count];
            this._deviceManager.GetDevices(ref deviceIds[0], ref count);
            foreach(var deviceId in deviceIds)
            {
                Add(new PortableDevice(deviceId));
            }
        }

        public void SetName(string name)
        {

        }
/*
        public static void SetFoldersAndFiles(PortableDevice currentDevice, string parent, PortableDeviceFolder folder, string[] filters,int ? topCount=null)
        {
            //if(parent == null)
            //    parent =
            int count = 0;
            foreach (var item in folder.Files)
            {
                if (item is PortableDeviceFolder)
                {
                   string unacceptedChars = "\\/:*?\"<>|";
                   string directoryPath = String.Format(@"{0}\{1}", parent, String.Join("",item.Name.Where(s => !unacceptedChars.Contains(s))));
                   Directory.CreateDirectory(directoryPath);
                   SetFoldersAndFiles(currentDevice, directoryPath, item as PortableDeviceFolder,filters);
                }
                else if (item is PortableDeviceFile)
                {
                    var ext = System.IO.Path.GetExtension(item.Name);
                    if (ext.Trim() == string.Empty) continue;
                    if (!filters.Any(f=>f == ext.ToLower().Substring(1))) continue;
                    try
                    {
                        currentDevice.DownloadFile(item as PortableDeviceFile, parent);

                        if (topCount != null)
                        {
                            count++;
                            if (count == topCount)
                                return;
                        }
                    }
                    catch (Exception ex)
                    { }
                }
                //else
                //{
                //    parent.Nodes.Add(item.Id, item.Name);
                //}

            }
        }

 */
        public static void SetFoldersAndFiles(PortableDevice currentDevice, string parent, PortableDeviceFolder folder, string[] filters,Action<string> onNewFileLoad)
        {
            //if(parent == null)
            //    parent =
            int count = 0;
            foreach (var item in folder.Files)
            {
                if (item is PortableDeviceFolder)
                {
                    string unacceptedChars = "\\/:*?\"<>|";
                    string directoryPath = String.Format(@"{0}\{1}", parent, String.Join("", item.Name.Where(s => !unacceptedChars.Contains(s))));
                    Directory.CreateDirectory(directoryPath);
                    SetFoldersAndFiles(currentDevice, directoryPath, item as PortableDeviceFolder, filters,onNewFileLoad);
                }
                else if (item is PortableDeviceFile)
                {
                    var ext = System.IO.Path.GetExtension(item.Name);
                    if (ext.Trim() == string.Empty) continue;
                    if (!filters.Any(f => f == ext.ToLower().Substring(1))) continue;
                    try
                    {
                        currentDevice.DownloadFile(item as PortableDeviceFile, parent);
                        if (onNewFileLoad != null)
                        {
                            var filename = Path.GetFileName(item.Name);
                            onNewFileLoad(Path.Combine(parent, filename));
                        }
                    }
                    catch (Exception ex)
                    { }
                }
                //else
                //{
                //    parent.Nodes.Add(item.Id, item.Name);
                //}

            }
        }
    }
}