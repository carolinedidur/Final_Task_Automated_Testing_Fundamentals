using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;

namespace CoreLayer.WebDriver
{
    public static class Factory
    {
        public static IWebDriver CreateWebDriver(BrowserType browserType)
        {
            switch (browserType)
            {
                case BrowserType.Chrome:
                    {
                        var serviceChrome = ChromeDriverService.CreateDefaultService();
                        ChromeOptions options = new();
                        options.AddArgument("disable-infobars");
                        options.AddArgument("--incognito");

                        return new ChromeDriver(serviceChrome, options, TimeSpan.FromSeconds(30));
                    }
                case BrowserType.Edge:
                    {
                        var serviceEdge = EdgeDriverService.CreateDefaultService();
                        EdgeOptions options = new();
                        options.AddArgument("-inprivate");

                        return new EdgeDriver(serviceEdge, options, TimeSpan.FromSeconds(30));
                    }
                case BrowserType.Firefox:
                    {
                        var serviceFireFox = FirefoxDriverService.CreateDefaultService();
                        FirefoxOptions options = new();
                        options.AddArgument("-private");

                        return new FirefoxDriver(serviceFireFox, options, TimeSpan.FromSeconds(30));
                    }
                default:
                    {
                        throw new ArgumentOutOfRangeException(nameof(browserType), browserType, null);
                    }
            }
        }
    }
}
