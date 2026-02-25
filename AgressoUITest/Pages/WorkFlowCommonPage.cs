using AgressoUITest.Enum;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Threading;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class WorkFlowCommonPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;

        public string _workFlowText = "*//*[contains(text(),'ReplaceText')]";
        private string _workFlowEnquiryResult = "(//tr[@class='SearchItem']/following-sibling::tr[contains(@class,'ListItem')])[1]";
        private string _linktaskOwner = "//a[contains(@title,'Task owner')]";
        private string _linkworkflowStatus = "//a[contains(@title,'Workflow status')]";
        private string _linkprocessStep = "/td[5]";

        public By _searchResult = By.CssSelector("tr[title*='Click to select row']");
        public By _attributeFilter = By.CssSelector("input[title='Attr.value - Filter']");
        public By _taskOwner = By.CssSelector("table[aria-label='Items'] td[onclick *= 'user_id']");
        public By _processSTep = By.CssSelector("td[onclick*='s_description']");
        public By _userId = By.CssSelector("table[aria-label='Items'] td[onclick *= 'user_id'] > div");
        public By _historical = By.CssSelector("div[title*='Historical']");
        private By _workFlowEnquiryExpense = By.CssSelector("div[data-title='Workflow enquiry - Expenses']");
        public By _transactionNo = By.CssSelector("input[title*='TransNo - Filter']");
       

        #endregion

        #region Elements
        public IWebElement workFlowEnquiry => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Workflow enquiry']"));

        public IWebElement workFlowEnquiryExpense => _webDriver.FindWebElement(_workFlowEnquiryExpense);
        public IWebElement itemToFollowUp => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Items to follow up']"));
        public IWebElement bankExpenses => _webDriver.FindWebElement(By.CssSelector("div[data-originaltext*='Bank Details for Staff Expenses']"));
        public IWebElement bankdetailsStaffFLowIcon => _webDriver.FindWebElement(By.XPath("//div[contains(@data-originaltext,'Bank Details for Staff Expenses')]/parent::td/preceding-sibling::td//button[@title='Click to see more details']"), Constants.LongWait);
        public IWebElement newUserFlowIcon => _webDriver.FindWebElementInFrame(By.XPath("//div[contains(@data-originaltext,'New User setup by Form')]/parent::td/preceding-sibling::td//button[@title='Click to see more details']"));

        public IWebElement attributeFilter => _webDriver.FindWebElement(_attributeFilter);
        public IWebElement taskOwner => _webDriver.FindWebElementInFrame(_taskOwner);
        private IWebElement closeWorkFlowMap => _webDriver.FindWebElement(By.CssSelector("a[data-u4id*='CLOSE']"));
        private IWebElement showWorkFlowMap => _webDriver.FindWebElement(By.CssSelector("button[title*='Show workflow map']"));
        private IWebElement historicalItem => _webDriver.FindWebElement(_historical);
        private IWebElement activeItems => _webDriver.FindWebElement(By.CssSelector("div[title*='Active']"));
        private IWebElement processStep => _webDriver.FindWebElement(_processSTep);

        public IWebElement searchValueFilter => _webDriver.FindWebElementInFrame(By.CssSelector("input[class='Edit']"));
        public IWebElement searchResult => _webDriver.FindWebElement(_searchResult);
        public IWebElement linktaskOwner => _webDriver.FindWebElement(By.XPath(_workFlowEnquiryResult + _linktaskOwner));
        public IWebElement linkworkflowStatus => _webDriver.FindWebElement(By.XPath(_workFlowEnquiryResult + _linkworkflowStatus));
        public IWebElement linkprocessStep => _webDriver.FindWebElement(By.XPath(_workFlowEnquiryResult + _linkprocessStep));
        public IWebElement transactionNo => _webDriver.FindWebElement(_transactionNo, Constants.LongWait);

        public IWebElement workflowState => _webDriver.FindWebElementInFrame(By.CssSelector("td[onclick*='state_descr']"));
        public IWebElement procressDescription => _webDriver.FindWebElementInFrame(By.CssSelector("td[onclick*='p_description']"));
        public IWebElement customerId => _webDriver.FindWebElementInFrame(By.CssSelector("td[onclick*='apar_id']"));
        public IWebElement customerName => _webDriver.FindWebElementInFrame(By.CssSelector("td[onclick*='apar_name']"));

        public IWebElement resourceId => _webDriver.FindWebElementInFrame(By.CssSelector("td[onclick*='resource_id'] > div"));


        #endregion

        #region[Constructor]

        public WorkFlowCommonPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        public void OpenWorkFlow()
        {
            try { _commonPage.Menu(); } catch { }
            _commonPage.OpenMenu(Enum.Menu.Common);
            workFlowEnquiry.JavaScriptClick();
            //Browser.StopPageLoading();
            Thread.Sleep(1000);
        }

        public void OpenItemToFollowUp()
        {
            try { _commonPage.Menu(); } catch { }
            _commonPage.OpenMenu(Enum.Menu.Common);
            itemToFollowUp.ClickElement();
            Browser.StopPageLoading();
            Thread.Sleep(1000);
        }

        public void SelectHistoricalAlso()
        {
            historicalItem.ClickElement();
        }

        public void GoToWorkEnquiry()
        {
            Browser.SwitchToFrame();
            bankdetailsStaffFLowIcon.ClickElement();
        }

        public void SearchBankExpenseFormId(string attributeID)
        {
            OpenWorkFlow();
            GoToWorkEnquiry();
            Browser.SwitchToFrame();
            attributeFilter.ClearAndEnterText(attributeID);
            _commonPage.ClickLoad();
        }

        public void ClickWorkFlowEnquiryExpense()
        {
            _webDriver.WaitForElementVisible(this._workFlowEnquiryExpense);
            _webDriver.WaitForElementClickable(this._workFlowEnquiryExpense);
            workFlowEnquiryExpense.ClickElement();
            Browser.StopPageLoading();
            Thread.Sleep(1000);
        }

        public void SearchExpense(string seachTransactionNo)
        {
            ClickWorkFlowEnquiryExpense();
            Browser.SwitchToFrame();
            transactionNo.ClearAndEnterText(seachTransactionNo);
            _commonPage.ClickLoad();
        }

        public void SearchExpenseOnTravelEnquiry(string seachTransactionNo)
        {
            Browser.SwitchToFrame();
            transactionNo.ClearAndEnterText(seachTransactionNo);
            _commonPage.Search();
        }

        public void ValidateWorkFlowState(WorkFlowStatus state)
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (linkworkflowStatus.Text != state.ToString())
                {
                    _commonPage.Search();
                }

                return linkworkflowStatus.Text == state.ToString();
            }
            , "Work Flow state is not updated as expected " + state.ToString(), Constants.LongWait);
        }

        public string GetTheTaskOwnerDetailsBySearch(string index = "1")
        {
            _workFlowEnquiryResult = _workFlowEnquiryResult.Replace("1", index);
            var taskOwner = _workFlowEnquiryResult + _linktaskOwner;
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                _commonPage.Search();
                return _webDriver.FindWebElement(By.XPath(taskOwner)).Text != " ";
            }
            , "task owner name is not displayed", Constants.NineMinWait);
            var owner = _webDriver.FindWebElement(By.XPath(taskOwner)).Text;
            owner = owner.Split(" ")[0] + owner.Split(" ")[1].Substring
                (0, 1);
            return owner;
        }

        public string GetLinkProcessStep()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (linkprocessStep.Text == " ")
                {
                    _commonPage.Search();
                }
                return linkprocessStep.Text != " ";
            }
            , "Process step is not displayed", Constants.VeryLongWait);
            return linkprocessStep.Text;
        }

        public string ValidateTheResourceId()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (resourceId.Text == " ")
                {
                    _commonPage.Search();
                }
                return resourceId.Text != " ";
            }
            , "Resource Id is not populated", Constants.VeryLongWait);
            return resourceId.Text;
        }

        public void ValidateSearchResultExist()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (_webDriver.FindWebElements(By.XPath(_workFlowEnquiryResult), 3).Count == 0)
                {
                    _commonPage.Search();
                }

                return _webDriver.FindWebElements(By.XPath(_workFlowEnquiryResult), 3).Count > 0;
            }
            , "Search result row is not displayed");
        }

        public void ValidateSearchResultIsExist(By searchElement, string searchValue, Menu menu = Menu.Expense)
        {
            Browser.SwitchToFrame();
            SelectHistoricalAlso();

            var isResult = Waiter.SpinWait(() =>
            {
                Browser.SwitchToFrame();
                _webDriver.FindWebElementInFrame(searchElement).Clear();
                _webDriver.FindWebElementInFrame(searchElement).SendKeys(searchValue);
                SelectHistoricalAlso();
                SelectActive();
                _commonPage.ClickLoad();
                return _webDriver.FindWebElements(By.XPath(_workFlowEnquiryResult), 1).Count > 0;
            }
            , TimeSpan.FromSeconds(Constants.VeryLongWait));

            if (!isResult)
            {
                _commonPage.Close();
                if (menu == Menu.Expense)
                    SearchExpense(searchValue);
                else if (menu == Menu.Forms)
                    SearchBankExpenseFormId(searchValue);
                Browser.SwitchToFrame();
                SelectHistoricalAlso();

                isResult = Waiter.SpinWait(() =>
                {
                    Browser.SwitchToFrame();
                    _commonPage.ClickLoad();
                    return _webDriver.FindWebElements(By.XPath(_workFlowEnquiryResult), 1).Count > 0;
                }
                , TimeSpan.FromSeconds(Constants.VeryLongWait));
            }
            Assert.IsTrue(isResult, "Search result row is not displayed");
        }

        public bool ValidateWorkFlowState(By searchElement, string state, string searchValue, int timeout = Constants.DefaultWait)
        {
            var xpath = _workFlowText.Replace("ReplaceText", state);
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                _commonPage.ClickLoad();
                _webDriver.FindWebElementInFrame(searchElement).Clear();
                _webDriver.FindWebElementInFrame(searchElement).SendKeys(searchValue);
                _commonPage.ClickLoad();
                Browser.SwitchToFrame();
                SelectActive();
                Browser.SwitchToFrame();
                SelectHistoricalAlso();
                _commonPage.ClickLoad();
                return _webDriver.FindWebElementsInFrame(By.XPath(xpath), 2).Count > 0;
            }
            , "Work Flow state is not updated as expected " + state, timeout);
            return true;
        }

        public bool ValidateTextInWorkFlow(string validateText, bool isClickLoad = false, int timeout = Constants.DefaultWait, int frameNo = 1)
        {
            var xpath = _workFlowText.Replace("ReplaceText", validateText);
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (isClickLoad)
                {
                    _commonPage.ClickLoad();
                }
                else
                {
                    _commonPage.Search();
                }
                Browser.SwitchToFrame(index: frameNo);
                return _webDriver.FindWebElements(By.XPath(xpath), 2).Count > 0;
            }
           , validateText + " does not exist", timeout);
            return true;
        }

        public bool ValidateTextNotExistInWorkFlow(string validateText, bool isClickLoad = false, int timeout = Constants.DefaultWait)
        {
            var xpath = _workFlowText.Replace("ReplaceText", validateText);
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                var count = _webDriver.FindWebElements(By.XPath(xpath), 2).Count;
                if (_webDriver.FindWebElements(By.XPath(xpath), 2).Count > 0)
                {
                    if (isClickLoad)
                    {
                        _commonPage.ClickLoad();
                    }
                    else
                    {
                        _commonPage.Search();
                    }
                }
                return _webDriver.FindWebElements(By.XPath(xpath), 2).Count == 0;
            }
           , validateText + " text does  exist", timeout);
            return true;
        }

        public string GetTheTaskOwnerDetails()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (taskOwner.Text == " ")
                {
                    _commonPage.ClickLoad();
                }
                return taskOwner.Text != " " && taskOwner.Text != "";
            }
            , "task owner name is not displayed", 420);
            return taskOwner.Text;
        }

        public string GetTheTaskOwnerDetails(By searchElement, string seachValue, int approvalIndex = 0, int timeOut = Constants.LongWait)
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                _commonPage.ClickLoad();
                _webDriver.FindWebElementInFrame(searchElement, 1).Clear();
                _webDriver.FindWebElementInFrame(searchElement, 1).SendKeys(seachValue);
                _commonPage.ClickLoad();
                return _webDriver.FindWebElementInFrame(_taskOwner, 1).Text.Trim() != "";
            }
            , "task owner name is not displayed", timeOut);
            var taskOwnerName = "";
            try {  taskOwnerName = _webDriver.FindWebElements(_userId, 2)[approvalIndex].Text; } catch {  taskOwnerName = _webDriver.FindWebElements(_userId, 2)[0].Text; }
            
            Console.WriteLine("TaskOwner Name {0}", taskOwnerName);
            return taskOwnerName;
        }

        public string ValidateTaskOwnerIsNotExist(By searchElement, string seachValue, string userName)
        {
            Waiter.SpinWait(() =>
            {
                if (taskOwner.Text == userName)
                {
                    _webDriver.FindWebElementInFrame(searchElement, 1).Clear();
                    _webDriver.FindWebElementInFrame(searchElement, 1).SendKeys(seachValue);
                    _commonPage.ClickLoad();
                }
                return taskOwner.Text != userName;
            }
            , TimeSpan.FromSeconds(Constants.VeryLongWait));
            return taskOwner.Text;
        }

        public string GetProcessStep()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (processStep.Text == " ")
                {
                    _commonPage.ClickLoad();
                }
                return processStep.Text != " ";
            }
            , "Process step is not displayed", 420);
            return processStep.Text;
        }

        public void ClickShowWorkFLowMap()
        {
            showWorkFlowMap.ClickElement();
        }

        public void CloseShowWorkFLowMap()
        {
            Browser.SwitchToDefault();
            closeWorkFlowMap.ClickElement();
        }

        public void SelectHistoricalOnly()
        {
            historicalItem.ClickElement();
            activeItems.ClickElement();
        }

        public void SelectActive()
        {
            activeItems.ClickElement();
        }

        public void SearcNewUser(string attributeID)
        {
            OpenItemToFollowUp();
            newUserFlowIcon.ClickElement();
            SelectActive();
            attributeFilter.ClearAndEnterText(attributeID);
            _commonPage.ClickLoad();
        }

        #endregion
    }
}