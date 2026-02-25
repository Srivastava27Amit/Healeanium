using System;
using WebUIFramework.Utils;

namespace AgressoUITest.Config
{
    /// <summary>
    /// Application Configuration Settings class
    /// </summary>
    public static class ApplicationConfiguration
    {
        /// <summary>
        /// Web browser type
        /// </summary>
        public static string Browser
        {
            get
            {
                var browserName = (System.Environment.GetEnvironmentVariable("Test_Browser") == null) ? ConfigManager.GetConfiguration("Browser") : System.Environment.GetEnvironmentVariable("Test_Browser");
                return browserName;
            }
        }

        /// <summary>
        /// Get base url
        /// </summary>
        public static string BaseUrl
        {
            get
            {
                //var easyjetUserPassword = (System.Environment.GetEnvironmentVariable("EasyJetUserPassword") == null) ? ConfigManager.GetConfiguration("EasyjetUserPassword") : System.Environment.GetEnvironmentVariable("EasyJetUserPassword");
                var url = ConfigManager.GetConfiguration("BaseUrl"); 
                //url = url.Replace("EasyJetUserName", ConfigManager.GetConfiguration("EasyJetUserName"));
                //Console.WriteLine(url);
                return url;
            }
        }

        /// <summary>
        /// get browser stack user
        /// </summary>
        public static string BrowserStackUser
        {
            get
            {
                var browserStackKey = (System.Environment.GetEnvironmentVariable("BrowserStackUser") == null) ? ConfigManager.GetConfiguration("BrowserStackUser") : System.Environment.GetEnvironmentVariable("BrowserStackUser");
                return browserStackKey;
            }
        }

        /// <summary>
        /// get browser stack key
        /// </summary>
        public static string BrowserStackKey
        {
            get
            {
                var browserStackKey = (System.Environment.GetEnvironmentVariable("BrowserStackKey") == null) ? ConfigManager.GetConfiguration("BrowserStackKey") : System.Environment.GetEnvironmentVariable("BrowserStackKey");
                return browserStackKey;
            }
        }

        /// <summary>
        /// Application UserName
        /// </summary>
        public static string AppUserName
        {
            get
            {
                return ConfigManager.GetConfiguration("applicationUserName");
            }
        }

        /// <summary>
        /// Application password
        /// </summary>
        public static string AppPassword
        {
            get
            {
                var applicationPassword = (Environment.GetEnvironmentVariable("ApplicationPassword") == null) ? ConfigManager.GetConfiguration("ApplicationPassword") : System.Environment.GetEnvironmentVariable("ApplicationPassword");
                return applicationPassword;
            }
        }

        /// <summary>
        /// Application password
        /// </summary>
        public static string AppDevPassword
        {
            get
            {
                return ConfigManager.GetConfiguration("ApplicationDevPassword");
            }
        }

        /// <summary>
        /// Application password
        /// </summary>
        public static string SqlConnectionString
        {
            get
            {
                return ConfigManager.GetConfiguration("SqlConnectionString");
            }
        }

        /// <summary>
        /// Client
        /// </summary>
        public static string Client
        {
            get
            {
                var client = ConfigManager.GetConfiguration("Client");
                return client;
            }
            set { }
        }

        /// <summary>
        /// EasyJetUserName
        /// </summary>
        public static string EasyJetUserName
        {
            get
            {
                return (System.Environment.GetEnvironmentVariable("EASYJETUSERNAME") == null) ? ConfigManager.GetConfiguration("EASYJETUSERNAME") : System.Environment.GetEnvironmentVariable("EasyJetUserName");
            }
        }

        /// <summary>
        /// Application EasyJetPassword
        /// </summary>
        public static string EasyJetPassword
        {
            get
            {
                var easyjetUserPassword = (System.Environment.GetEnvironmentVariable("EASYJETUSERPASSORD") == null) ? ConfigManager.GetConfiguration("EASYJETUSERPASSORD") : System.Environment.GetEnvironmentVariable("EASYJETUSERPASSORD");

                return easyjetUserPassword;
            }
        }

        /// <summary>
        /// Path to Logs file storage
        /// </summary>
        public static bool RunInHeadlessMode
        {
            get
            {
                return Convert.ToBoolean(ConfigManager.GetConfiguration("IsRunInHeadlessMode"));
            }
        }

        /// <summary>
        /// To execute tests on BrowserStack
        /// </summary>
        public static bool RunOnBrowserStack
        {
            get
            {
                var value = (System.Environment.GetEnvironmentVariable("IsRunOnBrowserStack") == null) ? ConfigManager.GetConfiguration("IsRunOnBrowserStack") : System.Environment.GetEnvironmentVariable("IsRunOnBrowserStack");
                return Convert.ToBoolean(value);
            }
        }

        /// <summary>
        /// To execute tests on BrowserStack
        /// </summary>
        public static bool RunWithHealenium
        {
            get
            {
                var value = (System.Environment.GetEnvironmentVariable("UseHealenium") == null) ? ConfigManager.GetConfiguration("UseHealenium") : System.Environment.GetEnvironmentVariable("UseHealenium");
                return Convert.ToBoolean(value);
            }
        }

        public static string HealeniumProxyUrl
        {
            get
            {

                var healeniumProxyServer = (System.Environment.GetEnvironmentVariable("HealeniumProxyUrl") == null) ? ConfigManager.GetConfiguration("HealeniumProxyUrl") : System.Environment.GetEnvironmentVariable("HealeniumProxyUrl");

                return healeniumProxyServer;
            }
        }

        public static string HealeniumBackendUrl
        {
            get
            {
                var healeniumbackendServer = (System.Environment.GetEnvironmentVariable("HealeniumBackendUrl") == null) ? ConfigManager.GetConfiguration("HealeniumBackendUrl") : System.Environment.GetEnvironmentVariable("HealeniumBackendUrl");
                return healeniumbackendServer;
            }
        }

        public static string HealeniumSeleniumGridUi
        {
            get
            {
                var healeniumSeleniumGridServer = (System.Environment.GetEnvironmentVariable("HealeniumSeleniumGridUi") == null) ? ConfigManager.GetConfiguration("HealeniumSeleniumGridUi") : System.Environment.GetEnvironmentVariable("HealeniumSeleniumGridUi");
                return healeniumSeleniumGridServer;
            }
        }


        /// <summary>
        /// To execute tests parallel
        /// </summary>
        public static int LevelOfParallelism
        {
            get
            {
                var value = (System.Environment.GetEnvironmentVariable("LevelOfParallelism") == null) ? ConfigManager.GetConfiguration("LevelOfParallelism") : System.Environment.GetEnvironmentVariable("LevelOfParallelism");
                return Convert.ToInt32(value);
            }
        }
    }
}