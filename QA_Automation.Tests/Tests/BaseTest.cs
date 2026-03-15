using Allure.Commons;
using Allure.NUnit;
using NUnit.Framework;
using QA_Automation.Core.Configuration;
using QA_Automation.Core.Drivers;
using QA_Automation.Core.Utilities;

namespace QA_Automation.Tests.Tests
{
    [AllureNUnit]
    public abstract class BaseTest
    {
        private readonly DriverFactory _driverFactory = new();

        protected AllureLifecycle Allure => AllureLifecycle.Instance;

        static BaseTest()
        {
            Environment.SetEnvironmentVariable("ALLURE_RESULTS_DIRECTORY", ConfigManager.Settings.AllureResultsFolder);
        }

        [SetUp]
        public void Setup()
        {
            Logger.Instance.Information("Starting test {TestName}", TestContext.CurrentContext.Test.Name);

            var driver = _driverFactory.CreateDriver();
            DriverContext.SetDriver(driver);

            driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(ConfigManager.Settings.ImplicitWaitSeconds);
            driver.Navigate().GoToUrl(ConfigManager.Settings.BaseUrl);
        }

        [TearDown]
        public void TearDown()
        {
            try
            {
                if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
                {
                    var screenshotPath = ScreenshotHelper.CaptureAndSave();
                    Logger.Instance.Error("Test failed. Screenshot saved to {Path}", screenshotPath);
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.Warning("Could not capture failure screenshot: {Message}", ex.Message);
            }

            Logger.Instance.Information("Finished test {TestName} with status {Status}", TestContext.CurrentContext.Test.Name, TestContext.CurrentContext.Result.Outcome.Status);
            DriverContext.Quit();
        }
    }
}
