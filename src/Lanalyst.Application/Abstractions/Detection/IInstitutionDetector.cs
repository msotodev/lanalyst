using Lanalyst.Application.DTOs;

namespace Lanalyst.Application.Abstractions.Detection
{
	public interface IInstitutionDetector
	{
		string InstitutionName { get; }

		bool CanDetect(string text);

		InstitutionDetectionResult Detect(string text);
	}
}