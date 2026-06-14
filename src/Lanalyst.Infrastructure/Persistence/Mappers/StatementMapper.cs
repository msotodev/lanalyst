using Lanalyst.Application.DTOs;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Infrastructure.Persistence.Mappers
{
	public static class StatementMapper
	{
		public static Statement ToEntity(
			this StatementDto dto
		)
		{
			return new Statement
			{
				ClosingBalance = dto.ClosingBalance,
				FileHash = dto.FileHash,
				FinancialAccountId = dto.FinancialAccountId,
				Id = dto.Id,
				ImportedAt = dto.ImportedAt,
				OpeningBalance = dto.OpeningBalance,
				OriginalFileName = dto.OriginalFileName,
				PeriodEnd = dto.PeriodEnd,
				PeriodStart = dto.PeriodStart,
				Type = dto.Type
			};
		}
	}
}