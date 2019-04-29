using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Controls;
using System.Xaml;
using System.IO;
using System.Xml;
using PhotosLoader;

namespace Collage
{
    public static class CollageUtils
    {
        //private string CreateUpdatePageImage(IMG.Bitmap page, string outputFileIndex)
        //{
        //    if (BookFolderPath == null)
        //        BookFolderPath = FilesUtils.CreateBookFolder(FilesActionManager.FileTransferManager.DestinationPath, BookName);
        //    string entirePagePath = FilesUtils.SaveBookPage(page, BookFolderPath, outputFileIndex);
        //    return entirePagePath;
        //    //page.Save(String.Format("{0}\\Page_{1}.jpg", BookFolderPath , outputFileIndex));
        //}
        //private Grid SerializeBookPage(Grid toSerialize = null)
        //{

        //    string savedImageContainer = XamlWriter.Save(((toSerialize != null) ? toSerialize : imageContainer));

        //    // Load the button
        //    StringReader stringReader = new StringReader(savedImageContainer);
        //    XmlReader xmlReader = XmlReader.Create(stringReader);
        //    Grid ImageContainer = (Grid)XamlReader.Load(xmlReader);
        //    return ImageContainer;
        //}
    }
}
