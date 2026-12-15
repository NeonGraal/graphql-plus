//HintName: test_alt-mod-Boolean+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}alt-mod-Boolean+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_Boolean_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModBoolDual
  : IGqlpInterfaceBase
{
  IDictionary<bool, ItestAltAltModBoolDual>? AsAltAltModBoolDual { get; }
  ItestAltModBoolDualObject? As_AltModBoolDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltModBoolDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModBoolDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltAltModBoolDualObject? As_AltAltModBoolDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltAltModBoolDualObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
