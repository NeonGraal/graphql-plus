//HintName: test_alt+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}alt+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltDual
  : IGqlpInterfaceBase
{
  ItestAltAltDual? AsAltAltDual { get; }
  ItestAltDualObject? As_AltDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltAltDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltDualObject? As_AltAltDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltAltDualObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
