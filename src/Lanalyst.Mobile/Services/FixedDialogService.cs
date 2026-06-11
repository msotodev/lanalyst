using Lanalyst.Application.Localization.Interfaces;
using Lanalyst.Mobile.Interfaces;
using Microsoft.Extensions.Logging;
using static Lanalyst.Application.Localization.Constants.LocalizationButtonConstant;
using static Lanalyst.Application.Localization.Constants.LocalizationLabelConstant;
using static Lanalyst.Mobile.Types.DialogTypes;
using BaseApp = Microsoft.Maui.Controls.Application;

namespace Lanalyst.Mobile.Services
{
	public class FixedDialogService(
		ILogger<FixedDialogService> logger,
		ILocalizationService localization
	) : IFixedDialogService
	{
		private static Page MainPage => GetCurrentPage();

		public Task<bool> ConfirmAsync(
			string message,
			string? title = null,
			CancellationToken? cancelToken = null
		)
		{
			title ??= localization.GetString(CONFIRMATION_LABEL);

			return DisplayAlertAsync(message, title);
		}

		public Task<bool> ConfirmByKeyAsync(
			string messageKey,
			string? titleKey = null,
			string? dynamicParameterKey = null,
			CancellationToken? cancelToken = null
		)
		{
			string message = localization.GetString(messageKey, dynamicParameterKey);
			string title = localization.GetString(titleKey ?? CONFIRMATION_LABEL);

			return ConfirmAsync(message, title);
		}

		public Task<bool> ErrorAsync(
			string message, string? title = null
		)
		{
			title ??= localization.GetString(ERROR_LABEL);

			return DisplayAlertAsync(message, title);
		}

		public Task<bool> InfoAsync(
			string message, string? title = null
		)
		{
			title ??= localization.GetString(INFO_LABEL);

			return DisplayAlertAsync(message, title);
		}

		public Task<string> PromptAsync(
			string message,
			string title,
			string? placeholder = null,
			string? initialValue = null,
			int maxLength = 45,
			KeyboardType keyboard = KeyboardType.Default
		) => DisplayPromptAsync(
			message, title, placeholder, initialValue, maxLength, keyboard
		);

		public Task<bool> WarningAsync(
			string message,
			string? title = null
		)
		{
			title ??= localization.GetString(WARNING_LABEL);

			return DisplayAlertAsync(message, title);
		}

		public Task<bool> ErrorByKeyAsync(string key)
		{
			string message = localization.GetString(key);
			string title = localization.GetString(ERROR_LABEL);

			return ErrorAsync(message, title);
		}

		public Task<bool> InfoByKeyAsync(
			string key,
			string? dynamicParameterKey = null
		)
		{
			string message = localization.GetString(key, dynamicParameterKey);
			string title = localization.GetString(INFO_LABEL);

			return InfoAsync(message, title);
		}

		public Task<string> PromptByKeyAsync(
			string messageKey,
			string titleKey,
			string? placeholder = null,
			string? initialValue = null,
			int maxLength = 45,
			KeyboardType keyboard = KeyboardType.Default
		)
		{
			string message = localization.GetString(messageKey);
			string title = localization.GetString(titleKey);

			placeholder ??= string.Empty;
			initialValue ??= string.Empty;

			return PromptAsync(message, title, placeholder, initialValue, maxLength, keyboard);
		}

		public Task<bool> WarningByKeyAsync(
			string messageKey, string? titleKey = null
		)
		{
			string message = localization.GetString(messageKey);
			string title = localization.GetString(titleKey ?? WARNING_LABEL);

			return WarningAsync(message, title);
		}

		private Task<bool> DisplayAlertAsync(
			string message, string title
		)
		{
			try
			{
				string accept = localization.GetString(OK_BUTTON);
				string cancel = localization.GetString(CANCEL_BUTTON);

				return MainPage.DisplayAlertAsync(title, message, accept, cancel);
			}
			catch (Exception e)
			{
				logger.LogError(e, "Error => {Message}", e.Message);

				return Task.FromResult(false);
			}
		}

		private Task<string> DisplayPromptAsync(
			string? message = null,
			string? title = null,
			string? placeholder = null,
			string? initialValue = null,
			int maxLength = 45,
			KeyboardType keyboard = KeyboardType.Default
		)
		{
			try
			{
				string accept = localization.GetString(OK_BUTTON);
				string cancel = localization.GetString(CANCEL_BUTTON);

				placeholder ??= string.Empty;
				initialValue ??= string.Empty;

				return MainPage.DisplayPromptAsync(
					title, message, accept, cancel,
					placeholder, maxLength, GetKeyboard(keyboard), initialValue
				);
			}
			catch (Exception e)
			{
				logger.LogError(
					e, "Error => {Message}", e.Message
				);

				return Task.FromResult(string.Empty);
			}
		}

		private static Page GetCurrentPage()
		{
			BaseApp? current = BaseApp.Current;

			Shell? shell = current?.Windows[0].Page as Shell;

			return shell is not null ? shell!.CurrentPage : current?.Windows[0].Page!;
		}

		private static Keyboard GetKeyboard(KeyboardType type) => type switch
		{
			KeyboardType.Chat => Keyboard.Chat,
			KeyboardType.Default => Keyboard.Default,
			KeyboardType.Email => Keyboard.Email,
			KeyboardType.Numeric => Keyboard.Numeric,
			KeyboardType.Plain => Keyboard.Plain,
			KeyboardType.Telephone => Keyboard.Telephone,
			KeyboardType.Text => Keyboard.Text,
			KeyboardType.Url => Keyboard.Url,
			_ => Keyboard.Default
		};
	}
}