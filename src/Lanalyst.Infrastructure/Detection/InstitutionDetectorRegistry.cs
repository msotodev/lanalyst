using Lanalyst.Application.Abstractions.Detection;
using Lanalyst.Application.DTOs;
using Lanalyst.Application.Exceptions;

namespace Lanalyst.Infrastructure.Detection
{
	internal sealed class InstitutionDetectorRegistry(
		IEnumerable<IInstitutionDetector> detectors
	) : IInstitutionDetectorRegistry
	{
		public InstitutionDetectionResult Detect(
			string text
		) => detectors.FirstOrDefault(
			d => d.CanDetect(text)
		)?.Detect(text) ?? throw new InstitutionNotSupportedException();
	}
}