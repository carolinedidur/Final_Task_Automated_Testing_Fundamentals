using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class SuccessPage
    {
        private readonly WebDriverWrapper driver;

        public SuccessPage(WebDriverWrapper driver)
        {
            this.driver = driver;
        }

        private readonly By accountDashboardButtonLocator = By.XPath("//ul[@class='side_account_list']//a[@href='https://automationteststore.com/index.php?rt=account/account']");

        public MyAccountPage OpenAccountDashboard()
        {
            driver.Click(accountDashboardButtonLocator);

            return new MyAccountPage(driver);
        }
    }
}
