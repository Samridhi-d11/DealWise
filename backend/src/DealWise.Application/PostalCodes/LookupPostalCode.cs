using System.Text.RegularExpressions;
using FluentValidation;
using FluentValidation.Results;

namespace DealWise.Application.PostalCodes;

public sealed partial class LookupPostalCode(IPostalCodeProvider provider)
{
    [GeneratedRegex(@"^[1-9][0-9]{5}\z")]
    private static partial Regex ValidPin();

    public Task<PostalCodeResult?> ExecuteAsync(string pin, CancellationToken token)
    {
        if (!ValidPin().IsMatch(pin))
            throw new ValidationException([new ValidationFailure("postalCode", "Enter a valid six-digit PIN code.")]);
        return provider.LookupAsync(pin, token);
    }
}
