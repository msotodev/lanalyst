using Lanalyst.Application.DTOs;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Infrastructure.Persistence.Mappers
{
	public static class FinancialAccountMapper
	{
		public static FinancialAccount ToEntity(
			this FinancialAccountDto dto
		) => new()
		{
			AccountIdentifier = dto.AccountIdentifier,
			Clabe = dto.Clabe,
			CreatedAt = dto.CreatedAt,
			Currency = dto.Currency,
			Id = dto.Id,
			InstitutionId = dto.InstitutionId,
			IsActive = dto.IsActive,
			PersonId = dto.PersonId,
			Type = dto.Type
		};
	}
}