using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class MyAccountPage
    {
        private readonly WebDriverWrapper driver;

        public MyAccountPage(WebDriverWrapper driver)
        {
            this.driver = driver;
        }

        private readonly By usernameTextLocator = By.CssSelector("span.subtext");
        private readonly By menuTextLocator = By.CssSelector("div.menu_text");

        public string GetUserNameText()
        {
            return driver.GetText(usernameTextLocator);
        }

        public string GetMenuText()
        {
            return driver.GetText(menuTextLocator);
        }
    }
}
