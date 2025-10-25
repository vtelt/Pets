using RestSharp;
using PetStoreApiFramework.Config;

namespace PetStoreApiFramework.Clients
{
    public class ApiClient
    {
        protected readonly RestClient _client;

        public ApiClient()
        {
            _client = new RestClient(TestSettings.BaseUrl);
        }

        protected async Task<RestResponse> ExecuteAsync(RestRequest request)
        {
            return await _client.ExecuteAsync(request);
        }
    }
}
