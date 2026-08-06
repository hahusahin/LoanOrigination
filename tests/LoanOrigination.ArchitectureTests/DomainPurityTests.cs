using NetArchTest.Rules;
using Shouldly;

// xUnit has a TestResult of its own, and it arrives through the global using.
using TestResult = NetArchTest.Rules.TestResult;

namespace LoanOrigination.ArchitectureTests;

/// <summary>
/// The dependency arrow points one way: persistence knows about the domain, the
/// domain knows nothing about persistence. Split across layer projects the
/// compiler would enforce this; inside one assembly per module it is this test
/// that does - slower than the compiler, just as binding.
/// </summary>
/// <remarks>
/// Runs against an empty set today: there is no Domain folder yet. The rule is in
/// place before the first aggregate arrives in 1.3, which is the only moment it
/// costs nothing to add.
/// </remarks>
public sealed class DomainPurityTests
{
    private const string EntityFrameworkCore = "Microsoft.EntityFrameworkCore";

    [Fact]
    public void Origination_domain_does_not_depend_on_EntityFrameworkCore() =>
        DomainIsFreeOfPersistence(Modules.Origination);

    [Fact]
    public void Identity_domain_does_not_depend_on_EntityFrameworkCore() =>
        DomainIsFreeOfPersistence(Modules.Identity);

    private static void DomainIsFreeOfPersistence(ModuleUnderTest module)
    {
        TestResult result = Types.InAssembly(module.Assembly)
            .That()
            .ResideInNamespaceStartingWith($"{module.RootNamespace}.Domain")
            .ShouldNot()
            .HaveDependencyOn(EntityFrameworkCore)
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"offending types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
