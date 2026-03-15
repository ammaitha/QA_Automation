using OpenQA.Selenium;
using QA_Automation.Core.Utilities;

namespace QA_Automation.Tests.Pages
{
    public class HomePage : BasePage
    {
        private readonly By _headerLogo = By.CssSelector("a.navbar-brand, header a[href='/']");
        private readonly By _logoutButton = By.CssSelector("button[class*='logout'], a[href*='logout'], [data-testid='logout']");
        private readonly By _eventsLink = By.Id("nav-events");

        public bool IsHomePageLoaded()
        {
            WaitHelper.WaitFor(d => !d.Url.Contains("/login"), timeoutSeconds: 15);
            return !Driver.Url.Contains("/login");
        }

        public string GetCurrentUrl() => Driver.Url;

        public bool IsLogoutDisplayed() => IsElementDisplayed(_logoutButton);

        public void ClickEvents() => Click(_eventsLink);
    }
}
