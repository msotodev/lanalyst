using System.Collections.ObjectModel;
using static Lanalyst.Application.Localization.Constants.LocalizationPageConstant;

namespace Lanalyst.Application.Localization.Controls
{
	public static class LocalizationPage
	{
		public static readonly IReadOnlyDictionary<string, string> English = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[VEHICLE_DATA_PAGE] = "Vehicle Data",
				[DRIVER_DATA_PAGE] = "Driver Data",
				[VIOLATION_REASON_PAGE] = "Violation Reason",
				[VIOLATION_PLACE_PAGE] = "Violation Place",
				[VIOLATION_EVIDENCES_PAGE] = "Violation Evidences",
				[VIOLATION_SUMMARY_PAGE] = "Violation Summary",
				[VIOLATION_ACTIONS_PAGE] = "Violation Actions",
			}
		);

		public static readonly IReadOnlyDictionary<string, string> Spanish = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[VEHICLE_DATA_PAGE] = "Datos del Vehículo",
				[DRIVER_DATA_PAGE] = "Datos del Conductor",
				[VIOLATION_REASON_PAGE] = "Motivo de la Infracción",
				[VIOLATION_PLACE_PAGE] = "Lugar de la Infracción",
				[VIOLATION_EVIDENCES_PAGE] = "Evidencias de la Infracción",
				[VIOLATION_SUMMARY_PAGE] = "Resumen de la Infracción",
				[VIOLATION_ACTIONS_PAGE] = "Acciones de la Infracción",
			}
		);
	}
}