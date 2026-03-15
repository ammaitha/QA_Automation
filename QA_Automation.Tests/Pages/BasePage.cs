using OpenQA.Selenium;
using QA_Automation.Core.Drivers;
using QA_Automation.Core.Extensions;
using QA_Automation.Core.Utilities;

namespace QA_Automation.Tests.Pages
{
    /// <summary>
    /// Application-specific base page. Each team creates their own BasePage
    /// leveraging Core utilities (WaitHelper, DriverContext, extensions).
    /// </summary>
    public abstract class BasePage
    {
        protected IWebDriver Driver => DriverContext.Current;

        protected void Click(By locator, int maxRetries = 3)
        {
            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                try
                {
                    var element = WaitHelper.WaitForElement(locator);
                    Driver.ScrollToElement(element);
                    element.Click();
                    return;
                }
                catch (ElementClickInterceptedException) when (attempt < maxRetries)
                {
                    Thread.Sleep(500);
                }
                catch (ElementNotInteractableException) when (attempt < maxRetries)
                {
                    Thread.Sleep(500);
                }
                catch (StaleElementReferenceException) when (attempt < maxRetries)
                {
                    Thread.Sleep(500);
                }
                catch (Exception) when (attempt == maxRetries)
                {
                    // Final attempt: fallback to JavaScript click
                    var element = WaitHelper.WaitForElement(locator);
                    Driver.ExecuteJavaScript("arguments[0].click();", element);
                }
            }
        }

        protected void EnterText(By locator, string value)
        {
            var element = WaitHelper.WaitForElement(locator);
            element.Clear();
            element.SendKeys(value);
        }

        protected string Text(By locator)
        {
            return WaitHelper.WaitForElement(locator).Text;
        }

        protected bool IsElementDisplayed(By locator)
        {
            try
            {
                return WaitHelper.WaitForElement(locator).Displayed;
            }
            catch
            {
                return false;
            }
        }

        protected void SelectByText(By locator, string text)
        {
            var element = WaitHelper.WaitForElement(locator);
            element.SelectByText(text);
        }
    }
}
