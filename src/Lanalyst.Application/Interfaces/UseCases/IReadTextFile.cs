namespace Lanalyst.Application.Interfaces.UseCases
{
	public interface IReadTextFile
	{
		Task<string> ExecuteAsync(string path);
	}
}