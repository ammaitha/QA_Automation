using Microsoft.Extensions.Configuration;
using QA_Automation.Core.Abstractions;

namespace QA_Automation.Core.Configuration
{
    /// <summary>
    /// Centralized configuration manager. Loads settings from appsettings.json
    /// and environment variables. Implements <see cref="IConfigProvider"/>
    /// for teams that prefer dependency injection.
    /// </summary>
    public sealed class ConfigManager : IConfigProvider
    {
        private static readonly Lazy<ConfigManager> _instance = new(() => new ConfigManager());
        private readonly IConfigurationRoot _configuration;

        private ConfigManager()
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
                .AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT") ?? "Production"}.json", optional: true)
                .AddEnvironmentVariables();

            _configuration = builder.Build();
        }

        public static ConfigManager Instance => _instance.Value;

        public T GetSection<T>(string sectionName) where T : new()
            => _configuration.GetSection(sectionName).Get<T>() ?? new T();

        public string? GetValue(string key)
            => _configuration[key];

        public static TestSettings Settings => Instance.GetSection<TestSettings>("TestSettings");
    }
}
