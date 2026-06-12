
using unit_conversion_api.Models;

namespace unit_conversion_api.Services;

public class UnitRepository
{
    public Dictionary<string, ConversionCategory> Categories { get; private set; }

    public UnitRepository()
    {
        Categories = new Dictionary<string, ConversionCategory>();
        InitializeCategories();
    }

    private void InitializeCategories()
    {
        // Length Category
        var length = new ConversionCategory("length", "meter");
        length.Units["meter"] = new Unit("meter", "m", 1.0);
        length.Units["kilometer"] = new Unit("kilometer", "km", 1000.0);
        length.Units["centimeter"] = new Unit("centimeter", "cm", 0.01);
        length.Units["millimeter"] = new Unit("millimeter", "mm", 0.001);
        length.Units["mile"] = new Unit("mile", "mi", 1609.344);
        length.Units["yard"] = new Unit("yard", "yd", 0.9144);
        length.Units["foot"] = new Unit("foot", "ft", 0.3048);
        length.Units["inch"] = new Unit("inch", "in", 0.0254);
        Categories["length"] = length;

        // Temperature Category (special handling with offsets)
        var temperature = new ConversionCategory("temperature", "celsius");
        temperature.Units["celsius"] = new Unit("celsius", "°C", 1.0, 0);
        temperature.Units["fahrenheit"] = new Unit("fahrenheit", "°F", 5.0 / 9.0, -32);
        temperature.Units["kelvin"] = new Unit("kelvin", "K", 1.0, -273.15);
        Categories["temperature"] = temperature;

        // Weight/Mass Category
        var weight = new ConversionCategory("weight", "kilogram");
        weight.Units["kilogram"] = new Unit("kilogram", "kg", 1.0);
        weight.Units["gram"] = new Unit("gram", "g", 0.001);
        weight.Units["milligram"] = new Unit("milligram", "mg", 0.000001);
        weight.Units["pound"] = new Unit("pound", "lb", 0.45359237);
        weight.Units["ounce"] = new Unit("ounce", "oz", 0.028349523125);
        weight.Units["ton"] = new Unit("ton", "t", 1000.0);
        weight.Units["stone"] = new Unit("stone", "st", 6.35029318);
        Categories["weight"] = weight;

        // Additional: Area
        var area = new ConversionCategory("area", "square_meter");
        area.Units["square_meter"] = new Unit("square_meter", "m²", 1.0);
        area.Units["square_kilometer"] = new Unit("square_kilometer", "km²", 1_000_000.0);
        area.Units["square_foot"] = new Unit("square_foot", "ft²", 0.09290304);
        area.Units["acre"] = new Unit("acre", "ac", 4046.8564224);
        area.Units["hectare"] = new Unit("hectare", "ha", 10000.0);
        Categories["area"] = area;

        // Additional: Volume
        var volume = new ConversionCategory("volume", "liter");
        volume.Units["liter"] = new Unit("liter", "L", 1.0);
        volume.Units["milliliter"] = new Unit("milliliter", "mL", 0.001);
        volume.Units["gallon_us"] = new Unit("gallon_us", "gal", 3.785411784);
        volume.Units["gallon_uk"] = new Unit("gallon_uk", "gal", 4.54609);
        volume.Units["cubic_meter"] = new Unit("cubic_meter", "m³", 1000.0);
        Categories["volume"] = volume;
    }
}