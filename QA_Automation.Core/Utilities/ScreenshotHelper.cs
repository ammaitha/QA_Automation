using OpenQA.Selenium;
using QA_Automation.Core.Drivers;
using QA_Automation.Core.Extensions;

namespace QA_Automation.Core.Utilities
{
    /// <summary>
    /// Utility for capturing and saving screenshots during test execution.
    /// </summary>
    public static class ScreenshotHelper
    {
        private static readonly string DefaultScreenshotDirectory =
            Path.Combine(AppContext.BaseDirectory, "screenshots");

        public static byte[] Capture()
        {
            return DriverContext.Current.TakeScreenshot();
        }

        public static string CaptureAndSave(string? fileName = null)
        {
            fileName ??= $"screenshot_{DateTime.Now:yyyyMMdd_HHmmss_fff}.png";
            var filePath = Path.Combine(DefaultScreenshotDirectory, fileName);

            Directory.CreateDirectory(DefaultScreenshotDirectory);
            DriverContext.Current.SaveScreenshot(filePath);

            return filePath;
        }

        public static string CaptureAndSave(string directory, string fileName)
        {
            Directory.CreateDirectory(directory);
            var filePath = Path.Combine(directory, fileName);

            DriverContext.Current.SaveScreenshot(filePath);
            return filePath;
        }
    }
}
