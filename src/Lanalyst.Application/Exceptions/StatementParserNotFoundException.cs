namespace Lanalyst.Application.Exceptions
{
	public sealed class StatementParserNotFoundException(
		string institution
	) : FinancialAnalyzerException(
		$"No parser registered for institution '{institution}'."
	)
	{
	}
}