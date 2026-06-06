using BookingAPI.Support;
using Microsoft.Playwright;

namespace BookingAPI.StepDefinitions
{
    [Binding]
    public class UserAuthenticationSteps
    {
        private IAPIResponse _response;
        public static string AuthToken { get; private set; }
        public static string Reason { get; private set; }
        private ApiClient Client = Hooks.AuthenticatedClient;

        [Given(@"I have an authorised user")]
        public async Task GivenIhaveAnAuthorisedUser()
        {
            await WhenIAuthenticateWithUsernameAndPassword("admin", "password123");
        }

        [When(@"I authenticate with username '(.*)' and password '(.*)'")]
        public async Task WhenIAuthenticateWithUsernameAndPassword(string username, string password)
        {
            var payload = new
            {
                username = username,
                password = password
            };

            _response = await Client.PostAsync("auth", payload);

            if (_response.Ok)
            {
                var json = await _response.JsonAsync();
                if (json.HasValue && json.Value.TryGetProperty("token", out var tokenElement))
                {
                    AuthToken = tokenElement.GetString();
                }
                if (json.HasValue && json.Value.TryGetProperty("reason", out var reasonElement))
                {
                    Reason = reasonElement.GetString();
                }
            }
        }

        [Then(@"I get a new authorisation token")]
        public void ThenIGetANewAuthorisationToken()
        {
            _response.Status.Should().Be(200);
            AuthToken.Should().NotBeNullOrEmpty();
        }

        [Then(@"a new authorisation token will not be generated")]
        public void ThenANewAuthorisationTokenWillNotBeGenerated()
        {
            _response.Status.Should().Be(200);
            Reason.Should().Be("Bad credentials");
        }

    }
}