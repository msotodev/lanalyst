using System.Collections.ObjectModel;
using static Lanalyst.Application.Localization.Constants.LocalizationSwitchConstant;

namespace Lanalyst.Application.Localization.Controls
{
	public static class LocalizationSwitch
	{
		public static readonly IReadOnlyDictionary<string, string> English = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[DRIVER_IS_OWNER_SWITCH] = "Driver is owner"
			}
		);

		public static readonly IReadOnlyDictionary<string, string> Spanish = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[DRIVER_IS_OWNER_SWITCH] = "El conductor es el propietario"
			}
		);
	}
}