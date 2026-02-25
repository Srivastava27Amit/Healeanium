using OpenQA.Selenium.Chrome;

namespace WebUIFramework.Drivers
{
    public class Chrome
    {
        public ChromeOptions Options()
        {
            ChromeOptions options = new ChromeOptions();
            options.AddArgument("--lang=en-GB");
            options.AddAdditionalOption("browserstack.idleTimeout", Constants.Constants.BrowserStackIdleTimeout.ToString());

            return options;
        }
    }
}