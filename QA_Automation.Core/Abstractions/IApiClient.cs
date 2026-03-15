namespace QA_Automation.Core.Abstractions
{
    /// <summary>
    /// Contract for HTTP API clients. Implement this interface to create
    /// custom API clients with organization-specific auth, retry, or logging.
    /// </summary>
    public interface IApiClient : IDisposable
    {
        Task<T?> GetAsync<T>(string endpoint);
        Task<T?> PostAsync<T>(string endpoint, object body);
        Task<T?> PutAsync<T>(string endpoint, object body);
        Task<T?> PatchAsync<T>(string endpoint, object body);
        Task<T?> DeleteAsync<T>(string endpoint);
        Task<HttpResponseMessage> SendAsync(HttpRequestMessage request);
        void SetBearerToken(string token);
        void SetBasicAuth(string username, string password);
        void SetDefaultHeader(string name, string value);
    }
}
