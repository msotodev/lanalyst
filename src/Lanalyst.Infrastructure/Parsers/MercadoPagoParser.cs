using Lanalyst.Application.DTOs;

namespace Lanalyst.Infrastructure.Parsers
{
	public sealed class MercadoPagoParser : StatementParserBase
	{
		public override bool CanParse(
			InstitutionDetectionResult institution
		) => institution.InstitutionName == "Mercado Pago";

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
			AccountIdentifier = "490678158",
			Currency = "MXN"
		};

		protected override StatementDto ExtractStatement(
			RawDocument document
		) => new();

		protected override List<TransactionDto> ExtractTransactions(
			RawDocument document
		) => [];
	}
}