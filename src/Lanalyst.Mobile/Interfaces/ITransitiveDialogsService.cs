namespace HandHeld.Mobile.Interfaces
{
	public interface ITransitiveDialogsService
	{
		Task ErrorAsync(string message);

		Task ErrorByKeyAsync(string key);

		Task InfoAsync(string message);

		Task InfoByKeyAsync(string key);

		Task WarningAsync(string message);

		Task WarningByKeyAsync(string key);
	}
}