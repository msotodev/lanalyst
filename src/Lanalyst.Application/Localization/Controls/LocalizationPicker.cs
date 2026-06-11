using System.Collections.ObjectModel;
using static Lanalyst.Application.Localization.Constants.LocalizationPickerConstant;

namespace Lanalyst.Application.Localization.Controls
{
	public static class LocalizationPicker
	{
		public static readonly IReadOnlyDictionary<string, string> English = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[VEHICLE_STATE_PICKER] = "State",
				[DRIVER_STATE_PICKER] = "State",
				[MUNICIPALITY_PICKER] = "Municipality",
				[LICENSE_TYPE_PICKER] = "License type",
				[ACTIVITY_TYPE_PICKER] = "Activity type",
				[BRAND_PICKER] = "Brand",
				[MODEL_PICKER] = "Model",
				[YEAR_PICKER] = "Year",
				[COLOR_PICKER] = "Color",
				[TRAFFIC_DIRECTION_PICKER] = "Traffic direction",
				[VEHICLE_IDENTIFIER_TYPE_PICKER] = "Identifier type",
				[GENDER_PICKER] = "Gender",
				[SETTLEMENT_PICKER] = "Colony",
				[ROLE_PICKER] = "Role",
				[SECTOR_PICKER] = "Sector",
				[OFFICER_UNIT_PICKER] = "Officer unit",
				[TICKET_FORMAT_TEXT_PLAIN_PICKER] = "Text plain",
				[TICKET_FORMAT_UNDEFINED_PICKER] = "Undefined",
				[TICKET_FORMAT_HTML_PICKER] = "HTML",
				[SELECT_PICKER] = "Select",
			}
		);

		public static readonly IReadOnlyDictionary<string, string> Spanish = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[VEHICLE_STATE_PICKER] = "Estado",
				[DRIVER_STATE_PICKER] = "Estado",
				[MUNICIPALITY_PICKER] = "Municipio",
				[LICENSE_TYPE_PICKER] = "Tipo de Licencia",
				[ACTIVITY_TYPE_PICKER] = "Tipo de actividad",
				[BRAND_PICKER] = "Marca",
				[MODEL_PICKER] = "Modelo",
				[YEAR_PICKER] = "Año",
				[COLOR_PICKER] = "Color",
				[TRAFFIC_DIRECTION_PICKER] = "Sentido de la circulación",
				[VEHICLE_IDENTIFIER_TYPE_PICKER] = "Tipo de identificación",
				[GENDER_PICKER] = "Género",
				[SETTLEMENT_PICKER] = "Colonia",
				[ROLE_PICKER] = "Rol",
				[SECTOR_PICKER] = "Sector",
				[OFFICER_UNIT_PICKER] = "Unidad oficial",
				[TICKET_FORMAT_TEXT_PLAIN_PICKER] = "Texto plano",
				[TICKET_FORMAT_UNDEFINED_PICKER] = "Indefinido",
				[TICKET_FORMAT_HTML_PICKER] = "HTML",
				[SELECT_PICKER] = "Seleccionar",
			}
		);
	}
}