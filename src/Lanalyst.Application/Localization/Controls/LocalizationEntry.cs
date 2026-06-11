using System.Collections.ObjectModel;
using static Lanalyst.Application.Localization.Constants.LocalizationEntryConstant;

namespace Lanalyst.Application.Localization.Controls
{
	public static class LocalizationEntry
	{
		public static readonly IReadOnlyDictionary<string, string> English = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[VEHICLE_IDENTIFIER_ENTRY] = "Vehicle identifier",
				[VEHICLE_IDENTIFIER_PLATE_ENTRY] = "Plate",
				[VEHICLE_IDENTIFIER_PERMISSION_ENTRY] = "Permission",
				[VEHICLE_IDENTIFIER_SERIAL_NUMBER_ENTRY] = "Serial number",
				[NO_LICENSE_ENTRY] = "No. License",
				[RFC_ENTRY] = "Rfc",
				[OWNER_NAME_ENTRY] = "Name",
				[OWNER_PATERNAL_SURNAME_ENTRY] = "Paternal surname",
				[OWNER_MATERNAL_SURNAME_ENTRY] = "Maternal surname",
				[ZIP_CODE_ENTRY] = "Zip code",
				[STREET_ENTRY] = "Street",
				[INTERNAL_NUMBER_ENTRY] = "Internal number",
				[EXTERNAL_NUMBER_ENTRY] = "External number",
				[ENTER_THE_ITEM_NUMBER_ENTRY] = "Enter the item number",
				[STREET_A_ENTRY] = "street",
				[STREET_B_ENTRY] = "street",
				[EMAIL_ENTRY] = "Email",
				[USER_NAME_ENTRY] = "Name",
				[USER_PATERNAL_SURNAME_ENTRY] = "Paternal surname",
				[USER_MATERNAL_SURNAME_ENTRY] = "Maternal surname",
				[USER_USERNAME_ENTRY] = "Username",
			}
		);

		public static readonly IReadOnlyDictionary<string, string> Spanish = new ReadOnlyDictionary<string, string>(
			new Dictionary<string, string>()
			{
				[VEHICLE_IDENTIFIER_ENTRY] = "Identificador del vehículo",
				[VEHICLE_IDENTIFIER_PLATE_ENTRY] = "Placa",
				[VEHICLE_IDENTIFIER_PERMISSION_ENTRY] = "Permiso",
				[VEHICLE_IDENTIFIER_SERIAL_NUMBER_ENTRY] = "Número de serie",
				[NO_LICENSE_ENTRY] = "No. Licencia",
				[RFC_ENTRY] = "Rfc",
				[OWNER_NAME_ENTRY] = "Nombre",
				[OWNER_PATERNAL_SURNAME_ENTRY] = "Apellido paterno",
				[OWNER_MATERNAL_SURNAME_ENTRY] = "Apellido materno",
				[ZIP_CODE_ENTRY] = "Código Postal",
				[STREET_ENTRY] = "Calle",
				[INTERNAL_NUMBER_ENTRY] = "Número interior",
				[EXTERNAL_NUMBER_ENTRY] = "Número exterior",
				[ENTER_THE_ITEM_NUMBER_ENTRY] = "Escriba el número de artículo",
				[STREET_A_ENTRY] = "calle",
				[STREET_B_ENTRY] = "calle",
				[EMAIL_ENTRY] = "Correo electrónico",
				[USER_NAME_ENTRY] = "Nombre",
				[USER_PATERNAL_SURNAME_ENTRY] = "Apellido paterno",
				[USER_MATERNAL_SURNAME_ENTRY] = "Apellido materno",
				[USER_USERNAME_ENTRY] = "Nombre de usuario",
			}
		);
	}
}