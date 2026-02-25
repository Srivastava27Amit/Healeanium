using OpenQA.Selenium;
using WebUIFramework.Constants;
using WebUIFramework.Extensions;
using WebUIFramework.PageBase;
using WebUIFramework.WaitHandler;

namespace AgressoUITest.Pages
{
    public class GoodRecievedPage : PageBase
    {
        #region[Local Variables]
        private readonly IWebDriver _webDriver;
        private readonly CommonPage _commonPage;

        //private readonly string _orderNo = "input[onblur*='Order number']";
        private readonly By _orderNo = By.CssSelector("input[onfocus*='order_id']");

        private readonly string _amount = "input[onblur*=\"Amount\"]";
        public readonly By amount = By.CssSelector("input[onblur*=\"Amount\"]");
        public string errorMessage = "Qty. received: Delivered number line 1 exceeded by **AmountRecieved**";
        #endregion

        #region[Constructor]

        public GoodRecievedPage(IWebDriver webDriver) : base(webDriver)
        {
            _webDriver = webDriver;
            _commonPage = new CommonPage(_webDriver);
        }

        #endregion

        #region[Element Locators]
        private IWebElement goodRecieved => _webDriver.FindWebElement(By.XPath("//div[text()='Goods received']"));
        private IWebElement goodReciept => _webDriver.FindWebElement(By.CssSelector("div[data-title^='Goods receipt']"));
        private IWebElement date => _webDriver.FindWebElement(By.CssSelector("div[title='Open the calendar']"));
        private IWebElement goodReturn => _webDriver.FindWebElement(By.CssSelector("div[data-title^='Goods return']"));
        #endregion

        #region Methods

        public void OpenGoodRecieved()
        {
            _commonPage.Menu();
            goodRecieved.ClickElement();
        }

        public void OpenGoodReciept()
        {
            goodReciept.JavaScriptClick();
            Browser.StopPageLoading();
        }

        public void OpenGoodReturn()
        {
            goodReturn.JavaScriptClick();
            Browser.StopPageLoading();
        }

        public void EnterOrderNo(string purchaseOrderNo)
        {
            bool isResult = false;
            _webDriver.WaitForElementInFrameIsDisplayed(_orderNo, Constants.LongWait);
            Waiter.SpinWaitEnsureSatisfied(() =>
            {
                _webDriver.FindWebElementInFrame(_orderNo).Clear();
                _webDriver.FindWebElement(_orderNo).SendKeys(purchaseOrderNo);
                date.ClickElement();

                if (_webDriver.FindWebElementsInFrame(By.CssSelector(_amount)).Count > 0 &&
                _webDriver.FindWebElementsInFrame(_orderNo).Count == 0)

                { isResult = true; }
                return isResult == true;
            }
            , "Order is not present", Constants.LongWait);
        }

        #endregion
    }
}