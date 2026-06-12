using unit_conversion_api.Models;

namespace unit_conversion_api.Models;

public class ConversionCategory
{
    public string Name { get; set; } = string.Empty;
    public string BaseUnit { get; set; } = string.Empty;
    public Dictionary<string, Unit> Units { get; set; } = new();

    public ConversionCategory(string name, string baseUnit)
    {
        Name = name;
        BaseUnit = baseUnit;
        Units = new Dictionary<string, Unit>();
    }
}