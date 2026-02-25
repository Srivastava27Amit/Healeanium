using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using WebUIFramework.BrowserUtil;

namespace WebUIFramework.PageBase
{
    public class PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        #endregion

        public PageBase(IWebDriver webDriver)
        {
            _webDriver = webDriver;
            Browser = new Browser(_webDriver);
        }

        public Browser Browser { get; }

        /// <summary>
        /// Get the Page instance
        /// </summary>
        /// <typeparam name="TPage"></typeparam>
        /// <param name="args"></param>
        /// <returns></returns>
        public TPages GetPage<TPages>(params object[] args) where TPages : PageBase
        {
            return CreatePage<TPages>(_webDriver, args);
        }

        /// <summary>
        /// Create the Page
        /// </summary>
        /// <typeparam name="TPage"></typeparam>
        /// <param name="webDriver"></param>
        /// <param name="additionalArgs"></param>
        /// <returns></returns>
        public static TPages CreatePage<TPages>(IWebDriver webDriver, params object[] additionalArgs) where TPages : PageBase
        {
            var args = MergeArguments(new object[] { webDriver }, additionalArgs);
            return CreateInstance<TPages>(args);
        }

        /// <summary>
        /// Create an instance of the page
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="args"></param>
        /// <returns></returns>
        public static T CreateInstance<T>(object[] args)
        {
            return (T)Activator.CreateInstance(typeof(T), args);
        }

        /// <summary>
        /// merge any arguments
        /// </summary>
        /// <param name="requiredArgs"></param>
        /// <param name="optionalArgs"></param>
        /// <returns></returns>
        private static object[] MergeArguments(object[] requiredArgs, params object[] optionalArgs)
        {
            var result = new List<object>();
            if (requiredArgs != null && requiredArgs.Length != 0)
            {
                result.AddRange(requiredArgs);
            }

            if (optionalArgs != null && optionalArgs.Length != 0)
            {
                result.AddRange(optionalArgs);
            }
            return result.ToArray();
        }
    }
}