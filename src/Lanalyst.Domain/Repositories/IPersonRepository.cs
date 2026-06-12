using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Domain.Repositories
{
	public interface IPersonRepository
	{
		Task<Response> AddAsync(Person entity);
	}
}