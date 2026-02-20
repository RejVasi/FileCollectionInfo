using FFMpegCore;
using FFMpegCore.Enums;
using FileCollectionInfo.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static FileCollectionInfo.BrowseFiles;
using static System.Net.WebRequestMethods;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;


namespace FileCollectionInfo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private BrowseFiles.folderStructure directoryStructure { get; set; }
        private uint totalFiles = 0;
        private uint captionLessFileCount = 0;
        private uint captionFileCount = 0;







        /*
          Open folder
          - check all files, subfolders and its files
          - check if there are subtitles, unknown files, files sizes, length, video quality and size (4k 24fps 10:28? )
          - add info to node tree folder - sub folder - sub folder files with file info, later button to check ffmpeg not corrupted
         
         
         */
  

        //        FileInfo fi;
        private string pathToFFmpeg = @"C:\ffmpeg\bin";
        private string[] filePattern = { ".mp4", ".webm" };
        private string[] captionPattern = {".eng.srt", ".fr.srt" };


        string pathVideo = @"C:\Users\PC\Downloads\test.mp4";
        private void btnOpenFolder_Click(object sender, EventArgs e)
        {
            GlobalFFOptions.Configure(new FFOptions
            {
                BinaryFolder = pathToFFmpeg          // Path to folder containing ffmpeg.exe and ffprobe.exe

            });

            if (folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                treeView1.ImageList = imageList1;

                //Properties.Resources.vlc;
                ;
                string selectedPath = folderBrowserDialog1.SelectedPath;
                MessageBox.Show(Path.GetDirectoryName(folderBrowserDialog1.SelectedPath));
                // Make all file and folders object with selected path
                directoryStructure = new BrowseFiles.folderStructure(selectedPath);
                findAndAddLocalFolders(directoryStructure);

                TreeNode mainTreeNode = new TreeNode()
                {
                    Tag = directoryStructure,
                    ImageIndex = (int)treeViewImagesIndex.folder,
                    SelectedImageIndex = (int)treeViewImagesIndex.folder
                };
                // Icon folderIcon = Icon.ExtractAssociatedIcon(@"C:\Windows\System32\shell32.dll");

                fillTreeView(directoryStructure, mainTreeNode);
                treeView1.Nodes.Add(mainTreeNode);
                Console.Write(directoryStructure);
                textBox1.Text += "Total files: " + totalFiles;
                textBox1.Text += "\r\nCaptionLess files: " + captionLessFileCount;
                textBox1.Text += "\r\nCaptionfiles: " + captionFileCount;


                /*
            public string fileExtension { get; set; }
            public uint fileSeconds { get; set; }
            public string fileQuality { get; set; }
            public double fps { get; set; }
            public captionFileAttributes captionFile { get; set; }
                             */
            }
            else
            {
                MessageBox.Show("Folder failed to open");
            }
        }

        private void fillTreeView(folderStructure directoryStructure, TreeNode mainNode)
        {
            mainNode.Text = directoryStructure.thisFolderName;

            for (int i = 0; i < directoryStructure.folders.Count; i++)
            {
                TreeNode subNode = new TreeNode() { Text = directoryStructure.folders[i].thisFolderName, Tag = directoryStructure.folders[i], ImageIndex = (int)treeViewImagesIndex.folder, SelectedImageIndex = (int)treeViewImagesIndex.folder };

                mainNode.Nodes.Add(subNode);
                fillTreeView(directoryStructure.folders[i], subNode);
            }
            for (int i = 0; i < directoryStructure.files.Count; i++)
            {
                TreeNode subNodeFile = new TreeNode() { Text = directoryStructure.files[i].fullName, ForeColor = getTreeNodeTextColor(directoryStructure.files[i]), Tag = directoryStructure.files[i], SelectedImageIndex = BrowseFiles.getImageIndex(directoryStructure.files[i].fileExtension), ImageIndex = BrowseFiles.getImageIndex(directoryStructure.files[i].fileExtension) };

                mainNode.Nodes.Add(subNodeFile);
            }

        }

        private DirectoryInfo[] getFolders(string path)
        {
            DirectoryInfo di = new DirectoryInfo(path);
            return di.GetDirectories().OrderBy(folder => folder.Name).ToArray();
        }

        private FileInfo[] getFiles(string path, string[] pattern)
        {
            DirectoryInfo di = new DirectoryInfo(path);
            return di.GetFiles()
                .Where(file => pattern.Any(p => file.Name.EndsWith(p, StringComparison.OrdinalIgnoreCase)))
                .OrderBy(_file => _file.Name)
                .ToArray();

      
        }

        private List<captionFileAttributes> getCaptionFiles(string path, string[] pattern)
        {
            DirectoryInfo di = new DirectoryInfo(path);
            List<captionFileAttributes> captionFilesArr = new List<captionFileAttributes>();
            for (int i = 0; i < pattern.Length; i++)
            {
                foreach (FileInfo file in di.GetFiles().Where(file => file.Name.EndsWith(pattern[i], StringComparison.OrdinalIgnoreCase)))
                {
                    captionFilesArr.Add
                    (
                        new captionFileAttributes()
                        { 
                            path = file.FullName, // Full path to file
                            fullName = file.Name, // Name of file with extension
                            name = file.Name.Substring(0, file.Name.IndexOf(pattern[i])), // Name without any extension
                            fileExtension = pattern[i]
                        }
                    );
                }
            }
             
            return captionFilesArr;
        }

        private Color getTreeNodeTextColor(containedFile file)
        {
            if (file.captionFile != null)
            {
                captionFileCount += 1;
                return Color.Green;
            }
            else
            {
                captionLessFileCount += 1;
                textBox1.Text += Environment.NewLine + file.path;
                return Color.Red;
            }
        }

        private void findAndAddLocalFolders(folderStructure currentStructureFolder)
        {
            //  Add files from current mainFolder
            var itemsVar = returnFilesWithInformation(currentStructureFolder.path);
            currentStructureFolder.files = new List<containedFile>();
            /*
            if (itemsVar.Count > 0)
            { }
            */
            currentStructureFolder.files.AddRange(itemsVar);



            DirectoryInfo[] foundFolders = getFolders(currentStructureFolder.path);

            currentStructureFolder.folders = new List<folderStructure>();
            for (int i = 0; i < foundFolders.Length; i++)
            {
                currentStructureFolder.folders.Add
                    (
                        new BrowseFiles.folderStructure(foundFolders[i].FullName)
                    );

                findAndAddLocalFolders(currentStructureFolder.folders[i]);

            }

        }
        private List<containedFile> returnFilesWithInformation(string mainFolderPath)
        {
            //  List of all files in directory of specified folder
            List<containedFile> files = new List<containedFile>();

            List<captionFileAttributes> captions = getCaptionFiles(mainFolderPath, captionPattern);
            FileInfo[] contentFiles = getFiles(mainFolderPath, filePattern);
            // Goes through all files in specified folder
            foreach (FileInfo file in contentFiles)
            {
                totalFiles += 1;
                //  Gets path to current file
                FileInfo fileRead = new FileInfo(file.FullName);
                string nameWithoutExtension = Path.GetFileNameWithoutExtension(fileRead.Name);


                //  Adds information about current file to List
                
                    files.Add
                    (
                         new containedFile() { path = fileRead.FullName, fullName = fileRead.Name, name = nameWithoutExtension, fileSize = fileRead.Length, fileExtension = fileRead.Extension, captionFile = setCaptionFile(captions, nameWithoutExtension) }
                    );
                
            }

            return files;
        }

        private captionFileAttributes setCaptionFile(List<captionFileAttributes> captionsInFolderList, string fileNameWithoutExtension)
        {
            for (int i = 0; i < captionsInFolderList.Count; i++)
            {
                if (fileNameWithoutExtension == captionsInFolderList[i].name)
                {
                    return captionsInFolderList[i];
                }

            }
            return null;
        }

        private void btnTestVideo_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                var analyseVideoFile = FFProbe.Analyse(openFileDialog1.FileName);
                double fps = analyseVideoFile.PrimaryVideoStream.FrameRate;
                var duration = analyseVideoFile.PrimaryVideoStream.GetDuration();
                string quality = analyseVideoFile.PrimaryVideoStream.Width.ToString() + "x" + analyseVideoFile.PrimaryVideoStream.Height.ToString();
                textBox1.Text += $"FPS: {fps}";
                textBox1.Text += $"Duration: {duration}\r\n";
                textBox1.Text += $"Quality: {quality}\r\n";



            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            //MessageBox.Show(Path.GetFileNameWithoutExtension("idk.eng.srt"));
         
            string film = "film";
            string final = "film.cap";
            
        }

        private void textBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {

        }

        private void treeView1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (treeView1.SelectedNode != null)
            {
                if (treeView1.SelectedNode.Tag is containedFile)
                {
                    var idk = treeView1.SelectedNode.Tag as containedFile;
                    MessageBox.Show(idk.name);
                }
                else if (treeView1.SelectedNode.Tag is folderStructure)
                {
                    var idk = treeView1.SelectedNode.Tag as folderStructure;
                    MessageBox.Show(idk.thisFolderName);
                }
                else
                {
                    MessageBox.Show("Some BS" + treeView1.SelectedNode.Tag.ToString());
                }
            }
        }
    }
}
