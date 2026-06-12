using static Lanalyst.Domain.Enums.TransactionTypes;

namespace Lanalyst.Domain.Entities
{
	public class StatementFile
	{
		public Guid Id { get; set; }

		public Guid StatementId { get; set; }

		public string FileName { get; set; } = string.Empty;

		public string FileHash { get; set; } = string.Empty;

		public int FileSize { get; set; }

		public byte[] FileContent { get; set; } = [];

		public DateTime UploadedAt { get; set; }
	}
}