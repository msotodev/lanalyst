using System.Collections.ObjectModel;
using static Lanalyst.Application.Localization.Constants.LocalizationErrorConstant;

namespace Lanalyst.Application.Localization.Controls
{
	public static class LocalizationError
	{
		public static readonly IReadOnlyDictionary<string, string> English = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[BLUETOOTH_COMPATIBILITY_ERROR] = "Bluetooth compatibility issue. Please check your device settings.",
				[NETWORK_CONNECTION_ERROR] = "Network connection problem. Please check your internet connection.",
				[PERMISSION_DENIED_ERROR] = "Permission required. Please grant the necessary permissions.",
				[FILE_NOT_FOUND_ERROR] = "Required file not found. Please try again.",
				[INVALID_OPERATION_ERROR] = "Operation cannot be completed at this time.",
				[UNKNOWN_ERROR] = "An unexpected error occurred. Please try again.",
				[NO_RECORDS_WERE_AFFECTED_ERROR] = "no records were affected.",
				[LOAD_CLIENT_CONFIGURATION_ERROR] = "Error on load the initial configuration.",
				[DEVICE_NOT_FOUND] = "Device not found.",
				[USER_HAS_ANOTHER_DEVICE] = "User is already logged in on another device.",
				[DEVICE_ALREADY_ASSIGNED] = "Device is already assigned to another user.",
				[DEVICE_INACTIVE] = "Device is inactive. Please contact support.",
				[TRAFFIC_VIOLATION_NOT_FOUND] = "Traffic violation not found."
			}
		);

		public static readonly IReadOnlyDictionary<string, string> Spanish = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[BLUETOOTH_COMPATIBILITY_ERROR] = "Problema de compatibilidad de Bluetooth. Por favor revise la configuración de su dispositivo.",
				[NETWORK_CONNECTION_ERROR] = "Problema de conexión de red. Por favor revise su conexión a internet.",
				[PERMISSION_DENIED_ERROR] = "Permiso requerido. Por favor otorgue los permisos necesarios.",
				[FILE_NOT_FOUND_ERROR] = "Archivo requerido no encontrado. Por favor intente nuevamente.",
				[INVALID_OPERATION_ERROR] = "La operación no puede completarse en este momento.",
				[UNKNOWN_ERROR] = "Ocurrió un error inesperado. Por favor intente nuevamente.",
				[NO_RECORDS_WERE_AFFECTED_ERROR] = "no se afectó ningún registro.",
				[LOAD_CLIENT_CONFIGURATION_ERROR] = "Error al cargar la configuración inicial.",
				[DEVICE_NOT_FOUND] = "Dispositivo no encontrado.",
				[USER_HAS_ANOTHER_DEVICE] = "El usuario ya ha iniciado sesión en otro dispositivo.",
				[DEVICE_ALREADY_ASSIGNED] = "El dispositivo ya está asignado a otro usuario.",
				[DEVICE_INACTIVE] = "El dispositivo está inactivo. Por favor contacte al soporte.",
				[TRAFFIC_VIOLATION_NOT_FOUND] = "Infracción de tráfico no encontrada."
			}
		);
	}
}