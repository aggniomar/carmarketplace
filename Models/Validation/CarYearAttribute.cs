using System.ComponentModel.DataAnnotations;

namespace CarMarketplace.Models.Validation;

/// <summary>
/// Restricts a model year to the range 1990 .. (current year + 1),
/// so the upper bound moves forward automatically every year.
/// </summary>
public class CarYearAttribute : RangeAttribute
{
    public const int MinYear = 1990;

    public static int MaxYear => DateTime.Now.Year + 1;

    public CarYearAttribute() : base(MinYear, MaxYear)
    {
        ErrorMessage = "The {0} field must be between {1} and {2}.";
    }
}
