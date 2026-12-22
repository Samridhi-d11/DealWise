namespace DealWise.Application.PostalCodes;

public interface IPostalCodeProvider
{
    Task<PostalCodeResult?> LookupAsync(string pin, CancellationToken token);
}
