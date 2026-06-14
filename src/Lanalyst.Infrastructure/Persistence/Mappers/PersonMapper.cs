using Lanalyst.Application.DTOs;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Infrastructure.Persistence.Mappers
{
	public static class PersonMapper
	{
		public static Person ToEntity(
			this PersonDto dto
		) => new()
		{
			CreatedAt = dto.CreatedAt,
			Email = dto.Email,
			FullName = dto.FullName,
			Id = dto.Id,
			TaxId = dto.TaxId
		};
	}
}