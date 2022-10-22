using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Helper for FileDialogs
    /// </summary>
    public class FileDialogHelper
    {
        /// <summary>
        /// Get a Filter for FileDialog for Images based on Codecs.
        /// </summary>
        /// <returns>String with Codec formatted in OFD/SFD Filter</returns>
        public static string GetImageFilter()
        {
            string Filter = "";

            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
            string sep = string.Empty;

            foreach (var c in codecs)
            {
                string codecName = c.CodecName.Substring(8).Replace("Codec", "").Trim();
                string LocalizedCodecName = string.Format("{0} File", codecName);
                Filter = String.Format("{0}{1}{2} ({3})|{3}", Filter, sep, LocalizedCodecName, c.FilenameExtension.ToLowerInvariant());
                sep = "|";
            }

            Filter = String.Format("{0}{1}{2} ({3})|{3}", Filter, sep, "All Files", "*.*");
            return Filter;
        }
        /// <summary>
        /// Returns every File Extension based on installed codecs
        /// </summary>
        /// <returns><seealso cref="IEnumerable{T}"/><<seealso cref="string"/>> list of Codecs. Manually adds "jpg"</returns>
        public static IEnumerable<string> GetImageExtensions()
        {

            ImageCodecInfo[] codecs = ImageCodecInfo.GetImageEncoders();
            foreach (ImageCodecInfo codecInfo in codecs)
            {
                yield return codecInfo.CodecName.Substring(8).Replace("Codec", "").Trim();
            }
            yield return "JPG";
        }
    }
}
