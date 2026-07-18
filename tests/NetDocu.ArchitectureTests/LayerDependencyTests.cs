using System.Reflection;
using Xunit;

namespace NetDocu.ArchitectureTests;

public sealed class LayerDependencyTests
{
    [Fact]
    public void Domain_does_not_reference_outer_layers()
    {
        var references = ReferencedAssemblyNames(typeof(global::NetDocu.Domain.Envelopes.Envelope).Assembly);

        Assert.DoesNotContain("NetDocu.Application", references);
        Assert.DoesNotContain("NetDocu.Infrastructure", references);
        Assert.DoesNotContain("NetDocu.Api", references);
    }

    [Fact]
    public void Application_references_domain_but_not_infrastructure_or_api()
    {
        var references = ReferencedAssemblyNames(typeof(global::NetDocu.Application.DependencyInjection).Assembly);

        Assert.Contains("NetDocu.Domain", references);
        Assert.DoesNotContain("NetDocu.Infrastructure", references);
        Assert.DoesNotContain("NetDocu.Api", references);
    }

    [Fact]
    public void Infrastructure_does_not_reference_api()
    {
        var references = ReferencedAssemblyNames(typeof(global::NetDocu.Infrastructure.DependencyInjection).Assembly);

        Assert.Contains("NetDocu.Application", references);
        Assert.Contains("NetDocu.Domain", references);
        Assert.DoesNotContain("NetDocu.Api", references);
    }

    private static IReadOnlySet<string> ReferencedAssemblyNames(Assembly assembly)
    {
        return assembly.GetReferencedAssemblies()
            .Select(reference => reference.Name)
            .Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name!)
            .ToHashSet(StringComparer.Ordinal);
    }
}
