namespace Lanalyst.Domain.Enums
{
	public static class TransactionTypes
	{
		public enum TransactionDirection
		{
			Credit = 1,
			Debit = 2
		}

		public enum TransactionCategory
		{
			Unknown = 0,

			TransferIn = 1,
			TransferOut = 2,

			Deposit = 3,
			Withdrawal = 4,

			Purchase = 5,
			CreditCardPayment = 6,

			Interest = 7,

			Fee = 8,
			Tax = 9
		}
	}
}