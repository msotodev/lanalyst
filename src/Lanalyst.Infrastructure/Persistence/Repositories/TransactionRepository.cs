using EssentialLayer.SQLite.Interfaces;
using EssentialLayers.Helpers.Result;
using Lanalyst.Application.Abstractions.Repositories;
using Lanalyst.Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using static Lanalyst.Infrastructure.Constant.DefaultConstant;

namespace Lanalyst.Infrastructure.Persistence.Repositories
{
	internal class TransactionRepository(
		[FromKeyedServices(DB_CLIENT)] IAsyncDatabaseService db
	) : ITransactionRepository
	{
		public async Task<Response> AddAsync(Transaction entity)
		{
			ResultHelper<Transaction> result = await db.NewAsync(entity);

			return result.Ok ? Response.Success() : Response.Fail(result.Message);
		}

		public Task<Response> BulkAsync(
			IReadOnlyList<Transaction> entities
		) => db.BulkInsertAsync(entities);
	}
}