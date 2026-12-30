using System.Reflection;

namespace Zetatech.Accelerate.Tests;

public sealed class ArchitectureTests
{
    [Fact]
    public void Library_DoesNotReferenceOtherPlatformLibraries()
    {
        Assembly library = Assembly.Load("Zetatech.Accelerate");

        Assert.DoesNotContain(
            library.GetReferencedAssemblies(),
            reference => reference.Name!.StartsWith("Zetatech.", StringComparison.Ordinal));
    }
}
