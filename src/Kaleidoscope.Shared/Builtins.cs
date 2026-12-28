using Kaleidoscope.Shared.AST;

namespace Kaleidoscope.Shared;

/// <summary>
/// Runtime functions implemented in C# and resolved by the JIT.
/// Every Kaleidoscope function returns a double; builtins return 0.
/// </summary>
public static class Builtins
{
    internal const string PutChar = "putchard";

    public static readonly PrototypeExpression[] Prototypes =
    [
        new(PutChar, ["ch"]),
    ];
}
