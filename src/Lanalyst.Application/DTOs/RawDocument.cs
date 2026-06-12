namespace Lanalyst.Application.DTOs
{
	public sealed class RawDocument
	{
		public required string FileName { get; init; }

		public required string TextContent { get; init; }

		public required byte[] Content { get; init; }

		public required string Hash { get; init; }
	}
}