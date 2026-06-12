using static Lanalyst.Domain.Enums.StatementTypes;

namespace Lanalyst.Application.DTOs
{
	public class StatementDto
	{
		public Guid Id { get; set; }

		public Guid FinancialAccountId { get; set; }

		public StatementType Type { get; set; }

		public DateOnly PeriodStart { get; set; }

		public DateOnly PeriodEnd { get; set; }

		public decimal OpeningBalance { get; set; }

		public decimal ClosingBalance { get; set; }

		public string OriginalFileName { get; set; } = string.Empty;

		public string FileHash { get; set; } = string.Empty;

		public DateTime ImportedAt { get; set; }
	}
}