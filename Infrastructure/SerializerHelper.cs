using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Xml.Serialization;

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
        public static void Save(object toSave, string path = null, bool asXml = false)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    path = toSave.GetType().GetFilePath();
                    asXml = toSave.GetType().GetAsXml();
                }
                catch (Exception e)
                {
                    Instance.GetInstance().Log(LogLevel.Error, "Unable to find path" + path, e);
                    return;
                }
            }

            if (!Directory.Exists(Path.GetDirectoryName(path))) Directory.CreateDirectory(Path.GetDirectoryName(path));
            if (asXml)
            {
                path = Path.ChangeExtension(path, "xml");
                File.WriteAllText(path, SaveToString(toSave));
            }
            else
            {
                SaveBinary(toSave, path);
            }
        }

        public static void Save(object toSave, Type type)
        {
            Save(toSave, type.GetFilePath(), type.GetAsXml());
        }

        public static T Load<T>(Type type)
        {
            return Load<T>(type.GetFilePath(), type.GetAsXml());
        }

        /// <summary>
        /// Loads an object of type <see cref="T"/>. Will return null if nothing to load.
        /// </summary>
        /// <typeparam name="T">Type of object to load</typeparam>
        /// <param name="path">Path to load. Can be null if object's class is provided with <see cref="FilePathAttribute"/></param>
        /// <returns></returns>
        public static T Load<T>(string path = null, bool asXml = false)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                try
                {
                    path = typeof(T).GetFilePath();
                    asXml = typeof(T).GetAsXml();
                }
                catch (Exception e)
                {
                    Instance.GetInstance().Log(LogLevel.Error, "Unable to find path " + path, e);
                    return default(T);
                }
            }
            if (asXml)
            {
                try
                {

                    path = Path.ChangeExtension(path, "xml");
                    return LoadFromString<T>(File.ReadAllText(path));
                }
                catch
                {
                    return default(T);
                }
            }
            else
            {
                try
                {
                    return LoadBinary<T>(path);
                }
                catch
                {
                    return default(T);
                }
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
                    Instance.GetInstance().Log(LogLevel.Error, "Unable to find path" + path, e);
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
                Instance.GetInstance().Log(LogLevel.Error, "Error while loading " + path, ex);
                return default(T);
            }
        }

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
                    Instance.GetInstance().Log(LogLevel.Error, "Unable to find path" + path, e);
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
                    Instance.GetInstance().Log(LogLevel.Error, "cannot serialize", e);
                }
            }
        }

        /// <summary>
        /// Loads object from a XML String
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="XmlString"></param>
        /// <returns></returns>
        public static T LoadFromString<T>(string XmlString)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(T));
            try
            {
                using (StringReader reader = new StringReader(XmlString))
                {
                    return (T)serializer.Deserialize(reader);
                }
            }
            catch
            {
                return default(T);
            }
        }

        /// <summary>
        /// Saves object to a XML String
        /// </summary>
        /// <param name="toSave"></param>
        /// <returns></returns>
        public static string SaveToString(object toSave)
        {
            Type t = toSave.GetType();

            XmlSerializer serializer = new XmlSerializer(t);
            try
            {
                using (TextWriter writer = new StringWriter())
                {
                    serializer.Serialize(writer, toSave);
                    return writer.ToString();
                }
            }
            catch
            {
                return default(string);
            }
        }
    }
}
