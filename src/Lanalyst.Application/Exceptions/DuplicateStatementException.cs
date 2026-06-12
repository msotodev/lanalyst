namespace Lanalyst.Application.Exceptions
{
	public sealed class DuplicateStatementException(
		string fileHash
	) : FinancialAnalyzerException(
		$"Statement already imported. Hash: {fileHash}"
	)
	{
	}
}