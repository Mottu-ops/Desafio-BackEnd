using NetArchTest.Rules; // Garante que 'Types' seja reconhecido
using Xunit;

namespace MottuRental.ArchitectureTests;

/// <summary>
/// Valida as regras de dependência da Clean Architecture.
/// As dependências devem sempre apontar para o centro (Domain).
/// </summary>
public class CleanArchitectureTests
{
    private const string DomainNamespace = "MottuRental.Domain";
    private const string ApplicationNamespace = "MottuRental.Application";
    private const string InfrastructureNamespace = "MottuRental.Infrastructure";
    private const string ApiNamespace = "MottuRental.Api";

    [Fact]
    public void Domain_Should_Not_Have_Dependency_On_Other_Projects()
    {
        var result = Types.InAssembly(typeof(MottuRental.Domain.Entities.Motorcycle).Assembly)
            .ShouldNot()
            .HaveDependencyOnAll(
                ApplicationNamespace,
                InfrastructureNamespace,
                ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, "O Domain não pode conhecer as camadas externas.");
    }

    [Fact]
    public void Application_Should_Not_Have_Dependency_On_Infrastructure_And_Api()
    {
        var result = Types.InAssembly(typeof(MottuRental.Application.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOnAll(
                InfrastructureNamespace,
                ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, "A Application deve depender apenas do Domain.");
    }

    [Fact]
    public void Infrastructure_Should_Not_Have_Dependency_On_Api()
    {
        var result = Types.InAssembly(typeof(MottuRental.Infrastructure.DependencyInjection).Assembly)
            .ShouldNot()
            .HaveDependencyOn(ApiNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, "A Infrastructure não deve conhecer a camada de API.");
    }

    [Fact]
    public void Handlers_Should_Reside_In_Application_Project()
    {
        var result = Types.InAssemblies(new[] {
            typeof(MottuRental.Domain.Entities.Motorcycle).Assembly,
            typeof(MottuRental.Infrastructure.DependencyInjection).Assembly,
            typeof(MottuRental.Api.Controllers.MotorcycleController).Assembly
        })
            .That()
            .HaveNameEndingWith("Handler")
            .Should()
            .ResideInNamespace(ApplicationNamespace)
            .GetResult();

        Assert.True(result.IsSuccessful, "Handlers foram encontrados fora do namespace Application.");
    }
}