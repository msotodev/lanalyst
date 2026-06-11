using static Lanalyst.Domain.Types.AccountTypes;

namespace Lanalyst.Domain.Entities
{
	public class FinancialAccount
	{
		public Guid Id { get; set; }

		public Guid PersonId { get; set; }

		public Guid InstitutionId { get; set; }

		public AccountType Type { get; set; }

		public string AccountIdentifier { get; set; } = string.Empty;

		public string? Clabe { get; set; }

		public string Currency { get; set; } = string.Empty;

		public bool IsActive { get; set; }

		public DateTime CreatedAt { get; set; }
	}
}