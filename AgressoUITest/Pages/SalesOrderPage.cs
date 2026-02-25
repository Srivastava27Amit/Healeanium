using AgressoUITest.Enum;
using AgressoUITest.TestData;
using Microsoft.SqlServer.Server;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.Extensions;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class SalesOrderPage : PageBase
    {
        #region[Local Variables]

        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;
        //private string _amount = "inputset[name*=\"amount\"][type*=\"text\"]";
        private string _amount = "input[name*=\"amount\"][type*=\"text\"]";
        public string _orderDetail = "//div[contains(@data-originaltext,'ReplaceText')]";
        public string _elementText = "input[type='text'][value*='ReplaceText']";
        private By _notSelectedSalesOrderRow = By.XPath("//tr[@class='ListItem']");
        private By _salesOrderRow = By.XPath("//tr[@id='b_g1s9_row1' and @class='EditRow']");
        //private By _taxCode = By.CssSelector("datalistcontrolInput[title='Tax code'] > input[type*='text']");
        private By _taxCode = By.CssSelector("datalistcontrol[title='Tax code'] > input[type*='text']");
        #endregion
        #region[Constructor]

        public SalesOrderPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(webDriver);
        }

        #endregion

        #region[Element Locators]
        public IWebElement customer => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title*='Customer'] > input[type=text]"));
        public IWebElement externalReference => _webDriver.FindWebElement(By.CssSelector("input[onchange*='External reference']"));
        public IWebElement price => _webDriver.FindWebElementUsingHelenium(By.CssSelector(_amount));
        private IWebElement currency => _webDriver.FindWebElement(By.CssSelector("datalistcontrol[title*='Currency'] > input[type=text]"));
        public IWebElement salesOrder => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Simple sales orders']"));
        public IWebElement product => _webDriver.FindWebElement(By.CssSelector("input[title*='Product']"));
        private IWebElement taxCode => _webDriver.FindWebElementUsingHelenium(_taxCode);
        //private IWebElement taxCode => _webDriver.FindWebElementInFrame(_taxCode);
        public IWebElement workenquirySalesOrder => _webDriver.FindWebElement(By.CssSelector("div[data-title *= 'Workflow enquiry - Sales orders']"));
        public IWebElement orderNo => _webDriver.FindWebElement(By.CssSelector("input[title*='OrderNo - Filter']"));
        public IWebElement customerSalesOrder => _webDriver.FindWebElement(By.CssSelector("a[aria-label*='Customers and sales']"));

        public By _selectRow = By.XPath("//table[@aria-label='Order lines']//tr//td[contains(@class,'CheckBox')]//input");
        private ReadOnlyCollection<IWebElement> salesOrderRow => _webDriver.FindWebElementsInFrame(_salesOrderRow);
        private ReadOnlyCollection<IWebElement> notSelectedSalesOrderRow => _webDriver.FindWebElementsInFrame(this._notSelectedSalesOrderRow);
        #endregion

        #region Methods

        public void OpenSalesOrder()
        {
            _commonPage.OpenMenu(Menu.CustomerAndSalesOrder);
            salesOrder.ClickElement();
        }

        public void OpenWorkFlowEnquirySalesOrder()
        {
            try { _commonPage.Menu(); } catch { }
            customerSalesOrder.ClickElement();
            workenquirySalesOrder.JavaScriptClick();
        }

        public void EnterCustomer(string customerId)
        {
            customer.ClearAndEnterText(customerId);
            _commonPage.SelectResultList("Customer");
        }

        public void EnterTaxCode(string taxCodeNo, bool IllegalTaxCode)
        {
            if (IllegalTaxCode == true)
            {
                taxCode.Clear();
                taxCode.Clear();
                Browser.SwitchToFrame();
                _webDriver.SelectAndSetValue(_taxCode, taxCodeNo);
            }
            else
            {
                taxCode.Clear();
                taxCode.Clear();
                Browser.SwitchToFrame();
                _webDriver.SelectAndSetValue(_taxCode, taxCodeNo);
                _commonPage.SelectResultList("TaxCode");
                Browser.SwitchToFrame();
                _webDriver.SetValueAndWaitUntilElementValueIsSet(_taxCode, taxCodeNo);
                _commonPage.SelectResultList("TaxCode");
                //after clicking on result list sometimes tab does not work immediately so add 1 sec wait
                Thread.Sleep(1000);
                taxCode.SendKeys(Keys.Tab);
            }
        }

        public void EnterExternelReference(string reference)
        {
            currency.ClickElement();
            externalReference.ClearAndEnterText(reference);
        }

        public void EnterProductCode(string productCode)
        {
            product.ClearAndEnterText(productCode);
            _commonPage.SelectResultList("Product code");
        }

        public void EnterAmount(string amount)
        {
            _commonPage.EnterAmount(By.CssSelector(_amount), amount);
        }

        public void GetOrder(string salesOrderNo, int frameIndex = 1)
        {
            OpenWorkFlowEnquirySalesOrder();
            Browser.SwitchToFrame(index: frameIndex);
            orderNo.ClearAndEnterText(salesOrderNo);
            _commonPage.Search();
        }

        public void SelectRow(int index = 0)
        {
            _webDriver.WaitUntilElementIsCheckedOrNot(_selectRow, index: index, checkState: true);
        }

        public void DeleteRow()
        {
            SelectRow(1);
            _commonPage.Delete();
        }

        public void ValidateOrderDetails(string salesOrderInf)
        {
            try
            {
                if (_webDriver.FindElement(By.XPath(_orderDetail.Replace("ReplaceText", salesOrderInf))).Displayed)
                {
                    Assert.IsTrue(_webDriver.FindElements(By.XPath(_orderDetail.Replace("ReplaceText", salesOrderInf))).Count > 0, salesOrderInf + " does not exist");
                }
            }
            catch
            {
                Assert.IsTrue(_webDriver.FindElement(By.CssSelector(_elementText.Replace("ReplaceText", salesOrderInf))).GetAttribute("value") == salesOrderInf, salesOrderInf + " does not exist");
            }
        }

        public void ValidateSalesOrderRowisCopied()
        {
            _webDriver.WaitForElementInFrameIsDisplayed(this._notSelectedSalesOrderRow);
            Assert.IsTrue(salesOrderRow.Count == 1, "Requisition row is not copied");
            Assert.IsTrue(notSelectedSalesOrderRow.Count == 1, "previous row is selected");
        }

        public void ValidateDeleteSalesOrderRow()
        {
            _webDriver.WaitForElementInFrameIsNotAvailable(this._salesOrderRow);
            Assert.IsTrue(salesOrderRow.Count == 0, "Row is not deleted");
        }

        #endregion
    }
}