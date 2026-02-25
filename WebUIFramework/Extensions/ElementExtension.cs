using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using WebUIFramework.BrowserUtil;
using WebUIFramework.WaitHandler;

namespace WebUIFramework.Extensions
{
    public static class ElementExtension
    {
        private static string script = "var items = [], el = arguments[0]; while (el && el.nodeType == 1) { var item = el.tagName.toLowerCase(); if (el.id) { item += '#' + el.id; } else { var parent = el.parentNode, child = el, pos = 1; while (parent && parent.nodeType == 1 && child != parent.firstElementChild) { pos++; child = child.previousElementSibling; } item += ':nth-child(' + pos + ')'; } items.splice(0, 0, item); el = el.parentNode; } return items.join(' > ');";

        /// <summary>
        /// Get the By locator of an element
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static By ByLocator(this IWebElement element, out bool isDollarInLocator)
        {
            string locator = string.Empty;
            // Use JavaScript to get the locator of the element
            try
            {
                locator = (string)((IJavaScriptExecutor)Driver(element)).ExecuteScript(script, element);
            }
            catch (StaleElementReferenceException)
            {
                Waiter.SpinWait(() =>
                {
                    locator = (string)((IJavaScriptExecutor)Driver(element)).ExecuteScript(script, element);
                    return locator != string.Empty;
                }, timeout: TimeSpan.FromSeconds(Constants.Constants.LongWait)
                );
            }
            if (locator.Contains("$"))
            { isDollarInLocator = true; }
            else
                isDollarInLocator = false;

            return By.CssSelector(locator);
        }

        /// <summary>
        /// Get the By locator of an element
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static string GetLocator(this IWebElement element)
        {
            // Use JavaScript to get the locator of the element
            string locator = (string)((IJavaScriptExecutor)Driver(element)).ExecuteScript(script, element);
            return locator;
        }

        /// <summary>
        /// ClickElement on the element
        /// </summary>
        /// <param name="element"></param>
        public static void ClickElement(this IWebElement element)
        {
            bool isDollarInLocator;
            var byLocator = ByLocator(element, out isDollarInLocator);
            var driver = ((IWrapsDriver)element).WrappedDriver;

            if (isDollarInLocator)
            {
                try
                {
                    element.ScrollToElement();
                    element.Click();
                }
                catch
                {
                    element.Click();
                }
            }
            else
            {
                try
                {
                    Wait.WaitForElementDisplayed(driver, byLocator);
                    Wait.WaitForElementClickable(driver, byLocator);
                    driver.FindWebElement(byLocator).ScrollToElement();
                    driver.FindWebElement(byLocator).Click();
                }
                catch
                {
                    Wait.WaitForElementDisplayed(driver, byLocator);
                    Wait.WaitForElementClickable(driver, byLocator);
                    driver.FindWebElement(byLocator).ScrollToElement();
                    driver.FindWebElement(byLocator).JavaScriptClick();
                }
            }
        }

        public static void DoubleClick(this IWebElement element)
        {// Create an instance of Actions class
            Actions actions = new Actions(((IWrapsDriver)element).WrappedDriver);

            // Perform the double ClickElement action
            actions.DoubleClick(element).Perform();
        }

        /// <summary>
        /// Get the driver from the element
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static IWebDriver Driver(this IWebElement element)
        {
            var driver = ((IWrapsDriver)element).WrappedDriver;
            return driver;
        }

        /// <summary>
        /// Enter the text
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        public static void ClearAndEnterText(this IWebElement element, string text, bool isClear = true)
        {
            bool isDollarInLocator;
            var byLocator = ByLocator(element, out isDollarInLocator);
            var driver = ((IWrapsDriver)element).WrappedDriver;

            if (isDollarInLocator)
            {
                element.ScrollToElement();
                element.ClickElement();
            }
            else
            {
                try
                {
                    Wait.WaitForElementDisplayed(driver, byLocator);
                    Wait.WaitForElementClickable(driver, byLocator);
                    driver.FindWebElement(byLocator).ScrollToElement();
                    if (isClear)
                        driver.FindWebElement(byLocator).Clear();
                    driver.FindWebElement(byLocator).SendKeys(text);
                    if(element.Text.Contains("PPRD"))
                    driver.FindWebElement(byLocator).SendKeys(Keys.Tab);


                }
                catch (StaleElementReferenceException)
                {
                    Wait.WaitForElementDisplayed(driver, byLocator);
                    Wait.WaitForElementClickable(driver, byLocator);
                    driver.FindWebElement(byLocator).ScrollToElement();
                    if (isClear)
                        driver.FindWebElement(byLocator).Clear();
                    driver.FindWebElement(byLocator).SendKeys(text);
                }
            }
        }

