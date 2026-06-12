Here's the improved `README.md` file, incorporating the new content while maintaining the existing structure and information:

# Unit Conversion API

A comprehensive ASP.NET Core Web API for converting between various units of measurement across multiple categories including length, temperature, weight, area, and volume.

## Table of Contents

- [Features](#features)
- [Technologies](#technologies)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Setup & Installation](#setup--installation)
- [Running the Application](#running-the-application)
- [API Endpoints](#api-endpoints)
- [End-to-End Flow](#end-to-end-flow)
- [Testing](#testing)
- [Conversion Categories](#conversion-categories)
- [Error Handling](#error-handling)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License](#license)
- [Support](#support)

## Features

- ? Convert between 50+ unit types across 5+ categories
- ? Comprehensive unit validation
- ? RESTful API design
- ? Interactive Swagger/OpenAPI documentation
- ? Detailed logging and error handling
- ? Full test coverage with unit and integration tests
- ? Type-safe models with validation

## Technologies

- **Framework**: ASP.NET Core 8.0
- **Language**: C# 12.0
- **Testing**: xUnit, FluentAssertions, WebApplicationFactory
- **Documentation**: Swagger/OpenAPI
- **IDE**: Visual Studio 2022

## Project Structure

unit-conversion-api/
??? Controllers/
?   ??? ConversionController.cs       # API endpoint definitions
??? Models/
?   ??? ConversionRequest.cs          # Input model with validation
?   ??? ConversionResponse.cs         # Output model
?   ??? ConversionCategory.cs         # Category definition
?   ??? Unit.cs                       # Unit definition with conversion factors
??? Services/
?   ??? ConversionService.cs          # Core conversion logic
?   ??? UnitRepository.cs             # Unit and category data store
?   ??? IConversionService.cs         # Service interface
??? Program.cs                        # Application configuration
??? appsettings.json                  # Configuration settings
??? unit_conversion_api.Tests/        # Test projects
    ??? Controller/
    ?   ??? ConversionControllerTests.cs
    ??? Integration/
        ??? ConversionIntegrationTests.cs

## Prerequisites

- **Visual Studio 2022** (or later) with ASP.NET and web development workload
- **.NET 8.0 SDK** or later
- **Git** (optional, for cloning the repository)

## Setup & Installation

### 1. Clone or Open the Project

# If cloning from repository
git clone <repository-url>
cd unit-conversion-api

# Or open the solution in Visual Studio
# File > Open > Select solution file

### 2. Restore NuGet Packages

**Using Visual Studio:**
- Right-click on the solution in **Solution Explorer**
- Select **Restore NuGet Packages**

**Using Command Line:**
dotnet restore

### 3. Verify Project Structure

Ensure all projects are loaded in Solution Explorer:
- `unit-conversion-api` (main API project)
- `unit_conversion_api.Tests` (test projects)

## Running the Application

### Option 1: Using Visual Studio

1. **Build the Solution**
   - Press `Ctrl + Shift + B` or go to **Build > Build Solution**
   - Verify all projects compile without errors

2. **Start the Application**
   - Select `unit-conversion-api` as the startup project (right-click > **Set as Startup Project**)
   - Press `F5` to run with debugging or `Ctrl + F5` to run without debugging

3. **Access the API**
   - The API starts at `https://localhost:5001` (HTTPS) or `http://localhost:5000` (HTTP)
   - Swagger UI is available at `https://localhost:5001/swagger`

### Option 2: Using Command Line

# Navigate to project directory
cd unit-conversion-api

# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run

# Application will start at https://localhost:5001

### Option 3: Using Visual Studio Code

# Install C# extension if not already installed
# Open the project folder
code .

# Build
Ctrl + Shift + B

# Run in terminal
cd unit-conversion-api
dotnet run

## API Endpoints

### 1. Convert Units

**POST** `/api/conversion/convert`

Converts a value from one unit to another.

**Request Body:**
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "value": 10
}

**Response (200 OK):**
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "originalValue": 10,
  "convertedValue": 32.8084,
  "formula": "foot = meter × 3.28084",
  "timestamp": "2026-06-12T10:30:45.123Z"
}

### 2. Get All Categories

**GET** `/api/conversion/categories`

Returns all available conversion categories.

**Response (200 OK):**
{
  "categories": [
    "length",
    "temperature",
    "weight",
    "area",
    "volume"
  ]
}

### 3. Get Units for Category

**GET** `/api/conversion/units/{category}`

Returns all available units within a specific category.

**Example:** `GET /api/conversion/units/length`

**Response (200 OK):**
{
  "category": "length",
  "units": [
    "meter",
    "kilometer",
    "centimeter",
    "millimeter",
    "mile",
    "foot",
    "inch",
    "yard"
  ]
}

### 4. Validate Conversion

**GET** `/api/conversion/validate`

Validates whether a conversion between two units is possible.

**Query Parameters:**
- `category`: The conversion category
- `fromUnit`: Source unit
- `toUnit`: Target unit

**Example:** `GET /api/conversion/validate?category=length&fromUnit=meter&toUnit=foot`

**Response (200 OK):**
{
  "category": "length",
  "fromUnit": "meter",
  "toUnit": "foot",
  "isValid": true,
  "message": "Conversion is valid"
}

## End-to-End Flow

### User Request Flow

1. User sends HTTP request to API endpoint
   ??? POST /api/conversion/convert
       ??? ConversionController.Convert()

2. Controller validates the request
   ??? Checks ModelState validity
   ??? Validates required fields

3. Service processes the conversion
   ??? ConversionService.Convert()
   ??? UnitRepository retrieves conversion data
   ??? Validates category and units exist
   ??? Performs mathematical conversion

4. Conversion logic execution
   ??? PerformConversion() calculates result
   ??? Handles special cases (e.g., temperature)
   ??? Rounds to appropriate precision

5. Response is built and returned
   ??? ConversionResponse object created
   ??? 200 OK status with conversion details
   ??? Includes formula for transparency

6. Logging occurs at each step
   ??? Information logged on success
   ??? Warnings logged on validation failures
   ??? Errors logged on exceptions

### Example Workflow: Converting 100 Celsius to Fahrenheit

Input:
{
  "category": "temperature",
  "fromUnit": "celsius",
  "toUnit": "fahrenheit",
  "value": 100
}
        ?
[Validation]
? Category "temperature" exists
? Unit "celsius" in temperature category
? Unit "fahrenheit" in temperature category
        ?
[Conversion]
1. Convert Celsius to Kelvin (base unit):
   K = (°C + 273.15) × 1.0 = 373.15 K

2. Convert Kelvin to Fahrenheit:
   °F = (373.15 / 1.0) - 459.67 = 212 °F
        ?
Output:
{
  "category": "temperature",
  "fromUnit": "celsius",
  "toUnit": "fahrenheit",
  "originalValue": 100,
  "convertedValue": 212,
  "formula": "Convert celsius to fahrenheit using temperature conversion formula",
  "timestamp": "2026-06-12T10:30:45.123Z"
}

## Testing

### Running Unit Tests

**Using Visual Studio:**
1. Open **Test Explorer** (`Ctrl + E, T`)
2. Click **Run All Tests** or run specific tests
3. View results in the Test Explorer window

**Using Command Line:**
# Run all tests
dotnet test

# Run tests with verbose output
dotnet test --verbosity normal

# Run specific test project
dotnet test unit_conversion_api.Tests

# Run tests with coverage (requires coverlet)
dotnet test /p:CollectCoverage=true

### Test Categories

**Controller Tests** (`ConversionControllerTests.cs`)
- Input validation tests
- Error handling verification
- Status code validation

**Integration Tests** (`ConversionIntegrationTests.cs`)
- End-to-end API workflows
- Multi-scenario conversions
- All HTTP endpoints
- Success and failure cases

### Sample Test Cases

[Fact]
public async Task ConvertEndpoint_ValidLengthConversion_ReturnsSuccess()
{
    // Tests: 10 meters = 32.8084 feet
}

[Theory]
[InlineData("length", "meter", "foot", 5, 16.4042)]
[InlineData("temperature", "celsius", "fahrenheit", 0, 32)]
[InlineData("weight", "kilogram", "pound", 10, 22.0462)]
public async Task ConvertEndpoint_MultipleScenarios_ReturnsCorrectValues(...)
{
    // Tests multiple conversion scenarios
}

## Conversion Categories

### Supported Categories and Units

#### Length
- meter, kilometer, centimeter, millimeter
- mile, foot, inch, yard

#### Temperature
- celsius, fahrenheit, kelvin

#### Weight
- kilogram, gram, milligram
- pound, ounce, ton (metric)

#### Area
- square_meter, square_kilometer
- square_mile, square_foot, square_inch

#### Volume
- liter, milliliter, cubic_meter
- gallon_us, gallon_imperial, pint, quart

## Error Handling

### Response Codes

| Status Code | Scenario |
|-------------|----------|
| **200 OK** | Conversion successful |
| **400 Bad Request** | Invalid category, units, or validation failure |
| **404 Not Found** | Category not found when retrieving units |
| **500 Internal Server Error** | Unexpected server error |

### Error Response Examples

**Invalid Category:**
{
  "error": "Category 'invalid' not supported"
}

**Invalid Unit:**
{
  "error": "Unit 'invalid' not found in category 'length'"
}

**Missing Required Field:**
{
  "Category": ["The Category field is required."],
  "FromUnit": ["The FromUnit field is required."]
}

## Troubleshooting

### Port Already in Use
If port 5001 is already in use:
dotnet run --urls "https://localhost:5002"

### NuGet Package Restore Fails
dotnet nuget locals all --clear
dotnet restore

### Build Errors
1. Ensure .NET 8 SDK is installed: `dotnet --version`
2. Check Visual Studio workloads: **Tools > Get Tools and Features**
3. Clean and rebuild: `Ctrl + Alt + Delete` in Visual Studio or `dotnet clean && dotnet build`

### Tests Fail to Run
- Ensure main project builds successfully first
- Check **Test > Test Settings > Use Lightweight Test Discovery**
- Rebuild the entire solution

## Contributing

When contributing to this project:
1. Ensure all tests pass before submitting
2. Add tests for new features
3. Follow existing code style and conventions
4. Keep models validation rules consistent
5. Update this README if adding new endpoints or categories

## License

[Add your license information here]

## Support

For issues or questions, please open an issue on the repository or contact the development team.

---

**Last Updated:** June 12, 2026  
**Framework Version:** .NET 8.0  
**C# Version:** 12.0

This version of the README.md file maintains the original structure while integrating the new content seamlessly, ensuring clarity and coherence throughout the document.