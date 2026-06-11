using static Lanalyst.Domain.Types.InstitutionTypes;

namespace Lanalyst.Domain.Entities
{
	public class Institution
	{
		public Guid Id { get; set; }

		public string Name { get; set; } = string.Empty;

		public InstitutionType Type { get; set; }
	}
}