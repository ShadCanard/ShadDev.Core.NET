using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media.Imaging;

namespace ShadDev.Core.NET.Infrastructure
{
    [Serializable]
    public abstract class StoredData : IEquatable<StoredData>
    {
        public byte[] DataContent { get; set; }

        public string DataFileName { get; set; }

        public string DataFileExtension { get; set; }

        public object AdditionalData { get; set; }

        /// <summary>
        /// Serialize a file into byte array of this object
        /// </summary>
        /// <param name="FileName"></param>
        public void SaveFile(string FileName)
        {
            if (FileName.StartsWith("http"))
                DataContent = new WebClient().DownloadData(FileName);
            else
                DataContent = File.ReadAllBytes(FileName);

            DataFileName = Path.GetFileNameWithoutExtension(FileName);
            DataFileExtension = Path.GetExtension(FileName);
        }

        /// <summary>
        /// Creates a file in the Temp Folder and returns the object Path
        /// </summary>
        /// <returns></returns>
        public string LoadFile()
        {
            if (DataContent != null && DataContent.Length > 0)
            {
                string TempFilePath = Path.Combine(Path.GetTempPath(), DataFileName + DataFileExtension);
                if (!File.Exists(TempFilePath))
                    File.WriteAllBytes(TempFilePath, DataContent);
                return TempFilePath;
            }
            else
                return string.Empty;
        }

        public bool Equals(StoredData? other)
        {
            if (other is null)
                return false;
                
            return Enumerable.SequenceEqual(DataContent, other.DataContent) &&
                DataFileName == other.DataFileName &&
                DataFileExtension == other.DataFileExtension;
        }

        /// <summary>
        /// Returns true if the StoredData is an Image (for later conversion)
        /// </summary>
        /// <returns>True : The Stored Data is an Image</returns>
        public bool IsImage()
        {
            var Extensions = FileDialogHelper.GetImageExtensions();

            return Extensions.Select(ext => "." + ext.ToLowerInvariant()).Contains(DataFileExtension.ToLowerInvariant());
        }

        public bool Search(string wordToSearch)
        {
            return DataFileName.SafeContains(wordToSearch)
                || DataFileExtension.SafeContains(wordToSearch);
        }
    }
}
