namespace unit_conversion_api.Models;

public class Unit
{
    public string Name { get; set; } = string.Empty;
    public string Symbol { get; set; } = string.Empty;
    public double ToBaseFactor { get; set; }  // Factor to convert to base unit
    public double ToBaseOffset { get; set; }  // Offset for temperature conversions
    public bool UsesOffset => Math.Abs(ToBaseOffset) > 0;

    public Unit(string name, string symbol, double toBaseFactor, double toBaseOffset = 0)
    {
        Name = name;
        Symbol = symbol;
        ToBaseFactor = toBaseFactor;
        ToBaseOffset = toBaseOffset;
    }
}