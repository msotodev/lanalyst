using EssentialLayers.Helpers.Result;

namespace Lanalyst.Application.Interfaces.Parsers
{
	public interface IStatementParser
	{
		Task<Response> ExecuteAsync();
	}
}