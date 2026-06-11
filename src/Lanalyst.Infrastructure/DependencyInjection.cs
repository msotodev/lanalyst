using HandHeld.Infrastructure.Localization;
using Lanalyst.Application.Interfaces.UseCases;
using Lanalyst.Application.Localization.Interfaces;
using Lanalyst.Infrastructure.UseCases.Files;
using Lanalyst.Infrastructure.UseCases.Scripts;
using Microsoft.Extensions.DependencyInjection;

namespace Lanalyst.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructure(
			this IServiceCollection services
		)
		{
			// Uses Cases
			services.AddTransient<IResetScript, ResetScriptUseCase>();
			services.AddTransient<IReadTextFile, ReadTextFileUseCase>();

			// Services
			services.AddTransient<ILocalizationService, LocalizationService>();

			return services;
		}
	}
}