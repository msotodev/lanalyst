using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Domain.Repositories
{
	public interface ITransactionRepository
	{
		Task<Response> AddAsync(Transaction entity);
	}
}
