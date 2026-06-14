using EssentialLayers.Helpers.Extension;
using EssentialLayers.Helpers.Result;
using Lanalyst.Application.Abstractions.Detection;
using Lanalyst.Application.Abstractions.Documents;
using Lanalyst.Application.Abstractions.Parsing;
using Lanalyst.Application.Abstractions.Repositories;
using Lanalyst.Application.Commands;
using Lanalyst.Application.DTOs;
using Lanalyst.Application.Exceptions;
using Lanalyst.Application.Interfaces.UseCases.Statements;
using Lanalyst.Infrastructure.Persistence.Mappers;

namespace Lanalyst.Infrastructure.UseCases.Statements
{
	internal class ImportStatementUseCase(
		IInstitutionDetectorRegistry detector,
		IStatementParserRegistry parserRegistry,
		IPdfTextExtractor textExtractor,
		IFinancialAccountRepository accountRepository,
		IStatementRepository statementRepository,
		IPersonRepository personRepository,
		ITransactionRepository transactionRepository
	) : IImportStatementUseCase
	{
		public async Task<Response> ExecuteAsync(
			ImportStatementCommand command
		)
		{
			try
			{
				string text = await textExtractor.ExtractAsync(
					command.File
				);

				InstitutionDetectionResult institution = detector.Detect(text);

				IStatementParser parser = parserRegistry.Resolve(
					institution
				);

				FinancialDocument document = parser.Parse(
					new RawDocument
					{
						FileName = command.FileName,
						TextContent = text,
						Hash = "",
						Content = []
					}
				);

				if (document.Account != null)
				{
					Response response = await accountRepository.AddAsync(
						document.Account.ToEntity()
					);

					if (response.Ok.False()) return response;
				}

				if (document.Person != null)
				{
					Response response = await personRepository.AddAsync(
						document.Person.ToEntity()
					);

					if (response.Ok.False()) return response;
				}

				if (document.Transactions.NotEmpty())
				{
					Response response = await transactionRepository.BulkAsync(
						[.. document.Transactions.Select(t => t.ToEntity())]
					);

					if (response.Ok.False()) return response;
				}

				if (document.Statement != null)
				{
					Response response = await statementRepository.AddAsync(
						document.Statement.ToEntity()
					);

					if (response.Ok.False()) return response;
				}

				return Response.Success();
			}
			catch (FinancialAnalyzerException e)
			{
				return Response.Fail(e.Message);
			}
		}
	}
}