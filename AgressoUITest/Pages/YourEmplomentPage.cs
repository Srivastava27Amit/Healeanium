using AgressoUITest.Enum;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;

namespace AgressoUITest.Pages
{
    public class YourEmplomentPage : PageBase
    {
        #region[Local Variables]

        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;

        #endregion

        #region[Element Locators]
        private IWebElement createExpenseLink => _webDriver.FindWebElement(By.CssSelector("div[data-title='Expenses']"));
        private IWebElement travelExpenseEnquiry => _webDriver.FindWebElement(By.CssSelector("div[data-title*='Travel expenses enquiry']"));
        private IWebElement costCenter => _webDriver.FindWebElement(By.CssSelector("a[title*='Cost Centre']"));
        private IWebElement resourceId => _webDriver.FindWebElement(By.CssSelector("a[title*='ResID']"));
        #endregion

        public YourEmplomentPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        public void OpenExpenseYourEmployment()
        {
            _commonPage.OpenMenu(Menu.YourEmployment);
            createExpenseLink.ScrollToElement();
            createExpenseLink.ClickElement();
        }

        public void TravelExpensesEnquiry()
        { travelExpenseEnquiry.ClickElement(); }

        public void ValidateExpenseDetails(Dictionary<string, string> expenseData)
        {
            Browser.SwitchToFrame();
            var expenseDetails = _webDriver.FindWebElementsInFrame(By.XPath(_commonPage.workFlowEnquiryResultColumns + @"/div"));
            Assert.IsTrue(!string.IsNullOrEmpty(resourceId.Text), resourceId.Text + " : Resource id is empty ");
            Assert.IsTrue(!string.IsNullOrEmpty(costCenter.Text), costCenter.Text + " : CostCenter is empty ");
            Assert.IsTrue(expenseDetails[expenseDetails.Count - 1].Text == expenseData[ExpenseData.Amount.ToString()], expenseDetails[expenseDetails.Count - 1].Text + " : amount is not matched with expected amount : " + expenseData[ExpenseData.Amount.ToString()]);
            expenseData.Remove(ExpenseData.ExpenseCategory.ToString());
            expenseData.Remove(ExpenseData.WorflowStatus.ToString());
            foreach (var data in expenseData.Values)
            {
                bool valueIsFound = false;
                foreach (var category in expenseDetails)
                {
                    if (category.GetAttribute("data-originaltext") == data)
                    {
                        valueIsFound = true;
                        break;
                    }
                }
                Assert.IsTrue(valueIsFound, data + " : value is not found");
            }
        }
    }
}