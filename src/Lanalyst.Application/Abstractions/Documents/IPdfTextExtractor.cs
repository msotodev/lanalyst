namespace Lanalyst.Application.Abstractions.Documents
{
	public interface IPdfTextExtractor
	{
		Task<string> ExtractAsync(
			Stream pdf, CancellationToken ct = default
		);
	}
}