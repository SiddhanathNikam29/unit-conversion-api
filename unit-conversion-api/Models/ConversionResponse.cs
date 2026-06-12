namespace unit_conversion_api.Models;

public class ConversionResponse
{
    public string Category { get; set; } = string.Empty;
    public string FromUnit { get; set; } = string.Empty;
    public string ToUnit { get; set; } = string.Empty;
    public double OriginalValue { get; set; }
    public double ConvertedValue { get; set; }
    public string Formula { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
}