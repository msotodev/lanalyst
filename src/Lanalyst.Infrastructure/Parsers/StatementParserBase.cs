using Lanalyst.Application.Abstractions.Parsing;
using Lanalyst.Application.DTOs;

namespace Lanalyst.Infrastructure.Parsers
{
	public abstract class StatementParserBase : IStatementParser
	{
		public abstract bool CanParse(
			InstitutionDetectionResult institution
		);

		public FinancialDocument Parse(
			RawDocument document
		)
		{
			PersonDto person = ExtractPerson(document);
			FinancialAccountDto account = ExtractAccount(document);
			StatementDto statement = ExtractStatement(document);
			List<TransactionDto> transactions = ExtractTransactions(document);

			return new FinancialDocument
			{
				Person = person,
				Account = account,
				Statement = statement,
				Transactions = transactions
			};
		}

		protected abstract PersonDto ExtractPerson(
			RawDocument document
		);

		protected abstract FinancialAccountDto ExtractAccount(
			RawDocument document
		);

		protected abstract StatementDto ExtractStatement(
			RawDocument document
		);

		protected abstract List<TransactionDto> ExtractTransactions(
			RawDocument document
		);
	}
}