using AgressoUITest.Enum;
using OpenQA.Selenium;
using System;
using System.Threading;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class EventAndReportPage : PageBase
    {
        #region[Constructor]

        public EventAndReportPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        #endregion
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;
        private string _eventStatus = "//tr[contains(@class,'slcRow')]//td[.='ReplaceText']";
        private By _interval = By.CssSelector("input[name*='interval'][type*='text']");
        #endregion

        #region[Elements]

        public IWebElement eventSetUp => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Event setup']"));
        public IWebElement reportSchedule => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Report schedule']"));
        public IWebElement eventStatus => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title*='Status'] > input[type*='text']"));
        public IWebElement runAs => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title*= 'Run as'] > input[type *= 'text']"));
        public IWebElement scheduleTab => _webDriver.FindWebElementInFrame(By.CssSelector("div[data-name*='ScheduleTab']"));
        public IWebElement interVal => _webDriver.FindWebElementInFrame(_interval);

        #endregion

        #region [Methods]

        public void OpenEventSetUp()
        {
            _commonPage.OpenMenu(Enum.Menu.SystemAdministration);
            eventSetUp.Click();
        }

        public void OpenReportSchedule()
        {
            _commonPage.OpenMenu(Enum.Menu.SystemAdministration);
            reportSchedule.Click();
        }

        public void ActivateOrDeactivateEventSetup(string jobId, JobStatus jobStatus, JobStatus changeJobStatus, bool isReport = false)
        {
            OpenJobID(jobId, isReport);
            Waiter.SpinWait(() =>
            {
                if (eventStatus.GetAtrributeValue() == jobStatus.ToString())
                {
                    try
                    {
                        _commonPage.openDropDown.Click();
                        Thread.Sleep(2000);
                        _webDriver.FindWebElementInFrame(By.XPath(_eventStatus.Replace("ReplaceText", changeJobStatus.ToString()))).Click();
                    }
                    catch
                    {
                        _webDriver.FindWebElementInFrame(By.XPath(_eventStatus.Replace("ReplaceText", changeJobStatus.ToString()))).Click();
                    }
                }
                return eventStatus.GetAtrributeValue() == changeJobStatus.ToString();
            }, timeout: TimeSpan.FromSeconds(Constants.LongWait)
                 );

            _commonPage.Save();
            _commonPage.OK();
            _commonPage.Close();
            _commonPage.ClosePopup(timeOut: 3);
        }

        public void ScheduleJob(string jobId, string interval = "30")
        {
            _commonPage.Close();
            _commonPage.ClosePopup(timeOut: 3);
            OpenJobID(jobId, true);

            Waiter.SpinWait(() =>
            {
                scheduleTab.Click();
                scheduleTab.Click();
                Browser.SwitchToFrame();
                if (interVal.GetAtrributeValue().Trim() != interval)
                {
                    _webDriver.SelectAndSetValue(_interval, interval);
                    interVal.SendKeys(Keys.Tab);
                }

                return interVal.GetAtrributeValue() == interval;
            }, timeout: TimeSpan.FromSeconds(Constants.LongWait)
             );
            Thread.Sleep(1000);
            _commonPage.Save();
            _commonPage.Save();
            _commonPage.OK();
            _commonPage.Close();
            _commonPage.ClosePopup(timeOut: 3);
        }

        private void OpenJobID(string jobId, bool isReport = false)
        {
            Waiter.SpinWait(() =>
            {
                Browser.SwitchToDefault();
                _commonPage.OpenMenu(Menu.SystemAdministration);
                if (isReport)
                { reportSchedule.Click(); }
                else
                {
                    eventSetUp.Click();
                }
                return _webDriver.FindWebElementInFrame(_commonPage.bylookUp, 3).Displayed == true;
            }, timeout: TimeSpan.FromSeconds(Constants.LongWait)
                 );
            Waiter.SpinWait(() =>
            {
                _commonPage.lookUp.SendKeys(jobId);
                _commonPage.SelectResultList("Select the event job");
                Thread.Sleep(2000);
                _commonPage.lookUp.SendKeys(Keys.Tab);
                Thread.Sleep(2000);
                return !string.IsNullOrEmpty(runAs.GetAtrributeValue().RemoveSpaces());
            }, timeout: TimeSpan.FromSeconds(Constants.LongWait)
                 );
        }

        #endregion
    }
}