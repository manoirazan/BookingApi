using Microsoft.Playwright;

namespace BookingAPI.Support
{
    [Binding]
    public class Hooks
    {
        private static IPlaywright _playwright;
        private static IAPIRequestContext _apiContext;
        public static ApiClient AuthenticatedClient { get; private set; }

        [BeforeTestRun]
        public static async Task BeforeTestRun()
        {
            _playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        }

        [BeforeScenario]
        public static async Task BeforeScenario()
        {
            // Create API request context with base URL
            _apiContext = await _playwright.APIRequest.NewContextAsync(new APIRequestNewContextOptions
            {
                BaseURL = "https://restful-booker.herokuapp.com/",
                IgnoreHTTPSErrors = true,
                ExtraHTTPHeaders = new Dictionary<string, string>
                {
                    { "Content-Type", "application/json" },
                    { "Accept", "application/json" }
                }
            });

            AuthenticatedClient = new ApiClient(_apiContext);

            var response = await _apiContext.GetAsync("/ping");

            response.Status.Should().Be(201, "the /ping endpoint should return 201 Created");
        }

        [AfterScenario]
        public static async Task AfterScenario()
        {
            if (_apiContext != null)
            {
                await _apiContext.DisposeAsync();
            }
        }

        [AfterTestRun]
        public static void AfterTestRun()
        {
            _playwright?.Dispose();
        }
    }
}
