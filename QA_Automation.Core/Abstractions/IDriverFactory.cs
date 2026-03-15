using OpenQA.Selenium;

namespace QA_Automation.Core.Abstractions
{
    /// <summary>
    /// Contract for WebDriver creation. Implement to add custom browser
    /// configurations, remote grid support, or cloud provider drivers (BrowserStack, Sauce Labs).
    /// </summary>
    public interface IDriverFactory
    {
        IWebDriver CreateDriver();
        IWebDriver CreateDriver(DriverOptions options);
    }
}
