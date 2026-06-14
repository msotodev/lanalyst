namespace Lanalyst.Application.Results
{
	public sealed class ImportStatementResult
	{
		public bool Success { get; init; }

		public Guid? StatementId { get; init; }

		public string? ErrorCode { get; init; }

		public string? ErrorMessage { get; init; }
	}
}