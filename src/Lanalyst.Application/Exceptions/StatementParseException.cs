namespace Lanalyst.Application.Exceptions
{
	public sealed class StatementParseException(
		string institution,
		Exception innerException
	) : FinancialAnalyzerException(
		$"An error occurred while parsing statement from '{institution}'.",
		innerException
	)
	{
	}
}