using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Application.Abstractions.Repositories
{
	public interface IStatementRepository
	{
		Task<Response> AddAsync(Statement entity);
	}
}