//HintName: test_generic-field+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}generic-field+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldDual<TType>
  : IGqlpInterfaceBase
{
  ItestGnrcFieldDualObject<TType>? As_GnrcFieldDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestGnrcFieldDualObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}
