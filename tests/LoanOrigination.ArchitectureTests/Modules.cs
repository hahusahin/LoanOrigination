using System.Reflection;
using LoanOrigination.Identity;
using LoanOrigination.Origination;

namespace LoanOrigination.ArchitectureTests;

/// <summary>
/// Every module reduced to the two things the rules below need: the assembly to
/// scan and the namespace it owns. A new module is added here once and picked up
/// by every rule.
/// </summary>
internal static class Modules
{
    public static readonly ModuleUnderTest Identity =
        new(typeof(IdentityModule).Assembly, "LoanOrigination.Identity");

    public static readonly ModuleUnderTest Origination =
        new(typeof(OriginationModule).Assembly, "LoanOrigination.Origination");
}

internal sealed record ModuleUnderTest(Assembly Assembly, string RootNamespace);
