using Microsoft.Playwright;

namespace BookingAPI.Support
{
    public class ApiClient
    {
        private readonly IAPIRequestContext _api;

        public ApiClient(IAPIRequestContext api)
        {
            _api = api;
        }

        public async Task<IAPIResponse> GetAsync(string endpoint, Dictionary<string, string>? queryParams = null)
        {
            if (queryParams != null && queryParams.Any())
            {
                var queryString = string.Join("&", queryParams.Select(kvp => $"{kvp.Key}={Uri.EscapeDataString(kvp.Value)}"));
                endpoint = $"{endpoint}?{queryString}";
            }
            return await _api.GetAsync(endpoint);
        }

        public async Task<IAPIResponse> PostAsync(string endpoint, object body)
        {
            return await _api.PostAsync(endpoint, new APIRequestContextOptions
            {
                DataObject = body
            });
        }

        public async Task<IAPIResponse> PutAsync(string endpoint, object body)
        {
            return await _api.PutAsync(endpoint, new APIRequestContextOptions
            {
                DataObject = body
            });
        }

        public async Task<IAPIResponse> PatchAsync(string endpoint, object body)
        {
            return await _api.PatchAsync(endpoint, new APIRequestContextOptions
            {
                DataObject = body
            });
        }

        public async Task<IAPIResponse> DeleteAsync(string endpoint, object body)
        {
            return await _api.DeleteAsync(endpoint, new APIRequestContextOptions
            {
                DataObject = body
            });
        }
    }
}
