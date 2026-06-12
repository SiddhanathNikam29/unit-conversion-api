using Xunit;
using FluentAssertions;
using unit_conversion_api.Services;
using unit_conversion_api.Models;

namespace unit_conversion_api.Tests.Services;

public class ConversionServiceTests
{
    private readonly ConversionService _service;
    private readonly UnitRepository _repository;

    public ConversionServiceTests()
    {
        _repository = new UnitRepository();
        _service = new ConversionService(_repository);
    }

    [Fact]
    public void Convert_Length_MetersToFeet_ReturnsCorrectValue()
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
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(32.8084, 0.0001);
        result.OriginalValue.Should().Be(10);
        result.FromUnit.Should().Be("meter");
        result.ToUnit.Should().Be("foot");
        result.Category.Should().Be("length");
        result.Timestamp.Should().NotBe(default);
    }

    [Fact]
    public void Convert_Length_KilometersToMiles_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "kilometer",
            ToUnit = "mile",
            Value = 100
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(62.1371, 0.0001);
    }

    [Fact]
    public void Convert_Length_InchesToCentimeters_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "inch",
            ToUnit = "centimeter",
            Value = 12
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(30.48, 0.0001);
    }

    [Fact]
    public void Convert_Temperature_CelsiusToFahrenheit_ReturnsCorrectValue()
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
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(212, 0.0001);
    }

    [Fact]
    public void Convert_Temperature_FahrenheitToCelsius_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "temperature",
            FromUnit = "fahrenheit",
            ToUnit = "celsius",
            Value = 32
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(0, 0.0001);
    }

    [Fact]
    public void Convert_Temperature_CelsiusToKelvin_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "temperature",
            FromUnit = "celsius",
            ToUnit = "kelvin",
            Value = 0
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(273.15, 0.0001);
    }

    [Fact]
    public void Convert_Temperature_KelvinToCelsius_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "temperature",
            FromUnit = "kelvin",
            ToUnit = "celsius",
            Value = 273.15
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(0, 0.0001);
    }

    [Fact]
    public void Convert_Temperature_FahrenheitToKelvin_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "temperature",
            FromUnit = "fahrenheit",
            ToUnit = "kelvin",
            Value = 32
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(273.15, 0.0001);
    }

    [Fact]
    public void Convert_Weight_KilogramsToPounds_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "weight",
            FromUnit = "kilogram",
            ToUnit = "pound",
            Value = 10
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(22.0462, 0.0001);
    }

    [Fact]
    public void Convert_Weight_PoundsToKilograms_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "weight",
            FromUnit = "pound",
            ToUnit = "kilogram",
            Value = 220.462
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(100, 0.001);
    }

    [Fact]
    public void Convert_Weight_GramsToOunces_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "weight",
            FromUnit = "gram",
            ToUnit = "ounce",
            Value = 100
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(3.5274, 0.0001);
    }

    [Fact]
    public void Convert_Area_SquareMetersToSquareFeet_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "area",
            FromUnit = "square_meter",
            ToUnit = "square_foot",
            Value = 100
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(1076.391, 0.001);
    }

    [Fact]
    public void Convert_Area_AcresToHectares_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "area",
            FromUnit = "acre",
            ToUnit = "hectare",
            Value = 100
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(40.4686, 0.0001);
    }

    [Fact]
    public void Convert_Volume_LitersToGallons_ReturnsCorrectValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "volume",
            FromUnit = "liter",
            ToUnit = "gallon_us",
            Value = 100
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(26.4172, 0.0001);
    }

    [Fact]
    public void Convert_ZeroValue_ReturnsZero()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 0
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().Be(0);
    }

    [Fact]
    public void Convert_NegativeValue_ReturnsNegativeValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "temperature",
            FromUnit = "celsius",
            ToUnit = "fahrenheit",
            Value = -40
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().Be(-40); // -40°C = -40°F
    }

    [Fact]
    public void Convert_SameUnit_ReturnsSameValue()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "meter",
            Value = 42.5
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().Be(42.5);
    }

    [Fact]
    public void Convert_InvalidCategory_ThrowsArgumentException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "invalid_category",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = 10
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Convert(request));
        exception.Message.Should().Contain("Category 'invalid_category' not supported");
    }

    [Fact]
    public void Convert_InvalidFromUnit_ThrowsArgumentException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "invalid_unit",
            ToUnit = "foot",
            Value = 10
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Convert(request));
        exception.Message.Should().Contain("Unit 'invalid_unit' not found");
    }

    [Fact]
    public void Convert_InvalidToUnit_ThrowsArgumentException()
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "invalid_unit",
            Value = 10
        };

        // Act & Assert
        var exception = Assert.Throws<ArgumentException>(() => _service.Convert(request));
        exception.Message.Should().Contain("Unit 'invalid_unit' not found");
    }

    [Fact]
    public void GetCategories_ReturnsAllCategories()
    {
        // Act
        var categories = _service.GetCategories();

        // Assert
        categories.Should().Contain(new[] { "length", "temperature", "weight", "area", "volume" });
        categories.Should().HaveCount(5);
    }

    [Fact]
    public void GetUnitsForCategory_ValidCategory_ReturnsUnits()
    {
        // Act
        var units = _service.GetUnitsForCategory("length");

        // Assert
        units.Should().Contain(new[] { "meter", "kilometer", "mile", "foot", "inch" });
        units.Should().HaveCount(8);
    }

    [Fact]
    public void GetUnitsForCategory_InvalidCategory_ReturnsEmpty()
    {
        // Act
        var units = _service.GetUnitsForCategory("invalid_category");

        // Assert
        units.Should().BeEmpty();
    }

    [Fact]
    public void IsValidConversion_ValidConversion_ReturnsTrue()
    {
        // Act
        var isValid = _service.IsValidConversion("length", "meter", "foot");

        // Assert
        isValid.Should().BeTrue();
    }

    [Fact]
    public void IsValidConversion_InvalidCategory_ReturnsFalse()
    {
        // Act
        var isValid = _service.IsValidConversion("invalid", "meter", "foot");

        // Assert
        isValid.Should().BeFalse();
    }

    [Fact]
    public void IsValidConversion_InvalidUnits_ReturnsFalse()
    {
        // Act
        var isValid = _service.IsValidConversion("length", "invalid", "foot");

        // Assert
        isValid.Should().BeFalse();
    }

    [Theory]
    [InlineData(1, 3.28084)]      // 1 meter = 3.28084 feet
    [InlineData(5, 16.4042)]      // 5 meters = 16.4042 feet
    [InlineData(10, 32.8084)]     // 10 meters = 32.8084 feet
    [InlineData(100, 328.084)]    // 100 meters = 328.084 feet
    public void Convert_MultipleMeterToFeetValues_ReturnsCorrectValues(double meters, double expectedFeet)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "length",
            FromUnit = "meter",
            ToUnit = "foot",
            Value = meters
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(expectedFeet, 0.0001);
    }

    [Theory]
    [InlineData(0, 32)]           // 0°C = 32°F
    [InlineData(100, 212)]        // 100°C = 212°F
    [InlineData(-40, -40)]        // -40°C = -40°F
    [InlineData(37, 98.6)]        // 37°C = 98.6°F
    public void Convert_MultipleCelsiusToFahrenheitValues_ReturnsCorrectValues(double celsius, double expectedFahrenheit)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "temperature",
            FromUnit = "celsius",
            ToUnit = "fahrenheit",
            Value = celsius
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(expectedFahrenheit, 0.0001);
    }

    [Theory]
    [InlineData(1, 2.20462)]      // 1 kg = 2.20462 lbs
    [InlineData(5, 11.0231)]      // 5 kg = 11.0231 lbs
    [InlineData(10, 22.0462)]     // 10 kg = 22.0462 lbs
    [InlineData(100, 220.462)]    // 100 kg = 220.462 lbs
    public void Convert_MultipleKgToLbsValues_ReturnsCorrectValues(double kg, double expectedLbs)
    {
        // Arrange
        var request = new ConversionRequest
        {
            Category = "weight",
            FromUnit = "kilogram",
            ToUnit = "pound",
            Value = kg
        };

        // Act
        var result = _service.Convert(request);

        // Assert
        result.ConvertedValue.Should().BeApproximately(expectedLbs, 0.001);
    }
}
