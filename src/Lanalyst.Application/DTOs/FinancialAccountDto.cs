using static Lanalyst.Domain.Enums.AccountTypes;

namespace Lanalyst.Application.DTOs
{
	public class FinancialAccountDto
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