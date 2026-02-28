using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;
using Newtonsoft.Json;
using NLog;

using ShadDev.Core.NET.Infrastructure.Attributes;

namespace ShadDev.Core.NET.Infrastructure
{
    /// <summary>
    /// Serialization Helper. Used in saving Files and repositories
    /// </summary>
    public static class SerializerHelper
    {
        /// <summary>
        /// Saves an object. Will search for a <see cref="FilePathAttribute"/> if no path provided
        /// </summary>
        /// <param name="toSave">Object to save</param>
        /// <param name="path">File to create. Can be null if object's class is provided with <see cref="FilePathAttribute"/></param>
        public static void Save(object toSave, string path = null, FileType fileType = FileType.Json)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    path = toSave.GetType().GetFilePath();
                    fileType = toSave.GetType().GetFileType();
                }
                catch (Exception e)
                {
                    BaseInstance.GetInstance().Log(LogLevel.Error, "Unable to find path" + path, e);
                    return;
                }
            }

            if (!Directory.Exists(Path.GetDirectoryName(path))) Directory.CreateDirectory(Path.GetDirectoryName(path));
            switch (fileType)
            {
                case FileType.Binary:
                    SaveBinary(toSave, path);
                    break;
                case FileType.Xml:
                    path = Path.ChangeExtension(path, "xml");
                    SaveToXml(toSave, path);
                    break;
                case FileType.Json:
                    path = Path.ChangeExtension(path, "json");
                    SaveToJson(toSave, path);
                    break;
                default:
                    throw new NotImplementedException("FileType " + fileType + " is not implemented");
            }
        }

        /// <summary>
        /// Saves the specified object to a file determined by the provided type information.
        /// </summary>
        /// <remarks>The file path and file type are derived from the provided type. Ensure that the type
        /// contains valid file path and file type information before calling this method.</remarks>
        /// <param name="toSave">The object to be saved. This parameter must not be null.</param>
        /// <param name="type">The type that specifies the file path and file type used for saving the object.</param>
        public static void Save(object toSave, Type type)
        {
            Save(toSave, type.GetFilePath(), type.GetFileType());
        }

        /// <summary>
        /// Loads an instance of the specified type from a file using the file path and file type associated with the
        /// provided type.
        /// </summary>
        /// <remarks>The method retrieves the file path and file type from the provided type before
        /// loading the instance. Ensure that the type has valid file path and file type information
        /// available.</remarks>
        /// <typeparam name="T">The type of the object to be loaded from the file.</typeparam>
        /// <param name="type">The type whose associated file path and file type are used to locate and load the object.</param>
        /// <returns>An instance of type T loaded from the file determined by the specified type.</returns>
        public static T? Load<T>(Type type)
        {
            return Load<T>(type.GetFilePath(), type.GetFileType());
        }

        /// <summary>
        /// Loads an object of type <see cref="T"/>. Will return null if nothing to load.
        /// </summary>
        /// <typeparam name="T">Type of object to load</typeparam>
        /// <param name="path">Path to load. Can be null if object's class is provided with <see cref="FilePathAttribute"/></param>
        /// <returns></returns>
        public static T? Load<T>(string path = null, FileType fileType = FileType.Json)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    path = typeof(T).GetFilePath();
                    fileType = typeof(T).GetFileType();
                }
                catch (Exception e)
                {
                    BaseInstance.GetInstance().Log(LogLevel.Error, "Unable to find path " + path, e);
                    return default;
                }
            }

            switch (fileType)
            {
                case FileType.Binary:
                    try
                    {
                        return LoadBinary<T>(path);
                    }
                    catch
                    {
                        return default;
                    }
                case FileType.Xml:
                    try
                    {
                        path = Path.ChangeExtension(path, "xml");
                        return LoadFromXml<T>(path);
                    }
                    catch
                    {
                        return default;
                    }
                case FileType.Json:
                    try
                    {
                        path = Path.ChangeExtension(path, "json");
                        return LoadFromJson<T>(path);
                    }
                    catch
                    {
                        return default;
                    }
                default:
                    throw new NotImplementedException("FileType " + fileType + " is not implemented");
            }
        }

        /// <summary>
        /// Loads an object of type <see cref="T"/>. Will return null if nothing to load.
        /// </summary>
        /// <typeparam name="T">Type of object to load</typeparam>
        /// <param name="path">Path to load. Can be null if object's class is provided with <see cref="FilePathAttribute"/></param>
        /// <returns></returns>
        public static T LoadBinary<T>(string path = null)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    path = typeof(T).GetFilePath();
                }
                catch (Exception e)
                {
                    BaseInstance.GetInstance().Log(LogLevel.Error, "Unable to find path" + path, e);
                    return default(T);
                }
            }
            if (!File.Exists(path)) return default(T);
            BinaryFormatter formatter = new BinaryFormatter();
            try
            {
                using (FileStream flux = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    flux.Position = 0;
                    T toReturn = (T)formatter.Deserialize(flux);
                    return toReturn;
                }
            }
                catch (Exception ex)
                {
                    BaseInstance.GetInstance().Log(LogLevel.Error, "Error while loading " + path, ex);
                    return default(T);
                }
        }

        /// <summary>
        /// Serializes the specified object to a binary file at the given path, or derives the path from the object's
        /// type if none is provided.
        /// </summary>
        /// <remarks>If the specified path is null or empty, the method attempts to determine a suitable
        /// file path based on the type of the object being serialized. The method creates the directory for the file if
        /// it does not already exist. Any exceptions during serialization are logged but do not propagate.</remarks>
        /// <param name="toSave">The object to serialize and save to a binary file. This object must be serializable.</param>
        /// <param name="path">The optional file path where the object will be saved. If not provided, the method attempts to derive the
        /// path from the object's type.</param>
        public static void SaveBinary(object toSave, string path = null)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    path = toSave.GetType().GetFilePath();
                }
                catch (Exception e)
                {
                    BaseInstance.GetInstance().Log(LogLevel.Error, "Unable to find path" + path, e);
                    return;
                }
            }
            string filePath = System.IO.Path.GetDirectoryName(path);
            if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);

            BinaryFormatter formatter = new BinaryFormatter();
            using (FileStream flux = new FileStream(path, FileMode.Create, FileAccess.Write))
            {
                try
                {
                    formatter.Serialize(flux, toSave);
                    flux.Flush();
                }
                catch (Exception e)
                {
                    BaseInstance.GetInstance().Log(LogLevel.Error, "cannot serialize", e);
                }
            }
        }

        /// <summary>
        /// Loads object from a XML String
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="XmlString"></param>
        /// <returns></returns>
        public static T? LoadFromXml<T>(string path)
        {
            string xmlString = LoadTextFromFile(path);
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            try
            {
                using (StringReader reader = new StringReader(xmlString))
                {
                    return (T)serializer.Deserialize(reader);
                }
            }
            catch
            {
                return default;
            }
        }

        /// <summary>
        /// Saves object to a XML String
        /// </summary>
        /// <param name="toSave"></param>
        /// <returns></returns>
        public static void SaveToXml(object toSave, string path)
        {
            Type t = toSave.GetType();

            XmlSerializer serializer = new XmlSerializer(t);
            try
            {
                using (TextWriter writer = new StringWriter())
                {
                    serializer.Serialize(writer, toSave);
                    var content = writer.ToString();
                    SaveTextToFile(content, path);
                }
            }
            catch
            {
                return;
            }
        }

        /// <summary>
        /// Loads object from a JSON String. Will return null if nothing to load.
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="jsonString"></param>
        /// <returns></returns>
        public static T? LoadFromJson<T>(string path)
        {
            string jsonString = LoadTextFromFile(path);
            if (string.IsNullOrWhiteSpace(jsonString)) return default;
            return JsonConvert.DeserializeObject<T>(jsonString, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate }) ?? default;
        }

        public static void SaveToJson(object toSave, string path)
        {

            var jsonString = JsonConvert.SerializeObject(toSave, Formatting.Indented, new JsonSerializerSettings() { NullValueHandling = NullValueHandling.Ignore, DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate });
            try
            {
                SaveTextToFile(jsonString, path);
            }
                catch (Exception e)
                {
                    BaseInstance.GetInstance().Log(LogLevel.Error, "Unable to find path", e);
                    return;
                }
        }

        /// <summary>
        /// Saves the text content to a specified file path. If the directory for the file does not exist, it will be created. Any existing file at the specified path will be overwritten.
        /// </summary>
        /// <param name="text">The text to Save</param>
        /// <param name="path">The path to the file</param>
        private static void SaveTextToFile(string text, string path)
        {
            if (!Directory.Exists(Path.GetDirectoryName(path))) Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, text);
        }

        /// <summary>
        /// Loads the text content from the specified file path.
        /// </summary>
        /// <remarks>If the file does not exist at the specified path, this method returns an empty string
        /// without throwing an exception.</remarks>
        /// <param name="path">The path to the file from which to read the text. Must be a valid file path; otherwise, an empty string is
        /// returned.</param>
        /// <returns>The text content of the file if it exists; otherwise, an empty string.</returns>
        private static string LoadTextFromFile(string path)
        {
            if (!File.Exists(path)) return string.Empty;
            return File.ReadAllText(path);
        }
    }
}
