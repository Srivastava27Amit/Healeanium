using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using WebUIFramework.Extensions;
using WebUIFramework.WaitHandler;

namespace WebUIFramework.BrowserUtil
{
    public class Browser
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        #endregion

        public Browser(IWebDriver webdriver)
        { _webDriver = webdriver; }

        /// <summary>
        /// Get the current window handle
        /// </summary>
        public string CurrentWindowHandle
        {
            get { return _webDriver.CurrentWindowHandle; }
        }

        /// <summary>
        /// Get the First window handle
        /// </summary>
        public string FirstWindowHandle
        {
            get
            {
                var windowHandles = _webDriver.WindowHandles;
                return windowHandles[0];
            }
        }

        /// <summary>
        ///get the driver
        /// </summary>
        public IWebDriver Driver
        {
            get { return _webDriver; }
        }

        /// <summary>
        /// Get the last window handle
        /// </summary>
        public string LastWindowHandle
        {
            get
            {
                var windowHandles = _webDriver.WindowHandles;
                return windowHandles[windowHandles.Count - 1];
            }
        }

        public ReadOnlyCollection<string> WindowHandles
        {
            get { return _webDriver.WindowHandles; }
        }

        /// <summary>
        /// Traverse back from the history in the browser.
        /// </summary>
        public Browser Back()
        {
            _webDriver.Navigate().Back();
            return this;
        }

        /// <summary>
        /// Remove the focus
        /// </summary>
        /// <param name="querySelector"></param>
        public void Blur(string querySelector)
        {
            ExecuteScript($"document.querySelector('{querySelector}').blur()");
        }

        /// <summary>
        /// Clears the cookies of the browser.
        /// </summary>
        public Browser ClearCookies()
        {
            _webDriver.Manage().Cookies.DeleteAllCookies(); // seems to cause some troubles for IE local runs
            return this;
        }

        /// <summary>
        /// Closes current tab
        /// </summary>
        public void CloseCurrentTab()
        {
            _webDriver.Close();
        }

        /// <summary>
        /// Run async script
        /// </summary>
        /// <param name="script"></param>
        /// <param name="args"></param>
        /// <returns></returns>
        public object ExecuteAsyncScript(string script, params object[] args)
        {
            try
            {
                return ((IJavaScriptExecutor)_webDriver).ExecuteAsyncScript(script, args);
            }
            catch (WebDriverTimeoutException)
            {
                // If timeout or any errors
                throw;
            }
        }

        /// <summary>
        /// Runs JS
        /// </summary>
        /// <param name="script">script to run</param>
        /// <param name="args">optional args</param>
        public object ExecuteScript(string script, params object[] args)
        {
            try
            {
                return ((IJavaScriptExecutor)_webDriver).ExecuteScript(script, args);
            }
            catch (WebDriverTimeoutException)
            {
                // If timeout or any errors
            }
            //TODO: check if we could just throw exception
            return null;
        }

        /// <summary>
        /// Traverse forward from the history of the browser.
        /// </summary>
        public Browser Forward()
        {
            _webDriver.Navigate().Forward();
            return this;
        }

        /// <summary>
        /// get All computed style element
        /// </summary>
        /// <param name="webElement"></param>
        /// <returns></returns>
        public string GetAnyComputedStyleOfElement(IWebElement element, string property)
        {
            IJavaScriptExecutor executor = (IJavaScriptExecutor)_webDriver;
            return executor.ExecuteScript("return window.getComputedStyle(arguments[0]).getPropertyValue(\'" + property + "\'); ", element).ToString();
        }

        /// <summary>
        /// get All computed style element
        /// </summary>
        /// <param name="webElement"></param>
        /// <returns></returns>
        public string GetAnyComputedStyleOfElement(string cssLable, string property)
        {
            IJavaScriptExecutor executor = (IJavaScriptExecutor)_webDriver;
            if (cssLable.Contains("before"))
            {
                cssLable = cssLable.Replace(":before", "");
                var text = ExecuteScript($"return window.getComputedStyle(document.querySelector('{cssLable}'), ':before').getPropertyValue(\'" + property + "\')").ToString();
                return text.ToString();
            }
            else
            {
                var text = ExecuteScript($"return window.getComputedStyle(document.querySelector('{cssLable}')).getPropertyValue(\'" + property + "\')").ToString();
                return text.ToString();
            }
        }

        /// <summary>
        /// Scrolls to the spcified element with use of JS
        /// </summary>
        /// <param name="webElement"></param>
        /// <returns></returns>
        public string GetComputedStyleElement(string element)
        {
            if (element.Contains("before"))
            {
                element = element.Replace(":before", "");
                var text = ExecuteScript($"return window.getComputedStyle(document.querySelector('{element}'), ':before').getPropertyValue('content')");
                return text.ToString();
            }
            else
            {
                var text = ExecuteScript($"return window.getComputedStyle(document.querySelector('{element}')).getPropertyValue('content')");
                return text.ToString();
            }
        }

        /// <summary>
        /// get the computed style element content text
        /// </summary>
        /// <param name="webElement"></param>
        /// <returns></returns>
        //public string GetComputedStyleElement(IWebElement element)
        //{
        //    IJavaScriptExecutor executor = (IJavaScriptExecutor)_webDriver;
        //    return executor.ExecuteScript("return window.getComputedStyle(arguments[0]).getPropertyValue('content');", element).ToString();
        //}
        public string GetComputedStyleElement(IWebElement element)
        {
            IJavaScriptExecutor executor = (IJavaScriptExecutor)_webDriver;
            return executor.ExecuteScript($"return window.getComputedStyle({element}.getPropertyValue('content');").ToString();
        }

