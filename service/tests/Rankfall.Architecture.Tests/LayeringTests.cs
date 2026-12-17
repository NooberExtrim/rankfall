using System.Reflection;

using NetArchTest.Rules;

namespace Rankfall.Architecture.Tests;

/// <summary>
/// Keeps the clean-architecture layering honest (NFR-M1): dependencies only point inwards,
/// towards the domain.
/// </summary>
public sealed class LayeringTests
{
    private const string Application = "Rankfall.Application";
    private const string Infrastructure = "Rankfall.Infrastructure";
    private const string Api = "Rankfall.Api";

    private static readonly Assembly DomainAssembly = typeof(Rankfall.Domain.AssemblyMarker).Assembly;
    private static readonly Assembly ApplicationAssembly = typeof(Rankfall.Application.AssemblyMarker).Assembly;
    private static readonly Assembly InfrastructureAssembly = typeof(Rankfall.Infrastructure.AssemblyMarker).Assembly;

    [Fact]
    public void Domain_depends_on_no_other_layer()
    {
        var result = Types.InAssembly(DomainAssembly)
            .ShouldNot().HaveDependencyOnAny(Application, Infrastructure, Api)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Application_does_not_depend_on_infrastructure_or_api()
    {
        var result = Types.InAssembly(ApplicationAssembly)
            .ShouldNot().HaveDependencyOnAny(Infrastructure, Api)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    [Fact]
    public void Infrastructure_does_not_depend_on_api()
    {
        var result = Types.InAssembly(InfrastructureAssembly)
            .ShouldNot().HaveDependencyOn(Api)
            .GetResult();

        Assert.True(result.IsSuccessful, Describe(result));
    }

    private static string Describe(TestResult result) =>
        "Types breaking the layering: " + string.Join(", ", result.FailingTypeNames ?? []);
}
