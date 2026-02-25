using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.UserMessages;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class TaskPage : PageBase
    {
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;

        public TaskPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        private string _xpathTaskTable = "*//table[@role='presentation']//tbody//tr/td/div[contains(text(),'ReplaceText')]";
        public string _textOnPage = "*//*[contains(text(),'ReplaceText')]";
        private By _tasks = By.CssSelector("div[title*='Tasks']");
        private By _taskTable = By.CssSelector("table[role='presentation'] tbody tr");
        private By _taskNumber = By.CssSelector("div[title='Tasks'] div");

        public IWebElement refreshTasks => _webDriver.FindWebElement(By.CssSelector("a[data-u4id*='refreshTasks']"));

        public IWebElement mainFormSectionApproval => _webDriver.FindWebElementInFrame(By.CssSelector("#mainSectionA"));
        public IWebElement approve => _webDriver.FindWebElement(By.CssSelector("a[aria-label*='Approve']"));
        public IWebElement reject => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label*='Reject']"));
        public IWebElement rejectComment => _webDriver.FindWebElement(By.XPath("//button/span[text()='Reject']"));
        public IWebElement rejectPopupTextBox => _webDriver.FindWebElement(By.CssSelector("input[onchange*='Enter your comment'][type='text']"));

        public void OpenTask()
        {
            _webDriver.WaitForElementDisplayed(this._tasks);
            try { _webDriver.FindWebElement(this._tasks).JavaScriptClick(); } catch { _webDriver.FindWebElement(this._tasks).Click(); }
        }

        public bool WaitNotification(int taskCount)
        {
            try
            {
                Browser.SwitchToDefault();
                OpenTask();
                var isResult = Waiter.SpinWait(() =>
                {
                    _webDriver.FindWebElement(_taskNumber, 1).ClickElement();
                    var newTask = Convert.ToInt32(_webDriver.FindWebElement(_taskNumber, 1).Text);
                    refreshTasks.ClickElement();
                    return newTask > taskCount;
                }, timeout: TimeSpan.FromSeconds(Constants.SixMinWait)
                         );
                return isResult;
            }
            catch { }

            return true;
        }

        public bool WaitUntilTaskCountIsIncreased(string task, int taskCount)
        {
            Browser.SwitchToDefault();
            OpenTask();
            var taskRow = this._xpathTaskTable.Replace("ReplaceText", task);
            var isResult = Waiter.SpinWait(() =>
            {
                _webDriver.FindWebElement(_taskNumber, 1).ClickElement();
                var newTask = Convert.ToInt32(_webDriver.FindWebElement(_taskNumber, 1).Text);
                refreshTasks.ClickElement();
                TaskIsFound(task, false);

                return Convert.ToInt32(GetTaskCount(task)) > taskCount;
            }, timeout: TimeSpan.FromSeconds(Constants.SevenMinWait)
                     );
            Console.WriteLine("Task count of activity {0}", Convert.ToInt32(GetTaskCount(task)));
            return isResult;
        }

        public bool WaitUntilTaskIsPresent(string task)
        {
            Browser.SwitchToDefault();
            OpenTask();
            var taskRow = this._xpathTaskTable.Replace("ReplaceText", task);
            var isResult = Waiter.SpinWait(() =>
            {
                _webDriver.FindWebElement(_taskNumber, 1).ClickElement();
                var newTask = Convert.ToInt32(_webDriver.FindWebElement(_taskNumber, 1).Text);
                refreshTasks.ClickElement();
                return TaskIsFound(task, false);
            }, timeout: TimeSpan.FromSeconds(Constants.SevenMinWait)
                     );
            return isResult;
        }

        public int GetNoOfTask()
        {
            OpenTask();
            return Convert.ToInt32(_webDriver.FindWebElement(_taskNumber).Text);
        }

        public int GetTask()
        {
            OpenTask();
            SelectTask(WorkFlowSteps.BankDetailsAmendmentRejected.ToStringValue());
            return Convert.ToInt32(_webDriver.FindWebElement(_taskNumber).Text);
        }

        public bool TaskIsFound(string task, bool isClick = true)
        {
            bool isResult = false;
            var taskRow = this._xpathTaskTable.Replace("ReplaceText", task);
            var taskIsFound = Waiter.SpinWait(() =>
            {
                for (int i = 0; i < _webDriver.FindWebElements(this._taskTable).Count; i++)
                {
                    _webDriver.FindWebElements(this._taskTable)[i].ScrollToElement();
                    if (_webDriver.FindWebElements(By.XPath(taskRow)).Count > 0)
                    {
                        isResult = true;
                        var elelment = _webDriver.FindWebElement(By.XPath(taskRow));
                        elelment.ScrollToElement();
                        if (isClick)
                            elelment.ClickElement();
                        break;
                    }
                }

                return isResult;
            }, timeout: TimeSpan.FromSeconds(Constants.DefaultWait)
                );
            return isResult;
        }

        public string GetTaskCount(string task)
        {
            OpenTask();
            var taskRow = this._xpathTaskTable.Replace("ReplaceText", task);
            var taskIsFound = TaskIsFound(task, false);
            return _webDriver.FindWebElement(By.XPath(taskRow)).Text.Split("(")[1].Replace(")", "");
        }

        public void SelectTask(string task, int timeout = Constants.LongWait)
        {
            OpenTask();
            var noOfTask = Convert.ToInt32(_webDriver.FindWebElement(_taskNumber).Text);
            var taskRow = this._xpathTaskTable.Replace("ReplaceText", task);
            Console.WriteLine("TaskNumber {0}", noOfTask);

            var taskIsFound = TaskIsFound(task);

            if (taskIsFound == false)
            {
                Waiter.SpinWait(() =>
                {
                    _webDriver.FindWebElement(_taskNumber).ClickElement();
                    var newTask = Convert.ToInt32(_webDriver.FindWebElement(_taskNumber).Text);
                    refreshTasks.ClickElement();
                    return TaskIsFound(task, false) == true;
                }, timeout: TimeSpan.FromSeconds(timeout)

                 );
                taskIsFound = TaskIsFound(task);
            }
        }

        public void ClickOnApprove()
        {
            Browser.SwitchToFrame();
            approve.ClickElement();
        }

        public void Reject(string comments)
        {
            reject.ClickElement();
            Browser.SwitchToFrame(1);
            rejectPopupTextBox.SendKeys(comments);
            rejectComment.ClickElement();
        }

        public void ApproveTask(string approverName, string taskNo, string clientType = "EA", bool isFormApproval = false, string formId = "", bool isCheckCloseActivity = false)
        {
            _commonPage.LogOut(isCheckCloseActivity, 5);
            _commonPage.Login(approverName, client: clientType);
            SelectTask(taskNo);
            if (isFormApproval) { SelectFormId(formId); }
            ClickOnApprove();
            _commonPage.Yes();
            _commonPage.ValidateSuccessBody(Messages.requestIsSuccessfullyApproved);
            _commonPage.LogOut();
            _commonPage.Login(ApplicationConfiguration.AppUserName, client: clientType);
        }

        public void RejectTask(string approverName, string taskNo, string clientType = "EA", bool isFormApproval = false, string formId = "", bool isCheckCloseActivity = false)
        {
            _commonPage.LogOut(isCheckCloseActivity);
            _commonPage.Login(approverName, client: clientType);
            SelectTask(taskNo);
            if (isFormApproval) { SelectFormId(formId); }
            Reject("Reject the bank expense");
            _commonPage.ValidateSuccessBody(Messages.requestIsSuccessfullyApproved);
            _commonPage.LogOut();
            _commonPage.Login(ApplicationConfiguration.AppUserName, client: clientType);
        }

        public void SelectFormId(string formId)
        {
            var locator = By.XPath(_textOnPage.Replace("ReplaceText", formId));
            mainFormSectionApproval.ScrollToElementBottom();
            Browser.ScrollBottom();
            _webDriver.FindWebElement(locator, 2).ScrollToElement();
            _webDriver.FindWebElement(locator).ClickElement();
        }
    }
}