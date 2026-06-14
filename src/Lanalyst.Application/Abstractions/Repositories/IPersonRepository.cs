using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Application.Abstractions.Repositories
{
	public interface IPersonRepository
	{
		Task<Response> AddAsync(Person entity);
	}
}