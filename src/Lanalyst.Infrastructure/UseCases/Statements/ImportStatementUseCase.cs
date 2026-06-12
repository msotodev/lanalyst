using EssentialLayers.Helpers.Result;
using Lanalyst.Application.DTOs;
using Lanalyst.Application.Interfaces.UseCases.Statements;
using Lanalyst.Application.Mappings;
using Lanalyst.Domain.Repositories;

namespace Lanalyst.Infrastructure.UseCases.Statements
{
	internal class ImportStatementUseCase(
		IStatementRepository repository
	) : IImportStatement
	{
		public Task<Response> ExecuteAsync(
			StatementDto dto
		) => repository.AddAsync(dto.ToEntity());
	}
}