        public static void EnterText(this IWebElement element, string text)
        {
            ClearAndEnterText(element, text, false);
        }

        public static void PressTab(this IWebElement element)
        {
            element.SendKeys(Keys.Tab);
        }

        /// <summary>
        /// get attribute value
        /// </summary>
        /// <param name="element"></param>
        /// <param name="text"></param>
        public static string GetAtrributeValue(this IWebElement element)
        {
            return element.GetAttribute("value");
        }

        /// <summary>
        /// wait at least 30 sec element is visible
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="by"></param>
        /// <param name="timeoutInSeconds"></param>
        /// <returns></returns>
        public static IWebElement FindWebElement(this IWebDriver driver, By by, double timeoutInSeconds = Constants.Constants.DefaultWait)
        {
            try
            {
                if (timeoutInSeconds > 0)
                {
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));

                    return wait.Until(drv => drv.FindElements(by).FirstOrDefault());
                }
            }
            catch (Exception ex)
            {
                Assert.IsTrue(false, "Element " + by.ToString() + " is not found", ex);
            }
            driver.WaitForElementDisplayed(by);
            return driver.FindElement(by);
        }

        //FreshImplementation

        public static IWebElement FindWebElementUsingHelenium(this IWebDriver driver, By by, double timeoutInSeconds = Constants.Constants.DefaultWait)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
            wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));

            try
            {
                IWebElement el = wait.Until(drv => drv.FindElement(by));

                wait.Until(drv =>
                 {
                     try { return el.Displayed; }
                     catch (StaleElementReferenceException) { el = drv.FindElement(by); return el.Displayed; }
                 });

                return el;
            }
            catch
            {
                throw;
            }
        }


        /// <summary>
        /// Find Element in frame
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="by"></param>
        /// <param name="timeoutInSeconds"></param>
        /// <returns></returns>
        public static IWebElement FindWebElementInFrame(this IWebDriver driver, By by, double timeoutInSeconds = Constants.Constants.DefaultWait)
        {
            try
            {
                if (timeoutInSeconds > 0)
                {
                    SwitchToFrame(driver);
                    var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                    wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
                    return wait.Until(drv => drv.FindElements(by).FirstOrDefault());
                }
            }
            catch (Exception ex)
            {
                Assert.IsTrue(false, "Element in frame " + by.ToString() + " is not found", ex);
            }
            return driver.FindElement(by);
        }

        /// <summary>
        /// wait at least 30 sec elements are visible
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="by"></param>
        /// <param name="timeoutInSeconds"></param>
        /// <returns></returns>
        public static ReadOnlyCollection<IWebElement> FindWebElements(this IWebDriver driver, By by, int timeoutInSeconds = Constants.Constants.DefaultWait)
        {
            if (timeoutInSeconds > 0)
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
                return wait.Until(drv => drv.FindElements(by));
            }
            return driver.FindElements(by);
        }

        /// <summary>
        /// Find Elements in frame
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="by"></param>
        /// <param name="timeoutInSeconds"></param>
        /// <returns></returns>
        public static ReadOnlyCollection<IWebElement> FindWebElementsInFrame(this IWebDriver driver, By by, double timeoutInSeconds = Constants.Constants.DefaultWait)
        {
            SwitchToFrame(driver);
            if (timeoutInSeconds > 0)
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutInSeconds));
                wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
                return wait.Until(drv => drv.FindElements(by));
            }
            return driver.FindElements(by);
        }

        public static void SwitchToFrame(IWebDriver _webDriver, double timeoutInSeconds = Constants.Constants.DefaultWait, int index = 1)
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
                _webDriver.SwitchTo().Frame(_webDriver.FindWebElements(bySelector, 60)[count - 1]);
                _webDriver.SwitchTo().Frame(_webDriver.FindWebElements(By.TagName("frame"), 30)[0]);
            }
        }

        /// <summary>
        /// Get the link Text
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static string GetLinkText(this IWebElement element)
        {
            return element.Text;
        }

        /// <summary>
        /// Get the selected drop down
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static string GetSelectedDropDown(this IWebElement element)
        {
            SelectElement ddl = new SelectElement(element);
            return ddl.AllSelectedOptions.First().ToString();
        }

        /// <summary>
        /// Get the dropdown list options
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static IList<IWebElement> GetSelectedListOptions(this IWebElement element)
        {
            SelectElement ddl = new SelectElement(element);
            return ddl.AllSelectedOptions;
        }

        /// <summary>
        /// Hover on the element
        /// </summary>
        /// <param name="element"></param>
        /// <param name="webDriver"></param>
        public static void Hover(this IWebElement element, IWebDriver webDriver)
        {
            Actions actions = new Actions(webDriver);
            actions.MoveToElement(element).Perform();
        }

        /// <summary>
        /// Element is displayed
        /// </summary>
        /// <param name="element"></param>
        /// <returns></returns>
        public static bool IsDisplayed(this IWebElement element)
        {
            bool result;
            try
            {
                result = element.Displayed;
                Console.WriteLine(element + " is Displayed.");
            }
            catch (Exception)
            {
                result = false;
                Console.WriteLine(element + " is not Displayed.");
            }

            return result;
        }

        /// <summary>
        /// Validate Element is present
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="by"></param>
        /// <returns></returns>
        public static bool IsElementPresent(this IWebDriver driver, By by)
        {
            try
            {
                return driver.FindElement(by).Displayed;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Validate element is displayed and enabled
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="by"></param>
        /// <returns></returns>
        public static bool IsElementVisible(this IWebDriver driver, By by)
        {
            try
            {
                return driver.FindElement(by).Displayed && driver.FindElement(by).Enabled;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        /// Sometime selenium ClickElement does not work so we can use javascript ClickElement
        /// </summary>
        /// <param name="element"></param>
        /// <param name="webDriver"></param>
        public static void JavaScriptClick(this IWebElement element)
        {
            bool isDollarInLocator;
            element.ScrollToElement();
            var byLocator = ByLocator(element, out isDollarInLocator);
            var driver = Driver(element);
            IJavaScriptExecutor executor = (IJavaScriptExecutor)driver;
            if (!isDollarInLocator)
            {
                driver.WaitForElementPresent(byLocator);
                executor.ExecuteScript("arguments[0].click();", driver.FindElement(byLocator));
            }
            else
            { executor.ExecuteScript("arguments[0].click();", element); }
        }

        /// <summary>
        /// Scrolls to the spcified element with use of JS
        /// </summary>
        /// <param name="webElement"></param>
        /// <returns></returns>
        public static void ScrollToElement(this IWebElement webElement, bool alignToTop = true)
        {
            try
            {
                ((IJavaScriptExecutor)Driver(webElement)).ExecuteScript($"arguments[0].scrollIntoView('{alignToTop}');", webElement);
            }
            catch (StaleElementReferenceException)
            {
                try { ((IJavaScriptExecutor)Driver(webElement)).ExecuteScript($"arguments[0].scrollIntoView('{alignToTop}');", webElement); } catch (Exception) { }
            }
            //System.Threading.Thread.Sleep(500);
        }

        /// <summary>
        /// Scrolls to the spcified element with use of JS
        /// </summary>
        /// <param name="webElement"></param>
        /// <returns></returns>
        public static void ScrollToElement(this IWebElement webElement, IWebDriver driver, bool alignToTop = true)
        {
            try
            {
                ((IJavaScriptExecutor)driver).ExecuteScript($"arguments[0].scrollIntoView('{alignToTop}');", webElement);
            }
            catch (StaleElementReferenceException)
            {
                ((IJavaScriptExecutor)driver).ExecuteScript($"arguments[0].scrollIntoView('{alignToTop}');", webElement);
            }
            //System.Threading.Thread.Sleep(500);
        }

        /// <summary>
        /// Scrolls to the bottom of an element's height with use of JS
        /// </summary>
        /// <param name="webElement"></param>
        /// <returns></returns>
        public static void ScrollToElementBottom(this IWebElement webElement)
        {
            ((IJavaScriptExecutor)Driver(webElement)).ExecuteScript($"arguments[0].scrollTop = arguments[0].scrollHeight;", webElement);
            // System.Threading.Thread.Sleep(500);
        }

        /// <summary>
        /// Select the dropdown list
        /// </summary>
        /// <param name="element"></param>
        /// <param name="value"></param>
        public static void SelectDropDownList(this IWebElement element, string value)
        {
            SelectElement ddl = new SelectElement(element);
            ddl.SelectByText(value);
        }

        public static void SelectAndSetValue(this IWebDriver driver, By locator, string value)
        {
            try { driver.FindWebElement(locator).ClickElement(); } catch { }

            Thread.Sleep(200);
            driver.FindWebElement(locator).EnterText(Keys.Control + "a");
            Thread.Sleep(500);
            driver.FindWebElement(locator).EnterText(Keys.Delete);
            Thread.Sleep(1000);
            driver.FindWebElement(locator).EnterText(value);
            Thread.Sleep(500);
        }

        public static void DeleteValue(this IWebDriver driver, By locator)
        {
            try { driver.FindWebElement(locator).ClickElement(); } catch { }

            Thread.Sleep(200);
            driver.FindWebElement(locator).EnterText(Keys.Control + "a");
            Thread.Sleep(500);
            driver.FindWebElement(locator).EnterText(Keys.Delete);
            Thread.Sleep(500);
        }
    }
}