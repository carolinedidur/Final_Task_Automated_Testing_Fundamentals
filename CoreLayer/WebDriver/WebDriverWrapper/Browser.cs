using OpenQA.Selenium;

namespace CoreLayer.WebDriver.WebDriverWrapper
{
    public partial class WebDriverWrapper
    {
        private readonly TimeSpan _timeout;

        private readonly IWebDriver _driver;

        private const int WaitTimeInSeconds = 10;

        public WebDriverWrapper(BrowserType browserType)
        {
            _driver = Factory.CreateWebDriver(browserType);
            _timeout = TimeSpan.FromSeconds(WaitTimeInSeconds);
        }

        public void StartBrowser(int implicitWaitTime = 10)
        {
            _driver.Manage().Window.Maximize();
            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(implicitWaitTime);
        }

        public void Close()
        {
            _driver.Quit();
            _driver.Dispose();
        }

        public void NavigateTo(string url)
        {
            _driver.Navigate().GoToUrl(url);
        }
    }
}
