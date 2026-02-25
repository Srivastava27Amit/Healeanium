using OpenQA.Selenium.Edge;

namespace WebUIFramework.Drivers
{
    public class Edge
    {
        public EdgeOptions Options()
        {
            EdgeOptions options = new EdgeOptions();
            options.AddArgument("--lang=en-GB");
            options.AddAdditionalOption("browserstack.idleTimeout", Constants.Constants.BrowserStackIdleTimeout.ToString());

            return options;
        }
    }
}