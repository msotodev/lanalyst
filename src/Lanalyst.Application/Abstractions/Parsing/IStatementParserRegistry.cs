using Lanalyst.Application.DTOs;

namespace Lanalyst.Application.Abstractions.Parsing
{
	public interface IStatementParserRegistry
	{
		IStatementParser Resolve(
			InstitutionDetectionResult institution
		);
	}
}