using AgressoUITest.Enum;
using NUnit.Framework;
using OpenQA.Selenium;
using System.Linq;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.Utils;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class UserMenuPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private string _clientTypeSubMenu = "//span[@class='u4-clientmenu-listitem-textrow']//span[.='**ReplaceText**']";
        private readonly CommonPage _commonPage;

        #endregion
        #region Elements
        public IWebElement currentClientMenu => _webDriver.FindWebElement(By.CssSelector("a[data-u4id*='u4-current-client']"));
        public By activityTab => By.CssSelector("span[class*='u4-activitytab-client']");
        #endregion

        public UserMenuPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        public void SwitchClient(ClientType clientType)
        {
            currentClientMenu.ClickElement();
            _webDriver.FindWebElement(By.XPath(_clientTypeSubMenu.Replace("**ReplaceText**", clientType.ToString()))).ClickElement();
        }

        public void ValidateClientIsChanged(ClientType clientType)
        {
            var currentClient = currentClientMenu.GetAttribute(ElementAttribute.Title.ToStringValue());
            Assert.IsTrue(currentClient.Contains(clientType.ToString()), currentClient + " is not switched as expected client " + clientType.ToString());
        }
    }
}