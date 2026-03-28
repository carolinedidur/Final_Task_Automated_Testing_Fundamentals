using CoreLayer.WebDriver.WebDriverWrapper;
using OpenQA.Selenium;

namespace BusinessLayer.PageObjects
{
    public class SpecialsPage
    {
        private readonly WebDriverWrapper driver;

        public SpecialsPage(WebDriverWrapper driver)
        {
            this.driver = driver;
        }

        private readonly By productLocator = By.XPath("//div[@class='col-md-3 col-sm-6 col-xs-12']");
        private readonly By oldPriceLocator = By.XPath(".//div[@class='priceold']");
        private readonly By newPriceLocator = By.XPath(".//div[@class='pricenew']");

        public List<bool> GetAllProducts()
        {
            var products = driver.FindElements(productLocator);
            var results = new List<bool>();

            foreach (var product in products)
            {
                var oldPriceIsDisplayed = product.FindElements(oldPriceLocator).Count > 0;
                var newPriceIsDisplayed = product.FindElements(newPriceLocator).Count > 0;

                results.Add(oldPriceIsDisplayed && newPriceIsDisplayed);
            }

            return results;
        }
    }
}
