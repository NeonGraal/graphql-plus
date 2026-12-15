//HintName: test_generic-parent-arg+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-parent-arg+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_arg_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcPrntArgDual<TType>
  : ItestRefGnrcPrntArgDual<TType>
{
  ItestGnrcPrntArgDualObject<TType>? As_GnrcPrntArgDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcPrntArgDualObject<TType>
  : ItestRefGnrcPrntArgDualObject<TType>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcPrntArgDual<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefGnrcPrntArgDualObject<TRef>? As_RefGnrcPrntArgDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefGnrcPrntArgDualObject<TRef>
  : IGqlpInterfaceBase
{
}
