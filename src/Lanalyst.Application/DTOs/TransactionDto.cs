using static Lanalyst.Domain.Enums.TransactionTypes;

namespace Lanalyst.Application.DTOs
{
	public class TransactionDto
	{
		public Guid Id { get; set; }

		public Guid StatementId { get; set; }

		public DateTime Date { get; set; }

		public string Description { get; set; } = string.Empty;

		public decimal Amount { get; set; }

		public TransactionDirection Direction { get; set; }

		public TransactionCategory Category { get; set; }

		public string? Counterparty { get; set; }

		public string? ReferenceNumber { get; set; }
	}
}