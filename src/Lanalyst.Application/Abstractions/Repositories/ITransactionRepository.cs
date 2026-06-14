using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Application.Abstractions.Repositories
{
	public interface ITransactionRepository
	{
		Task<Response> AddAsync(Transaction entity);

		Task<Response> BulkAsync(IReadOnlyList<Transaction> entities);
	}
}
