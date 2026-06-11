using EssentialLayers.Helpers.Models;

namespace Lanalyst.Application.Localization.Interfaces
{
	public interface ILocalizationService
	{
		string GetString(
			string key, string? dynamicParameterKey = null
		);

		void SetCulture(string cultureCode);

		string CurrentCulture { get; }

		IList<OptionModel> SupportedCultures { get; }
	}
}