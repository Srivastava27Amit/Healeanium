using OpenQA.Selenium;
using System;
using System.Threading;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class NewUserPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;
        private By _startDate = By.CssSelector("input[name*='start_date'][type*='text']");
        private By _lineManager = By.CssSelector("datalistcontrol[title*='Who is their Line Manager'] input[type*='text']");

        //these value are set only for temperory it will change by dynamic value later
        public string newUserTaskOwnerName = "ZISHANZ";

        public string lineManagerUserID = "SUMITG";
        #endregion

        #region[Constructor]

        public NewUserPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        #endregion

        #region[Element Locators]
        public IWebElement userName => _webDriver.FindWebElement(By.CssSelector("input[name*='name'][type*='text']"));
        public IWebElement formDescription => _webDriver.FindWebElementInFrame(By.CssSelector("input[name*='description'][type*='text']"));
        public IWebElement startDate => _webDriver.FindWebElement(_startDate);
        public IWebElement lineManager => _webDriver.FindWebElement(_lineManager);
        public IWebElement costCenter => _webDriver.FindWebElementInFrame(By.CssSelector("datalistcontrol[title*='What is their Cost Centre'] input[type*='text']"));
        public IWebElement employeeNo => _webDriver.FindWebElement(By.CssSelector("input[name*='employee_no_if'][type*='text']"));

        public IWebElement newUser => _webDriver.FindWebElement(By.CssSelector("div[data-title*='New User"));

        #endregion

        #region Methods

        public void OpenNewForm()
        {
            _commonPage.OpenMenu(Enum.Menu.Forms);
            newUser.Click();
        }

        public void FillNewUserDetails()
        {
            OpenNewForm();
            formDescription.ClearAndEnterText("Create New User for testing only " + RandomUtils.RandomizeAlphanumericString(8));
            costCenter.ClearAndEnterText(Keys.Space);
            Thread.Sleep(1000);
            costCenter.EnterText(Keys.Space);
            _commonPage.SelectResultList("costCenter");
            _webDriver.SelectAndSetValue(_startDate, DateTime.Now.AddDays(1).ToDateFormat(DateUtility.DateFormat.DDMMYYYY));
            _webDriver.WaitForElementDisplayed(_lineManager);
            try { lineManager.EnterText(Keys.Space); } catch { lineManager.SendKeys(Keys.Space); }

            lineManager.SendKeys(lineManagerUserID);
            _commonPage.SelectResultList("LineManager");
            lineManager.PressTab();

            employeeNo.ClearAndEnterText(RandomUtils.RandomizeAlphanumericString(6));
            //when we click first time sometime it works and sometimes does not so we click two times to avoid any script failure
            _commonPage.Submit(false);
            _commonPage.Submit(false);
        }

        #endregion
    }
}