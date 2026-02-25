using BrowserStack;
using System.Collections.Generic;

namespace WebUIFramework
{
    /// <summary>
    /// Create a secure connection to BrowserStack so that secure websites can be accessed by BrowserStack.
    /// </summary>
    public static class BrowserStackLocal
    {
        private static Local _browserStackLocal;

        /// <summary>
        /// Start BrowserStackLocal connection.
        /// </summary>
        public static void Start(string browserStackKey)
        {
            _browserStackLocal = new Local();
            List<KeyValuePair<string, string>> bsLocalArgs = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("key", browserStackKey)
            };
            _browserStackLocal.start(bsLocalArgs);
        }

        /// <summary>
        /// Stop BrowserStackLocal connection if it active.
        /// </summary>
        public static void Stop()
        {
            if (_browserStackLocal != null) _browserStackLocal.stop();
        }
    }
}