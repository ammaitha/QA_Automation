namespace QA_Automation.Core.Abstractions
{
    /// <summary>
    /// Contract for test reporting. Implement to integrate with Allure, ExtentReports,
    /// ReportPortal, or any custom reporting system.
    /// </summary>
    public interface ITestReporter
    {
        void StartTest(string testName, string? description = null);
        void EndTest(string testName, TestOutcome outcome, string? message = null);
        void LogStep(string stepDescription);
        void AttachScreenshot(string name, byte[] screenshot);
        void AttachData(string name, string content, string mimeType = "text/plain");
    }

    public enum TestOutcome
    {
        Passed,
        Failed,
        Skipped,
        Broken
    }
}
