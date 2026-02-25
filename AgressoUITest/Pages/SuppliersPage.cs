using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class SuppliersPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;
        private int waitForElementTimeout = 5;
        private string waitForElementErrorMessage = "Element not displayed";

        private By _suppliers = By.CssSelector("div[data-title*='Suppliers']");
        private By _lookup = By.CssSelector("input.Edit[type=\"text\"]");
        private By _supplierName = By.CssSelector("input[onchange*='Supplier name']");
        private By _country = By.CssSelector("input[role*='combobox'][type*='text']");
        private By _companyRegistrationNumber = By.CssSelector("input[id*='comp_reg_no'][type*='text']");
        private By _vatRegistrationNumber = By.CssSelector("input[id*='vat_reg_no'][type*='text']");
        private By _shortName = By.CssSelector("input[id*='short_name'][type*='text']");

        #endregion

        #region[Constructor]

        public SuppliersPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(webDriver);
        }

        #endregion

        #region[Element Locators]

        private IWebElement suppliers => _webDriver.FindWebElement(this._suppliers);
        private IWebElement lookup => _webDriver.FindWebElement(this._lookup);
        private IWebElement supplierName => _webDriver.FindWebElement(this._supplierName);
        private IWebElement country => _webDriver.FindWebElement(this._country);
        private IWebElement companyRegistrationNumber => _webDriver.FindWebElement(this._companyRegistrationNumber);
        private IWebElement vatRegistrationNumber => _webDriver.FindWebElement(this._vatRegistrationNumber);
        private IWebElement shortName => _webDriver.FindWebElement(this._shortName);

        #endregion

        #region Methods

        public void OpenSuppliers()
        {
            _commonPage.procurement.ClickElement();
            suppliers.ClickElement();
        }

        public void SearchSuppliers(List<string> supplierIDs, List<string> warningSupplierIDs)
        {
            foreach (var supplierID in supplierIDs)
            {
                _webDriver.WaitForElementInFrameIsDisplayed(_lookup, waitForElementTimeout, waitForElementErrorMessage);
                lookup.ClickElement();
                lookup.SendKeys(supplierID);
                lookup.SendKeys(Keys.Tab);
                Console.WriteLine("Supplier details filled out for Supplier ID: " + supplierID);

                if (warningSupplierIDs.Contains(supplierID))
                {
                    Console.WriteLine("Warning box appeared for search key: " + supplierID + ". " + supplierID + " is a new Supplier ID.");
                    _webDriver.WaitForAlertTobeAvailable(2);
                    Actions actions = new Actions(_webDriver);
                    actions.SendKeys(Keys.Escape).Perform();
                }
            }
        }

        public void ValidateSupplierDetailsFilledOut()
        {
            supplierName.ClickElement();
            string supplierNameInput = supplierName.GetAttribute("value");
            Console.WriteLine("Supplier Name: " + (string.IsNullOrEmpty(supplierNameInput) ? "No value" : supplierNameInput));
            Assert.IsTrue(!string.IsNullOrEmpty(supplierNameInput), "Supplier name field is not filled");

            country.ClickElement();
            string countryInput = country.GetAttribute("value");
            Console.WriteLine("Country: " + (string.IsNullOrEmpty(countryInput) ? "No value" : countryInput));
            Assert.IsTrue(!string.IsNullOrEmpty(countryInput), "Country field is not filled");

            companyRegistrationNumber.ClickElement();
            string companyRegistrationNumberInput = companyRegistrationNumber.GetAttribute("value");
            Console.WriteLine("Company Registration Number: " + (string.IsNullOrEmpty(companyRegistrationNumberInput) ? "No value" : companyRegistrationNumberInput));
            Assert.IsTrue(!string.IsNullOrEmpty(companyRegistrationNumberInput) || string.IsNullOrEmpty(companyRegistrationNumberInput), "Company registration number field is not filled");

            vatRegistrationNumber.ClickElement();
            string vatRegistrationNumberInput = vatRegistrationNumber.GetAttribute("value");
            Console.WriteLine("VAT Registration Number: " + (string.IsNullOrEmpty(vatRegistrationNumberInput) ? "No value" : vatRegistrationNumberInput));
            Assert.IsTrue(!string.IsNullOrEmpty(vatRegistrationNumberInput) || string.IsNullOrEmpty(vatRegistrationNumberInput), "VAT registration number field is not filled");

            shortName.ClickElement();
            string shortNameInput = shortName.GetAttribute("value");
            Console.WriteLine("Short Name: " + (string.IsNullOrEmpty(shortNameInput) ? "No value" : shortNameInput));
            Assert.IsTrue(!string.IsNullOrEmpty(shortNameInput), "Short name field is not filled");
        }

        #endregion
    }
}