using AgressoUITest.Config;
using AgressoUITest.Enum;
using AgressoUITest.UserMessages;
using NUnit.Framework;
using OpenQA.Selenium;

using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Remote;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class CommonPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private string fileNameDescription = "TESTDOC";
        #endregion
        #region locators

        public string _elementText = "//*[text()='ReplaceText']";
        public string _containElementText = "//*[contains(text(),'ReplaceText')]";
        private string _workFlowEnquiryResult = "(//tr[@class='SearchItem']/following-sibling::tr[@class='ListItemReadOnly Locked'])[1]";
        public string workFlowEnquiryResultColumns = "(//tr[@class='SearchItem']/following-sibling::tr[@class='ListItemReadOnly Locked'])[1]/td";
        private string _taskOwner = "//a[contains(@title,'Task owner')]";
        private string _workflowStatus = "//a[contains(@title,'Workflow status')]";
        private string _processStep = "/td[5]";
        private string _xpathTaskTable = "*//table[@role='presentation']//tbody//tr/td/div[contains(text(),'ReplaceText')]";
        public string _workFlowText = "*//*[contains(text(),'ReplaceText')]";

        private By _resultList = By.CssSelector("table[class*='slcBody'] tr");
        private By _userName = By.CssSelector("input[name*='name']");
        private By _fileDescription = By.CssSelector("table[data-u4id*='description'] input");
        private By _menu = By.CssSelector("div[title='Menu'][aria-selected=false]");
        private By _actionMenu = By.CssSelector("a[data-qtip='Action menu']");
        private By _returnToLoginWindow = By.CssSelector("td input[value*='Return to the login window']");

        private By _close = By.CssSelector("div[aria-label='Close (Escape)'][class*='close']");
        private By _tasks = By.CssSelector("div[title*='Tasks']");
        private By _taskTable = By.CssSelector("table[role='presentation'] tbody tr");
        private By _taskNumber = By.CssSelector("div[title='Tasks'] div");

        private By _commonMenu = By.CssSelector("a[aria-label*='Common']");

        private By _systemAdministration = By.CssSelector("a[aria-label*='System administration']");
        private By _procurement = By.CssSelector("a[aria-label='Procurement']");
        private By _formMenu = By.CssSelector("a[aria-label*='Forms']");

        private By _search = By.CssSelector("button[onclick*='Search']");
        private By _yes = By.CssSelector("button[onclick*='YES']");
        private By _CloseActivity = By.CssSelector("a[data-u4id*='YES']");
        private By _closeForm = By.CssSelector("span[aria-label*='Close']");
        private By _collapser = By.CssSelector("div .u4-menu-folder-collapser");
        private By _editRow = By.CssSelector("tr.EditRow");
        private By _searchValueFilter = By.CssSelector("input[class='Edit']");
        public By _searchResult = By.CssSelector("tr[title*='Click to select row']");
        private By _refreshTasks = By.CssSelector("a[data-u4id*='refreshTasks']");
        private By _load = By.CssSelector("button[title*='Reload the contents of the table']");
        private By _logOut = By.XPath("//span[text()='Logout']/parent::a");
        public By _amount = By.CssSelector("input[name*=\"amount\"][type*=\"text\"]");
        public By _deliveryDateInput = By.CssSelector("input[onchange*='Delivery']");
        public By _errorMessage = By.CssSelector("ul#clientsideErrorContainer > li");
        public By _expenseMenu = By.CssSelector("a[aria-label='Expenses']");
        public By _successMessage = By.CssSelector("div[class*='success-body'] span div");
        public By _errorMessageInPopUp = By.CssSelector("div[class*='error-body'] span div");
        private By _clipIcon => By.CssSelector("a[aria-label*='Open documents']");
        private By _addDocumentLink => By.CssSelector("a[data-u4id$='newDocument']");
        public By bylookUp = By.CssSelector("datalistcontrol[title*='Lookup'] > input[type='text']");

        #endregion

        #region Elements
        public IWebElement userName => _webDriver.FindElement(_userName);
        public IWebElement passsword => _webDriver.FindElement(By.CssSelector("input[name*='password']"));
        public IWebElement clientType => _webDriver.FindElement(By.CssSelector("input[name*='client']"));
        public IWebElement loginBtn => _webDriver.FindElement(By.CssSelector("input[name*='next']"));
        public IWebElement submit => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label*='Submit']"));

        public IWebElement resubmitTheDetails => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label*='Re-submit bank details']"));
        public IWebElement open => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label='Open']"));
        public IWebElement saveAsDraft => _webDriver.FindWebElement(By.CssSelector("a[aria-label*='Save as']"));
        public IWebElement successMessage => _webDriver.FindWebElement(_successMessage);
        public IWebElement errorMessageInPopup => _webDriver.FindWebElement(_errorMessageInPopUp);
        public IWebElement Ok => _webDriver.FindElement(By.CssSelector("a[data-u4id*=OK]"));
        public IWebElement clipIcon => _webDriver.FindWebElement(By.CssSelector("a[aria-label*='Open documents']"));
        public IWebElement addDocumentLink => _webDriver.FindWebElement(By.CssSelector("a[data-u4id$='newDocument']"), Constants.VeryLongWait);
        public IWebElement upload => _webDriver.FindWebElement(By.CssSelector("a[class*='file-btn']"));
        public IWebElement fileInput => _webDriver.FindWebElement(By.CssSelector("input[type = 'file']"));
        public IWebElement saveDocument => _webDriver.FindWebElement(By.CssSelector("a[data-u4id='save']"));
        public IWebElement save => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label='Save']"));
        public IWebElement add => _webDriver.FindWebElementInFrame(By.CssSelector("button[title*='Add a new row to the table (Alt+i)']"));
        public IWebElement delete => _webDriver.FindWebElementInFrame(By.CssSelector("tr .TableButtonRow  button[onclick*='elete']"));
        public IWebElement copy => _webDriver.FindWebElementInFrame(By.CssSelector("tr .TableButtonRow  button[onclick*='opy']"));
        public IWebElement park => _webDriver.FindWebElementInFrame(By.CssSelector("tr .TableButtonRow  button[onclick*='park']"));
        public IWebElement reset => _webDriver.FindWebElementInFrame(By.CssSelector("tr .TableButtonRow  button[onclick*='reset']"));
        public IWebElement userNameActionMenu => _webDriver.FindWebElement(By.CssSelector("a[aria-label*='Action menu']"));

        public IWebElement logOut => _webDriver.FindWebElement(_logOut);

        public IWebElement closeActivity => _webDriver.FindWebElement(_CloseActivity);
        public IWebElement returnToLoginWindow => _webDriver.FindWebElement(this._returnToLoginWindow);
        public IWebElement approve => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label*='Approve']"));
        public IWebElement search => _webDriver.FindWebElement(_search);
        public IWebElement yes => _webDriver.FindWebElementInFrame(_yes);
        public IWebElement searchValueFilter => _webDriver.FindWebElementInFrame(this._searchValueFilter);
        public IWebElement searchResult => _webDriver.FindWebElement(this._searchResult);
        public IWebElement taskOwner => _webDriver.FindWebElement(By.XPath(_workFlowEnquiryResult + _taskOwner));
        public IWebElement workFlowStatus => _webDriver.FindWebElement(By.XPath(_workFlowEnquiryResult + _workflowStatus));
        public IWebElement processStep => _webDriver.FindWebElement(By.XPath(_workFlowEnquiryResult + _processStep));
        public IWebElement tasks => _webDriver.FindWebElementInFrame(this._tasks);
        public IWebElement refreshTasks => _webDriver.FindWebElement(_refreshTasks);
        public IWebElement procurement => _webDriver.FindWebElement(By.CssSelector("a[aria-label='Procurement']"));
        private IWebElement expenseMenu => _webDriver.FindWebElement(_expenseMenu);
        private IWebElement customerSalesOrder => _webDriver.FindWebElementUsingHelenium(By.CssSelector("a[aria-label*='Customers and sales']"));
        public IWebElement back => _webDriver.FindWebElement(By.CssSelector("a[data-u4id*='activitybreadcrumb-back']"));

        public IWebElement systemAdministration => _webDriver.FindWebElement(_systemAdministration);
        public IWebElement commonMenu => _webDriver.FindWebElement(_commonMenu);
        public IWebElement formMenu => _webDriver.FindWebElement(_formMenu);

        public IWebElement yourEmployment => _webDriver.FindWebElement(By.CssSelector("a[aria-label='Your employment']"));
        public IWebElement tabScrollBarBottom => _webDriver.FindWebElement(By.CssSelector("div[id*='after-scroller'][class*='tabbar-scroll-bottom']"));
        public IWebElement tabScrollBarTop => _webDriver.FindWebElement(By.CssSelector("div[id*='before-scroller'][class*='tabbar-scroll-top']"));
        public ReadOnlyCollection<IWebElement> error2MessageInWindow => _webDriver.FindWebElementsInFrame(By.CssSelector("a[class*='TopGenErrorMessage']"));
        public IWebElement openErrorMessage => _webDriver.FindWebElementInFrame(By.CssSelector("div[aria-label='Messages']"));
        public ReadOnlyCollection<IWebElement> error1Message => _webDriver.FindWebElementsInFrame(_errorMessage);

        public IWebElement lookUp => _webDriver.FindWebElementInFrame(bylookUp);
        public IWebElement openDropDown => _webDriver.FindWebElementInFrame(By.CssSelector("div[class*='DropdownIcon']"));

        public IWebElement menuValueLookUpOrFieldHelp => _webDriver.FindWebElementInFrame(By.CssSelector("div[class*='MenuButton']"));
        public IWebElement valueLookUp => _webDriver.FindWebElementInFrame(By.CssSelector("a[title*='Opens the Value lookup window']"));
        public IWebElement resubmit => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label*='Resubmit']"));

        #endregion

        public CommonPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
        }

        public void Login(string username, string password = null, string client = "EA")
        {
            ApplicationConfiguration.Client = client;

            if (string.IsNullOrEmpty(password))
                password = ApplicationConfiguration.AppPassword;

            userName.ClearAndEnterText(username);
            clientType.ClearAndEnterText(client);
            passsword.ClearAndEnterText(password);
            loginBtn.JavaScriptClick();

            _webDriver.WaitForElementPresent(_actionMenu, 60, "Password is changed for this user : " + username);
        }

        public bool ValidateUserNameExist()
        {
            var isUserNameExist = Waiter.SpinWait(() =>
            {
                return _webDriver.FindWebElements(_userName, 1).Count > 0;
            }, timeout: TimeSpan.FromSeconds(5));
            return isUserNameExist;
        }

        public void ClosePopup(int timeOut = 3)
        {
            var isCloseActivity = Waiter.SpinWait(() =>
                {
                    return _webDriver.FindWebElements(_CloseActivity, 1).Count > 0;
                }, timeout: TimeSpan.FromSeconds(timeOut));
            if (isCloseActivity)
            { closeActivity.ClickElement(); }
        }

        public void LogOut(bool isCheckCloseActivity = false, int timeOut = 10)
        {
            Browser.SwitchToDefault();
            userNameActionMenu.ClickElement();
            _webDriver.WaitForElementDisplayed(_logOut);
            logOut.ClickElement();
            if (isCheckCloseActivity)
            {
                ClosePopup();
            }

            _webDriver.WaitForElementVisible(this._returnToLoginWindow);
            _webDriver.WaitForElementClickable(this._returnToLoginWindow);
            returnToLoginWindow.JavaScriptClick();

            var condition = Waiter.SpinWait(() =>
            {
                return _webDriver.FindWebElements(_userName, 3).Count > 0;
            }, timeout: TimeSpan.FromSeconds(timeOut));
            if (!condition)
            { returnToLoginWindow.JavaScriptClick(); }
        }

        public void Submit(bool isJavaScript = true, bool isClickAgain = false)
        {
            if (isJavaScript)
                submit.JavaScriptClick();
            else submit.Click();

            try { if (isClickAgain) { Thread.Sleep(1000); submit.Click(); } } catch { }
        }

        public void EnterDeliveryDate(By _deliveryDateInput, string date)
        {
            _webDriver.SelectAndSetValue(_deliveryDateInput, date);
        }

        public void ResubmitTheDetails()
        {
            resubmitTheDetails.JavaScriptClick();
        }

        public void Open()
        {
            try { open.JavaScriptClick(); } catch (Exception ex) { open.Click(); }
        }

        public void Save(bool isClickAgain = false)
        {
            save.JavaScriptClick();

            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                try { save.Click(); } catch { }
                Browser.SwitchToDefault();
                return _webDriver.FindWebElements(_successMessage, 5).Count > 0 || _webDriver.FindWebElements(_errorMessageInPopUp, 5).Count > 0 || _webDriver.FindWebElementsInFrame(_errorMessage, 5).Count > 0
                || _webDriver.FindWebElementsInFrame(this._yes, 5).Count > 0;
            }, "Success Message result is not present");
        }

        public void SelectResultList(string resultType)
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                return _webDriver.FindWebElementInFrame(this._resultList).Displayed == true;
            }, resultType + " result is not present");
            try { _webDriver.FindWebElementInFrame(this._resultList).ClickElement(); } catch { _webDriver.FindWebElementInFrame(this._resultList).ClickElement(); }
        }

        public void Back()
        {
            Browser.SwitchToDefault();
            back.JavaScriptClick();
        }

        public void Search()
        {
            try
            {
                _webDriver.FindWebElement(_search).DoubleClick();
                //it is required because after the search page takes time to respond
                Thread.Sleep(1000);
                _webDriver.FindWebElement(_search).JavaScriptClick();
            }
            catch { }
        }

        public void SearchByJavascript()
        {
            _webDriver.FindWebElement(_search).JavaScriptClick();
        }

        public void Add()
        {
            add.ClickElement();
            if (_webDriver.FindWebElements(_editRow, 2).Count == 0)
            { add.JavaScriptClick(); }
        }

        public void Delete()
        {
            delete.JavaScriptClick();
        }

        public IWebElement GetAnyElementByText(string replaceText)
        {
            return _webDriver.FindWebElement(By.XPath(_elementText.Replace("ReplaceText", replaceText)));
        }

        public void Close(int count = 0)
        {
            try
            {
                Browser.SwitchToDefault();
                if (_webDriver.FindWebElements(_closeForm, 5).Count > 0)
                    _webDriver.FindWebElements(_closeForm)[count].JavaScriptClick();
            }
            catch { }
        }

        public void Yes()
        {
            if (_webDriver.FindWebElementsInFrame(this._yes, 5).Count > 0)
            {
                yes.JavaScriptClick();
                Thread.Sleep(1000);
            }
        }

        public void EnterAmount(By locator, string amount)
        {
            _webDriver.SelectAndSetValue(locator, amount);
            _webDriver.FindElement(locator).SendKeys(Keys.Tab);
            var price = _webDriver.FindElement(locator).Text;
            Console.WriteLine("Entered amount {0}", price);
            if (price == "0.00" || price.Trim() == "")
            { _webDriver.SelectAndSetValue(locator, amount); }
        }

        public void Copy()
        {
            copy.ClickElement();
        }

        public void ClickLoad()
        {
            try
            {
                _webDriver.FindWebElementInFrame(_load).JavaScriptClick();

                Thread.Sleep(500);
                _webDriver.FindWebElementInFrame(_load).DoubleClick();
            }
            catch { }
        }

        public void Park()
        {
            park.ClickElement();
        }

        public void Reset()
        {
            reset.ClickElement();
        }

        public void SaveAsDraft(bool isReClick = false)
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                Browser.SwitchToFrame();

                try { saveAsDraft.Click(); } catch { }
                Browser.SwitchToDefault();

                return _webDriver.FindWebElements(_successMessage, 5).Count > 0;
            }, "Success Message result is not present");
        }

        public string GetTaskNumber()
        {
            Browser.SwitchToDefault();
            var message = successMessage.Text;
            // Define the regular expression pattern
            string pattern = @"\d+";

            // Create a Regex object with the pattern
            Regex regex = new Regex(pattern);

            // Find all matches in the input string
            MatchCollection matches = regex.Matches(message);
            string number = string.Empty;
            // Iterate over the matches and extract the numbers
            foreach (Match match in matches)
            {
                number = match.Value;
            }
            Console.WriteLine("Task is generated {0}", number);
            var getNumber = message.Substring(message.Length - 9);
            getNumber = getNumber.Replace(".", "").Trim();
            return number;
        }

        public string GetSuccessMessageInPopupWindow()
        {
            Browser.SwitchToDefault();
            try
            {
                var message = successMessage.Text;
                OK();

                return message;
            }
            catch (Exception ex) { return null; }
        }

        public string GetErrorMessageInPopupWindow()
        {
            Browser.SwitchToDefault();
            var message = errorMessageInPopup.Text;
            OK();

            return message;
        }

        public string GetErrorMessage()
        {
            var message = string.Empty;
            Browser.SwitchToFrame();
            foreach (var element in error1Message)
            {
                if (!string.IsNullOrEmpty(element.Text))
                {
                    message = element.Text;
                    break;
                }
            }

            return message;
        }

        public List<string> GetError1Messages()
        {
            List<string> errorMessages = new List<string>();
            Browser.SwitchToFrame();
            foreach (var element in error1Message)
            { errorMessages.Add(element.Text); ; }
            return errorMessages;
        }

        public List<string> GetErrorMessages()
        {
            List<string> errorMessages = new List<string>();
            Browser.SwitchToFrame();
            foreach (var element in error2MessageInWindow)
            { errorMessages.Add(element.Text); ; }
            return errorMessages;
        }

        public void OK()
        {
            try { Ok.ClickElement(); } catch { }
        }

        public void Menu()
        {
            Browser.SwitchToDefault();
            try { _webDriver.FindWebElements(this._menu, 3)[0].ClickElement(); } catch { }
        }

        public void OpenClipIcon()
        {
            Waiter.SpinWait(() =>
            {
                Browser.SwitchToDefault();

                try { _webDriver.FindWebElement(_clipIcon, 5).Click(); } catch { }

                Browser.SwitchToDefault();
                return _webDriver.FindWebElement(_addDocumentLink, 15).Displayed == true;
            }, timeout: TimeSpan.FromSeconds(Constants.VeryLongWait)
                 );
        }

        public void OpenMenu(Menu menu)
        {
            switch (menu)
            {
                case Enum.Menu.Expense:
                    expenseMenu.ClickElement();
                    break;

                case Enum.Menu.Procurement:
                    TabBottomScroll(_procurement, true);
                    procurement.ClickElement();
                    break;

                case Enum.Menu.CustomerAndSalesOrder:
                    customerSalesOrder.ClickElement();
                    customerSalesOrder.JavaScriptClick();

                    break;

                case Enum.Menu.Common:
                    TabBottomScroll(_commonMenu);
                    commonMenu.ClickElement();
                    break;

                case Enum.Menu.Forms:
                    TabBottomScroll(_formMenu, true);
                    formMenu.ClickElement();
                    break;

                case Enum.Menu.YourEmployment:
                    yourEmployment.ClickElement();
                    break;

                case Enum.Menu.SystemAdministration:
                    TabBottomScroll(_systemAdministration);
                    systemAdministration.ClickElement();
                    break;
            }
        }

        public void TabBottomScroll(By locator, bool IsTop = false)
        {
            Waiter.SpinWait(() =>
            {
                if (!_webDriver.FindWebElement(locator, 1).Displayed)
                {
                    if (IsTop)
                    {
                        tabScrollBarTop.ClickElement();
                        tabScrollBarTop.ClickElement();
                    }
                    else
                    {
                        tabScrollBarBottom.ClickElement();
                        tabScrollBarBottom.ClickElement();
                    }
                }
                return _webDriver.FindWebElement(locator, 1).Displayed == true;
            }, timeout: TimeSpan.FromSeconds(60));
        }

        public void AddDocument(string fileName = "")
        {
            var fileNameExtension = "docx";
            var fDescription = fileName;
            var filePath = string.Empty;
            if (string.IsNullOrEmpty(fileName))
            {
                fDescription = fileNameDescription;
                var fileType = RandomUtils.GetRandomValueFromEnum<Enum.FileType>();

                switch (fileType)
                {
                    case FileType.Pdf:
                        fileNameExtension = "pdf";
                        break;

                    case FileType.Img:
                        fileNameExtension = "jpg";
                        break;
                }
                filePath = Path.Combine(ConfigManager.GetCurrentlyExecutingDirectory(), @"TestData\TESTDOC." + fileNameExtension + "");
            }
            else
            {
                fDescription = fileName;
                filePath = Path.Combine(ConfigManager.GetCurrentlyExecutingDirectory(), @"TestData\" + fileName + ".docx");
            }
            OpenClipIcon();
            addDocumentLink.JavaScriptClick();
            try
            {
                Thread.Sleep(1000);
                addDocumentLink.Click();
            }
            catch { }

            LocalFileDetector detector = new LocalFileDetector();
            var allowsDetection = _webDriver as IAllowsFileDetection;
            if (allowsDetection != null)
            {
                allowsDetection.FileDetector = detector;
            }
            fileInput.SendKeys(filePath);
            _webDriver.WaitForValuePresent(_fileDescription, fDescription);
            Thread.Sleep(1000);
            saveDocument.JavaScriptClick();
            _webDriver.WaitForTextPresent(By.XPath(_elementText.Replace("ReplaceText", fDescription)), fDescription, 50);
        }

        public void ValidateDocIsAttached()
        {
            OpenClipIcon();
            _webDriver.WaitForTextPresent(By.XPath(_containElementText.Replace("ReplaceText", fileNameDescription)), fileNameDescription, Constants.LongWait);
            CloseAddDocumentWindow(true);
            Browser.SwitchToDefault();
            System.Threading.Thread.Sleep(4000);
            var clipColor = _webDriver.FindWebElement(_clipIcon, 5).GetCssValue("background-color");
            Console.WriteLine("{0} clip icon color", _webDriver.FindWebElement(_clipIcon, 5).GetCssValue("background-color"));
            Assert.IsTrue(clipColor == "rgba(13, 120, 170, 1)" || clipColor == "rgba(0, 100, 142, 1)", "Clip icon color " + clipColor + " is not as expected color: rgba(13, 120, 170, 1");
        }

        public void CloseAddDocumentWindow(bool isReclick = false)
        {
            _webDriver.FindWebElements(_close)[0].JavaScriptClick();
            try { Thread.Sleep(1000); if (isReclick) _webDriver.FindWebElements(_close, 3)[0].Click(); } catch { }
        }

        public void OpenTask()
        {
            Waiter.SpinWait(() =>
            {
                return tasks.Displayed == true;
            }, timeout: TimeSpan.FromSeconds(Constants.MediumWait));
            _webDriver.FindWebElement(this._tasks).ClickElement();
        }

        public void SelectTask(string task)
        {
            OpenTask();
            var noOfTask = Convert.ToInt32(_webDriver.FindWebElement(_taskNumber).Text);
            var taskRow = this._xpathTaskTable.Replace("ReplaceText", task);
            Console.WriteLine("TaskNumber {0}", noOfTask);
            var taskIsFound = Waiter.SpinWait(() =>
            {
                for (int i = 0; i < 2; i++)
                { _webDriver.FindWebElements(this._taskTable).Last().ScrollToElement(); }
                return _webDriver.FindWebElements(By.XPath(taskRow)).Count > 0;
            }, timeout: TimeSpan.FromSeconds(60)
                );

            if (taskIsFound == false)
            {
                Waiter.SpinWait(() =>
                {
                    _webDriver.FindWebElement(_taskNumber).ClickElement();
                    var newTask = Convert.ToInt32(_webDriver.FindWebElement(_taskNumber).Text);
                    refreshTasks.Click();
                    return newTask > noOfTask;
                }, timeout: TimeSpan.FromSeconds(60)
                 );
                Waiter.SpinWait(() =>
                {
                    var text = _webDriver.FindWebElement(_taskNumber).Text;
                    for (int i = 0; i < Convert.ToInt32(text) / 30; i++)
                    {
                        _webDriver.FindWebElements(this._taskTable).Last().ScrollToElement();
                    }
                    return _webDriver.FindWebElements(By.XPath(taskRow)).Count > 0;
                }
                );
            }
            var elelment = _webDriver.FindWebElement(By.XPath(taskRow));
            elelment.ScrollToElement();
            elelment.ClickElement();
        }

        public void ClickOnApprove()
        { approve.ClickElement(); }

        public bool ValidateSuccessBody(string successBody)
        {
            Browser.SwitchToDefault();
            var message = successMessage.Text;
            Assert.IsTrue(message.Contains(successBody), message + " Success message is not correct : expected message is " + successBody);
            OK();
            return true;
        }

        public bool IsCollapseIconExist()
        {
            if (_webDriver.FindElements(_collapser).Count > 0)
            { return true; }
            return false;
        }
    }
}