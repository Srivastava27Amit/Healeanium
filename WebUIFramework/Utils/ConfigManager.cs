using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.IO;
using System.Reflection;

namespace WebUIFramework.Utils
{
    public class ConfigManager
    {
        private static IConfiguration Conf { get; set; }

        public ConfigManager()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(GetCurrentlyExecutingDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .AddEnvironmentVariables();
            Conf = builder.Build();
        }

        public static ConfigManager Instance { get; } = new ConfigManager();

        /// <summary>
        /// get the key value based on key name
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public static string GetConfiguration(string key)
        {
            var val = ConfigurationManager.AppSettings[key];
            if (val == null)
                val = Conf.GetValue<string>(key);
            return val;
        }

        /// <summary>
        /// get the current executing directory location
        /// </summary>
        /// <returns></returns>
        public static string GetCurrentlyExecutingDirectory()
        {
            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar;
        }
    }
}