        /// <summary>
        /// Get any hidden value of element
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public string GetHiddenValueOfAElement(IWebElement element)
        {
            string newPasswordFieldValue = ExecuteScript("return arguments[0].value;", element).ToString();
            return newPasswordFieldValue;
        }

        /// <summary>
        /// Gets the current URL of the browser.
        /// </summary>
        public string GetUrl()
        {
            return _webDriver.Url;
        }

        /// <summary>
        /// Get read only collection of window handles
        /// </summary>
        /// <returns></returns>
        public ReadOnlyCollection<string> GetWindowHandles()
        {
            return _webDriver.WindowHandles;
        }

        public void GoFrame()
        {
            _webDriver.SwitchTo().DefaultContent();
            WebDriverWait wait = new WebDriverWait(_webDriver, TimeSpan.FromSeconds(60));
            wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.TagName("iframe")));
            wait.Until(ExpectedConditions.FrameToBeAvailableAndSwitchToIt(By.TagName("frame")));
        }

        /// <summary>
        /// Returns value of cookie
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public string JsGetCookieNamed(string name)
        {
            var script = $@"var n='{name}'+'=';var cookies=decodeURIComponent(document.cookie).split(';');" +
                    @"for(var i=0;i<cookies.length;i++){var c=cookies[i];while (c.charAt(0)==' '){" +
                    @"c=c.substring(1);}if (c.indexOf(n)==0&&c.length!=n.length)" +
                    @"{return c.substring(n.length, c.length);}}return ''";
            return ExecuteScript(script) as string;
        }

        /// <summary>
        /// Maximizes this instance of the browser.
        /// </summary>
        public Browser Maximize()
        {
            _webDriver.Manage().Window.Maximize();
            return this;
        }

        /// <summary>
        /// Move hover
        /// </summary>
        /// <param name="webElement"></param>
        public void MouseHover(IWebElement webElement)
        {
            webElement.ScrollToElement();

            try
            {
                Actions toolAct = new Actions(_webDriver);
                toolAct.MoveToElement(webElement).Build().Perform();
            }
            catch
            { }
        }

        /// <summary>
        /// Mouse hover without the scrolling to the element
        /// </summary>
        /// <param name="webElement"></param>
        public void MouseHoverWithoutScrollingToElement(IWebElement webElement)
        {
            try
            {
                Actions toolAct = new Actions(_webDriver);
                toolAct.MoveToElement(webElement).Build().Perform();
            }
            catch
            { }
        }

        /// <summary>
        /// Opens the specified URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        public Browser Open(string url)
        {
            _webDriver.Url = url;
            _webDriver.WaitForPageLoaded();
            _webDriver.SwitchTo().DefaultContent();
            return this;
        }

        /// <summary>
        /// Traverses the specified URL.
        /// </summary>
        /// <param name="url">The URL.</param>
        public Browser OpenUrl(string url)
        {
            Open(url);
            return this;
        }

        /// <summary>
        /// Press Enter
        /// </summary>
        public void PressEnter()
        {
            Actions builder = new Actions(_webDriver);
            builder.SendKeys(Keys.Enter);
        }

        /// <summary>
        /// Press Key
        /// </summary>
        public void PressTab()
        {
            Actions builder = new Actions(_webDriver);
            builder.SendKeys(Keys.Tab);
        }

        /// <summary>
        /// Refreshes this browser instance by resubmitting the URL.
        /// </summary>
        public Browser Refresh()
        {
            _webDriver.Navigate().Refresh();
            _webDriver.Navigate().Refresh();
            //_webDriver.WaitForPageLoaded();
            return this;
        }

        /// <summary>
        /// Scroll whole page to Bottom
        /// </summary>
        public void ScrollBottom()
        {
            ExecuteScript("window.scrollTo(0, document.body.scrollHeight)");
        }

        /// <summary>
        /// Scroll whole page to Top
        /// </summary>
        public void ScrollTop()
        {
            ExecuteScript("window.scrollTo(0,0)");
        }

        public void StopPageLoading()
        { ExecuteScript("window.stop();"); }

        public ITargetLocator SwitchTo()
        {
            return _webDriver.SwitchTo();
        }

        /// <summary>
        /// Switch to default content
        /// </summary>
        public void SwitchToDefault()
        {
            try { SwitchTo().DefaultContent(); }
            catch { }
        }

        /// <summary>
        /// wait at least 30 sec element is visible
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="by"></param>
        /// <param name="timeoutInSeconds"></param>
        /// <returns></returns>
        public void SwitchToFrame(double timeoutInSeconds = Constants.Constants.DefaultWait, int index = 1)
        {
            var bySelector = By.TagName("iframe");
            int count = 0;
            if (timeoutInSeconds > 0)
            {
                _webDriver.SwitchTo().DefaultContent();
                Waiter.SpinWait(() =>
                {
                    return _webDriver.FindWebElements(bySelector, 1).Count() >= index && _webDriver.FindWebElements(bySelector, 1)[index - 1].Displayed == true;
                }, TimeSpan.FromSeconds(60));


                count = _webDriver.FindWebElements(bySelector, 60).Count();
                if (count > 1)
                {
                    count = index;
                }
                else
                { count = 1; }

                try
                {
                    _webDriver.SwitchTo().Frame(_webDriver.FindWebElements(bySelector, 60)[count - 1]);
                    _webDriver.SwitchTo().Frame(_webDriver.FindWebElements(By.TagName("frame"), 30)[0]);
                }
                catch { }
            }
        }

        /// <summary>
        /// Switches to determined window handle
        /// </summary>
        /// <param name="windowHandle">int windowHandle</param>
        public void SwitchToWindowHandle(string windowHandle)
        {
            _webDriver.SwitchTo().Window(windowHandle);
        }
    }
}