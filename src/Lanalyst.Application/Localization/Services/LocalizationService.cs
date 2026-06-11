using EssentialLayers.Helpers.Models;
using Lanalyst.Application.Localization.Controls;
using Lanalyst.Application.Localization.Interfaces;

namespace HandHeld.Infrastructure.Localization
{
	public class LocalizationService : ILocalizationService
	{
		private const string CULTURE_SPANISH = "es-MX";

		private const string CULTURE_ENGLISH = "en-US";

		private readonly Dictionary<string, Dictionary<string, string>> _localizedStrings;

		private string _currentCulture = CULTURE_SPANISH;

		public string CurrentCulture => _currentCulture;

		public IList<OptionModel> SupportedCultures => [
			new OptionModel("English", CULTURE_ENGLISH),
			new OptionModel("Español", CULTURE_SPANISH)
		];

		public LocalizationService()
		{
			List<KeyValuePair<string, string>> cultureEnglish = [];

			cultureEnglish.AddRange([.. LocalizationButton.English]);
			cultureEnglish.AddRange([.. LocalizationError.English]);
			cultureEnglish.AddRange([.. LocalizationLabel.English]);
			cultureEnglish.AddRange([.. LocalizationMessage.English]);
			cultureEnglish.AddRange([.. LocalizationEntry.English]);
			cultureEnglish.AddRange([.. LocalizationPicker.English]);
			cultureEnglish.AddRange([.. LocalizationPage.English]);
			cultureEnglish.AddRange([.. LocalizationSwitch.English]);

			List<KeyValuePair<string, string>> cultureSpanish = [];

			cultureSpanish.AddRange([.. LocalizationButton.Spanish]);
			cultureSpanish.AddRange([.. LocalizationError.Spanish]);
			cultureSpanish.AddRange([.. LocalizationLabel.Spanish]);
			cultureSpanish.AddRange([.. LocalizationMessage.Spanish]);
			cultureSpanish.AddRange([.. LocalizationEntry.Spanish]);
			cultureSpanish.AddRange([.. LocalizationPicker.Spanish]);
			cultureSpanish.AddRange([.. LocalizationPage.Spanish]);
			cultureSpanish.AddRange([.. LocalizationSwitch.Spanish]);

			_localizedStrings = new Dictionary<string, Dictionary<string, string>>
			{
				[CULTURE_ENGLISH] = cultureEnglish.ToDictionary(c => c.Key, c => c.Value),
				[CULTURE_SPANISH] = cultureSpanish.ToDictionary(c => c.Key, c => c.Value)
			};
		}

		public string GetString(string key, string? dynamicParameterKey = null)
		{
			if (dynamicParameterKey == null) return GetString(key);

			string dynamicString = GetString(dynamicParameterKey);

			return GetString(key).Replace("dynamicParameterKey", dynamicString);
		}

		public void SetCulture(string cultureCode)
		{
			if (_localizedStrings.ContainsKey(cultureCode))
			{
				_currentCulture = cultureCode;
			}
		}

		private string GetString(string key)
		{
			if (_localizedStrings.TryGetValue(
				_currentCulture, out Dictionary<string, string>? cultureStrings) &&
				cultureStrings.TryGetValue(key, out string? localizedString)
			)
			{
				return localizedString;
			}

			// Fallback to English if key not found in current culture
			if (_currentCulture != CULTURE_ENGLISH &&
				_localizedStrings.TryGetValue(CULTURE_ENGLISH, out Dictionary<string, string>? englishStrings) &&
				englishStrings.TryGetValue(key, out string? englishString)
			)
			{
				return englishString;
			}

			return key; // Return key as fallback
		}

		private static string NormalizeCulture(string? culture)
		{
			if (string.IsNullOrWhiteSpace(culture))
				return CULTURE_SPANISH;

			if (culture.StartsWith("es", StringComparison.OrdinalIgnoreCase))
				return CULTURE_SPANISH;

			if (culture.StartsWith("en", StringComparison.OrdinalIgnoreCase))
				return CULTURE_ENGLISH;

			return CULTURE_SPANISH;
		}
	}
}