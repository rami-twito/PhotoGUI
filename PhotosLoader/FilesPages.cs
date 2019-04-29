using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Collections.ObjectModel;
using PhotosLoader.Data;
using System.Configuration;
using PhotoGUI.Configuration;

namespace PhotosLoader
{
    public class FilesPages
    {
        int factor = ConfigurationManager.ItemsPerPage;

        public event Action PageChange;
        private ObservableCollection<PictureInf> _files;
        public ObservableCollection<PictureInf> Files
        {
            get
            {
                return _files; 
            }
            set
            {
                _files = value;
                setMembersValues();
            } 
        }
        public int PagesCount { get; set; }
        public int CurrentPageIndex { get; set; }

       
        private void setMembersValues()
        {
            CurrentPageIndex = 0;
            PagesCount = 1;
            Refresh();
        }

        public void Refresh()
        {
            if (Files == null) return;
            int factorPlus = factor;
            PagesCount = 1;
            while (Files.Count > factorPlus)
            {
                PagesCount++;
                factorPlus += factor;
            }
        }

        public ObservableCollection<PictureInf> MoveNext
        {
            get
            {
                if (CurrentPageIndex < PagesCount) CurrentPageIndex++;
                ObservableCollection<PictureInf> result = Files.Skip(CurrentPageIndex * factor).Take(factor).ToObservableCollection<PictureInf>();//Where(f => _files.IndexOf(f) > (index * factor) && _files.IndexOf(f) < ((index * factor) + factor)).ToObservableCollection<PictureInf>();
                if (PageChange != null)
                    PageChange();
                return result;
            }
        }

        public ObservableCollection<PictureInf> MoveTo(int pageIndex)
        {
            CurrentPageIndex = pageIndex;
            ObservableCollection<PictureInf> result = Files.Skip(CurrentPageIndex * factor).Take(factor).ToObservableCollection<PictureInf>();//Where(f => _files.IndexOf(f) > (index * factor) && _files.IndexOf(f) < ((index * factor) + factor)).ToObservableCollection<PictureInf>();
            if (PageChange != null)
                PageChange();
            return result;
        }

        public ObservableCollection<PictureInf> GetFilesByPageIndex(int pageIndex)
        {
            return Files.Skip(pageIndex * factor).Take(factor).ToObservableCollection<PictureInf>();
        }

        public ObservableCollection<PictureInf> Current
        {
            get
            {
                if (Files == null) return null; 
                ObservableCollection<PictureInf> result = Files.Skip(CurrentPageIndex * factor).Take(factor).ToObservableCollection<PictureInf>();//Where(f => _files.IndexOf(f) > (index * factor) && _files.IndexOf(f) < ((index * factor) + factor)).ToObservableCollection<PictureInf>();
                if (PageChange != null)
                    PageChange();
                return result;
            }
        }

        public ObservableCollection<PictureInf> MovePrevious
        {
            get
            {
                if (Files == null) return null;
                if (CurrentPageIndex > 0) CurrentPageIndex--;
                ObservableCollection<PictureInf> result = Files.Skip(CurrentPageIndex * factor).Take(factor).ToObservableCollection<PictureInf>();//Where(f => _files.IndexOf(f) > (index * factor) && _files.IndexOf(f) < ((index * factor) + factor)).ToObservableCollection<PictureInf>();
                if (PageChange != null)
                    PageChange();
                return result;
            }
        }

        public bool isFirstPage
        {
            get 
            {
                return CurrentPageIndex == 0;
            }
        }

        public bool isLastPage
        {
            get
            {
                return CurrentPageIndex == PagesCount-1;
            }
        }
    }
}
