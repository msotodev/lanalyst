using Lanalyst.Application.Interfaces.Providers;

namespace Lanalyst.Mobile.Providers
{
	internal class ResourceFileProvider : IResourceFileProvider
	{
		public Task<Stream> OpenAsync(
			string path
		) => FileSystem.OpenAppPackageFileAsync(path);
	}
}