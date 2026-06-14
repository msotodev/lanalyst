using Lanalyst.Application.Interfaces.Providers;
using Lanalyst.Application.Interfaces.UseCases;

namespace Lanalyst.Infrastructure.UseCases.Files
{
	public class ReadTextFileUseCase(
		IResourceFileProvider provider	
	) : IReadTextFileUseCase
	{
		public Task<string> ExecuteAsync(string path)
		{
			Task<Stream> stream = provider.OpenAsync(path);

			using StreamReader reader = new(stream.Result);

			return reader.ReadToEndAsync();
		}
	}
}