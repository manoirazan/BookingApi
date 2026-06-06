# Booking API Test Automation

A comprehensive test automation framework for testing a Booking API using SpecFlow, NUnit, and Microsoft Playwright.

## 🚀 Features

- **BDD Testing** with SpecFlow (Gherkin syntax)
- **API Testing** using Microsoft Playwright
- **NUnit** test framework
- **FluentAssertions** for readable assertions
- **User Authentication** testing
- **CRUD Operations** for bookings
- **Database Verification** tests

## 📋 Prerequisites

- .NET 6.0 SDK or later
- Visual Studio 2022 or Visual Studio Code
- Git

## 🛠️ Technologies Used

- **SpecFlow** - BDD framework for .NET
- **NUnit** - Unit testing framework
- **Microsoft Playwright** - Browser and API automation
- **FluentAssertions** - Fluent assertion library
- **System.Text.Json** - JSON serialization/deserialization

## 📁 Project Structure

```
BookingAPI/
├── Features/
│   ├── Bookings.feature           # Gherkin feature files
│   └── Bookings.feature.cs        # Generated step bindings
├── StepDefinitions/
│   ├── BookingSteps.cs            # Booking-related step definitions
│   └── UserAuthenticationSteps.cs # Authentication step definitions
├── Models/
│   └── Booking.cs                 # Data models
├── Support/
│   ├── ApiClient.cs               # API client wrapper
│   └── Hooks.cs                   # SpecFlow hooks (setup/teardown)
└── BookingAPI.csproj              # Project file
```

## 🔧 Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/YOUR_USERNAME/BookingAPI.git
   cd BookingAPI
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Build the project**
   ```bash
   dotnet build
   ```

4. **Install Playwright browsers** (if not already installed)
   ```bash
   pwsh bin/Debug/net6.0/playwright.ps1 install
   ```

## ▶️ Running Tests

### Run all tests
```bash
dotnet test
```

### Run tests in Visual Studio
1. Open the solution in Visual Studio
2. Open **Test Explorer** (Test > Test Explorer)
3. Click **Run All** or select specific tests

### Run specific scenarios
```bash
dotnet test --filter "FullyQualifiedName~CreateANewBooking"
```

## 📝 Test Scenarios

### Authentication
- ✅ Authenticate with valid credentials
- ✅ Validate invalid username/password combinations

### Booking Operations
- ✅ Get all booking IDs without filters
- ✅ Get booking details by ID
- ✅ Search bookings with parameters (firstname, lastname, etc.)
- ✅ Create a new booking with valid data
- ✅ Verify new booking exists in the database

## 🔑 Configuration

Update the API base URL in `Support/Hooks.cs`:

```csharp
private const string BaseUrl = "https://restful-booker.herokuapp.com";
```

## 📊 Test Reports

SpecFlow generates Living Documentation. To view reports:

1. Install LivingDoc CLI (if not already installed)
2. Generate the report after test execution
3. Reports will be available in the `LivingDoc` output folder

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 🐛 Bug Fixes

### Recent Fixes
- **JSON Deserialization Issue**: Fixed async/await handling in `ThenTheNewBookingExistsInTheDb` step where `JsonElement` property access was causing `'N' is an invalid start of a value` exception.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 📧 Contact

For questions or support, please open an issue in the GitHub repository.

## 🙏 Acknowledgments

- [Restful-Booker API](https://restful-booker.herokuapp.com/) - Test API used in this project
- [SpecFlow](https://specflow.org/) - BDD framework
- [Microsoft Playwright](https://playwright.dev/dotnet/) - API automation tool
