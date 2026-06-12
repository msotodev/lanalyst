namespace Lanalyst.Application.Exceptions
{
	public sealed class TransactionExtractionException(
		string transactionText
	) : FinancialAnalyzerException(
		$"Unable to extract transaction from: {transactionText}"
	)
	{
	}
}