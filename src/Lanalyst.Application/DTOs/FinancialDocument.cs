namespace Lanalyst.Application.DTOs
{
	public class FinancialDocument
	{
		public PersonDto? Person { get; set; }

		public FinancialAccountDto? Account { get; set; }

		public StatementDto? Statement { get; set; }

		public List<TransactionDto> Transactions { get; set; } = [];
	}
}