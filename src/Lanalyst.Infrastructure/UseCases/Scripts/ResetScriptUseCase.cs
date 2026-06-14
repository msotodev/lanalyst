using EssentialLayer.SQLite.Interfaces;
using EssentialLayers.Helpers.Extension;
using EssentialLayers.Helpers.Result;
using Lanalyst.Application.Interfaces.UseCases;
using Microsoft.Extensions.DependencyInjection;
using static Lanalyst.Infrastructure.Constant.DefaultConstant;

namespace Lanalyst.Infrastructure.UseCases.Scripts
{
	public class ResetScriptUseCase(
		[FromKeyedServices(DB_CLIENT)] IAsyncDatabaseService localDb,
		IReadTextFileUseCase readTextFile
	) : IResetScriptUseCase
	{
		public async Task<Response> ExecuteAsync()
		{
			try
			{
				string stringScript = await readTextFile.ExecuteAsync($"EntitiesScript.sql");
				string[] scripts = stringScript.Split(';', StringSplitOptions.RemoveEmptyEntries);
				Response response = Response.Success();

				foreach (string script in scripts)
				{
					response = await localDb.ExecuteAsync(script);

					if (response.Ok.False()) return response;
				}

				return response;
			}
			catch (Exception e)
			{
				return Response.Fail(e.Message);
			}
		}
	}
}