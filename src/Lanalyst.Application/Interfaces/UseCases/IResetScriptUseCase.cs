using EssentialLayers.Helpers.Result;

namespace Lanalyst.Application.Interfaces.UseCases
{
	public interface IResetScriptUseCase
	{
		Task<Response> ExecuteAsync();
	}
}