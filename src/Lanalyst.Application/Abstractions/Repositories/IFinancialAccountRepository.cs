using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Application.Abstractions.Repositories
{
	public interface IFinancialAccountRepository
	{
		Task<Response> AddAsync(FinancialAccount entity);
	}
}