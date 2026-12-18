namespace StudyfiedBackendUnitTests.Helpers.ServiceInterfaces
{
    public class BaseServiceInterface
    {
        protected readonly HttpClient _httpClient;

        public BaseServiceInterface(HttpClient client)
        {
            _httpClient = client;
        }
    }
}
