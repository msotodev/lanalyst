using Lanalyst.Application.Abstractions.Detection;
using Lanalyst.Application.DTOs;

namespace Lanalyst.Infrastructure.Detection
{
	public sealed class NuDetector : IInstitutionDetector
	{
		public string InstitutionName => "Nu";

		public bool CanDetect(string text)
		{
			return text.Contains("Cuenta Nu",
					StringComparison.OrdinalIgnoreCase)
				|| text.Contains("Nu México",
					StringComparison.OrdinalIgnoreCase);
		}

		public InstitutionDetectionResult Detect(
			string text
		) => new()
		{
			InstitutionName = InstitutionName,
			Confidence = 1.0f
		};
	}
}