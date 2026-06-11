using EssentialLayers.Helpers.Extension;
using Lanalyst.Mobile.Interfaces;
using Microsoft.Extensions.Logging;

namespace HandHeld.Mobile.Services
{
	public class NavigationService(
		ILogger<NavigationService> logger
	) : INavigationService
	{
		public string CurrentRoute =>
			Shell.Current?.CurrentState?.Location?.ToString() ?? string.Empty;

		public Task BackAsync(
			IDictionary<string, object>? parameters = null
		)
		{
			if (Shell.Current is null) return Task.CompletedTask;

			parameters ??= new Dictionary<string, object>();

			logger.LogInformation(
				"Backing to back with params: {Params}", parameters.Serialize()
			);

			string state = "..";

			if (parameters != null) return Shell.Current.GoToAsync(state, true, parameters);

			return Shell.Current.GoToAsync(state, true);
		}

		public Task NavigateToAsync(
			string route, IDictionary<string, object>? parameters = null, bool isRootPage = false
		)
		{
			if (Shell.Current is null) return Task.CompletedTask;

			parameters ??= new Dictionary<string, object>();

			logger.LogInformation(
				"Navigating to: {Route} with params: {Params}", route, parameters.Serialize()
			);

			string state = isRootPage ? $"///{route}" : route;

			return Shell.Current.GoToAsync(state, true, parameters ?? new Dictionary<string, object>());
		}
	}
}