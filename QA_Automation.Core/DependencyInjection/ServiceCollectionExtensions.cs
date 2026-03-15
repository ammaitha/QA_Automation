using Microsoft.Extensions.DependencyInjection;
using QA_Automation.Core.Abstractions;
using QA_Automation.Core.Api;
using QA_Automation.Core.Configuration;
using QA_Automation.Core.Drivers;

namespace QA_Automation.Core.DependencyInjection
{
    /// <summary>
    /// Extension methods for registering QA Automation Core services
    /// with the Microsoft DI container.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Registers all core QA Automation services with the DI container.
        /// </summary>
        public static IServiceCollection AddQAAutomationCore(this IServiceCollection services, string? apiBaseUrl = null)
        {
            services.AddSingleton<IConfigProvider>(ConfigManager.Instance);
            services.AddSingleton<IDriverFactory, DriverFactory>();

            if (!string.IsNullOrEmpty(apiBaseUrl))
            {
                services.AddScoped<IApiClient>(_ => new ApiClient(apiBaseUrl));
            }

            return services;
        }
    }
}
