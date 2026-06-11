namespace Lanalyst.Application.Interfaces.Providers
{
	public interface IResourceFileProvider
	{
		Task<Stream> OpenAsync(string path);
	}
}