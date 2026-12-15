//HintName: test_generic-alt-simple+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_simple_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltSmplDual
  : IGqlpInterfaceBase
{
  ItestRefGnrcAltSmplDual<string>? AsRefGnrcAltSmplDual { get; }
  ItestGnrcAltSmplDualObject? As_GnrcAltSmplDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltSmplDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltSmplDual<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcAltSmplDualObject<TRef>? As_RefGnrcAltSmplDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltSmplDualObject<TRef>
  : IGqlpInterfaceBase
{
}
