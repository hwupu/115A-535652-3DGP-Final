using System;
using System.IO;
using System.Security;
using UnityEngine;

namespace Project3DGP.Core.Persistence
{
    /// <summary>JSON file storage for plain serializable data; callers validate their own schema.</summary>
    public static class JsonFileStore
    {
        public static bool TrySave<T>(string path, T data, out string error) where T : class
        {
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(path) || data == null)
            {
                error = "A save path and non-null save data are required.";
                return false;
            }

            string temporaryPath = null;
            try
            {
                var json = JsonUtility.ToJson(data, true);
                if (string.IsNullOrWhiteSpace(json) || json == "null")
                {
                    error = "Save data did not produce a JSON object.";
                    return false;
                }

                var fullPath = Path.GetFullPath(path);
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));
                // A sibling keeps the temporary file on the same volume for atomic replacement.
                temporaryPath = fullPath + "." + Guid.NewGuid().ToString("N") + ".tmp";
                File.WriteAllText(temporaryPath, json);
                if (File.Exists(fullPath))
                    File.Replace(temporaryPath, fullPath, null);
                else
                    File.Move(temporaryPath, fullPath);
                return true;
            }
            catch (Exception exception) when (IsStorageFailure(exception))
            {
                error = "Could not save: " + exception.Message;
                return false;
            }
            finally
            {
                if (temporaryPath != null)
                {
                    try
                    {
                        File.Delete(temporaryPath);
                    }
                    catch (Exception exception) when (IsStorageFailure(exception))
                    {
                        // Cleanup must not hide the write error or change the previous good save.
                    }
                }
            }
        }

        public static bool TryLoad<T>(string path, out T data, out string error) where T : class
        {
            data = null;
            error = string.Empty;
            if (string.IsNullOrWhiteSpace(path))
            {
                error = "A save path is required.";
                return false;
            }

            try
            {
                var json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                {
                    error = "The save file is empty.";
                    return false;
                }
                var loaded = JsonUtility.FromJson<T>(json);
                if (loaded == null)
                {
                    error = "The save file does not contain a JSON object.";
                    return false;
                }
                data = loaded;
                return true;
            }
            catch (Exception exception) when (IsStorageFailure(exception))
            {
                error = "Could not load: " + exception.Message;
                return false;
            }
        }

        static bool IsStorageFailure(Exception exception)
        {
            return exception is IOException || exception is UnauthorizedAccessException ||
                exception is ArgumentException || exception is NotSupportedException ||
                exception is InvalidOperationException || exception is SecurityException;
        }
    }
}
