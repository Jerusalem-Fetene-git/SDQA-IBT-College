using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace AddisEats.Api.Validation;

public class EthiopianMobileAttribute : ValidationAttribute
{
    // Accepts 09xxxxxxxx, 07xxxxxxxx, +2519xxxxxxxx, +2517xxxxxxxx
    private static readonly Regex Pattern =
        new(@"^(?:\+251|0)(?:9|7)\d{8}$", RegexOptions.Compiled);

    protected override ValidationResult? IsValid(
        object? value,
        ValidationContext validationContext)
    {
        if (value is not string s || !Pattern.IsMatch(s))
        {
            return new ValidationResult(
                ErrorMessage ?? "Enter a valid Ethiopian mobile number (09, 07, or +251 format).");
        }

        return ValidationResult.Success;
    }
}