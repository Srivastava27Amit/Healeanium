using AgressoUITest.Enum;
using AgressoUITest.TestData;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using System;
using System.Threading;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class BankDetailsPage : PageBase
    {
        #region[Local Variables]

        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;

        private readonly By _sort = By.CssSelector("input[name*='sort'][type*='text']");
        private By _formId = By.CssSelector("datalistcontrol[title*='Form ID'] > input[type*='text']");

        //it will be used only for temporary purpose
        public string newBankDetailsApprovalName = "SUMITG";


        private By _bankAccountNumber = By.CssSelector("input[name*='bank_account_num'][type*='text']");
        private By _warningErrorIcon = By.CssSelector("div[id='errorInfoDiv']");
        #endregion

        #region[Elements]

        public IWebElement formDescription => _webDriver.FindWebElementInFrame(By.CssSelector("input[name*='description'][type*='text']"));
        public IWebElement bankAccount => _webDriver.FindWebElement(By.CssSelector("input[name*='bank'][type*='text']"));
        public IWebElement sortCodeNumber => _webDriver.FindWebElement(_sort);
        public IWebElement bankDetailsStaffExpense => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Employee Bank Details for UK Expenses']"));
        public IWebElement bankAccountNumber => _webDriver.FindWebElementInFrame(this._bankAccountNumber);
        public IWebElement warningErrorIcon => _webDriver.FindWebElementInFrame(_warningErrorIcon);
        public IWebElement resourceId => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title*='Resource id'] > input[type*='text']"));
        public IWebElement userName => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title*='User name'] > input[type*='text']"));
        public IWebElement supplierId => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title*='Supplier'] > input[type*='text']"));
        public IWebElement formID => _webDriver.FindWebElementInFrame(_formId);
        #endregion

        #region[Constructor]

        public BankDetailsPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        #endregion

        #region Methods

        public void OpenBankDetailsExpense()
        {
            _commonPage.OpenMenu(Enum.Menu.Forms);
            bankDetailsStaffExpense.ClickElement();
        }

        public void EnterDescription(string description)
        {
            formDescription.ClearAndEnterText(description);
        }

        public void EnterBankAccountNumber(string bankAccount)
        {
            bankAccountNumber.ClearAndEnterText(bankAccount);
        }

        public void EnterSortCode(string sortCode)
        {
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_sort, sortCode);
        }

        public void EnterFormId(string formId)
        {
            Browser.SwitchToFrame();
            _webDriver.SelectAndSetValue(_formId, formId);
            _commonPage.SelectResultList("form id");
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_formId, formId);
            _commonPage.SelectResultList("form id");
            //after clicking on result list sometimes tab does not work immediately so add 1 sec wait
            Thread.Sleep(1000);
            formID.SendKeys(Keys.Tab);
        }
        public BankDetailsData FillBankDetails(BankDetailsData bankDetailsData)
        {
            var newformDescription = "New Bank details " + RandomUtils.RandomizeAlphanumericString(8);
            bankDetailsData.Description = newformDescription;
            Console.WriteLine("formDescription {0}", newformDescription);
            formDescription.ClearAndEnterText(newformDescription);
            var accountNumber = RandomUtils.RandomizeNumericString(8).ToString();
            bankDetailsData.BankAccountNumber = accountNumber;
            var sortCode = RandomUtils.RandomizeNumericString(6).ToString();
            bankDetailsData.SortCode = sortCode;
            bankAccountNumber.ClearAndEnterText(accountNumber);
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_sort, sortCode);
            return bankDetailsData;
        }

        public BankDetailsData UpdateBankDetails(BankDetailsData bankDetailsData)
        {
            var accountNumber = RandomUtils.RandomizeNumericString(8).ToString();
            bankDetailsData.BankAccountNumber = accountNumber;
            var sortCode = RandomUtils.RandomizeNumericString(6).ToString();
            bankDetailsData.SortCode = sortCode;
            bankAccountNumber.ClearAndEnterText(accountNumber);
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_sort, sortCode);
            return bankDetailsData;
        }

        public void ResubmitDetails()
        {
            _commonPage.ResubmitTheDetails();
        }

        #endregion
    }
}