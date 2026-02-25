using Microsoft.VisualStudio.TestPlatform.ObjectModel;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Remote;
using System;
using System.Collections.Generic;
using WebUIFramework.BrowserStack;
using WebUIFramework.Utils;

namespace WebUIFramework.Drivers
{
    public class DriverManager
    {
        private IWebDriver webDriver { get; set; }

        /// <summary>
        /// Get the webdriver on browser stack
        /// </summary>
        /// <param name="browsers"></param>
        /// <returns></returns>
        public IWebDriver CreateWebDriverOnBrowserStack(string browsers, string browserStackUser, string browserStackKey, string testName)
        {
            DriverOptions driverOptions;

            Dictionary<string, object> browserstackOptions = new Dictionary<string, object>();
            browserstackOptions.Add("os", "Windows");
            browserstackOptions.Add("osVersion", BrowserStackSettings.BrowserStackWindowsVersion);
            browserstackOptions.Add("local", BrowserStackSettings.BrowserStackLocal);
            browserstackOptions.Add("seleniumVersion", BrowserStackSettings.BrowserStackSeleniumVersion);
            browserstackOptions.Add("userName", browserStackUser);
            browserstackOptions.Add("accessKey", browserStackKey);
            browserstackOptions.Add("projectName", "Agresso Automation");
            browserstackOptions.Add("buildName", "Agresso: " + DateUtility.ToDateFormatddMMYYYY(DateTime.Now));
            browserstackOptions.Add("sessionName", testName);
            switch (browsers.ToLower())
            {
                case "chrome":
                    goto default;
                case "edge":
                    EdgeOptions edgeOptions = new Edge().Options();
                    edgeOptions.BrowserVersion = BrowserStackSettings.BrowserStackBrowserVersion;
                    edgeOptions.AddAdditionalOption("bstack:options", browserstackOptions);
                    driverOptions = edgeOptions;
                    break;

                default:
                    var chromeOptions = new Chrome().Options();
                    chromeOptions.BrowserVersion = BrowserStackSettings.BrowserStackBrowserVersion;
                    chromeOptions.AddAdditionalOption("bstack:options", browserstackOptions);
                    driverOptions = chromeOptions;
                    break;
            }

            webDriver = new RemoteWebDriver(
                 new Uri(BrowserStackSettings.BrowserStackUrl.ToString()), driverOptions
               );
            webDriver.Manage().Window.Maximize();
            return webDriver;
        }

        /// <summary>
        /// Get the webDriver based on requested browser
        /// </summary>
        /// <param name="browser"></param>
        /// <returns></returns>
        public IWebDriver GetDriver(string browser)
        {
            if (browser.Equals("Edge", StringComparison.OrdinalIgnoreCase))
            {
                webDriver = new EdgeDriver(
                    EdgeDriverService.CreateDefaultService(new Edge().Options()), new Edge().Options(), TimeSpan.FromMinutes(2));
                webDriver.Manage().Window.Maximize();
                return webDriver;
            }
            else
            {
                webDriver = new ChromeDriver(ChromeDriverService.CreateDefaultService(new Chrome().Options()), new Chrome().Options(), TimeSpan.FromMinutes(2));
                webDriver.Manage().Window.Maximize();
                return webDriver;
            }
        }

        public static IWebDriver Driver(string browser)
        {
            IWebDriver webDriver;
            if (browser.Equals("Edge", StringComparison.OrdinalIgnoreCase))
            {
                webDriver = new EdgeDriver(
                    EdgeDriverService.CreateDefaultService(new Edge().Options()), new Edge().Options(), TimeSpan.FromMinutes(2));
                webDriver.Manage().Window.Maximize();
                return webDriver;
            }
            else
            {
                webDriver = new ChromeDriver(ChromeDriverService.CreateDefaultService(new Chrome().Options()), new Chrome().Options(), TimeSpan.FromMinutes(2));
                webDriver.Manage().Window.Maximize();
                return webDriver;
            }
        }
    }
}