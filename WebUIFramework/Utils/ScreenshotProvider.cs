using OpenQA.Selenium;
using System;
using System.IO;

namespace WebUIFramework.Utils
{
    public class ScreenshotProvider
    {
        /// <summary>
        /// Capture the screenshot
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="outputDirectory"></param>
        /// <param name="filePath"></param>
        public void CaptureScreenshot(IWebDriver webDriver, string outputDirectory, string filePath)
        {
            var snapshot = webDriver as ITakesScreenshot;
            try
            {
                var screenshot = snapshot.GetScreenshot();
                if (!Directory.Exists(outputDirectory))
                    Directory.CreateDirectory(outputDirectory);
                screenshot.SaveAsFile(filePath, ScreenshotImageFormat.Png);

                //return $"Screenshot: {filePath}";
            }
            catch (Exception ex)
            {
                try
                {
                    Console.WriteLine("No screenshot taken (Screenshot Exception Thrown!) {0}", ex.Message);
                    String ss = ((ITakesScreenshot)webDriver).GetScreenshot().ToString();

                    byte[] imageBytes = Convert.FromBase64String(ss);
                    if (!Directory.Exists(outputDirectory))
                        Directory.CreateDirectory(outputDirectory);
                    using (BinaryWriter bw = new BinaryWriter(new FileStream(filePath, FileMode.Append, FileAccess.Write)))
                    {
                        bw.Write(imageBytes);
                        bw.Close();
                    }
                }
                catch
                { Console.WriteLine("No screenshot taken (Screenshot Exception Thrown!) {0}", ex.Message); }

                //return "No screenshot taken (Screenshot Exception Thrown!)";
            }
        }
    }
}