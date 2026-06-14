using Lanalyst.Application.Abstractions.Documents;
using System.Text;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

namespace Lanalyst.Infrastructure.Documents
{
	internal class PdfPigTextExtractor : IPdfTextExtractor
	{
		public async Task<string> ExtractAsync(
			Stream pdf,
			CancellationToken ct = default)
		{
			using MemoryStream memory = new();

			await pdf.CopyToAsync(memory, ct);

			memory.Position = 0;

			using PdfDocument document = PdfDocument.Open(memory);

			StringBuilder text = new();

			foreach (Page page in document.GetPages())
			{
				text.AppendLine(page.Text);
			}

			return text.ToString();
		}
	}
}