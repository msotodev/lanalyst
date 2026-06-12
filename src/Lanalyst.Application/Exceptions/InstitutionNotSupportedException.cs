namespace Lanalyst.Application.Exceptions
{
	public sealed class InstitutionNotSupportedException
		: FinancialAnalyzerException
	{
		public InstitutionNotSupportedException() : base(
			"The financial institution could not be identified."
		)
		{ }

		public InstitutionNotSupportedException(
			string detectedText
		) : base(
			$"No detector could identify the institution. Text sample: {detectedText}"
		)
		{
		}
	}
}