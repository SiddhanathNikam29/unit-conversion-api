using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using unit_conversion_api.Controllers;
using unit_conversion_api.Interface;
using unit_conversion_api.Models;
using Xunit;

namespace unit_conversion_api.Tests.Controllers;

public class ConversionControllerTests
{
    private readonly Mock<IConversionService> _mockService;
    private readonly Mock<ILogger<ConversionController>> _mockLogger;
    private readonly ConversionController _controller;

    public ConversionControllerTests()
    {
        _mockService = new Mock<IConversionService>();
        _mockLogger = new Mock<ILogger<ConversionController>>();
        _controller = new ConversionController(_mockService.Object, _mockLogger.Object);
    }

    [Fact]
    public void Convert_ValidRequest_ReturnsOkResult()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 10
        };

        var expectedResponse = new ConversionResponse
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "foot",
            OriginalValue = 10,
            ConvertedValue = 32.8084,
            Formula = "foot = meter × 3.28084",
            Timestamp = DateTime.UtcNow
        };

        _mockService.Setup(s => s.Convert(request)).Returns(expectedResponse);

        // Act
        var result = _controller.Convert(request);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult.StatusCode.Should().Be(200);

        var response = okResult.Value as ConversionResponse;
        response.Should().BeEquivalentTo(expectedResponse);
    }

    [Fact]
    public void Convert_InvalidModelState_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 10
        };

        _controller.ModelState.AddModelError("Value", "Value is required");

        // Act
        var result = _controller.Convert(request);

        // Assert
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult.StatusCode.Should().Be(400);
    }

    [Fact]
    public void Convert_ServiceThrowsArgumentException_ReturnsBadRequest()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "invalid",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 10
        };

        _mockService.Setup(s => s.Convert(request))
            .Throws(new ArgumentException("Category 'invalid' not supported"));

        // Act
        var result = _controller.Convert(request);

        // Assert
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult.Should().NotBeNull();
        badRequestResult.StatusCode.Should().Be(400);
    }

    [Fact]
    public void Convert_ServiceThrowsException_ReturnsInternalServerError()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 10
        };

        _mockService.Setup(s => s.Convert(request))
            .Throws(new Exception("Database connection failed"));

        // Act
        var result = _controller.Convert(request);

        // Assert
        var statusCodeResult = result as ObjectResult;
        statusCodeResult.Should().NotBeNull();
        statusCodeResult.StatusCode.Should().Be(500);
    }

    [Fact]
    public void GetCategories_ReturnsAllCategories()
    {
        // Arrange
        var categories = new[] { "length", "temperature", "weight" };
        _mockService.Setup(s => s.GetCategories()).Returns(categories);

        // Act
        var result = _controller.GetCategories();

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public void GetUnitsForCategory_ValidCategory_ReturnsUnits()
    {
        // Arrange
        var category = "length";
        var units = new[] { "meter", "kilometer", "mile" };
        _mockService.Setup(s => s.GetUnitsForCategory(category)).Returns(units);

        // Act
        var result = _controller.GetUnitsForCategory(category);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public void GetUnitsForCategory_InvalidCategory_ReturnsNotFound()
    {
        // Arrange
        var category = "invalid";
        _mockService.Setup(s => s.GetUnitsForCategory(category)).Returns(Enumerable.Empty<string>());

        // Act
        var result = _controller.GetUnitsForCategory(category);

        // Assert
        var notFoundResult = result as NotFoundObjectResult;
        notFoundResult.Should().NotBeNull();
        notFoundResult.StatusCode.Should().Be(404);
    }

    [Fact]
    public void ValidateConversion_ValidConversion_ReturnsTrue()
    {
        // Arrange
        var category = "length";
        var fromUnit = "meter";
        var toUnit = "foot";
        _mockService.Setup(s => s.IsValidConversion(category, fromUnit, toUnit)).Returns(true);

        // Act
        var result = _controller.ValidateConversion(category, fromUnit, toUnit);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult.StatusCode.Should().Be(200);
    }

    [Fact]
    public void ValidateConversion_InvalidConversion_ReturnsFalse()
    {
        // Arrange
        var category = "length";
        var fromUnit = "invalid";
        var toUnit = "foot";
        _mockService.Setup(s => s.IsValidConversion(category, fromUnit, toUnit)).Returns(false);

        // Act
        var result = _controller.ValidateConversion(category, fromUnit, toUnit);

        // Assert
        var okResult = result as OkObjectResult;
        okResult.Should().NotBeNull();
        okResult.StatusCode.Should().Be(200);
    }
}