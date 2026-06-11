using CommunityToolkit.Maui.Alerts;
using CommunityToolkit.Maui.Core;
using HandHeld.Mobile.Interfaces;
using Lanalyst.Application.Localization.Interfaces;
using Microsoft.Extensions.Logging;
using static Lanalyst.Application.Localization.Constants.LocalizationButtonConstant;
using BaseApp = Microsoft.Maui.Controls.Application;
using Font = Microsoft.Maui.Font;

namespace HandHeld.Mobile.Services
{
	public class TransitiveDialogsService(
		ILogger<TransitiveDialogsService> logger,
		ILocalizationService localizationService
	) : ITransitiveDialogsService
	{
		private readonly TimeSpan Duration = TimeSpan.FromSeconds(5);

		public async Task ErrorAsync(string message)
		{
			SnackbarOptions options = DefaultSnackbarOptions(
				Color.FromArgb("#FF5733"), Color.FromArgb("#FFFFFF")
			);

			await DisplaySnackbarAsync(message, options);
		}

		public async Task InfoAsync(string message)
		{
			SnackbarOptions options = DefaultSnackbarOptions(
				Color.FromArgb("#f0f8ff"), Color.FromArgb("#2f4f4f")
			);

			await DisplaySnackbarAsync(message, options);
		}

		public async Task WarningAsync(string message)
		{
			SnackbarOptions options = DefaultSnackbarOptions(
				Color.FromArgb("#ff8c00"), Color.FromArgb("#FFFFFF")
			);

			await DisplaySnackbarAsync(message, options);
		}

		public Task ErrorByKeyAsync(string key)
		{
			string message = localizationService.GetString(key);

			return ErrorAsync(message);
		}

		public Task InfoByKeyAsync(string key)
		{
			string message = localizationService.GetString(key);

			return InfoAsync(message);
		}

		public Task WarningByKeyAsync(string key)
		{
			string message = localizationService.GetString(key);

			return WarningAsync(message);
		}

		private async Task DisplaySnackbarAsync(
			string message, SnackbarOptions options
		)
		{
			try
			{
				Page? page = GetCurrentPage();

				string accept = localizationService.GetString(OK_BUTTON);

				if (page != null)
				{
					await page.DisplaySnackbar(
						message, actionButtonText: accept,
						duration: Duration,
						visualOptions: options
					);
				}
			}
			catch (Exception e)
			{
				logger.LogError(e, "Error => {Message}", e.Message);
			}
		}

		private static SnackbarOptions DefaultSnackbarOptions(
			Color backgroundColor, Color textColor
		)
		{
			return new SnackbarOptions()
			{
				BackgroundColor = backgroundColor,
				Font = Font.SystemFontOfSize(14),
				TextColor = textColor,
				CornerRadius = new CornerRadius(4)
			};
		}

		private static Page GetCurrentPage()
		{
			BaseApp? current = BaseApp.Current;

			Shell? shell = current?.Windows[0].Page as Shell;

			return shell is not null ? shell!.CurrentPage : current?.Windows[0].Page!;
		}
	}
}
