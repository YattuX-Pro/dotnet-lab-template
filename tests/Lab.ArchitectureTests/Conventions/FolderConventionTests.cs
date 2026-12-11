using System.Reflection;
using Lab.Application.Messaging.Interfaces;
using Lab.ArchitectureTests.Helpers;
using Lab.Domain.Exceptions;
using NetArchTest.Rules;

namespace Lab.ArchitectureTests.Conventions;

// Un rôle par dossier : chaque type vit dans le dossier (donc le namespace) de son rôle.
// Exemple : une interface de l'Application doit être dans un dossier Interfaces, une commande dans Commands.
// Si vous ajoutez un nouveau rôle, créez son dossier et ajoutez sa règle ici.
public sealed class FolderConventionTests
{
    private static readonly Assembly Domain = typeof(DomainException).Assembly;
    private static readonly Assembly Application = typeof(Lab.Application.DependencyInjection).Assembly;
    private static readonly Assembly Infrastructure = typeof(Lab.Infrastructure.DependencyInjection).Assembly;
    private static readonly Assembly Api = typeof(Program).Assembly;

    public static TheoryData<string, string, string> NameSuffixRules => new()
    {
        // couche,          suffixe du nom,      dossier attendu
        { "Domain",         "Exception",         ".Exceptions" },
        { "Domain",         "Repository",        ".Repositories" },
        { "Application",    "Service",           ".Services" },
        { "Application",    "Command",           ".Commands" },
        { "Application",    "Query",             ".Queries" },
        { "Application",    "Handler",           ".Handlers" },
        { "Application",    "Sender",            ".Senders" },
        { "Application",    "Response",          ".Dtos" },
        { "Application",    "MappingConfig",     ".Mappings" },
        { "Infrastructure", "DbContext",         ".Contexts" },
        { "Infrastructure", "Configuration",     ".Configurations" },
        { "Infrastructure", "Repository",        ".Repositories" },
        { "Infrastructure", "Initializer",       ".Initializers" },
        { "Infrastructure", "UnitOfWork",        ".UnitsOfWork" },
        { "Api",            "Endpoints",         ".Endpoints" },
        { "Api",            "ExceptionHandler",  ".ExceptionHandlers" },
    };

    [Theory]
    [MemberData(nameof(NameSuffixRules))]
    public void Chaque_type_est_dans_le_dossier_de_son_role(string layer, string suffix, string folder)
    {
        var result = Types.InAssembly(AssemblyOf(layer))
            .That().HaveNameEndingWith(suffix)
            .And().AreNotInterfaces()
            .Should().ResideInNamespaceEndingWith(folder)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(result.FailingTypesMessage());
    }

    [Fact]
    public void Les_interfaces_de_l_application_sont_dans_Interfaces()
    {
        var result = Types.InAssembly(Application)
            .That().AreInterfaces()
            .Should().ResideInNamespaceEndingWith(".Interfaces")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(result.FailingTypesMessage());
    }

    // Les comportements du pipeline sont génériques (LoggingBehavior`2) : la règle par suffixe ne les voit pas,
    // on les repère donc par l'interface qu'ils implémentent.
    [Fact]
    public void Les_comportements_du_pipeline_sont_dans_Behaviors()
    {
        var offenders = Application.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false })
            .Where(type => type.GetInterfaces().Any(contract =>
                contract.IsGenericType && contract.GetGenericTypeDefinition() == typeof(IPipelineBehavior<,>)))
            .Where(type => type.Namespace?.EndsWith(".Behaviors", StringComparison.Ordinal) != true)
            .Select(type => type.FullName)
            .ToList();

        offenders.ShouldBeEmpty("Ces comportements doivent être dans un dossier Behaviors.");
    }

    // Ports d'une fonctionnalité (IItemRepository) dans <Fonctionnalité>/Repositories,
    // ports communs à toutes les fonctionnalités (IUnitOfWork) dans Abstractions.
    [Fact]
    public void Les_ports_du_domaine_sont_dans_Repositories_ou_Abstractions()
    {
        var result = Types.InAssembly(Domain)
            .That().AreInterfaces()
            .Should().ResideInNamespaceEndingWith(".Repositories")
            .Or().ResideInNamespace("Lab.Domain.Abstractions")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(result.FailingTypesMessage());
    }

    private static Assembly AssemblyOf(string layer) => layer switch
    {
        "Domain" => Domain,
        "Application" => Application,
        "Infrastructure" => Infrastructure,
        "Api" => Api,
        _ => throw new ArgumentOutOfRangeException(nameof(layer), layer, null),
    };
}
