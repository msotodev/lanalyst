using Lanalyst.Application.Abstractions.Parsing;
using Lanalyst.Application.DTOs;
using Lanalyst.Application.Exceptions;

namespace Lanalyst.Infrastructure.Parsers
{
	public sealed class StatementParserRegistry(
		IEnumerable<IStatementParser> parsers
	) : IStatementParserRegistry
	{
		public IStatementParser Resolve(
			InstitutionDetectionResult institution
		)
		{
			IStatementParser parser = parsers.FirstOrDefault(
				x => x.CanParse(institution)
			) ?? throw new StatementParserNotFoundException(
				institution.InstitutionName
			);

			return parser;
		}
	}
}