using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
using WebUIFramework.Extensions;

namespace WebUIFramework.WaitHandler
{
    public static class Wait
    {
        /// <summary>
        /// set the driver implicit wait
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="waitTimeSpan"></param>
        public static void SetImplicitWait(this IWebDriver driver, TimeSpan waitTimeSpan)
        {
            driver.Manage().Timeouts().ImplicitWait = waitTimeSpan;
        }

        /// <summary>
        /// Wait until element text is set
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void SetTextAndWaitUntilElementTextIsSet(this IWebDriver webDriver, By locator, string text, int secs = Constants.Constants.DefaultWait)
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() =>
                {
                    webDriver.FindWebElement(locator).Clear();
                    webDriver.FindWebElement(locator).SendKeys(text);
                    var element = webDriver.FindWebElement(locator);
                    return (element.Text.Contains(text));
                }, locator.ToString() + " Element text is not set", secs);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Wait until element text is set
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void SetValueAndWaitUntilElementValueIsSet(this IWebDriver webDriver, By locator, string text, int secs = Constants.Constants.DefaultWait)
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() =>
                {
                    webDriver.FindWebElement(locator).Clear();
                    Thread.Sleep(2000);
                    webDriver.SelectAndSetValue(locator, text);
                    return (webDriver.FindWebElement(locator, 2).GetAttribute("value").Contains(text));
                }, locator.ToString() + " Element value is not set", secs);
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        /// <summary>
        /// Wait until ajax is loaded
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="secs"></param>
        public static void WaitAjax(this IWebDriver driver, int secs = Constants.Constants.DefaultWait)
        {
            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(secs));
            wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript("return (typeof jQuery != 'undefined') && (jQuery.active === 0)"));
        }

        /// <summary>
        /// Wait until alert is available
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="secs"></param>
        public static void WaitForAlertTobeAvailable(this IWebDriver driver, int secs = Constants.Constants.DefaultWait)
        {
            try
            {
                TimeSpan ts = new TimeSpan(0, 0, secs);
                WebDriverWait myWait = new WebDriverWait(driver, ts);
                myWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(InvalidElementStateException), typeof(WebDriverException));
                myWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.AlertIsPresent());
            }
            catch
            {
            }
        }

        /// <summary>
        /// Wait until the dom is ready
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="pollingDuration"></param>
        /// <param name="iterations"></param>
        public static void WaitForDomReady(this IWebDriver driver, TimeSpan pollingDuration, int iterations)
        {
            var javaScriptExecutor = driver as IJavaScriptExecutor;
            if (!Equals(javaScriptExecutor, null))
            {
                for (var index = 0; index < iterations; ++index)
                {
                    try
                    {
                        if (javaScriptExecutor.ExecuteScript("return document.readyState", Array.Empty<object>()).ToString().Equals("complete"))
                            return;
                    }
                    catch
                    {
                    }

                    Thread.Sleep(pollingDuration);
                }
                throw new Exception("Dom is not ready");
            }
        }

        /// <summary>
        /// Wait until element is available to be clicked
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementClickable(this IWebDriver driver, By locator, int secs = Constants.Constants.DefaultWait, string message = "Element is not clickable")
        {
            try
            {
                TimeSpan ts = new TimeSpan(0, 0, secs);
                WebDriverWait myWait = new WebDriverWait(driver, ts);
                myWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(InvalidElementStateException), typeof(WebDriverException));
                myWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementToBeClickable(locator));
            }
            catch (Exception e)
            {
                throw new NoSuchDriverException(locator.ToString() + message, e);
            }
        }

        /// <summary>
        /// Wait until element is displayed
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementDisplayed(this IWebDriver webDriver, By locator, int secs = Constants.Constants.DefaultWait, string message = "")
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() => webDriver.FindElement(locator).Displayed == true, message, secs);
            }
            catch
            {
                throw new NoSuchDriverException(locator.ToString() + "Element is not displayed");
            }
        }

        /// <summary>
        /// Wait until element is Enabled
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementEnabled(this IWebDriver webDriver, By locator, int secs = Constants.Constants.DefaultWait, string message = "")
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() => webDriver.FindElement(locator).Enabled == true, message, secs);
            }
            catch
            {
                throw new NoSuchDriverException(locator.ToString() + " Element is not enabled");
            }
        }

        /// <summary>
        /// Wait until element is displayed
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementInFrameIsDisplayed(this IWebDriver webDriver, By locator, int secs = Constants.Constants.DefaultWait, string message = "")
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() => webDriver.FindWebElementsInFrame(locator, 1)[0].Displayed == true, message, secs);
            }
            catch
            {
                throw new Exception(locator.ToString() + " Element in frame is not displayed");
            }
        }

        /// <summary>
        /// Wait until element is not available
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementInFrameIsNotAvailable(this IWebDriver webDriver, By locator, int secs = Constants.Constants.DefaultWait, string message = "")
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() => webDriver.FindWebElementsInFrame(locator, 1).Count == 0, message, secs);
            }
            catch
            {
                throw new Exception(locator.ToString() + "Element is Available");
            }
        }

        /// <summary>
        /// Wait until element is not displayed
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementNotDisplayed(this IWebDriver webDriver, By locator, int secs = Constants.Constants.DefaultWait, string message = "")
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() => webDriver.FindElement(locator).Displayed == false, message, secs);
            }
            catch
            {
                throw new NoSuchDriverException(locator.ToString() + " Element is displayed");
            }
        }

        /// <summary>
        /// Wait until element is not present
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementNotPresent(this IWebDriver webDriver, By locator, int secs = 1, string message = "")
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() => webDriver.FindWebElements(locator, secs).Count == 0, message + " Element is present", secs);
            }
            catch
            {
                throw new NoSuchDriverException(locator.ToString() + " Element is present");
            }
        }

        /// <summary>
        /// Wait until element is  present
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="secs"></param>
        public static void WaitForElementPresent(this IWebDriver driver, By atBy, int secs = Constants.Constants.DefaultWait, string errorMessage = "")
        {
            try
            {
                var driverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(secs));
                //driverWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
                //driverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(atBy));
            }
            catch
            {
                if (errorMessage != string.Empty) { Console.WriteLine("Error message is {0}", errorMessage); }
                throw new NoSuchElementException(atBy.ToString() + "Element is not present");
            }
        }

        /// <summary>
        /// wait until element is visible
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForElementVisible(this IWebDriver driver, By atBy, int secs = Constants.Constants.DefaultWait, string message = "")
        {
            try
            {
                var driverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(secs));
                //driverWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
                //driverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementIsVisible(atBy));
            }
            catch
            {
                throw new NoSuchElementException(atBy.ToString() + " Element Not Visible");
            }
        }

        /// <summary>
        /// Wait until frame is available
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitForFrameTobeAvailable(this IWebDriver driver, By atBy, int secs = Constants.Constants.DefaultWait)
        {
            try
            {
                TimeSpan ts = new TimeSpan(0, 0, secs);
                WebDriverWait myWait = new WebDriverWait(driver, ts);
                myWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(InvalidElementStateException), typeof(WebDriverException));
                myWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.FrameToBeAvailableAndSwitchToIt(atBy));
            }
            catch
            {
            }
        }

        /// <summary>
        /// Wait until page is in intaractive state or page is completly loaded
        /// </summary>
        /// <param name="webDriver"></param>
        public static void WaitForIntractive(this IWebDriver webDriver)
        {
            try
            {
                new WebDriverWait(webDriver, TimeSpan.FromSeconds(5))
     .Until(d =>
     {
         var result = ((IJavaScriptExecutor)d).ExecuteScript("return document.readyState");
         return result.Equals("interactive") || result.Equals("complete");
     });
            }
            catch
            { }
        }

        /// <summary>
        /// Wait until page is loaded
        /// </summary>
        /// <param name="driver"></param>
        public static void WaitForPageLoaded(this IWebDriver driver)
        {
            try
            {
                var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(Constants.Constants.LongWait));
                wait.Until(d => (bool)((IJavaScriptExecutor)d).ExecuteScript("return document.readyState").Equals("complete"));
            }
            catch (WebDriverTimeoutException)
            {
                // If timeout, then page is not loaded. For all other exceptions, do not catch.
            }
        }

        /// <summary>
        /// Wait until element text is expected text
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="text"></param>
        /// <param name="pollingInterval"></param>
        /// <param name="iterations"></param>
        public static void WaitForTextPresent(this IWebDriver driver, By atBy, string text, int secs = Constants.Constants.DefaultWait)
        {
            try
            {
                var driverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(secs));
                driverWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
                driverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.TextToBePresentInElement(driver.FindWebElement(atBy), text));
            }
            catch
            {
                throw new Exception(atBy.ToString() + " text is not present");
            }
        }

        /// <summary>
        /// Wait until element text is expected text
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="text"></param>
        /// <param name="pollingInterval"></param>
        /// <param name="iterations"></param>
        public static void WaitForValuePresent(this IWebDriver driver, By atBy, string text, int secs = Constants.Constants.DefaultWait)
        {
            try
            {
                var driverWait = new WebDriverWait(driver, TimeSpan.FromSeconds(secs));
                driverWait.IgnoreExceptionTypes(typeof(StaleElementReferenceException), typeof(NoSuchElementException));
                driverWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.TextToBePresentInElementValue(driver.FindElement(atBy), text));
            }
            catch
            {
                throw new Exception(atBy.ToString() + " value is not present");
            }
        }

        /// <summary>
        /// Wait in sec
        /// </summary>
        /// <param name="sec"></param>
        public static void WaitInSec(int sec = 2)
        {
            Thread.Sleep(sec * 1000);
        }

        /// <summary>
        /// Wait until element is checked
        /// </summary>
        /// <param name="webDriver"></param>
        /// <param name="locator"></param>
        /// <param name="message"></param>
        public static void WaitUntilElementIsCheckedOrNot(this IWebDriver webDriver, By locator, int index = 0, bool checkState = true, int secs = Constants.Constants.DefaultWait)
        {
            try
            {
                Waiter.SpinWaitEnsureSatisfied(() =>
                {
                    webDriver.FindWebElements(locator)[index].JavaScriptClick();
                    Thread.Sleep(500);
                    return Convert.ToBoolean(webDriver.FindWebElements(locator)[index].GetAttribute("checked")) == checkState;
                }, "Wait until element value is checked or unchecked", secs);
            }
            catch
            {
                throw new NoSuchDriverException(locator.ToString() + " Element is not checked");
            }
        }

        /// <summary>
        /// Wait until element is not exist
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitUntilNotExists(this IWebDriver driver, By atBy, int secs, string message = "Element is not visible")
        {
            try
            {
                TimeSpan ts = new TimeSpan(0, 0, secs);
                WebDriverWait myWait = new WebDriverWait(driver, ts);

                myWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.ElementExists(atBy));
            }
            catch (Exception e)
            {
                throw new NoSuchDriverException(message, e);
            }
        }

        /// <summary>
        /// Wait until element is not visible
        /// </summary>
        /// <param name="driver"></param>
        /// <param name="atBy"></param>
        /// <param name="secs"></param>
        /// <param name="message"></param>
        public static void WaitUntilNotVisible(this IWebDriver driver, By atBy, int secs, string message = "Element is not visible")
        {
            try
            {
                TimeSpan ts = new TimeSpan(0, 0, secs);
                WebDriverWait myWait = new WebDriverWait(driver, ts);

                myWait.Until(SeleniumExtras.WaitHelpers.ExpectedConditions.InvisibilityOfElementLocated(atBy));
            }
            catch (Exception e)
            {
                throw new NoSuchDriverException(message, e);
            }
        }
    }
}