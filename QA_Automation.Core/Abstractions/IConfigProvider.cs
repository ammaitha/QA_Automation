namespace QA_Automation.Core.Abstractions
{
    /// <summary>
    /// Contract for configuration providers. Implement to support custom
    /// config sources (vault, database, remote config service).
    /// </summary>
    public interface IConfigProvider
    {
        T GetSection<T>(string sectionName) where T : new();
        string? GetValue(string key);
    }
}
