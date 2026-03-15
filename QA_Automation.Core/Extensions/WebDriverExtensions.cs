using OpenQA.Selenium;

namespace QA_Automation.Core.Extensions
{
    /// <summary>
    /// Extension methods for <see cref="IWebDriver"/> providing common
    /// operations like screenshots, JavaScript execution, and navigation helpers.
    /// </summary>
    public static class WebDriverExtensions
    {
        public static byte[] TakeScreenshot(this IWebDriver driver)
        {
            var screenshot = ((ITakesScreenshot)driver).GetScreenshot();
            return screenshot.AsByteArray;
        }

        public static void SaveScreenshot(this IWebDriver driver, string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var screenshotBytes = driver.TakeScreenshot();
            File.WriteAllBytes(filePath, screenshotBytes);
        }

        public static T ExecuteJavaScript<T>(this IWebDriver driver, string script, params object[] args)
        {
            var jsExecutor = (IJavaScriptExecutor)driver;
            return (T)jsExecutor.ExecuteScript(script, args);
        }

        public static void ExecuteJavaScript(this IWebDriver driver, string script, params object[] args)
        {
            var jsExecutor = (IJavaScriptExecutor)driver;
            jsExecutor.ExecuteScript(script, args);
        }

        public static void ScrollToElement(this IWebDriver driver, IWebElement element)
        {
            driver.ExecuteJavaScript("arguments[0].scrollIntoView({behavior: 'smooth', block: 'center'});", element);
        }

        public static void ScrollToTop(this IWebDriver driver)
        {
            driver.ExecuteJavaScript("window.scrollTo(0, 0);");
        }

        public static void ScrollToBottom(this IWebDriver driver)
        {
            driver.ExecuteJavaScript("window.scrollTo(0, document.body.scrollHeight);");
        }

        public static void SwitchToFrame(this IWebDriver driver, By frameLocator)
        {
            var frame = driver.FindElement(frameLocator);
            driver.SwitchTo().Frame(frame);
        }

        public static void SwitchToDefaultContent(this IWebDriver driver)
        {
            driver.SwitchTo().DefaultContent();
        }

        public static void AcceptAlert(this IWebDriver driver)
        {
            driver.SwitchTo().Alert().Accept();
        }

        public static void DismissAlert(this IWebDriver driver)
        {
            driver.SwitchTo().Alert().Dismiss();
        }

        public static string GetAlertText(this IWebDriver driver)
        {
            return driver.SwitchTo().Alert().Text;
        }

        public static void SwitchToWindow(this IWebDriver driver, int windowIndex)
        {
            var handles = driver.WindowHandles;
            if (windowIndex >= 0 && windowIndex < handles.Count)
            {
                driver.SwitchTo().Window(handles[windowIndex]);
            }
            else
            {
                throw new ArgumentOutOfRangeException(nameof(windowIndex), $"Window index {windowIndex} is out of range. Available windows: {handles.Count}");
            }
        }

        public static void CloseCurrentAndSwitchTo(this IWebDriver driver, int windowIndex)
        {
            driver.Close();
            driver.SwitchToWindow(windowIndex);
        }
    }
}
