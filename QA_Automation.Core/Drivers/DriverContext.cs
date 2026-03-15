using OpenQA.Selenium;

namespace QA_Automation.Core.Drivers
{
    public static class DriverContext
    {
        private static readonly AsyncLocal<IWebDriver?> _driver = new();

        public static IWebDriver Current
        {
            get => _driver.Value ?? throw new InvalidOperationException("WebDriver has not been initialized. Call DriverContext.SetDriver() before using it.");
            private set => _driver.Value = value;
        }

        public static void SetDriver(IWebDriver driver)
        {
            Current = driver;
        }

        public static void Quit()
        {
            try
            {
                _driver.Value?.Quit();
                _driver.Value?.Dispose();
            }
            catch
            {
                // Ignore errors on shutdown
            }
            finally
            {
                _driver.Value = null;
            }
        }
    }
}
