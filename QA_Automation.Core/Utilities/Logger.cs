using Serilog;

namespace QA_Automation.Core.Utilities
{
    public static class Logger
    {
        private static readonly Lazy<ILogger> _instance = new(() =>
        {
            var baseDir = AppContext.BaseDirectory;
            var logDir = Path.Combine(baseDir, "logs");
            Directory.CreateDirectory(logDir);
            var logFile = Path.Combine(logDir, "test.log");

            return new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File(logFile, rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7)
                .CreateLogger();
        });

        public static ILogger Instance => _instance.Value;
    }
}
