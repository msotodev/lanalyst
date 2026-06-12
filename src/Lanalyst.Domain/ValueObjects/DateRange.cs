namespace Lanalyst.Domain.ValueObjects
{
	public record DateRange(
		DateOnly Start,
		DateOnly End
	);
}