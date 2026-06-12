using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Domain.Repositories
{
	public interface IFinancialAccountRepository
	{
		Task<Response> AddAsync(FinancialAccount entity);
	}
}