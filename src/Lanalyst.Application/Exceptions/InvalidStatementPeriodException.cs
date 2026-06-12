namespace Lanalyst.Application.Exceptions
{
	public sealed class InvalidStatementPeriodException(
		DateOnly start,
		DateOnly end
	) : FinancialAnalyzerException(
		$"Invalid statement period [{start} - {end}]."
	)
	{
	}
}