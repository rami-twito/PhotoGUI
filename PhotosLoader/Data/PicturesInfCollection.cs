using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Configuration;
using PhotoGUI.Configuration;

namespace PhotosLoader.Data
{
    public class PicturesInfCollection
    {
        List<PicturesInf> _dirAndFiles=new List<PicturesInf>();

        public List<PicturesInf> DirAndFiles
        {
            get { return _dirAndFiles;}
        }

        public PicturesInf this[int index]
        {
            get { return _dirAndFiles[index]; }
            set { _dirAndFiles[index] = value;}
        }

        public PicturesInf this[string directoryName]
        {
            get { 
                
                return getByDirectoryName(directoryName);
            }
            set
            {
                PicturesInf temp = getByDirectoryName(directoryName);
                if (temp != null)
                    temp = value;
            }
        }


        private List<DriveInfo> _drivers;

        public List<DriveInfo> Drivers
        {
            get
            {
                if (_drivers == null)
                {
                    _drivers = new List<DriveInfo>();
                    string drivers = ConfigurationManager.DriversToGrab;
                    if (!String.IsNullOrEmpty(drivers))
                        foreach (string drive in drivers.Trim().Split(','))
                        {
                            _drivers.Add(new DriveInfo(drive));
                        }
                   
                }
                return _drivers;
            }
        }

        

        private PicturesInf getByDirectoryName(string directoryName)
        {
            foreach (PicturesInf item in _dirAndFiles)
            {
                if (item.Dirctory.DirInfo.FullName == directoryName)
                    return item; 
            }
            return null;
        }

       

        public int ChoiceProductsCount
        {
            get
            {
                int count = 0;
                foreach (PicturesInf item in _dirAndFiles)
                {
                    count += item.Files.Count(pi => pi.PicturesCount > 0 && pi.IsSimpleImage == true);
                }
                return count;
            }
        }

        public int ChoiceUnitsCount
        {
            get
            {
                int count = 0;
                foreach (PicturesInf item in _dirAndFiles)
                {

                    count += item.Files.Where(pi=> pi.IsBook == false).Sum(pi =>  pi.PicturesCount );
                }
                return count;
            }
        }

        public int AlbumsProductCount
        {
            get
            {
                int count = 0;
                foreach (PicturesInf item in _dirAndFiles)
                {

                    count += item.Files.Count(pi => pi.IsBook);
                }
                return count;
            }
        }

        public int CalendarProductCount
        {
            get
            {
                int count = 0;
                foreach (PicturesInf item in _dirAndFiles)
                {

                    count += item.Files.Count(pi => pi.IsCalendar);
                }
                return count;
            }
        }

    }
}
