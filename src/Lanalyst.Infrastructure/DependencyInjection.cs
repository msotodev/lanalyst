using HandHeld.Infrastructure.Localization;
using Lanalyst.Application.Abstractions.Detection;
using Lanalyst.Application.Abstractions.Documents;
using Lanalyst.Application.Abstractions.Parsing;
using Lanalyst.Application.Abstractions.Repositories;
using Lanalyst.Application.Interfaces.UseCases;
using Lanalyst.Application.Interfaces.UseCases.Statements;
using Lanalyst.Application.Localization.Interfaces;
using Lanalyst.Infrastructure.Detection;
using Lanalyst.Infrastructure.Documents;
using Lanalyst.Infrastructure.Parsers;
using Lanalyst.Infrastructure.Persistence.Repositories;
using Lanalyst.Infrastructure.UseCases.Files;
using Lanalyst.Infrastructure.UseCases.Scripts;
using Lanalyst.Infrastructure.UseCases.Statements;
using Microsoft.Extensions.DependencyInjection;

namespace Lanalyst.Infrastructure
{
	public static class DependencyInjection
	{
		public static IServiceCollection AddInfrastructure(
			this IServiceCollection services
		)
		{
			services.AddSingleton<IInstitutionDetector, NuDetector>();
			services.AddSingleton<IInstitutionDetector, MercadoPagoDetector>();

			services.AddSingleton<IInstitutionDetectorRegistry, InstitutionDetectorRegistry>();

			services.AddSingleton<IStatementParser, NuParser>();
			services.AddSingleton<IStatementParser, MercadoPagoParser>();

			services.AddSingleton<IStatementParserRegistry, StatementParserRegistry>();

			// Extractors
			services.AddSingleton<IPdfTextExtractor, PdfPigTextExtractor>();

			// Repositories
			services.AddTransient<IFinancialAccountRepository, FinancialAccountRepository>();
			services.AddTransient<IInstitutionRepository, InstitutionRepository>();
			services.AddTransient<IPersonRepository, PersonRepository>();
			services.AddTransient<IStatementRepository, StatementRepository>();
			services.AddTransient<ITransactionRepository, TransactionRepository>();

			// Uses Cases
			services.AddTransient<IImportStatementUseCase, ImportStatementUseCase>();
			services.AddTransient<IReadTextFileUseCase, ReadTextFileUseCase>();
			services.AddTransient<IResetScriptUseCase, ResetScriptUseCase>();

			// Services
			services.AddTransient<ILocalizationService, LocalizationService>();

			return services;
		}
	}
}