using System.Collections.ObjectModel;
using static Lanalyst.Application.Localization.Constants.LocalizationButtonConstant;

namespace Lanalyst.Application.Localization.Controls
{
	public static class LocalizationButton
	{
		public static readonly IReadOnlyDictionary<string, string> English = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[OK_BUTTON] = "OK",
				[RETRY_BUTTON] = "Retry",
				[CANCEL_BUTTON] = "Cancel",
				[CONTINUE_BUTTON] = "Continue",
				[RESET_BUTTON] = "Reset",
				[PRINT_TICKET_BUTTON] = "Print ticket",
				[SHARE_BY_MAIL_BUTTON] = "Share by mail",
				[PAY_WITH_CARD_BUTTON] = "Pay with card",
				[FINALIZE_BUTTON] = "Finalize",
				[TAKE_PHOTO_BUTTON] = "Take photo",
				[UPLOAD_PHOTO_BUTTON] = "Upload photo",
				[CONNECT_BUTTON] = "Connect",
				[DEVICES_BUTTON] = "Devices",
				[RELOAD_CLIENTS_BUTTON] = "Reload clients",
				[SYNC_BUTTON] = "Synchronize",
				[RESET_CLIENT_BUTTON] = "Reset client",
				[ADVANCED_SETTING_BUTTON] = "Advanced setting",
				[CHANGE_PASSWORD_BUTTON] = "Change password",
				[REACTIVE_USER_BUTTON] = "Raactive",
				[SAVE_BUTTON] = "Save",
				[REPLICATE_ENTITIES_BUTTON] = "Replicate entities",
				[BACK_UP_BUTTON] = "Back up",
				[ACTIVE_BUTTON] = "Active",
				[CREATE_USER_BUTTON] = "Create User",
				[VIEW_USERS_BUTTON] = "View Users"
			}
		);

		public static readonly IReadOnlyDictionary<string, string> Spanish = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[OK_BUTTON] = "Aceptar",
				[RETRY_BUTTON] = "Reintentar",
				[CANCEL_BUTTON] = "Cancelar",
				[CONTINUE_BUTTON] = "Continuar",
				[RESET_BUTTON] = "Resetear",
				[PRINT_TICKET_BUTTON] = "Imprimir ticket",
				[SHARE_BY_MAIL_BUTTON] = "Compartir por correo",
				[PAY_WITH_CARD_BUTTON] = "Pagar con tarjeta",
				[FINALIZE_BUTTON] = "Finalizar",
				[TAKE_PHOTO_BUTTON] = "Tomar foto",
				[UPLOAD_PHOTO_BUTTON] = "Cargar foto",
				[CONNECT_BUTTON] = "Conectar",
				[DEVICES_BUTTON] = "Dispositivos",
				[RELOAD_CLIENTS_BUTTON] = "Recargar clientes",
				[SYNC_BUTTON] = "Sincronizar",
				[RESET_CLIENT_BUTTON] = "Reiniciar cliente",
				[ADVANCED_SETTING_BUTTON] = "Configuración avanzada",
				[CHANGE_PASSWORD_BUTTON] = "Cambiar contraseña",
				[REACTIVE_USER_BUTTON] = "Reactivar",
				[SAVE_BUTTON] = "Guardar",
				[REPLICATE_ENTITIES_BUTTON] = "Replicar entidades",
				[BACK_UP_BUTTON] = "Respaldar",
				[ACTIVE_BUTTON] = "Activar",
				[CREATE_USER_BUTTON] = "Crear Usuario",
				[VIEW_USERS_BUTTON] = "Ver Usuarios",
				
			}
		);
	}
}