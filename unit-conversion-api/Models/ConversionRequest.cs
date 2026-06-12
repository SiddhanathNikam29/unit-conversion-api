using System.ComponentModel.DataAnnotations;

namespace unit_conversion_api.Models;

public class ConversionRequest
{
    [Required]
    public string Category { get; set; } = string.Empty;

    [Required]
    public string FromUnit { get; set; } = string.Empty;

    [Required]
    public string ToUnit { get; set; } = string.Empty;

    [Required]
    [Range(-1e9, 1e9, ErrorMessage = "Value must be within valid range")]
    public double Value { get; set; }
}