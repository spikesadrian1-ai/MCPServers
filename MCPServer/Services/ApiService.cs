public class ApiService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _baseUrl;
    public ApiService(
        IHttpClientFactory httpClientFactory
        , string baseUrl
        // , workspace
        // , projectId
        // , apiKey
    )
    {
        _httpClientFactory = httpClientFactory;
        _baseUrl = baseUrl;
    }
}