namespace QA_Automation.Core.Configuration
{
    public class TestSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string AppUrl { get; set; } = string.Empty;
        public string Browser { get; set; } = "chrome";
        public bool Headless { get; set; }
        public int ImplicitWaitSeconds { get; set; } = 5;
        public int ExplicitWaitSeconds { get; set; } = 10;
        public string Environment { get; set; } = "local";
        public string AllureResultsFolder { get; set; } = "allure-results";
    }
}
