using unit_conversion_api.Models;

namespace unit_conversion_api.Interface
{
    public interface IConversionService
    {
        ConversionResponse Convert(ConversionRequest request);
        IEnumerable<string> GetCategories();
        IEnumerable<string> GetUnitsForCategory(string category);
        bool IsValidConversion(string category, string fromUnit, string toUnit);
    }
}
