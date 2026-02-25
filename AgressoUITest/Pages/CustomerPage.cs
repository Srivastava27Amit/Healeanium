using NUnit.Framework;
using OpenQA.Selenium;
using System.Collections.ObjectModel;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;

namespace AgressoUITest.Pages
{
    public class CustomerPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;
    #endregion

        #region[Constructor]

        public CustomerPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        #endregion

        #region[Element Locators]
        public IWebElement customer => _webDriver.FindWebElement(By.CssSelector("div[data-title='Customer']"));
        public IWebElement customerName => _webDriver.FindWebElement(By.CssSelector("input[onblur*=\"Customer name\"]"));
        public IWebElement vatRegNo => _webDriver.FindWebElement(By.CssSelector("input[id*='vat_reg_no'][type*='text']"));
        public IWebElement customerId => _webDriver.FindWebElement(By.CssSelector("input[name*='apar_id'][type*='text']"));
        public IWebElement paymentStatus => _webDriver.FindWebElementInFrame(By.CssSelector("input[value*='Active'][type*='text']"));
        public IWebElement paymentTab => _webDriver.FindWebElement(By.CssSelector("div[data-name*='Payment']"));
        public IWebElement lookUp => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title *= 'Lookup'] > input[type *= 'text']"));

        public IWebElement workflowEnquiryCustomer => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Workflow enquiry - Customer']"));
        #endregion

        #region Methods

        public void OpenCustomer()
        {
            customer.JavaScriptClick();
        }

        public void SearchCustomer(string customerId)
        {
            lookUp.ClearAndEnterText(customerId);
            _commonPage.SelectResultList("Customer");
        }

        public void ValidateCustomerDetails()
        {
            customerId.ClickElement();
            Assert.IsTrue(customerName.GetAtrributeValue() != string.Empty, "Customer Name is  Empty");
            Assert.IsTrue(customerId.GetAtrributeValue() != string.Empty, "Customer ID is  Empty");
            Assert.IsTrue(vatRegNo.GetAtrributeValue() != string.Empty, "Vat Reg no is  Empty");
            paymentTab.ClickElement();
            Assert.IsTrue(paymentStatus.GetAtrributeValue() == "Active", "Payment status is not Active");
        }

        #endregion
    }
}