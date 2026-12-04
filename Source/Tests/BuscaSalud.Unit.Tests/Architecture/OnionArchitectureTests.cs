using FluentAssertions;
using Xunit;

namespace BuscaSalud.Unit.Tests.Architecture;

public class OnionArchitectureTests
{
    [Fact]
    public void Domain_ShouldNotReferenceInfrastructureOrPresentation()
    {
        var domainAssembly = typeof(BuscaSalud.Core.Domain.AssemblyReference).Assembly;
        var referencedNames = domainAssembly.GetReferencedAssemblies().Select(a => a.Name).ToList();

        referencedNames.Should().NotContain(name =>
            name != null && (
                name.Contains("Infrastructure") ||
                name.Contains("Presentation") ||
                name.Contains("Application") ||
                name.Contains("EntityFrameworkCore") ||
                name.Contains("Npgsql")));
    }

    [Fact]
    public void Application_ShouldOnlyReferenceDomainWithinSolution()
    {
        var appAssembly = typeof(BuscaSalud.Core.Application.AssemblyReference).Assembly;
        var solutionRefs = appAssembly.GetReferencedAssemblies()
            .Where(a => a.Name != null && a.Name.StartsWith("BuscaSalud."))
            .Select(a => a.Name)
            .ToList();

        solutionRefs.Should().BeSubsetOf(["BuscaSalud.Core.Domain"]);
    }
}
