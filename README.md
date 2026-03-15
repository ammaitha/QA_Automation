# QA Automation Framework (C# / Selenium)

An enterprise-grade, reusable Selenium WebDriver automation framework built in C#. Designed as a **shared core library** that any team across the organization can extend for their application-specific testing needs.

- **Test Framework:** NUnit
- **UI Automation:** Selenium WebDriver (Page Object Model)
- **API Automation:** HttpClient wrapper with full REST support
- **Data Handling:** JSON + Excel (EPPlus)
- **Reporting:** Pluggable — Allure, ExtentReports, or custom via `ITestReporter`
- **Logging:** Serilog (console + file with daily rolling)
- **Assertions:** FluentAssertions
- **DI Support:** Microsoft.Extensions.DependencyInjection
- **CI/CD:** GitHub Actions

## Architecture

```
QA_Automation.Core/          ← Shared NuGet-packageable core library
├── Abstractions/            ← Interfaces (IApiClient, IDriverFactory, IConfigProvider, ITestReporter)
├── Api/                     ← HTTP client with auth, retry, full CRUD
├── Configuration/           ← Environment-aware config (appsettings + env vars)
├── Data/                    ← JSON & Excel data readers
├── DependencyInjection/     ← ServiceCollection extensions for DI registration
├── Drivers/                 ← WebDriver factory, context (thread-safe), browser types
├── Extensions/              ← WebDriver & WebElement extension methods
├── Integration/             ← External tool integrations (Jira, etc.)
└── Utilities/               ← Logger, WaitHelper, RetryHelper, ScreenshotHelper

QA_Automation.Tests/         ← Application-specific test project (example consumer)
├── Pages/                   ← Page Objects (team-specific, NOT in Core)
├── Tests/                   ← Test classes
└── TestData/                ← Test data files
```

### Key Design Principles

- **Core has no application-specific code** — Pages, test data models, and business logic live in consuming test projects.
- **Interface-driven extensibility** — Override `IDriverFactory` for remote grids (BrowserStack, Sauce Labs), implement `IApiClient` for custom auth flows, plug in `ITestReporter` for any reporting tool.
- **Thread-safe parallel execution** — `DriverContext` uses `AsyncLocal<T>` for safe parallel test runs.
- **Environment-aware configuration** — Supports `appsettings.json`, `appsettings.{DOTNET_ENVIRONMENT}.json`, and environment variable overrides.

## Getting Started

1. **Restore packages**
   ```bash
   dotnet restore
   ```

2. **Run tests**
   ```bash
   dotnet test
   ```

3. **View Allure report**
   - Results are written to `allure-results/`.
   - Generate a report using the Allure CLI.

## Configuration

Test configuration is sourced from `appsettings.json` and can be overridden per environment:

- `appsettings.json` — default settings
- `appsettings.{DOTNET_ENVIRONMENT}.json` — environment overrides (e.g., `appsettings.Staging.json`)
- **Environment variables** — highest priority overrides

## Using Core in Another Project

1. Reference `QA_Automation.Core` (project or NuGet package).
2. Create your own `Pages/` folder with application-specific page objects.
3. Create a `BaseTest` class using `DriverFactory`, `DriverContext`, and `ConfigManager`.
4. Optionally register services via DI:

   ```csharp
   services.AddQAAutomationCore(apiBaseUrl: "https://api.example.com");
   ```

## Extending the Framework

| To do this | Implement / Extend |
|---|---|
| Custom browser config (remote grid, cloud) | `IDriverFactory` |
| Custom API auth or retry | `IApiClient` |
| Custom config source (vault, DB) | `IConfigProvider` |
| Custom reporting (ExtentReports, ReportPortal) | `ITestReporter` |
| Add page objects | Create `Pages/` in your test project |
| Add reusable utilities | Contribute to `QA_Automation.Core/Utilities` |

---

This framework is designed to be **modular, extensible, and organization-wide**.
