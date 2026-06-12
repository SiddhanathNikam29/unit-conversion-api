
using unit_conversion_api.Interface;
using unit_conversion_api.Models;

namespace unit_conversion_api.Services
{
    public class ConversionService : IConversionService
    {
        private readonly UnitRepository _unitRepository;

        public ConversionService(UnitRepository unitRepository)
        {
            _unitRepository = unitRepository;
        }

        public ConversionResponse Convert(ConversionRequest request)
        {
            // Validate category exists
            if (!_unitRepository.Categories.ContainsKey(request.Category.ToLower()))
            {
                throw new ArgumentException($"Category '{request.Category}' not supported");
            }

            var category = _unitRepository.Categories[request.Category.ToLower()];

            // Validate units exist
            if (!category.Units.ContainsKey(request.FromUnit.ToLower()))
            {
                throw new ArgumentException($"Unit '{request.FromUnit}' not found in category '{request.Category}'");
            }

            if (!category.Units.ContainsKey(request.ToUnit.ToLower()))
            {
                throw new ArgumentException($"Unit '{request.ToUnit}' not found in category '{request.Category}'");
            }

            var fromUnit = category.Units[request.FromUnit.ToLower()];
            var toUnit = category.Units[request.ToUnit.ToLower()];

            // Perform conversion
            double convertedValue = PerformConversion(request.Value, fromUnit, toUnit);

            // Generate formula string for transparency
            string formula = GenerateFormula(request.FromUnit, request.ToUnit, fromUnit, toUnit);

            return new ConversionResponse
            {
                Category = category.Name,
                FromUnit = fromUnit.Name,
                ToUnit = toUnit.Name,
                OriginalValue = request.Value,
                ConvertedValue = convertedValue,
                Formula = formula,
                Timestamp = DateTime.UtcNow
            };
        }

        private double PerformConversion(double value, Unit fromUnit, Unit toUnit)
        {
            // Convert to base unit first
            double inBaseUnit;

            if (fromUnit.UsesOffset)
            {
                // For temperature: (value + offset) * factor
                inBaseUnit = (value + fromUnit.ToBaseOffset) * fromUnit.ToBaseFactor;
            }
            else
            {
                inBaseUnit = value * fromUnit.ToBaseFactor;
            }

            // Convert from base unit to target unit
            double result;

            if (toUnit.UsesOffset)
            {
                // For temperature: (value / factor) - offset
                result = (inBaseUnit / toUnit.ToBaseFactor) - toUnit.ToBaseOffset;
            }
            else
            {
                result = inBaseUnit / toUnit.ToBaseFactor;
            }

            return Math.Round(result, 10); // Round to reasonable precision
        }

        private string GenerateFormula(string fromUnitName, string toUnitName, Unit fromUnit, Unit toUnit)
        {
            if (fromUnit.UsesOffset || toUnit.UsesOffset)
            {
                return $"Convert {fromUnitName} to {toUnitName} using temperature conversion formula";
            }

            double factor = fromUnit.ToBaseFactor / toUnit.ToBaseFactor;
            return $"{toUnitName} = {fromUnitName} × {factor}";
        }

        public IEnumerable<string> GetCategories()
        {
            return _unitRepository.Categories.Keys;
        }

        public IEnumerable<string> GetUnitsForCategory(string category)
        {
            if (!_unitRepository.Categories.ContainsKey(category.ToLower()))
            {
                return Enumerable.Empty<string>();
            }

            return _unitRepository.Categories[category.ToLower()].Units.Keys;
        }

        public bool IsValidConversion(string category, string fromUnit, string toUnit)
        {
            if (!_unitRepository.Categories.ContainsKey(category.ToLower()))
            {
                return false;
            }

            var categoryObj = _unitRepository.Categories[category.ToLower()];

            return categoryObj.Units.ContainsKey(fromUnit.ToLower()) &&
                   categoryObj.Units.ContainsKey(toUnit.ToLower());
        }
    }
}
