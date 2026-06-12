using Lanalyst.Application.DTOs;

namespace Lanalyst.Application.Abstractions.Parsing
{
	public interface IStatementParser
	{
		bool CanParse(InstitutionDetectionResult institution);

		FinancialDocument Parse(RawDocument document);
	}
}