//HintName: test_alt-simple+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}alt-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltSmplDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltSmplDualObject? As_AltSmplDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltSmplDualObject
  : IGqlpInterfaceBase
{
}
