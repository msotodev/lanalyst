namespace Lanalyst.Mobile.Interfaces
{
	public interface INavigationService
	{
		string CurrentRoute { get; }

		Task BackAsync(
			IDictionary<string, object>? parameters = null
		);

		Task NavigateToAsync(
			string route, IDictionary<string, object>? parameters = null, bool isRootPage = false
		);
	}
}