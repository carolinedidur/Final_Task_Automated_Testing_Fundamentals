using CoreLayer.Data;
using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class CreateAccountPage
    {
        private readonly WebDriverWrapper driver;

        public CreateAccountPage(WebDriverWrapper driver)
        {
            this.driver = driver;
        }

        private readonly By firstNameLocator = By.Id("AccountFrm_firstname");
        private readonly By lastNameLocator = By.Id("AccountFrm_lastname");
        private readonly By emailLocator = By.Id("AccountFrm_email");

        private readonly By address1Locator = By.Id("AccountFrm_address_1");
        private readonly By cityLocator = By.Id("AccountFrm_city");
        private readonly By regionLocator = By.Id("AccountFrm_zone_id");
        private readonly By zipcodeLocator = By.Id("AccountFrm_postcode");
        private readonly By countryLocator = By.Id("AccountFrm_country_id");

        private readonly By loginNameLocator = By.Id("AccountFrm_loginname");
        private readonly By passwordLocator = By.Id("AccountFrm_password");
        private readonly By passwordConfirmLocator = By.Id("AccountFrm_confirm");

        private readonly By createFormContinueButtonLocator = By.CssSelector("button[title='Continue']");
        private readonly By privacyPolicyCheckboxLocator = By.Id("AccountFrm_agree");

        private readonly By blankLoginNameErrorLocator = By.XPath("//span[text()='Login name must be alphanumeric only and between 5 and 64 characters!']");

        public SuccessPage CreateNewAccount(UserData user)
        {
            driver.EnterText(firstNameLocator, user.FirstName);
            driver.EnterText(lastNameLocator, user.LastName);
            driver.EnterText(emailLocator, user.Email);

            driver.EnterText(address1Locator, user.Address);
            driver.SelectByText(countryLocator, user.Country);
            driver.EnterText(cityLocator, user.City);
            driver.SelectByText(regionLocator, user.Region);
            driver.EnterText(zipcodeLocator, user.ZipCode);

            driver.EnterText(loginNameLocator, user.LoginName);
            driver.EnterText(passwordLocator, user.Password);
            driver.EnterText(passwordConfirmLocator, user.Password);

            driver.SetCheckbox(privacyPolicyCheckboxLocator);

            driver.Click(createFormContinueButtonLocator);

            return new SuccessPage(driver);
        }

        public string EnterInvalidLoginName(string loginName)
        {
            driver.EnterText(loginNameLocator, loginName);

            driver.SetCheckbox(privacyPolicyCheckboxLocator);

            driver.Click(createFormContinueButtonLocator);

            return driver.GetText(blankLoginNameErrorLocator);
        }
    }
}
