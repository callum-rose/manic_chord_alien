using System;
using System.IO;
using UnityEngine;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace Utils
{
    public static class FileUtil
    {
        public readonly static string persistantPath = Application.persistentDataPath + "/SaveData";
        public readonly static string resourcesPath = Application.dataPath + "/Resources/SaveData";

        readonly static string uncompressedFileTag = "<uncompressed>";
        readonly static string appendedFileTag = "<appended>";
        readonly static string appendTag = "<json>";

        // ********************************
        // SAVE
        // ********************************

        /// <summary>
        /// Finds all <see cref="MonoBehaviour"/> in the scene that implement 
        /// <see cref="ISaveAndLoadable"/> and invokes their <see cref="ISaveAndLoadable.SaveData"/>
        /// method.
        /// </summary>
        public static void SaveAll()
        {
            var iFileables = UnityEngine.Object.FindObjectsOfType<UnityEngine.Object>().OfType<ISaveAndLoadable>();
            foreach (var f in iFileables)
                f.SaveData();
        }

        /// <summary>
        /// Saves object as a json string. Object must implement <see cref="IJsonable"/>.
        /// </summary>
        public static void SaveAsJsonToPersistantData(string filename, object data)
        {
            SaveAsJson(persistantPath, filename, data);
        }

        /// <summary>
        /// Saves object as a json string. Object must implement <see cref="IJsonable"/>.
        /// </summary>
        public static void SaveAsJsonToResources(string filename, object data)
        {
            // redirect 
            SaveAsJson(resourcesPath, filename, data);
        }

        /// <summary>
        /// Saves object as a json string. Object must implement <see cref="IJsonable"/>.
        /// </summary>
        public static void SaveAsJson(string directory, string filename, object data)
        {
            //if (!data.GetType().GetInterfaces().Contains(typeof(IJsonable)))
            //{
            //    LogUtil.WriteError("Object " + data + "does not implement " + typeof(IJsonable));
            //    return;
            //}

            string dataString = JsonConvert.SerializeObject(data);

            WriteText(directory, filename, dataString, WriteMode.OVERWRITE);
        }

        public static void AppendJsonToResources(string filename, object data)
        {
            AppendJson(persistantPath, filename, data);
        }

        public static void AppendJson(string directory, string filename, object data)
        {
            //if (!data.GetType().GetInterfaces().Contains(typeof(IJsonable)))
            //{
            //    LogUtil.WriteError("Object " + data + "does not implement " + typeof(IJsonable));
            //    return;
            //}

            string dataString = JsonConvert.SerializeObject(data);

            WriteText(directory, filename, dataString, WriteMode.APPEND_JSON);
        }

        public static void WriteTextToResources(string filename, string data, WriteMode mode)
        {
            WriteText(persistantPath, filename, data, mode);
        }

        public static void WriteText(string directory, string filename, string data, WriteMode mode)
        {
            if (!Directory.Exists(directory))
            {
                try
                {
                    Directory.CreateDirectory(directory);
                }
                catch (Exception e)
                {
                    LogUtil.WriteException(e);
                    return;
                }
            }

            filename = filename.Replace('/', '_');
            filename = filename.Replace('\\', '_');
            string filePath = directory + "/" + filename + ".txt";

            try
            {
                switch (mode)
                {
                    case WriteMode.OVERWRITE:
                        File.WriteAllText(filePath, data);
                        break;
                    case WriteMode.APPEND:
                        File.AppendAllText(filePath, data);
                        break;
                    case WriteMode.NEW_LINE:
                        File.AppendAllText(filePath, "\n" + data);
                        break;
                    case WriteMode.APPEND_JSON:
                        data = appendTag + data;
                        if (!File.Exists(filePath))
                            File.AppendAllText(filePath, appendedFileTag + "\n" + data);
                        else
                            File.AppendAllText(filePath, data);
                        break;
                }
            }
            catch (Exception e)
            {
                LogUtil.WriteException(e);
                return;
            }

            LogUtil.Write("Saved data to " + directory + "/" + filename);
        }

        // ********************************
        // LOAD
        // ********************************

        /// <summary>
        /// Loads object from a json string/>.
        /// </summary>
        public static T LoadFromPersistantData<T>(string filename)
        {
            LogUtil.Write($"LoadFromPersistantData {typeof(T)}");
            return LoadJson<T>(persistantPath, filename);
        }

        /// <summary>
        /// Loads object from a json string/>.
        /// </summary>
        public static T LoadJsonFromResources<T>(string filename)
        {
            TextAsset text = Resources.Load<TextAsset>(filename);

            if (text == null)
            {
                LogUtil.WriteError($"No text resource at path {filename}");
                return default;
            }

            string dataString = text.text;

            if (string.IsNullOrEmpty(dataString))
            {
                LogUtil.WriteError($"Text asset at path {filename} is empty");
                return default;
            }

            T dataObj;
            try
            {
                dataObj = JsonConvert.DeserializeObject<T>(dataString);
            }
            catch (JsonException e)
            {
                LogUtil.WriteException(e);
                return default;
            }

            LogUtil.Write("Loaded object " + dataObj);

            return dataObj;
        }

        /// <summary>
        /// Loads object from a json string/>.
        /// </summary>
        public static T LoadJson<T>(string directory, string filename)
        {
            //if (!typeof(T).GetInterfaces().Contains(typeof(IJsonable)))
            //{
            //    LogUtil.WriteError("Type " + typeof(T) + " does not implement " + typeof(IJsonable));
            //    return default(T);
            //}

            string dataString;
            if (!ReadText(directory, filename, out dataString))
            {

                return default(T);
            }

            if (dataString == null)
                return default(T);

            T dataObj;
            try
            {
                dataObj = JsonConvert.DeserializeObject<T>(dataString);
            }
            catch (Exception e)
            {
                return default(T);
            }

            LogUtil.Write("Loaded object " + dataObj);

            return dataObj;
        }

        public static List<T> LoadAppendedJsonsFromResources<T>(string filename)
        {
            return LoadAppendedJsons<T>(persistantPath, filename);
        }

        public static List<T> LoadAppendedJsons<T>(string directory, string filename)
        {
            //if(!typeof(T).GetInterfaces().Contains(typeof(IJsonable)))
            //{
            //    LogUtil.WriteError("Type " + typeof(T) + " does not implement " + typeof(IJsonable));
            //    return null;
            //}

            string dataString;
            if (!ReadText(directory, filename, out dataString))
            {
                LogUtil.WriteError($"returning null for load json type {typeof(T)}");
                return null;
            }

            if (dataString == null)
                return null;

            //int zippedTagIndex = dataString.IndexOf(uncompressedFileTag);
            //if (zippedTagIndex < 0)
            //    // data looks to be compressed still
            //    dataString = ZipUtil.Decompress(dataString);

            //int appendTagIndex = dataString.IndexOf(appendedFileTag);
            //if (appendTagIndex < 0)
            //{
            //    LogUtil.WriteError("File not in the correct format. " + filename);
            //    return null;
            //}

            //dataString = dataString.Remove(appendTagIndex, appendedFileTag.Length);

            List<string> dataStrings = dataString.Split(new string[] { appendTag }, StringSplitOptions.RemoveEmptyEntries).ToList();

            List<T> dataList = new List<T>();
            foreach (string s in dataStrings)
            {
                try
                {
                    T alien = JsonConvert.DeserializeObject<T>(s);
                    dataList.Add(alien);
                }
                catch (Exception e)
                {

                }
            }
            
            LogUtil.Write("Loaded objects");

            return dataList;
        }

        public static bool ReadTextFromResouces(string filename, out string text)
        {
            text = null;

            TextAsset asset = Resources.Load<TextAsset>(filename);

            if (asset == null)
                return false;

            text = asset.text;

            return text != null;
        }

        public static bool ReadText(string directory, string filename, out string text)
        {
            text = null;

            filename = filename.Replace('/', '_');
            filename = filename.Replace('\\', '_');
            string filePath = directory + "/" + filename + ".txt";

            if (!File.Exists(filePath))
            {
                LogUtil.WriteWarning("Path: " + filePath + " does not exist.");
                return false;
            }

            try
            {
                text = File.ReadAllText(filePath);
            }
            catch (Exception e)
            {
                LogUtil.WriteException(e);
                return false;
            }

            LogUtil.Write("Loaded text from " + filePath);

            return true;
        }
    }
}

public enum WriteMode
{
    APPEND, APPEND_JSON, OVERWRITE, NEW_LINE
}