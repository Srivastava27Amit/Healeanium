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
    public class EnquiryRequistionPage : PageBase
    {
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;
        private readonly WorkFlowCommonPage _workflowCommonPage;

        public EnquiryRequistionPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
            _workflowCommonPage = new WorkFlowCommonPage(_webDriver);
        }

        private string _searchResult = "(//tr[@class='SearchItem']/following-sibling::tr[@class='ListItemReadOnly Locked'])[1]";
        private string _taskOwner = "/td[5]";
        private string _workflowStatus = "//a[contains(@title,'Workflow status')]";
        private string _amount = "//tr[@class='ListItemReadOnly Locked']//div[@data-originaltext='amount']";

        private By _ownRequisitionNumber = By.XPath("(//a[contains(@title,'Requisition')])[1]");
        private By _purchaseOrder = By.CssSelector("a[title*='Purchase order: ']");
        private By _enquiry = By.XPath("//div[.='Requisitions']/following-sibling::ul//div[text()='Enquiries']");

        public IWebElement enquiry => _webDriver.FindWebElement(_enquiry);
        public IWebElement ownRequisition => _webDriver.FindWebElement(By.CssSelector("div[data-title='Own requisitions']"));
        private IWebElement workFlowEnquiry => _webDriver.FindWebElement(By.CssSelector("div[data-title='Workflow enquiry - Requisitions']"), Constants.LongWait);
        private IWebElement requisitionNumberLike => _webDriver.FindWebElement(By.CssSelector("input[onchange*=\"RequisitionNo. like\"]"), Constants.LongWait);
        public IWebElement taskOwner => _webDriver.FindWebElement(By.XPath(_searchResult + _taskOwner));
        public IWebElement workFlowStatus => _webDriver.FindWebElement(By.XPath(_searchResult + _workflowStatus));
        public IWebElement requisitionFilter => _webDriver.FindWebElement(By.CssSelector("input[title*='Requisition - Filter']"));
        public IWebElement purchaseOrder => _webDriver.FindWebElement(_purchaseOrder);
        public IWebElement purchaseOrderStatus => _webDriver.FindWebElement(By.CssSelector("td[onclick*='status']"));
        public IWebElement workflowStatusOnOwnRequistion => _webDriver.FindWebElement(By.XPath(_searchResult + _taskOwner));

        public IWebElement requisition => _webDriver.FindWebElement(By.CssSelector("a[title*='Requisition'][class*='LinkActive']"));
        public IWebElement product => _webDriver.FindWebElement(By.CssSelector("a[title*='Product'][class*='LinkActive']"));
        public IWebElement supplierId => _webDriver.FindWebElement(By.CssSelector("a[title*='SuppID']"));

        public void Enquiry()
        {
            try
            {
                _commonPage.Menu();
                _commonPage.OpenMenu(Menu.Procurement);
            }
            catch
            {
                _commonPage.Menu();
                _commonPage.OpenMenu(Menu.Procurement);
            }
            Wait.WaitForElementDisplayed(_webDriver, _enquiry, Constants.LongWait);
            enquiry.JavaScriptClick();
            if (!_commonPage.IsCollapseIconExist())
            { enquiry.ClickElement(); }
        }

        public void OpenOwnRequisition()
        {
            Enquiry();

            ownRequisition.ClickElement();
        }

        public void OpenWorkFlowEnquiryRequisition()
        {
            try { _commonPage.Menu(); } catch { }
            Enquiry();

            workFlowEnquiry.Click();
            //Browser.StopPageLoading();
            //it is required otherwise screen stucks sometimes
            Thread.Sleep(3000);
        }

        public string GetRequisitionNumbr()
        {
            _webDriver.WaitForElementInFrameIsDisplayed(_ownRequisitionNumber);
            return _webDriver.FindWebElement(_ownRequisitionNumber).Text;
        }

        public void SearchRequisitionOnWorkFlowEnquiryPage(string requisitionNo, int frameNo = 1)
        {
            Browser.SwitchToFrame(index: frameNo);
            requisitionNumberLike.SendKeys(requisitionNo);
            _commonPage.Search();
            var isResult = Waiter.SpinWait(() =>
            {
                if (_webDriver.FindWebElements(By.XPath(this._searchResult), 3).Count == 0)
                {
                    Browser.SwitchToFrame(index: frameNo);
                    _workflowCommonPage.SelectHistoricalAlso();
                    Browser.SwitchToFrame(index: frameNo);
                    requisitionNumberLike.Clear();
                    Browser.SwitchToFrame(index: frameNo);
                    requisitionNumberLike.SendKeys(requisitionNo);
                    _commonPage.Search();
                    Browser.SwitchToFrame(index: frameNo);
                }
                return _webDriver.FindWebElements(By.XPath(this._searchResult), 1).Count > 0;
            }
             , TimeSpan.FromSeconds(Constants.VeryLongWait));
            //this code is repetive because some times row does not display with in time frame in automation when we run with 6
            //thread so we verify the again that row is exist
            if (!isResult)
            {
                _commonPage.Close(frameNo - 1);

                OpenWorkFlowEnquiryRequisition();
                Browser.SwitchToFrame(index: frameNo);
                requisitionNumberLike.SendKeys(requisitionNo);
                _commonPage.Search();
                isResult = Waiter.SpinWait(() =>
                 {
                     if (_webDriver.FindWebElements(By.XPath(this._searchResult), 3).Count == 0)
                     {
                         Browser.SwitchToFrame(index: frameNo);
                         _workflowCommonPage.SelectHistoricalAlso();
                         Browser.SwitchToFrame(index: frameNo);
                         requisitionNumberLike.Clear();
                         Browser.SwitchToFrame(index: frameNo);
                         requisitionNumberLike.SendKeys(requisitionNo);
                         _commonPage.Search();
                         Browser.SwitchToFrame(index: frameNo);
                     }
                     return _webDriver.FindWebElements(By.XPath(this._searchResult), 1).Count > 0;
                 }
                  , TimeSpan.FromSeconds(Constants.VeryLongWait));
            }
            Assert.IsTrue(isResult, "Requisition row is not displayed");
        }

        public void FilterRequisitionOwnRequisitionPage(string requisitionNo)
        {
            Browser.SwitchToFrame();
            requisitionFilter.ClearAndEnterText(requisitionNo);
            _commonPage.Search();
            ValidateRequisitionRow();
        }

        public string GetRequisitionTaskOwnerDetails(string requisitionNo, int frameNo = 1)
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                Browser.SwitchToFrame(index: frameNo);
                if (taskOwner.Text == " ")
                {
                    requisitionNumberLike.Clear();
                    requisitionNumberLike.SendKeys(requisitionNo);
                    _commonPage.Search();
                    Browser.SwitchToFrame(index: frameNo);
                }
                return taskOwner.Text != " ";
            }
            , "task owner name is not displayed", 420);
            return taskOwner.Text;
        }

        public string GetTheTaskOwnerNameInOnClickMethod(string requisitionNo,string previoustaskOwnerName, int frameNo = 1)
        {
             Waiter.SpinWait(() =>
            {
                if (taskOwner.Text != " ")
                {
                    requisitionNumberLike.Clear();
                    requisitionNumberLike.SendKeys(requisitionNo);
                    _commonPage.Search();
                    Browser.SwitchToFrame(index: frameNo);
                }
                var taskOwnerName = taskOwner.GetAttribute("outerHTML").Split("dim_value")[1].Split("'")[0].Replace("=", "");
                return taskOwnerName != previoustaskOwnerName;
            }
            , TimeSpan.FromSeconds(Constants.VeryLongWait));
            return taskOwner.GetAttribute("outerHTML").Split("dim_value")[1].Split("'")[0].Replace("=", "");
        }

        public string WaitTaskOwnerIsBlank(string requisitionNo, int frameNo = 1)
        {
            Browser.SwitchToFrame(index: frameNo);
            Waiter.SpinWait(() =>
            {
                if (taskOwner.Text != " ")
                {
                    requisitionNumberLike.Clear();
                    requisitionNumberLike.SendKeys(requisitionNo);
                    _commonPage.Search();
                    Browser.SwitchToFrame(index: frameNo);
                }
                return taskOwner.Text == " ";
            }
            , TimeSpan.FromSeconds(Constants.VeryLongWait));
            return taskOwner.Text;
        }

        public string GetWorkFlowState()
        {
            return workFlowStatus.Text;
        }

        public string ValidatePurchaseOrderIsGenerated()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (_webDriver.FindWebElements(this._purchaseOrder, 1).Count == 0)
                    _commonPage.Search();
                return _webDriver.FindWebElements(this._purchaseOrder, 1).Count > 0;
            }
            , "Purchase order is not created", 420);
            return _webDriver.FindWebElements(this._purchaseOrder, 1)[0].Text;
        }

        public void ValidateRequisitionRow()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
             {
                 if (_webDriver.FindWebElements(By.XPath(this._searchResult), 1).Count == 0)
                 { _commonPage.Search(); }
                 return _webDriver.FindWebElements(By.XPath(this._searchResult), 1).Count == 1;
             }
             , "Requisition row is not displayed");
        }

        public bool ValidateStatusInWorkFlow(string requisitionNo, string validateText, int timeout = Constants.DefaultWait, int frameNo = 1)
        {
            var xpath = _commonPage._elementText.Replace("ReplaceText", validateText);
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                Browser.SwitchToFrame(index: frameNo);
                _workflowCommonPage.SelectHistoricalAlso();
                Browser.SwitchToFrame(index: frameNo);
                requisitionNumberLike.Clear();
                Browser.SwitchToFrame(index: frameNo);
                requisitionNumberLike.SendKeys(requisitionNo);
                _commonPage.Search();
                Browser.SwitchToFrame(index: frameNo);

                return _webDriver.FindWebElements(By.XPath(xpath), 2).Count > 0;
            }
           , validateText + " does not exist", timeout);
            return true;
        }

        public void ValidateQuantityAndAmount(string amount)
        {
            Assert.IsTrue(_webDriver.FindWebElement(By.XPath(_amount.Replace("amount", amount.ToString()))).Displayed, "Product amount is not present");
            Assert.IsTrue(_webDriver.FindWebElement(By.XPath(_amount.Replace("amount", "1.00"))).Displayed, "Product quantity is not present");
        }
    }
}