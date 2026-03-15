using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using QA_Automation.Core.Abstractions;
using QA_Automation.Core.Configuration;

namespace QA_Automation.Core.Drivers
{
    /// <summary>
    /// Creates WebDriver instances based on test configuration.
    /// Implements <see cref="IDriverFactory"/> so teams can override with
    /// remote grids, cloud providers, or custom browser configurations.
    /// </summary>
    public class DriverFactory : IDriverFactory
    {
        public IWebDriver CreateDriver()
        {
            var settings = ConfigManager.Settings;
            var browser = settings.Browser?.Trim().ToLowerInvariant() ?? "chrome";

            return browser switch
            {
                "firefox" => CreateFirefox(settings),
                "edge" => CreateEdge(settings),
                _ => CreateChrome(settings)
            };
        }

        public IWebDriver CreateDriver(DriverOptions options)
        {
            return options switch
            {
                ChromeOptions chromeOptions => new ChromeDriver(chromeOptions),
                FirefoxOptions firefoxOptions => new FirefoxDriver(firefoxOptions),
                EdgeOptions edgeOptions => new EdgeDriver(edgeOptions),
                _ => throw new NotSupportedException($"Driver options of type {options.GetType().Name} are not supported.")
            };
        }

        private static IWebDriver CreateChrome(TestSettings settings)
        {
            var options = new ChromeOptions();
            if (settings.Headless)
            {
                options.AddArgument("--headless=new");
            }

            options.AddArgument("--disable-gpu");
            options.AddArgument("--window-size=1920,1080");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            return new ChromeDriver(options);
        }

        private static IWebDriver CreateFirefox(TestSettings settings)
        {
            var options = new FirefoxOptions();
            if (settings.Headless)
            {
                options.AddArgument("-headless");
            }

            return new FirefoxDriver(options);
        }

        private static IWebDriver CreateEdge(TestSettings settings)
        {
            var options = new EdgeOptions();
            if (settings.Headless)
            {
                options.AddArgument("--headless=new");
            }

            return new EdgeDriver(options);
        }
    }
}
