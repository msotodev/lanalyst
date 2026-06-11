using static Lanalyst.Mobile.Types.DialogTypes;

namespace Lanalyst.Mobile.Interfaces
{
	public interface IFixedDialogService
	{
		Task<bool> ConfirmAsync(
			string message,
			string? title = null,
			CancellationToken? cancelToken = null
		);

		Task<bool> ConfirmByKeyAsync(
			string messageKey,
			string? titleKey = null,
			string? dynamicParameterKey = null,
			CancellationToken? cancelToken = null
		);

		Task<bool> ErrorAsync(
			string message,
			string? title = null
		);

		Task<bool> ErrorByKeyAsync(string key);

		Task<bool> InfoAsync(
			string message,
			string? title = null
		);

		Task<bool> InfoByKeyAsync(
			string key,
			string? dynamicParameterKey = null
		);

		Task<string> PromptAsync(
			string message,
			string title,
			string? placeholder = null,
			string? initialValue = null,
			int maxLength = 45,
			KeyboardType keyboard = KeyboardType.Default
		);

		Task<string> PromptByKeyAsync(
			string messageKey,
			string titleKey,
			string? placeholder = null,
			string? initialValue = null,
			int maxLength = 45,
			KeyboardType keyboard = KeyboardType.Default
		);

		Task<bool> WarningAsync(
			string message,
			string? title = null
		);

		Task<bool> WarningByKeyAsync(
			string messageKey,
			string? titleKey = null
		);
	}
}