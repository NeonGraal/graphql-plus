//HintName: test_generic-alt-dual+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-alt-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_dual_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltDualDual
  : IGqlpInterfaceBase
{
  ItestRefGnrcAltDualDual<ItestAltGnrcAltDualDual>? AsRefGnrcAltDualDual { get; }
  ItestGnrcAltDualDualObject? As_GnrcAltDualDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcAltDualDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltDualDual<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcAltDualDualObject<TRef>? As_RefGnrcAltDualDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcAltDualDualObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltGnrcAltDualDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcAltDualDualObject? As_AltGnrcAltDualDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltGnrcAltDualDualObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
