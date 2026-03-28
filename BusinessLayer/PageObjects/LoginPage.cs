using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class LoginPage
    {
        private readonly WebDriverWrapper driver;

        public LoginPage(WebDriverWrapper driver)
        {
            this.driver = driver;
        }

        private readonly By continueAsNewCustomerButtonLocator = By.CssSelector("#accountFrm button[title='Continue']");

        public CreateAccountPage ContinueAsNewCustomer()
        {
            driver.Click(continueAsNewCustomerButtonLocator);
            return new CreateAccountPage(driver);
        }
    }
}
