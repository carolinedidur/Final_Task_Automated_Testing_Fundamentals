using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class MainPage
    {
        private readonly WebDriverWrapper driver;

        public MainPage(WebDriverWrapper driver)
        {
            this.driver = driver;
        }

        private readonly By loginOrRegisterButtonLocator = By.XPath("//a[text() = 'Login or register']");

        private readonly By specialsButtonLocator = By.XPath("//ul[@id='main_menu_top']//span[@class='menu_text' and text()='Specials']");

        public LoginPage GoToLoginPage()
        {
            driver.Click(loginOrRegisterButtonLocator);

            return new LoginPage(driver);
        }

        public SpecialsPage GoToSpecialsPage()
        {
            driver.Click(specialsButtonLocator);

            return new SpecialsPage(driver);
        }
    }
}
