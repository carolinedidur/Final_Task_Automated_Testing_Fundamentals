using BusinessLayer.PageObjects;
using CoreLayer;
using CoreLayer.Data;
using CoreLayer.WebDriver.WebDriverWrapper;
using FluentAssertions;
using log4net;
using Xunit;

[assembly: CollectionBehavior(MaxParallelThreads = 3)]

namespace TestLayer
{
    public abstract class BaseTest : IDisposable
    {
        protected readonly ILog Logger;
        public WebDriverWrapper Browser { get; private set; }

        protected BaseTest()
        {
            Logger = CoreLayer.Logger.GetLogger(GetType());

            Logger.Info("Initializing browser...");

            var browserType = (BrowserType)Enum.Parse(typeof(BrowserType), Configuration.BrowserType);

            Browser = new WebDriverWrapper(browserType);
            Browser.StartBrowser();
            Browser.NavigateTo(Configuration.ApplicationUrl);

            Logger.Info($"Browser started. Navigated to {Configuration.ApplicationUrl}");
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                Logger.Info("Test finished. Closing browser.");
                Browser.Close();
            }
        }
    }

    public class NewAccountCreationTests : BaseTest
    {
        private readonly MainPage _mainPage;

        //Arrange
        public NewAccountCreationTests()
        {
            _mainPage = new MainPage(Browser);
        }

        public static IEnumerable<object[]> ValidUserData =>
        new List<object[]>
        {
            new object[] { Configuration.TestData.ValidUser }
        };

        [Theory]
        [MemberData(nameof(ValidUserData))]
        public void CreateNewAccountTest(UserData user)
        {
            //Act
            Logger.Info($"Starting {nameof(CreateNewAccountTest)}");

            Logger.Info($"Creating account for user: {user.LoginName}");
            var myAccount = _mainPage.GoToLoginPage()
                .ContinueAsNewCustomer()
                .CreateNewAccount(user)
                .OpenAccountDashboard();

            var usernameExpected = user.FirstName;
            var usernameActual = myAccount.GetUserNameText();

            var greetingsExpected = $"Welcome back {user.FirstName}";
            var greetingsActual = myAccount.GetMenuText();

            //Assert
            Logger.Info("Verifying account dashboard...");
            usernameActual.Should().Be(usernameExpected);
            greetingsActual.Should().Be(greetingsExpected);

            Logger.Info($"{nameof(CreateNewAccountTest)} passed.");
        }
    }

    public class InvalidAccountCreationTests : BaseTest
    {
        private readonly MainPage _mainPage;

        //Arrange
        public InvalidAccountCreationTests()
        {
            _mainPage = new MainPage(Browser);
        }

        private const string LoginNameErrorMessage =
        "Login name must be alphanumeric only and between 5 and 64 characters!";

        [Theory]
        [InlineData("", LoginNameErrorMessage)]
        [InlineData("abc", LoginNameErrorMessage)]
        [InlineData("InvalidUserInvalidUserInvalidUserInvalidUserInvalidUserInvalidUserInvalid", LoginNameErrorMessage)]
        public void ContinueWithInvalidLoginNameTest(string loginName, string errorMessageExpected)
        {
            //Act
            Logger.Info($"Starting {nameof(ContinueWithInvalidLoginNameTest)} with loginName: '{loginName}'");

            var errorMessageActual = _mainPage.GoToLoginPage()
                .ContinueAsNewCustomer()
                .EnterInvalidLoginName(loginName);

            //Assert
            Logger.Info("Verifying error message...");
            errorMessageActual.Should().Be(errorMessageExpected);

            Logger.Info($"{nameof(ContinueWithInvalidLoginNameTest)} passed.");
        }
    }

    public class ProductDiscountValidationTests : BaseTest
    {
        private readonly MainPage _mainPage;

        //Arrange
        public ProductDiscountValidationTests()
        {
            _mainPage = new MainPage(Browser);
        }

        [Fact]
        public void ValidateDiscountOnAllProductsTest()
        {
            //Act
            Logger.Info($"Starting {nameof(ValidateDiscountOnAllProductsTest)}");

            var productsWithDiscount = _mainPage.GoToSpecialsPage()
                .GetAllProducts();

            //Assert
            Logger.Info($"Found {productsWithDiscount.Count} products. Verifying discounts...");

            productsWithDiscount.Should().OnlyContain(
            status => status,
            "every product on the Specials page should have a discount");

            Logger.Info($"{nameof(ValidateDiscountOnAllProductsTest)} passed.");
        }
    }
}