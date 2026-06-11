using EssentialLayer.SQLite;
using Lanalyst.Application.Interfaces.Providers;
using Lanalyst.Mobile.Components.Pages;
using Lanalyst.Mobile.Providers;
using Lanalyst.Mobile.ViewModels;
using static Lanalyst.Infrastructure.Constant.DefaultConstant;

namespace Lanalyst.Mobile
{
	internal static class DependencyInjection
	{
		public static IServiceCollection AddServices(
			this IServiceCollection services
		)
		{
			services.AddSQLiteInstance(
				DB_CLIENT,
				databasePathFactory: provider =>
				{
					return Path.Combine(FileSystem.AppDataDirectory, $"{DB_CLIENT}.db3");
				}
			);

			// Providers
			services.AddTransient<IResourceFileProvider, ResourceFileProvider>();

			// App

			return services;
		}

		public static IServiceCollection AddPages(
			this IServiceCollection services
		)
		{
			services.AddTransient<AppShell>();
			services.AddTransient<MainPage>();

			return services;
		}

		public static IServiceCollection AddViewModels(
			this IServiceCollection services
		)
		{
			services.AddTransient<MainPageViewModel>();

			return services;
		}
	}
}