namespace Lanalyst.Application.Interfaces.UseCases
{
	public interface IReadTextFileUseCase
	{
		Task<string> ExecuteAsync(string path);
	}
}