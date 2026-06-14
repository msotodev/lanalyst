using Lanalyst.Application.DTOs;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Infrastructure.Persistence.Mappers
{
	public static class TransactionMapper
	{
		public static Transaction ToEntity(
			this TransactionDto dto
		) => new()
		{
			Amount = dto.Amount,
			Category = dto.Category,
			Counterparty = dto.Counterparty,
			Date = dto.Date,
			Description = dto.Description,
			Direction = dto.Direction,
			Id = dto.Id,
			ReferenceNumber = dto.ReferenceNumber,
			StatementId = dto.StatementId
		};
	}
}