using EssentialLayers.Helpers.Result;

namespace Lanalyst.Application.Interfaces.UseCases
{
	public interface IResetScript
	{
		Task<Response> ExecuteAsync();
	}
}