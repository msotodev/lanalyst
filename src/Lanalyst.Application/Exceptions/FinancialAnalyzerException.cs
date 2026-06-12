namespace Lanalyst.Application.Exceptions
{
	public abstract class FinancialAnalyzerException
		: Exception
	{
		protected FinancialAnalyzerException(
			string message
		) : base(message) { }

		protected FinancialAnalyzerException(
			string message,
			Exception innerException
		) : base(message, innerException) { }
	}
}