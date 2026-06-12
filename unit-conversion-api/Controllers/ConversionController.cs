using Microsoft.AspNetCore.Mvc;
using unit_conversion_api.Interface;
using unit_conversion_api.Models;

namespace unit_conversion_api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class ConversionController : ControllerBase
{
    private readonly IConversionService _conversionService;
    private readonly ILogger<ConversionController> _logger;

    public ConversionController(IConversionService conversionService, ILogger<ConversionController> logger)
    {
        _conversionService = conversionService;
        _logger = logger;
    }

    /// <summary>
    /// Convert a value from one unit to another
    /// </summary>
    /// <param name="request">Conversion request containing category, units, and value</param>
    /// <returns>Conversion result</returns>
    [HttpPost("convert")]
    [ProducesResponseType(typeof(ConversionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult Convert([FromBody] ConversionRequest request)
    {
        try
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var result = _conversionService.Convert(request);
            _logger.LogInformation("Converted {Value} {FromUnit} to {ToUnit} in category {Category}",
                request.Value, request.FromUnit, request.ToUnit, request.Category);

            return Ok(result);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex.Message);
            return BadRequest(new { error = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error during conversion");
            return StatusCode(500, new { error = "An unexpected error occurred" });
        }
    }

    /// <summary>
    /// Get all available conversion categories
    /// </summary>
    [HttpGet("categories")]
    public IActionResult GetCategories()
    {
        var categories = _conversionService.GetCategories();
        return Ok(new { categories });
    }

    /// <summary>
    /// Get all available units for a specific category
    /// </summary>
    [HttpGet("units/{category}")]
    public IActionResult GetUnitsForCategory(string category)
    {
        var units = _conversionService.GetUnitsForCategory(category);

        if (!units.Any())
        {
            return NotFound(new { error = $"Category '{category}' not found" });
        }

        return Ok(new { category, units });
    }

    /// <summary>
    /// Validate if a conversion between two units is possible
    /// </summary>
    [HttpGet("validate")]
    public IActionResult ValidateConversion([FromQuery] string category, [FromQuery] string fromUnit, [FromQuery] string toUnit)
    {
        var isValid = _conversionService.IsValidConversion(category, fromUnit, toUnit);
        return Ok(new
        {
            category,
            fromUnit,
            toUnit,
            isValid,
            message = isValid ? "Conversion is valid" : "Invalid conversion"
        });
    }
}