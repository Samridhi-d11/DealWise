using System.ComponentModel.DataAnnotations;

namespace DealWise.Application.Validation;

// Range with whole-number limits rounds the amount first, so 0.6 would pass as 1.
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public sealed class RupeesAttribute(int minimum, int maximum)
    : ValidationAttribute("Enter an amount in range, with at most 2 decimals.")
{
    public int Minimum { get; } = minimum;
    public int Maximum { get; } = maximum;

    public override bool IsValid(object? value) =>
        value is null || (value is decimal amount && amount >= Minimum && amount <= Maximum
            && decimal.Round(amount, 2) == amount);
}
