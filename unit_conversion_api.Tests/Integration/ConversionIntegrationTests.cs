using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using System.Net;
using System.Net.Http.Json;
using unit_conversion_api.Models;

namespace unit_conversion_api.Tests.Integration;

public class ConversionIntegrationTests : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public ConversionIntegrationTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = _factory.CreateClient();
    }

    public void Dispose()
    {
        _client?.Dispose();
    }

    [Fact]
    public async Task ConvertEndpoint_ValidLengthConversion_ReturnsSuccess()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 10
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().NotBeNull();
        result!.ConvertedValue.Should().BeApproximately(32.8084, 0.0001);
        result.Category.Should().Be("length");
        result.FromUnit.Should().Be("meter");
        result.ToUnit.Should().Be("foot");
        result.OriginalValue.Should().Be(10);
    }

    [Fact]
    public async Task ConvertEndpoint_ValidTemperatureConversion_ReturnsSuccess()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "temperature",
            FromUnit = "celsius",
            ToUnit = "fahrenheit",
            Value = 100
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().NotBeNull();
        result!.ConvertedValue.Should().BeApproximately(212, 0.0001);
        result.Category.Should().Be("temperature");
    }

    [Fact]
    public async Task ConvertEndpoint_InvalidCategory_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "invalid",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 10
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ConvertEndpoint_InvalidUnits_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "invalid",
            ToUnit = "foot",
            Value = 10
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ConvertEndpoint_MissingRequiredField_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = string.Empty,
            Value = 10
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task GetCategoriesEndpoint_ReturnsAllCategories()
    {
        // Act
        var response = await _client.GetAsync("/api/conversion/categories");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().Contain("length");
        content.Should().Contain("temperature");
        content.Should().Contain("weight");
    }

    [Fact]
    public async Task GetUnitsForCategoryEndpoint_ValidCategory_ReturnsUnits()
    {
        // Act
        var response = await _client.GetAsync("/api/conversion/units/length");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().Contain("meter");
        content.Should().Contain("kilometer");
        content.Should().Contain("mile");
        content.Should().Contain("foot");
    }

    [Fact]
    public async Task GetUnitsForCategoryEndpoint_InvalidCategory_ReturnsNotFound()
    {
        // Act
        var response = await _client.GetAsync("/api/conversion/units/invalid");

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task ValidateConversionEndpoint_ValidConversion_ReturnsTrue()
    {
        // Act
        var response = await _client.GetAsync("/api/conversion/validate?category=length&fromUnit=meter&toUnit=foot");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().Contain("\"isValid\":true");
    }

    [Fact]
    public async Task ValidateConversionEndpoint_InvalidUnits_ReturnsFalse()
    {
        // Act
        var response = await _client.GetAsync("/api/conversion/validate?category=length&fromUnit=invalid&toUnit=foot");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        content.Should().Contain("\"isValid\":false");
    }

    [Theory]
    [InlineData("length", "meter", "foot", 5, 16.4042)]
    [InlineData("temperature", "celsius", "fahrenheit", 0, 32)]
    [InlineData("weight", "kilogram", "pound", 10, 22.0462)]
    [InlineData("area", "square_meter", "square_foot", 10, 107.6391)]
    [InlineData("volume", "liter", "gallon_us", 10, 2.64172)]
    public async Task ConvertEndpoint_MultipleScenarios_ReturnsCorrectValues(
        string category, string fromUnit, string toUnit, double value, double expected)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = category,
            FromUnit = fromUnit,
            ToUnit = toUnit,
            Value = value
        };

        // Act
        var response = await _client.PostAsJsonAsync("/api/conversion/convert", request);
        var result = await response.Content.ReadFromJsonAsync<ConversionResponse>();

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        result.Should().NotBeNull();
        result!.ConvertedValue.Should().BeApproximately(expected, 0.001);
        result.Category.Should().Be(category);
        result.FromUnit.Should().Be(fromUnit);
        result.ToUnit.Should().Be(toUnit);
    }
}
