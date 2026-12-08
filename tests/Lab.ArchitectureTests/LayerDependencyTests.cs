using Lab.Domain;
using NetArchTest.Rules;

namespace Lab.ArchitectureTests;

// La règle de dépendance de la Clean Architecture, vérifiée à chaque build :
// Domain <- Application <- Infrastructure <- Api.
public sealed class LayerDependencyTests
{
    private const string ApplicationNs = "Lab.Application";
    private const string InfrastructureNs = "Lab.Infrastructure";
    private const string ApiNs = "Lab.Api";

    [Fact]
    public void Domain_ne_depend_d_aucune_autre_couche_ni_d_aucun_framework()
    {
        var result = Types.InAssembly(typeof(DomainException).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(ApplicationNs, InfrastructureNs, ApiNs, "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailingTypes(result));
    }

    [Fact]
    public void Application_ne_depend_ni_de_l_infrastructure_ni_de_l_api()
    {
        var result = Types.InAssembly(typeof(Lab.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNs, ApiNs, "Microsoft.EntityFrameworkCore", "Microsoft.AspNetCore")
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailingTypes(result));
    }

    [Fact]
    public void Infrastructure_ne_depend_pas_de_l_api()
    {
        var result = Types.InAssembly(typeof(Lab.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNs)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(FailingTypes(result));
    }

    private static string FailingTypes(NetArchTest.Rules.TestResult result) =>
        string.Join(", ", result.FailingTypeNames ?? []);
}
