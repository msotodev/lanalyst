using EssentialLayers.Helpers.Result;
using Lanalyst.Application.DTOs;

namespace Lanalyst.Application.Interfaces.UseCases.Statements
{
	public interface IImportStatement
	{
		Task<Response> ExecuteAsync(
			StatementDto dto
		);
	}
}