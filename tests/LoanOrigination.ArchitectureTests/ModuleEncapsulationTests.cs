using NetArchTest.Rules;
using Shouldly;

// xUnit has a TestResult of its own, and it arrives through the global using.
using TestResult = NetArchTest.Rules.TestResult;

namespace LoanOrigination.ArchitectureTests;

/// <summary>
/// No module leaks its insides. A module's public surface is its root namespace -
/// the AddX/UseX class - plus Contracts. Everything under Domain, Features or Data
/// is an implementation detail and must be internal, because in a single assembly
/// per module "internal" is exactly the sentence "closed to the rest of the
/// system". A public aggregate is an aggregate everyone may construct, and from
/// that moment on it can no longer be changed freely.
/// </summary>
/// <remarks>
/// Nothing else covers this: project files say nothing about accessibility.
/// </remarks>
public sealed class ModuleEncapsulationTests
{
    /// <summary>
    /// Migrations are generated, and the generator emits public classes. Nothing is
    /// leaked by that - a Migration subclass carries no domain, only DDL - and the
    /// alternative is editing every generated file by hand, forever.
    /// </summary>
    private const string GeneratedMigrations = ".Data.Migrations";

    [Fact]
    public void Origination_exposes_nothing_but_its_module_class_and_contracts() =>
        ModuleExposesNothingBelowItsRoot(Modules.Origination);

    [Fact]
    public void Identity_exposes_nothing_but_its_module_class_and_contracts() =>
        ModuleExposesNothingBelowItsRoot(Modules.Identity);

    private static void ModuleExposesNothingBelowItsRoot(ModuleUnderTest module)
    {
        TestResult result = Types.InAssembly(module.Assembly)
            .That()
            .ResideInNamespaceStartingWith($"{module.RootNamespace}.")
            .And()
            .DoNotResideInNamespaceStartingWith($"{module.RootNamespace}.Contracts")
            .And()
            .DoNotResideInNamespaceStartingWith($"{module.RootNamespace}{GeneratedMigrations}")
            .Should()
            .NotBePublic()
            .GetResult();

        result.IsSuccessful.ShouldBeTrue(
            $"offending types: {string.Join(", ", result.FailingTypeNames ?? [])}");
    }
}
