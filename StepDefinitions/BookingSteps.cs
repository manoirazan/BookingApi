using BookingAPI.Models;
using BookingAPI.Support;
using Microsoft.Playwright;
using System.Text.Json;

namespace BookingAPI.StepDefinitions
{
    [Binding]
    public class BookingSteps
    {
        private IAPIResponse _response;
        private ApiClient Client = Hooks.AuthenticatedClient;
        private Booking? bookingDetails; 

        [When("I execute the GetbookingIds api without any parameter")]
        public async Task WhenIExecuteTheGetbookingIdsApiWithoutAnyParameter()
        {            
            _response = await Client.GetAsync("booking");
        }

        [When("I get booking id '(.*)' using the GetBooking api")]
        public async Task WhenIGetBookingIdUsingTheGetBookingApi(int bookingId)
        {
            _response = await Client.GetAsync($"booking/{bookingId}");
            var result = await _response.TextAsync();
            bookingDetails = JsonSerializer.Deserialize<Booking>(result, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
        }

        [Then("I get a list of all booking ids from the db without filters")]
        public async Task ThenIGetAListOfAllBookingIdsFromTheDbWithoutFilters()
        {
            var bookingIds = await _response.JsonAsync<List<BookingIdResponse>>();

            bookingIds.Should().NotBeNull();
            bookingIds.Should().NotBeEmpty();
            bookingIds.Should().OnlyContain(b => b.bookingid > 0);
        }

        [Then("I get the booking details for the booking id '(.*)'")]
        public async Task ThenIGetTheBookingDetailsForTheBookingId(int bookingId)
        {
            // Get booking from response
            var bookingDetails =  _response.TextAsync();
            bookingDetails.Id.Should().Be(bookingId, $"the booking id in the response should match the requested booking id {bookingId}");
            bookingDetails.Result.Should().NotBeNull();
        }

        [When("I execute the GetbookingIds api with the following parameters:")]
        public async Task WhenIExecuteTheGetbookingIdsApiWithTheFollowingParameters(Table table)
        {
            // Get the first row from the table
            var row = table.Rows[0];

            // Build query parameters dictionary from all available columns
            var queryParams = new Dictionary<string, string>();

            foreach (var header in table.Header)
            {
                if (row.ContainsKey(header) && !string.IsNullOrWhiteSpace(row[header]))
                {
                    queryParams[header] = row[header];
                }
            }

            _response = await Client.GetAsync("booking", queryParams);
        }

        [When("Create a new booking using the CreateBooking endpoint with the following data:")]
        public void WhenCreateANewBookingUsingTheCreateBookingEndpointWithTheFollowingData(Table table)
        {
            // Convert table to dictionary - access by column name
            var data = new Dictionary<string, string>();
            foreach (var row in table.Rows)
            {
                data[row["Key"]] = row["Value"];
            }

            var payload = new
            {
                firstname = data["firstname"],
                lastname = data["lastname"],
                totalprice = int.Parse(data["totalprice"]),
                depositpaid = bool.Parse(data["depositpaid"]),
                bookingdates = new
                {
                    checkin = data["bookingdates.checkin"],
                    checkout = data["bookingdates.checkout"]
                },
                additionalneeds = data.ContainsKey("additionalneeds") ? data["additionalneeds"] : null
            };

            _response = Client.PostAsync("/booking", payload).Result;
        }

        [Then("then a new booking is created")]
        public async Task ThenThenANewBookingIsCreated()
        {
            _response.Status.Should().Be(200, "the CreateBooking endpoint should return 200 OK");
            var responseJson = _response.JsonAsync().Result;
            responseJson.Should().NotBeNull("the response should contain a valid JSON body");
            responseJson.Value.TryGetProperty("bookingid", out var bookingIdElement).Should().BeTrue("the response should contain a bookingid property");
        }

        [Then("the new booking exists in the db")]
        public async Task ThenTheNewBookingExistsInTheDb(Table table)
        {
            var responseJson = await _response.JsonAsync();
            var newBookingId = responseJson.Value.GetProperty("bookingid").GetInt32();
            var bookingFromDb = await Client.GetAsync($"booking/{newBookingId}");

            var result = await bookingFromDb.TextAsync();
            var booking = JsonSerializer.Deserialize<Booking>(result, new JsonSerializerOptions { });

            foreach (var row in table.Rows)
            {
                var fieldName = row[0];
                var expectedValue = row[1];
                
                var property = booking?.GetType().GetProperty(fieldName);
                var actualValue = property?.GetValue(booking)?.ToString();
                
                actualValue.Should().Be(expectedValue);
            }
        }


        [Then("I get a list of booking id based on the search criteria")]
        public async Task ThenIGetAListOfBookingIdBasedOnTheSearchCriteria()
        {
            var bookingIds = await _response.JsonAsync<List<BookingIdResponse>>();

            bookingIds.Should().NotBeNull();
            bookingIds.Should().NotBeEmpty();
            bookingIds.Should().OnlyContain(b => b.bookingid > 0);
        }


        public class BookingIdResponse
        {
            public int bookingid { get; set; }
        }

    }
}