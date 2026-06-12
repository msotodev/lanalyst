namespace Lanalyst.Application.DTOs
{
	public sealed class InstitutionDetectionResult
	{
		public required string InstitutionName { get; init; }

		public required float Confidence { get; init; }
	}
}