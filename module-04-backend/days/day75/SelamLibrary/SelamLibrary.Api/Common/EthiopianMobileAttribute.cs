using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace SelamLibrary.Api.Common;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed partial class EthiopianMobileAttribute : ValidationAttribute
{
    public EthiopianMobileAttribute()
    {
        ErrorMessage = "Phone must be a valid Ethiopian mobile number (09xxxxxxxx).";
    }

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is null) return ValidationResult.Success;
        if (value is string phone && EthiopianPhoneRegex().IsMatch(phone))
        {
            return ValidationResult.Success;
        }
        return new ValidationResult(ErrorMessage);
    }

    [GeneratedRegex(@"^09\d{8}$")]
    private static partial Regex EthiopianPhoneRegex();
}