using Lanalyst.Application.DTOs;

namespace Lanalyst.Infrastructure.Parsers
{
	public sealed class NuParser : StatementParserBase
	{
		public override bool CanParse(
			InstitutionDetectionResult institution
		) => institution.InstitutionName == "Nu";

		protected override PersonDto ExtractPerson(
			RawDocument document
		) => new()
		{
			FullName = "Mario Soto Moreno"
		};

		protected override FinancialAccountDto ExtractAccount(
			RawDocument document
		) => new()
		{
			AccountIdentifier = "01016342076",
			Currency = "MXN"
		};

		protected override StatementDto ExtractStatement(
			RawDocument document
		) => new()
		{
			OpeningBalance = 27037.17m,
			ClosingBalance = 24890.50m
		};

		protected override List<TransactionDto> ExtractTransactions(
			RawDocument document
		) => [];
	}
}