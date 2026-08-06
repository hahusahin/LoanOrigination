using NetArchTest.Rules;
using Shouldly;

// xUnit has a TestResult of its own, and it arrives through the global using.
using TestResult = NetArchTest.Rules.TestResult;

namespace LoanOrigination.ArchitectureTests;

/// <summary>
/// No module reaches into another module. This is the promise a modular monolith
/// lives or dies by: a monolith does not rot because a layer was crossed, it rots
/// because Identity started writing to Origination's tables.
/// </summary>
/// <remarks>
/// <see cref="ProjectReferenceTests"/> already blocks this earlier and harder, by
/// refusing the reference that would make such a call compile at all. This rule is
/// kept as a second line that fails for a different reason: it reads the compiled
/// assemblies, so it keeps working even if the folder layout the other rule
/// discovers modules from ever changes.
/// </remarks>
public sealed class ModuleIsolationTests
{
    [Fact]
    public void Origination_does_not_depend_on_Identity() =>
        ModuleDoesNotDependOnTheOther(Modules.Origination, Modules.Identity);

    [Fact]
    public void Identity_does_not_depend_on_Origination() =>
        ModuleDoesNotDependOnTheOther(Modules.Identity, Modules.Origination);

    private static void ModuleDoesNotDependOnTheOther(ModuleUnderTest module, ModuleUnderTest other)
    {
        TestResult result = Types.InAssembly(module.Assembly)
            .ShouldNot()
            .HaveDependencyOn(other.RootNamespace)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"offending types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
