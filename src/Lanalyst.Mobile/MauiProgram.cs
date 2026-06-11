using CommunityToolkit.Maui;
using Lanalyst.Infrastructure;
using Microsoft.Extensions.Logging;

namespace Lanalyst.Mobile
{
	public static class MauiProgram
	{
		public static MauiApp CreateMauiApp()
		{
			MauiAppBuilder builder = MauiApp.CreateBuilder();

			builder.UseMauiApp<App>().UseMauiCommunityToolkit().ConfigureFonts(
				fonts =>
				{
					fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
					fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				}
			);

			builder.Services.AddServices();
			builder.Services.AddInfrastructure();
			builder.Services.AddViewModels();
			builder.Services.AddPages();

#if DEBUG
			builder.Logging.AddDebug();
#endif

			return builder.Build();
		}
	}
}
