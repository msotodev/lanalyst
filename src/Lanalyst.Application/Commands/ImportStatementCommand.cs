namespace Lanalyst.Application.Commands
{
	public sealed class ImportStatementCommand
	{
		public required Stream File { get; init; }

		public required string FileName { get; init; }
	}
}