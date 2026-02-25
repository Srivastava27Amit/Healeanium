using AgressoUITest.Enum;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class ExpensePage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;

        private string _expenseAmount = "input[onblur*=\"Amount (Curr) or Mileage\"]";
        private string _strExpenseCategory = "//td[text()='ExpenseType']";
        private By _expenseDate = By.CssSelector("input[title*='Expense date']");
        private By _expenseDescription = By.CssSelector("input[onblur*='Description']");
        private By closeExpense = By.CssSelector("span[aria-label*='Close activity Expenses']");
        private By _expenseCategory = By.CssSelector("table.slcBody tr");
        public By _searchResultData = By.CssSelector("tr[title*='Click to select row'] td");
        public By _allExpenseCategoryDescription = By.XPath("//tr[@title='Click to edit row']//td[contains(@title,'Active')]/preceding-sibling::td[contains(@onclick,'description')]");
        public By _transactionNo = By.CssSelector("input[title*='TransNo - Filter']");
        public By _createExpenseLink = By.XPath("(//span[contains(.,'Expenses')]/parent::div/following-sibling::ul//div[@data-title='Expenses'])[1]");
        public By _copiedRow = By.CssSelector("table[aria-label='Expense items'] tr[class*='MarkRow']");
        public By _firstRow = By.CssSelector("table[aria-label='Expense items']  tr[class*='AltListItemRead']");
        private By _selectRow = By.XPath("//table[@aria-label='Expense items']//tr[contains(@class,'MarkRow')]//td[contains(@class,'CheckBox')]//input");
        #endregion

        #region[Constructor]

        public ExpensePage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(webDriver);
        }

        #endregion

        #region[Element Locators]
        private IWebElement createExpenseLink => _webDriver.FindWebElement(_createExpenseLink);
        private IWebElement period => _webDriver.FindWebElementInFrame(By.CssSelector("textarea[class*='Edit']"));
        private IWebElement tabExpense => _webDriver.FindWebElement(By.CssSelector("[data-name='b$_tab-Expenses']"));
        public IWebElement openExpenseCategory => _webDriver.FindWebElement(By.CssSelector("div[title$='Open drop-down list']"));
        public IWebElement fixedRegistrars => _webDriver.FindWebElement(By.XPath("//div[@data-u4id='u4_expenses_folder']//div[text()='Fixed registers']"));
        public IWebElement expenseTypes => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Expense types']"));
        public ReadOnlyCollection<IWebElement> allExpenseCategoryDescription => _webDriver.FindWebElementsInFrame(_allExpenseCategoryDescription);
        private IWebElement transactionNumber => _webDriver.FindWebElement(By.CssSelector("input[id *= 'voucher_no'][class*='EditSize Upper Locked']"));
        private IWebElement amount => _webDriver.FindWebElement(By.XPath("*//label[text()='Amount']/parent::td//input[@type='text']"));
        private IWebElement uploadFailedWarning => _webDriver.FindWebElement(By.CssSelector("input[type='text'][class*='message-error u4-message-control']"));
        public IWebElement transactionNo => _webDriver.FindWebElement(By.CssSelector("input[title*='TransNo - Filter']"));
        public IWebElement expenseCategory => _webDriver.FindWebElementInFrame(By.XPath(" //datalistcontrol[contains(@title,'Expense category')]/input"));

        public IWebElement expenseRow => _webDriver.FindWebElementInFrame(By.CssSelector("tr[title*='Click to select row']"));
        private ReadOnlyCollection<IWebElement> copiedRow => _webDriver.FindWebElementsInFrame(this._copiedRow);
        private ReadOnlyCollection<IWebElement> firstRow => _webDriver.FindWebElementsInFrame(_firstRow);
        #endregion

        #region Methods

        public void OpenExpenseForm()
        {
            Waiter.SpinWait(() =>
            {
                _webDriver.FindWebElement(_commonPage._expenseMenu, 1).Click();
                return _webDriver.FindWebElement(_createExpenseLink, 1).Displayed == true;
            }, timeout: TimeSpan.FromSeconds(60)
                );

            createExpenseLink.ScrollToElement();
            createExpenseLink.ClickElement();
        }

        public void OpenExpenseMenu()
        {
            try
            {
                try { _commonPage.Menu(); } catch { }
                _commonPage.OpenMenu(Menu.Expense);
            }
            catch { }
        }

        public void EnterClaim(string claim)
        {
            period.ClearAndEnterText(claim);
        }

        public void AddExpense()
        {
            ClickTabExpense();
            _commonPage.Add();
        }

        public string SelectAnyCategory(bool isAttachedDoc = true, bool isYourEmployment = false)
        {
            var category = string.Empty;
            openExpenseCategory.ClickElement();
            var elements = _webDriver.FindWebElements(_expenseCategory);
            var randomNumber = RandomUtils.RandomNumeric(1, elements.Count);
            if (!isAttachedDoc)
            {
                //delay step does not come with mileage expense category and no doc is required for raising mileage expense category like car mileage.
                var nonMileageExpenseCategories = elements.Where(x => !x.Text.ToLower().Contains("mileage") && !x.Text.ToLower().Contains("subscription") && !x.Text.ToLower().Contains("miscellaneous") && !x.Text.ToLower().Contains("play")).ToList();
                randomNumber = RandomUtils.RandomNumeric(1, nonMileageExpenseCategories.Count);
                category = nonMileageExpenseCategories[randomNumber].Text;
                nonMileageExpenseCategories[randomNumber].ClickElement();
                ;
            }
            else
            {
                if (isYourEmployment)
                {
                    //for your employment resource id is not mapped for these category,we will map this one later
                    var nonPlayWrigtExpenseCategories = elements.Where(x => !x.Text.ToLower().Contains("play") && !x.Text.ToLower().Contains("miscellaneous")).ToList();
                    randomNumber = RandomUtils.RandomNumeric(1, nonPlayWrigtExpenseCategories.Count);
                    category = nonPlayWrigtExpenseCategories[randomNumber].Text;
                    nonPlayWrigtExpenseCategories[randomNumber].ClickElement();
                    ;
                }
                else
                {
                    randomNumber = RandomUtils.RandomNumeric(1, elements.Count);
                    category = elements[randomNumber].Text;
                    elements[randomNumber].ClickElement();
                }
            }
            return category;
        }

        public void SelectCategory(string category)
        {
            openExpenseCategory.ClickElement();
            _webDriver.FindWebElement(By.XPath(_strExpenseCategory.Replace("ExpenseType", category))).ClickElement();
        }

        public void EnterExpenseDescription(string expenseDescription)
        {
            _webDriver.SetValueAndWaitUntilElementValueIsSet(_expenseDescription, expenseDescription);
        }

        public void EnterAmount(string amount)
        {
            _commonPage.EnterAmount(By.CssSelector(_expenseAmount), amount);
        }

        public void ClickTabExpense()
        {
            tabExpense.ClickElement();
            tabExpense.ClickElement();
        }

        public void EnterDate(string date)
        {
            _webDriver.SetTextAndWaitUntilElementTextIsSet(_expenseDate, date);
        }

        public string GetAmount()
        {
            Browser.SwitchToFrame();
            ClickTabExpense();
            return amount.GetAtrributeValue();
        }

        public void CloseExpense()
        {
            _webDriver.FindWebElement(closeExpense).JavaScriptClick();
        }

        public void CopyExpenseRow()
        {
            SelectRow();
            _commonPage.Copy();
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                if (_webDriver.FindWebElementsInFrame(this._firstRow).Count == 0)
                { _commonPage.Copy(); }
                return _webDriver.FindWebElementsInFrame(this._firstRow).Count > 0;
            }, "Row is not copied");
        }

        public void SelectRow(int index = 0)
        {
            _webDriver.WaitUntilElementIsCheckedOrNot(_selectRow, index: index);
        }

        public void DeleteExpenseRow()
        {
            SelectRow();
            _commonPage.Delete();
        }

        public List<string> GetAllExpenseCategory()
        {
            List<string> listCategory = new List<string>();
            foreach (var category in _webDriver.FindWebElements(_expenseCategory))
            {
                listCategory.Add(category.Text);
            }
            listCategory.Remove(" ");
            return listCategory;
        }

        public void ValidateExpenseDetails(Dictionary<string, string> expenseData)
        {
            Browser.SwitchToFrame();
            var transactionNo = transactionNumber.GetAttribute("value");
            Assert.IsTrue(transactionNo == expenseData[ExpenseData.TransactionNumber.ToString()], transactionNo + " is not as expected " + expenseData[ExpenseData.TransactionNumber.ToString()]);
            Assert.IsTrue(period.Text == expenseData[ExpenseData.Claim.ToString()], period.Text + " is not as expected " + expenseData[ExpenseData.Claim.ToString()]);
            Browser.SwitchToFrame();
            ClickTabExpense();
            Browser.SwitchToFrame();
            var elements = _webDriver.FindWebElements(this._searchResultData).Where(element => (element.Text != " " && element.Text != ""))
                                            .ToList();
            elements.RemoveAt(elements.Count - 1);
            foreach (var category in elements)
            {
                Assert.IsTrue(expenseData.ContainsValue(category.Text), category.Text + " is not as expected");
            }
        }

        public ReadOnlyCollection<IWebElement> AllExpenseCategoryDescription()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                return _webDriver.FindWebElementsInFrame(this._allExpenseCategoryDescription)[0].Displayed == true;
            }, "Fixed registrars expense types are not present");
            return _webDriver.FindWebElementsInFrame(this._allExpenseCategoryDescription);
        }

        public void ValidateExpenseCategoryIsDisabled()
        {
            expenseRow.Click();
            Assert.IsTrue(Convert.ToBoolean(expenseCategory.GetAttribute("readonly")), "Expense category is not disabled");
        }

        public void ValidateFailedFileUpload()
        {
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                return uploadFailedWarning.Displayed == true;
            }, "Element is not present");
            Assert.IsTrue(uploadFailedWarning.IsDisplayed(), "File did not fail to upload");
        }

        public void ValidateExpenseRowIsCopied()
        {
            _webDriver.WaitForElementInFrameIsDisplayed(this._copiedRow);
            Assert.IsTrue(firstRow.Count == 1, "expense row is not copied");
            Assert.IsTrue(copiedRow.Count == 1, "Row is not copied");
        }

        public void ValidateExpenseRowIsDeleted()
        {
            _webDriver.WaitForElementInFrameIsNotAvailable(this._firstRow);
            Assert.IsTrue(firstRow.Count == 0, "Row is not deleted");
        }

        #endregion
    }
}