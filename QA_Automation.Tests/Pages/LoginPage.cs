using OpenQA.Selenium;
using QA_Automation.Core.Configuration;

namespace QA_Automation.Tests.Pages
{
    public class LoginPage : BasePage
    {
        // Locators
        private readonly By _emailInput = By.Id("email");
        private readonly By _passwordInput = By.Id("password");
        private readonly By _loginButton = By.Id("login-btn");

        public LoginPage NavigateToLogin()
        {
            Driver.Navigate().GoToUrl(ConfigManager.Settings.AppUrl);
            return this;
        }

        public LoginPage EnterEmail(string email)
        {
            EnterText(_emailInput, email);
            return this;
        }

        public LoginPage EnterPassword(string password)
        {
            EnterText(_passwordInput, password);
            return this;
        }

        public void ClickLogin()
        {
            Click(_loginButton);
        }

        public void LoginAs(string email, string password)
        {
            EnterEmail(email);
            EnterPassword(password);
            ClickLogin();
        }

        public bool IsEmailFieldDisplayed() => IsElementDisplayed(_emailInput);

        public bool IsPasswordFieldDisplayed() => IsElementDisplayed(_passwordInput);

        public bool IsLoginButtonDisplayed() => IsElementDisplayed(_loginButton);

        public string GetLoginButtonText() => Text(_loginButton);
    }
}
