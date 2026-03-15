using Allure.Net.Commons;
using Allure.NUnit.Attributes;
using FluentAssertions;
using NUnit.Framework;
using QA_Automation.Core.Data;
using QA_Automation.Tests.Pages;
using QA_Automation.Tests.TestData;

namespace QA_Automation.Tests.Tests.UITests
{
    public class LoginTests : BaseTest
    {
        private LoginPage _loginPage = null!;
        private HomePage _homePage = null!;
        private UserData _user = null!;

        [SetUp]
        public void TestSetup()
        {
            var testData = JsonDataReader.Read<SampleTestData>("TestData/sampledata.json");
            _user = testData!.Users.First();
            _loginPage = new LoginPage();
            _homePage = new HomePage();
        }

        [Test]
        [AllureTag("smoke", "login")]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("QA Team")]
        [Description("Verify user can login with valid credentials and lands on home page")]
        public void Login_WithValidCredentials_ShouldLandOnHomePage()
        {
            // Step 1: Navigate to login URL
            _loginPage.NavigateToLogin();

            // Step 2: Enter email and password from test data
            _loginPage.EnterEmail(_user.Email);
            _loginPage.EnterPassword(_user.Password);

            // Step 3: Click Sign In
            _loginPage.ClickLogin();

            // Step 4: Verify user is logged in and lands on home page
            _homePage.IsHomePageLoaded().Should().BeTrue("user should be redirected away from login page after successful sign in");
            _homePage.GetCurrentUrl().Should().NotContain("/login", "user should no longer be on the login page");
        }
    }
}
