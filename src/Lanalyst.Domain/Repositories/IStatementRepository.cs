using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Domain.Repositories
{
	public interface IStatementRepository
	{
		Task<Response> AddAsync(Statement entity);
	}
}