using Lanalyst.Application.Interfaces.Providers;
using Lanalyst.Mobile.Components.Pages;
using Lanalyst.Mobile.Providers;
using Lanalyst.Mobile.ViewModels;

namespace Lanalyst.Mobile
{
	internal static class DependencyInjection
	{
		public static IServiceCollection AddServices(
			this IServiceCollection services
		)
		{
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