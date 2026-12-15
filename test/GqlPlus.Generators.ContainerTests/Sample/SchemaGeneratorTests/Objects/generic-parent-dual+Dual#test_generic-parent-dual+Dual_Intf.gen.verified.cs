//HintName: test_generic-parent-dual+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcPrntDualDual
  : ItestRefGnrcPrntDualDual<ItestAltGnrcPrntDualDual>
{
  ItestGnrcPrntDualDualObject? As_GnrcPrntDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestGnrcPrntDualDualObject
  : ItestRefGnrcPrntDualDualObject<ItestAltGnrcPrntDualDual>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcPrntDualDual<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcPrntDualDualObject<TRef>? As_RefGnrcPrntDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefGnrcPrntDualDualObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcPrntDualDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestAltGnrcPrntDualDualObject? As_AltGnrcPrntDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltGnrcPrntDualDualObject
  : IGqlpInterfaceBase
{
  decimal Alt { get; }
}
