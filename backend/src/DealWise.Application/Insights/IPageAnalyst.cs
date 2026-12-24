namespace DealWise.Application.Insights;

// Reads reviews and offers out of page text. Null means no usable answer.
public interface IPageAnalyst
{
    Task<PageClaims?> ReadAsync(string text, CancellationToken token);
}
