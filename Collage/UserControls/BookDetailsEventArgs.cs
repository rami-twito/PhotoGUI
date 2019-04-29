using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using PhotosLoader.Data;

namespace Collage.UserControls
{
    public class BookDetailsEventArgs : EventArgs
    {

        public AlbumDetails BookDetails { get; set; }
        public BookDetailsEventArgs(AlbumDetails BookDetails)
        {
            this.BookDetails = BookDetails;
        }
    }
   
}


