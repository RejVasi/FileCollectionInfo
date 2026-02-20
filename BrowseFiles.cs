using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using FFMpegCore;

namespace FileCollectionInfo
{
    internal class BrowseFiles
    {

        // directory structure
        public class folderStructure
        {
            public folderStructure(string _path)
            {
                this.path = _path;
                this.thisFolderName = _path.Substring(_path.LastIndexOf('\\') + 1);
            }
            public string path { get; set; }
            public string thisFolderName { get; set; }
            public List<containedFile> files { get; set; }
            public List<folderStructure> folders { get; set; }


        }
        public enum treeViewImagesIndex
        {
            folder = 0,
            vlc = 1,
            empty = 2
        }
        public static int getImageIndex(string fileExtensionOrFolder)
        {
            switch (fileExtensionOrFolder)
            {
                /*
                case "folder":
                    return (int)treeViewImagesIndex.folder;
                */
                case ".mp4":
                    return (int)treeViewImagesIndex.vlc;
                case ".webm":
                    return (int)treeViewImagesIndex.vlc;
                default:
                    return (int)treeViewImagesIndex.empty;
            }
        }

        public class containedFile
        {
            public string path { get; set; }
            public uint imageIndex { get; set; }
            public string fullName { get; set; }
            public string name { get; set; }
            public long fileSize { get; set; } // in Bytes
            public string fileExtension { get; set; }
            public uint fileSeconds { get; set; }
            public string fileQuality { get; set; }
            public double fps { get; set; }

            public captionFileAttributes captionFile { get; set; }
  
        }

        public class captionFileAttributes
        {
            public string path { get; set; }
            public string fullName { get; set; }
            public string name { get; set; }
            public string fileExtension { get; set; }

        }

    }
}
