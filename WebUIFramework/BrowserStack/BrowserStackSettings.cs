using System;

namespace WebUIFramework.BrowserStack
{
    internal static class BrowserStackSettings
    {
        /// <summary>
        /// Number of days in the past of which screenshots are kept, older ones should be deleted
        /// </summary>
        public static int DaysOfScreenshotsToKeep { get; set; }

        /// <summary>
        /// BrowserStack's grid Uri.
        /// </summary>
        public static Uri BrowserStackUrl { get; set; }

        /// <summary>
        /// BrowserStack user name
        /// </summary>
        public static string BrowserStackUser { get; set; }

        /// <summary>
        /// BrowserStack access key
        /// </summary>
        public static string BrowserStackKey { get; set; }

        /// <summary>
        /// Connect to BrowserStack as a local connection.  (BrowserStackLocal.exe must be running)
        /// </summary>
        /// <see cref="https://www.browserstack.com/local-testing#command-line"/>
        public static string BrowserStackLocal { get; set; }

        /// <summary>
        /// Enable debug mode on BrowserStack
        /// </summary>
        public static string BrowserStackDebug { get; set; }

        /// <summary>
        /// Capability Custom - The windows version of the desktop OS. I.E (Windows 10, Windows 7..)
        /// </summary>
        public static string BrowserStackWindowsVersion { get; set; }

        /// <summary>
        /// To define selenoum version on BrowserStack
        /// </summary>
        public static string BrowserStackSeleniumVersion { get; set; }

        /// <summary>
        /// Capability Custom - The type of web browser to use. I.E (Edge, IE..)
        /// </summary>
        public static string BrowserStackCustomBrowser { get; set; }

        /// <summary>
        /// Capability Custom - The version of the selected browser to use. I.E (11.0, 7.0 for IE)
        /// </summary>
        public static string BrowserStackBrowserVersion { get; set; }

        /// <summary>
        /// Release version
        /// </summary>
        public static string ReleaseVersion { get; set; }

        /// <summary>
        /// Test environment
        /// </summary>
        public static string TestEnvironment { get; set; }

        static BrowserStackSettings()
        {
            var Browser = Environment.GetEnvironmentVariable("Browser") ?? "chrome";
            DaysOfScreenshotsToKeep = Convert.ToInt32(Environment.GetEnvironmentVariable("DaysOfScreenshotsToKeep") ?? "10");
            BrowserStackUrl = new Uri(Environment.GetEnvironmentVariable("BrowserStackUrl") ?? "https://hub-cloud.browserstack.com/wd/hub/");
            BrowserStackUser = BrowserStackSettings.BrowserStackUser;
            BrowserStackKey = BrowserStackSettings.BrowserStackKey;
            BrowserStackLocal = Environment.GetEnvironmentVariable("BrowserStackLocal") ?? "true";
            BrowserStackDebug = Environment.GetEnvironmentVariable("BrowserStackDebug") ?? "true";
            BrowserStackWindowsVersion = Environment.GetEnvironmentVariable("BrowserStackWindowsVersion") ?? "10";
            BrowserStackSeleniumVersion = Environment.GetEnvironmentVariable("BrowserStackSeleniumVersion") ?? "4.1.0";
            BrowserStackCustomBrowser = Environment.GetEnvironmentVariable("BrowserStackCustomBrowser") ?? String.Empty;
            BrowserStackBrowserVersion = Environment.GetEnvironmentVariable("BrowserStackBrowserVersion") ?? "latest";
            ReleaseVersion = Environment.GetEnvironmentVariable("ReleaseVersion") ?? "0.0.0.0";
            TestEnvironment = Environment.GetEnvironmentVariable("TestEnvironment") ?? "Test environment";
        }
    }
}