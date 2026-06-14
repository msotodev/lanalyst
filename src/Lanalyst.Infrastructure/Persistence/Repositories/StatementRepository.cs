using EssentialLayer.SQLite.Interfaces;
using EssentialLayers.Helpers.Result;
using Lanalyst.Application.Abstractions.Repositories;
using Lanalyst.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using static Lanalyst.Infrastructure.Constant.DefaultConstant;

namespace Lanalyst.Infrastructure.Persistence.Repositories
{
	internal class StatementRepository(
		[FromKeyedServices(DB_CLIENT)] IAsyncDatabaseService db
	) : IStatementRepository
	{
		public async Task<Response> AddAsync(Statement entity)
		{
			ResultHelper<Statement> result = await db.NewAsync(entity);

			return result.Ok ? Response.Success() : Response.Fail(result.Message);
		}
	}
}