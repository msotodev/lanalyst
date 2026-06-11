namespace Lanalyst.Domain.Entities
{
	public class Person
	{
		public Guid Id { get; set; }

		public string FullName { get; set; } = string.Empty;

		public string? TaxId { get; set; }

		public string? Email { get; set; }

		public DateTime CreatedAt { get; set; }
	}
}