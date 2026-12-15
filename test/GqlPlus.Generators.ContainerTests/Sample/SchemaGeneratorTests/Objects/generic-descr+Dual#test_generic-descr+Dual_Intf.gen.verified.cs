//HintName: test_generic-descr+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_descr_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcDescrDual<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcDescrDualObject<TType>? As_GnrcDescrDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcDescrDualObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}
