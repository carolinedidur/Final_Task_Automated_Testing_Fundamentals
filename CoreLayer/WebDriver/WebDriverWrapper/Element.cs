using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CoreLayer.WebDriver.WebDriverWrapper
{
    public partial class WebDriverWrapper
    {
        public void Click(By by)
        {
            WaitForElementToBePresent(_driver, by, _timeout).Click();
        }

        public void EnterText(By by, string text)
        {
            var element = WaitForElementToBePresent(_driver, by, _timeout);
            element.Clear();
            element.SendKeys(text);
        }

        public IReadOnlyCollection<IWebElement> FindElements(By by)
        {
            WaitForElementToBePresent(_driver, by, _timeout);
            return _driver.FindElements(by);
        }

        public IWebElement FindElement(By by)
        {
            return WaitForElementToBePresent(_driver, by, _timeout);

        }

        public string GetText(By by)
        {
            var elementPresent = WaitForElementToBePresent(_driver, by, _timeout);
            return elementPresent.Text;
        }

        public void SetCheckbox(By by)
        {
            var elementPresent = WaitForElementToBePresent(_driver, by, _timeout);

            bool isChecked = elementPresent.Selected;

            if (!isChecked)
            {
                elementPresent.Click();
            }
        }

        public void SelectByText(By by, string text)
        {
            var elementPresent = WaitForElementToBePresent(_driver, by, _timeout);

            var select = new SelectElement(elementPresent);

            select.SelectByText(text);
        }

        private static IWebElement WaitForElementToBePresent(IWebDriver driver, By by, TimeSpan timeout)
        {
            var wait = new WebDriverWait(driver, timeout);

            return wait.Until(drv =>
            {
                try
                {
                    var element = drv.FindElement(by);
                    if (element != null && element.Displayed)
                    {
                        return element;
                    }
                }
                catch (NoSuchElementException)
                {
                    Console.WriteLine("WaitForElementToBePresen method: 'NoSuchElementException' was raised.");
                }

                return null;
            });
        }
    }
}
