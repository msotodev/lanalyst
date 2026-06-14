using EssentialLayers.Helpers.Result;
using Lanalyst.Application.Commands;

namespace Lanalyst.Application.Interfaces.UseCases.Statements
{
	public interface IImportStatementUseCase
	{
		Task<Response> ExecuteAsync(
			ImportStatementCommand command
		);
	}
}