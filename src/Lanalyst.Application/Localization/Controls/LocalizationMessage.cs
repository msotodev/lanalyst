using System.Collections.ObjectModel;
using static Lanalyst.Application.Localization.Constants.LocalizationMessageConstant;

namespace Lanalyst.Application.Localization.Controls
{
	public static class LocalizationMessage
	{
		public static readonly IReadOnlyDictionary<string, string> English = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[DELETE_QUESTION_MESSAGE] = "¿Are you sure delete?",
				[REQUIRED_DYNAMIC_MESSAGE] = "The field \"dynamicParameterKey\" is required.",
				[CLIENT_INITIALIZATION_MESSAGE] = "Client initialization successfully.",
				[FILE_SAVE_MESSAGE] = "Error saving the file. Please try again.",
				[YOU_WANT_TO_GO_NEXT_ROUTE_MESSAGE] = "Do you want to navigate to \"dynamicParameterKey\".",
				[INVALID_FORMAT_DYNAMIC_MESSAGE] = "The field format of \"dynamicParameterKey\" is invalid.",
				[BACKUP_SUCCESS_MESSAGE] = "Backed up correctly",
				[COMPROVING_CREDENTITALS_MESSAGE] = "Comproving credentials",
				[LOADING_CATALOGS_MESSAGE] = "Loading catalogs...",
				[LOADING_FOLIOS_MESSAGE] = "Loading folios...",
				[FOLIOS_RANGE_COULDNT_GENERATED_MESSAGE] = "Couldn't generate a new range of folios, try again",
				[EMAIL_SENT_SUCCESSFULLY] = "Email sent successfully",
				[SYNCHRONIZING] = "Synchronizing...",
				[VERIFYING_PAYMENT] = "Verifying payment...",
				[FINALIZING_PAYMENT] = "Finalizing payment...",
				[PAYMENT_SUCCESSFUL_WITH_REFERENCE] = "Payment successful with reference: \"dynamicParameterKey\"",
				[SENDING_MAIL_MESSAGE] = "Sending mail...",
				[LOADING_MESSAGE] = "Loading...",
				[INVALID_PASSWORD_MESSAGE] = "Invalid password",
				[ENCRYPTING_PASSWORD_MESSAGE] = "Encrypting password...",
				[PASSWORD_CHANGED_MESSAGE] = "Password changed!",
				[REQUIRED_MESSAGE] = "This field is required",
				[INVALID_FORMAT_MESSAGE] = "Invalid format",
				[USER_REACTIVATED_MESSAGE] = "User reactivated!",
				[LOADING_REGULATION_MESSAGE] = "Loading regulation...",
				[ARTCILE_SELECTION_CANT_BE_EMPTY_MESSAGE] = "The article selection can't be empty",
				[CANT_GENERATE_TRAFFIC_VIOLATION_MESSAGE] = "You don't have permission to generate a new traffic violation",
				[NO_FOLIO_REMAINING_MESSAGE] = "You can't generate a new traffic violation,\n because there are no remaining folios.",
				[DEVICE_ACTIVATED_MESSAGE] = "Device activated!",
				[INVALID_DATE_RANGE_MESSAGE] = "Start date cannot be greater than end date.",
				[PASSWORDS_DO_NOT_MATCH_MESSAGE] = "Passwords do not match",
				[SELECT_AN_EMPLOYEE_MAESSAGE] = "Select an employee",
				[SESSION_EXPIRED_MAESSAGE] = "The session has expired",
			}
		);

		public static readonly IReadOnlyDictionary<string, string> Spanish = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[DELETE_QUESTION_MESSAGE] = "¿Esta seguro de eliminar?",
				[REQUIRED_DYNAMIC_MESSAGE] = "El campo \"dynamicParameterKey\" es requerido.",
				[CLIENT_INITIALIZATION_MESSAGE] = "Cliente inicializado correctamente.",
				[FILE_SAVE_MESSAGE] = "Error al guardar el archivo. Por favor intente nuevamente.",
				[YOU_WANT_TO_GO_NEXT_ROUTE_MESSAGE] = "¿Quieres navegar a \"dynamicParameterKey\"?",
				[INVALID_FORMAT_DYNAMIC_MESSAGE] = "El formato del campo \"dynamicParameterKey\" es invalido.",
				[BACKUP_SUCCESS_MESSAGE] = "Respaldado correctamente",
				[COMPROVING_CREDENTITALS_MESSAGE] = "Comprobando credenciales",
				[LOADING_CATALOGS_MESSAGE] = "Cargando catalogos...",
				[LOADING_FOLIOS_MESSAGE] = "Cargando folios...",
				[FOLIOS_RANGE_COULDNT_GENERATED_MESSAGE] = "No se pudo generar un nuevo rango de folios, intente nuevamente",
				[EMAIL_SENT_SUCCESSFULLY] = "Correo enviado exitosamente",
				[SYNCHRONIZING] = "Sincronizando...",
				[VERIFYING_PAYMENT] = "Verificando pago...",
				[FINALIZING_PAYMENT] = "Finalizando pago...",
				[PAYMENT_SUCCESSFUL_WITH_REFERENCE] = "Pago exitoso con referencia: \"dynamicParameterKey\"",
				[SENDING_MAIL_MESSAGE] = "Enviando correo...",
				[LOADING_MESSAGE] = "Cargando...",
				[INVALID_PASSWORD_MESSAGE] = "Contraseña incorrecta",
				[ENCRYPTING_PASSWORD_MESSAGE] = "Encriptando constraseña...",
				[PASSWORD_CHANGED_MESSAGE] = "Contraseña cambiada!",
				[REQUIRED_MESSAGE] = "El campo es requerido",
				[INVALID_FORMAT_MESSAGE] = "Formato invalido",
				[USER_REACTIVATED_MESSAGE] = "Usuario reactivado!",
				[LOADING_REGULATION_MESSAGE] = "Cargando reglamento...",
				[ARTCILE_SELECTION_CANT_BE_EMPTY_MESSAGE] = "La selección del artículo no puede estar vacía",
				[CANT_GENERATE_TRAFFIC_VIOLATION_MESSAGE] = "No tienes permiso para generar una nueva infracción.",
				[NO_FOLIO_REMAINING_MESSAGE] = "No puedes generar una nueva infracción,\n ya que no existen folios restantes.",
				[DEVICE_ACTIVATED_MESSAGE] = "Dispositivo activado!",
				[INVALID_DATE_RANGE_MESSAGE] = "La fecha de inicio no puede ser mayor a la fecha fin.",
				[PASSWORDS_DO_NOT_MATCH_MESSAGE] = "Las contraseñas no coinciden",
				[SELECT_AN_EMPLOYEE_MAESSAGE] = "Selecciona un empleado",
				[SESSION_EXPIRED_MAESSAGE] = "La sesión ha expirado",
			}
		);
	}
}