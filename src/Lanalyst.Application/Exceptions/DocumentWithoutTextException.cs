namespace Lanalyst.Application.Exceptions
{
	public sealed class DocumentWithoutTextException : FinancialAnalyzerException
	{
		public DocumentWithoutTextException() : base(
			"The document does not contain readable text."
		)
		{
		}
	}
}