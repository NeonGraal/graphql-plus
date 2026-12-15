//HintName: test_field+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDual
  : IGqlpInterfaceBase
{
  ItestFieldDualObject? As_FieldDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDualObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
