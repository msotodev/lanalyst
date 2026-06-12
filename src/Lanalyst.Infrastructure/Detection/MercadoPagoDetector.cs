using Lanalyst.Application.Abstractions.Detection;
using Lanalyst.Application.DTOs;

namespace Lanalyst.Infrastructure.Detection
{
	public sealed class MercadoPagoDetector : IInstitutionDetector
	{
		public string InstitutionName => "Mercado Pago";

		public bool CanDetect(string text)
		{
			return text.Contains("Mercado Pago",
					StringComparison.OrdinalIgnoreCase)
				|| text.Contains("mercadopago.com.mx",
					StringComparison.OrdinalIgnoreCase);
		}

		public InstitutionDetectionResult Detect(
			string text
		) => new()
		{
			InstitutionName = InstitutionName,
			Confidence = 1.0f
		};
	}
}