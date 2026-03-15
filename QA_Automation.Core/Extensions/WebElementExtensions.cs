using OpenQA.Selenium;

namespace QA_Automation.Core.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IWebElement"/> providing common
    /// element interaction patterns.
    /// </summary>
    public static class WebElementExtensions
    {
        public static void ClearAndType(this IWebElement element, string text)
        {
            element.Clear();
            element.SendKeys(text);
        }

        public static bool IsDisplayedSafe(this IWebElement element)
        {
            try
            {
                return element.Displayed;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public static bool ExistsOnPage(this IWebDriver driver, By locator)
        {
            try
            {
                driver.FindElement(locator);
                return true;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public static void Highlight(this IWebDriver driver, IWebElement element)
        {
            var jsExecutor = (IJavaScriptExecutor)driver;
            jsExecutor.ExecuteScript("arguments[0].style.border='3px solid red'", element);
        }

        public static string GetAttribute(this IWebElement element, string attributeName, string defaultValue)
        {
            return element.GetAttribute(attributeName) ?? defaultValue;
        }

        public static void SelectByText(this IWebElement selectElement, string text)
        {
            var select = new OpenQA.Selenium.Support.UI.SelectElement(selectElement);
            select.SelectByText(text);
        }

        public static void SelectByValue(this IWebElement selectElement, string value)
        {
            var select = new OpenQA.Selenium.Support.UI.SelectElement(selectElement);
            select.SelectByValue(value);
        }

        public static void SelectByIndex(this IWebElement selectElement, int index)
        {
            var select = new OpenQA.Selenium.Support.UI.SelectElement(selectElement);
            select.SelectByIndex(index);
        }
    }
}
