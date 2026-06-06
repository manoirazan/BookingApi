Feature: Get User API

Scenario: Authenticate with valid credentials
    When I authenticate with username 'admin' and password 'password123'
    Then I get a new authorisation token

Scenario:Do not generate a new auth token if the user or password are invalid
     When I authenticate with username '<Username>' and password '<Password>'
    Then a new authorisation token will not be generated
    Examples:
    | Username | Password    |
    | admi     | password123 |
    | admin    | password124 |
    |          | password123 |
    | admin    |             |

Scenario: Get all the booking Ids without any filters
    Given I have an authorised user
    When I execute the GetbookingIds api without any parameter
    Then I get a list of all booking ids from the db without filters

#To investigate: Sometimes the respond body contains a different Id
Scenario: Get details of a booking by id
    Given I have an authorised user
    When I get booking id '2' using the GetBooking api
	Then I get the booking details for the booking id '2'


Scenario: Get a list of bookings by using the available parameters
    Given I have an authorised user
    When I execute the GetbookingIds api with the following parameters:
        |firstname|
        |<firstname>|
    Then I get a list of booking id based on the search criteria
    Examples:
    | firstname | 
    | Eric     |

#This test fails due to nested bookingdates.checkin and bookingdates.checkout, need to investigate
Scenario: Create a new booking using CreateBooking endpiont  with validate data
    Given I have an authorised user
	When Create a new booking using the CreateBooking endpoint with the following data:
    | Key                   | Value      |
    | firstname             | MTest      |
    | lastname              | NTest      |
    | totalprice            |        512 |
    | depositpaid           | True       |
    | bookingdates.checkin  | 2026-06-01 |
    | bookingdates.checkout | 2026-06-10 |
    | additionalneeds       | Breakfast  |
    Then then a new booking is created
    And the new booking exists in the db
    | Key                   | Value      |
    | firstname             | MTest      |
    | lastname              | NTest      |
    | totalprice            |        512 |
    | depositpaid           | True       |
    | bookingdates.checkin  | 2026-06-01 |
    | bookingdates.checkout | 2026-06-10 |
    | additionalneeds       | Breakfast  |


