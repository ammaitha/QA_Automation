using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using QA_Automation.Core.Drivers;

namespace QA_Automation.Core.Utilities
{
    public static class WaitHelper
    {
        public static T WaitFor<T>(Func<IWebDriver, T> condition, int timeoutSeconds = 10)
        {
            var wait = new WebDriverWait(DriverContext.Current, TimeSpan.FromSeconds(timeoutSeconds));
            return wait.Until(condition);
        }

        public static IWebElement WaitForElement(By by, int timeoutSeconds = 10)
        {
            return WaitFor(d => d.FindElement(by), timeoutSeconds);
        }

        public static IWebElement WaitForElementVisible(By by, int timeoutSeconds = 10)
        {
            return WaitFor(d =>
            {
                var element = d.FindElement(by);
                if (element.Displayed && element.Enabled)
                {
                    return element;
                }

                throw new WebDriverTimeoutException($"Element {by} was not visible within {timeoutSeconds} seconds.");
            }, timeoutSeconds);
        }
    }
}
