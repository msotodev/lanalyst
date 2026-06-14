using EssentialLayers.Helpers.Result;
using Lanalyst.Domain.Entities;

namespace Lanalyst.Application.Abstractions.Repositories
{
	public interface IInstitutionRepository
	{
		Task<Response> AddAsync(Institution entity);
	}
}