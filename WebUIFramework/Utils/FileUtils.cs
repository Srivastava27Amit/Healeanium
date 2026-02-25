using System;
using System.IO;

namespace WebUIFramework.Utils
{
    public class FileUtils
    {
        /// <summary>
        /// Write the file
        /// </summary>
        /// <param name="directoryPath">directory path</param>
        /// <param name="fileName">File name</param>
        /// <param name="txt">text is going to be written</param>
        public void WriteFile(string directoryPath, string fileName, string txt)
        {
            try
            {
                if (!Directory.Exists(directoryPath))
                    Directory.CreateDirectory(directoryPath);
                string path = Path.Combine(directoryPath, fileName);
                // Check if file already exists. If yes, delete it.
                if (!File.Exists(path))
                {
                    using (FileStream fs = File.Create(path))
                    {
                    }
                    File.Delete(path);
                }
                using (var tw = new StreamWriter(path, true))
                {
                    tw.WriteLine(txt);
                    tw.WriteLine(Environment.NewLine);
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.ToString());
            }
        }

        /// <summary>
        /// Delete the file from the given path
        /// </summary>
        /// <param name="filePath"></param>
        public void DeleteFile(string filePath)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
            }
            catch (Exception Ex)
            {
                Console.WriteLine(Ex.ToString());
            }
        }
    }
}