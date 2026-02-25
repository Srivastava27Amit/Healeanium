using AgressoUITest.Enum;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.ObjectModel;
using System.Threading;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class RequisitionsEntryPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;

        private string _priceInput = "input[name*=\"price\"][type=\"text\"]";
        private By _supplier = By.CssSelector("datalistcontrol[title*=\"Supplier\"] input[type=\"text\"]");

        private By _yourReference = By.CssSelector("input[onchange*=\"Your reference\"]");
        private By _messageToSupplier = By.CssSelector("textarea[onchange*=\"Message to supplier shown at beginning of PO\"]");
        public By _productCategoryInput = By.CssSelector("datalistcontrol[title*='Product'] input[type='text']");
        public By _productCategory = By.CssSelector("td[onclick*='article']");
        private By _notSelectedRequisitationRow = By.CssSelector("table[aria-label='Requisition details'] tr[onblur*='AltListItem']");
        private By _selectRow = By.XPath("//table[@aria-label='Requisition details']//tr//td[contains(@class,'CheckBox')]//input");
        private By _deliveryDateInput = By.CssSelector("input[title*='Delivery']");
        private By _projectCode = By.CssSelector("input[title*='Project']");
        #endregion

        #region[Constructor]

        public RequisitionsEntryPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(webDriver);
        }

        #endregion

        #region[Element Locators]

        private IWebElement requisitionEntry => _webDriver.FindWebElement(By.CssSelector("div [data-u4id='u4_requisitions_folder'] div[data-title*='Requisition Entry']"));
        private IWebElement requisitionLineStatus => _webDriver.FindWebElement(By.CssSelector("td[onclick*='status']"));
        private IWebElement openDeliveryAddressList => _webDriver.FindWebElement(By.XPath("//label[contains(.,'Contact')]/following-sibling::table//tr//div[@title='Open drop-down list']"));
        private IWebElement productDescription => _webDriver.FindWebElement(By.CssSelector("input[title*='Description']"));
        private IWebElement quantity => _webDriver.FindWebElement(By.CssSelector("input[title*='Quantity']"));
        private IWebElement projectCode => _webDriver.FindWebElement(_projectCode);
        private IWebElement emailPoNo => _webDriver.FindWebElement(By.XPath("//td[contains(text(),'No')]/parent::tr"));
        public IWebElement productcategory => _webDriver.FindWebElement(_productCategory);

        public IWebElement productcategoryInput => _webDriver.FindWebElement(_productCategoryInput);
        public IWebElement price => _webDriver.FindWebElement(By.CssSelector("td[onclick*=\"unit_price\"]"));
        public IWebElement priceInput => _webDriver.FindWebElement(By.CssSelector(_priceInput));
        public IWebElement deliveryDate => _webDriver.FindWebElement(By.CssSelector("td[onclick*='deliv_date']"));
        public IWebElement emailPo => _webDriver.FindWebElement(By.CssSelector("datalistcontrol[title*='Emailpo'] > input[type=text]"));

        public IWebElement resubmitDetails => _webDriver.FindWebElementInFrame(By.CssSelector("a[aria-label*='Resubmit Requisition']"));
        private IWebElement cat2 => _webDriver.FindWebElement(By.CssSelector("datalistcontrol[title*='Cat2'] > input[type*='text']"));
        private ReadOnlyCollection<IWebElement> requisitionRow => _webDriver.FindWebElementsInFrame(By.XPath("//table[@aria-label='Requisition details']//tr[@class='EditRow']"));
        private ReadOnlyCollection<IWebElement> notSelectedRequisitationRow => _webDriver.FindWebElementsInFrame(this._notSelectedRequisitationRow);
        #endregion

        #region Methods

        public void OpenRequisitionEntry()
        {
            _commonPage.OpenMenu(Menu.Procurement);
            requisitionEntry.ClickElement();
        }

        public void SelectSupplier(string value)
        {
            _webDriver.WaitForElementInFrameIsDisplayed(this._supplier);
            _webDriver.FindElement(this._supplier).ClearAndEnterText(value);
            _webDriver.FindElement(this._supplier).SendKeys(Keys.Space);
            _commonPage.SelectResultList("Supplier");
        }

        public void EnterReference(string reference)
        {
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_yourReference, reference);
        }

        public void EnterMessageToSupplier(string message)
        {
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_messageToSupplier, message);
        }

        public void EnterDeliveryDate(string date)
        {
            _webDriver.SelectAndSetValue(_deliveryDateInput, date);
        }

        public void SelectEmailPO()
        {
            emailPo.ClearAndEnterText("N");
            emailPoNo.ClickElement();
        }

        public void SelectDeliveryAddress()
        {
            openDeliveryAddressList.ClickElement();
        }

        public void EnterProductCode(string productCode)
        {
            _webDriver.WaitForElementInFrameIsDisplayed(this._productCategoryInput);
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_productCategoryInput, productCode);
            _commonPage.SelectResultList("Product Code");
            productcategoryInput.SendKeys(Keys.Tab);
            productcategoryInput.SendKeys(Keys.Enter);
            Thread.Sleep(1000);
        }

        public void ClearProductCode()
        {
            _webDriver.WaitForElementInFrameIsDisplayed(this._productCategoryInput);
            _webDriver.DeleteValue(this._productCategoryInput);
            Thread.Sleep(1000);
            productcategoryInput.SendKeys(Keys.Tab);
            productcategoryInput.Clear();
            Thread.Sleep(1000);
        }

        public void EnterQuantity()
        {
            quantity.ClearAndEnterText(RandomUtils.RandomNumeric(5).ToString());
        }

        public void EnterPrice(string priceofProduct)
        {
            _commonPage.EnterAmount(By.CssSelector(_priceInput), priceofProduct);
        }

        public void EnterProductDescription()
        {
            productDescription.ClearAndEnterText(RandomUtils.RandomizeAlphabeticalString(10));
        }

        public void CopyRequisition()
        {
            SelectRow();
            _commonPage.Copy();
        }

        public void ParkRequisition()
        {
            SelectRow();
            _commonPage.Park();
        }

        public void ResetRequisition()
        {
            SelectRow();
            _commonPage.Reset();
        }

        public void SelectRow(int index = 0)
        {
            _webDriver.WaitUntilElementIsCheckedOrNot(_selectRow, index: index);
        }

        public void DeSelectRow(int index = 0)
        {
            _webDriver.WaitUntilElementIsCheckedOrNot(_selectRow, checkState: false, index: index);
        }

        public void DeleteRequisition()
        {
            SelectRow(1);
            DeSelectRow(0);
            _commonPage.Delete();
        }

        public void EnterProject(string pcode, bool isManipulation = false, string client = "EA")
        {
            if (isManipulation)
            {
                productcategory.ClickElement();
                productcategoryInput.SendKeys(Keys.Tab);
            }
            else
            {
                productcategoryInput.ClickElement();
                productcategoryInput.SendKeys(Keys.Tab);
            }
            Thread.Sleep(1000);

            Browser.SwitchToFrame();
            if (client != ClientType.ET.ToString())
            {
                var condition = Waiter.SpinWait(() =>
                {
                    return _webDriver.FindWebElements(_projectCode).Count > 0;
                }, timeout: TimeSpan.FromSeconds(5));
                if (!condition)
                {
                    cat2.ClearAndEnterText(pcode);
                }
                else { projectCode.ClearAndEnterText(pcode); }

                _commonPage.SelectResultList("Project code");
            }
        }

        public void ValidateRequisitionRowisCopied()
        {
            _webDriver.WaitForElementInFrameIsDisplayed(this._notSelectedRequisitationRow);
            Assert.IsTrue(requisitionRow.Count == 1, "Requisition row is not copied");
            Assert.IsTrue(notSelectedRequisitationRow.Count == 1, "previous row is selected");
        }

        public void ValidateRequisitionLineStatus(JobStatus rqlStatus)
        {
            Assert.IsTrue(requisitionLineStatus.Text.Contains(rqlStatus.ToString()), " sql status is " + requisitionLineStatus.GetAtrributeValue() + " and it is not as expected : " + rqlStatus.ToString());
        }

        public void ValidateDeleteRequisition()
        {
            _webDriver.WaitForElementInFrameIsNotAvailable(this._notSelectedRequisitationRow);

            Assert.IsTrue(notSelectedRequisitationRow.Count == 0, "Row is not deleted");
        }

        public void ReSubmitRequisition()
        {
            resubmitDetails.Click();
        }

        #endregion
    }
}