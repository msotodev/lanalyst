using EssentialLayer.SQLite.Interfaces;
using EssentialLayers.Helpers.Result;
using Lanalyst.Application.Abstractions.Repositories;
using Lanalyst.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using static Lanalyst.Infrastructure.Constant.DefaultConstant;

namespace Lanalyst.Infrastructure.Persistence.Repositories
{
	internal class InstitutionRepository(
		[FromKeyedServices(DB_CLIENT)] IAsyncDatabaseService db
	) : IInstitutionRepository
	{
		public async Task<Response> AddAsync(Institution entity)
		{
			ResultHelper<Institution> result = await db.NewAsync(entity);

			return result.Ok ? Response.Success() : Response.Fail(result.Message);
		}
	}
}