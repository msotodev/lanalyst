using Lanalyst.Application.DTOs;

namespace Lanalyst.Application.Abstractions.Detection
{
	public interface IInstitutionDetectorRegistry
	{
		InstitutionDetectionResult Detect(string text);
	}
}