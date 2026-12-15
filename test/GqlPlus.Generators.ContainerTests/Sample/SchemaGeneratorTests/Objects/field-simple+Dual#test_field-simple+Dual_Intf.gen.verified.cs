//HintName: test_field-simple+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldSmplDual
  : IGqlpInterfaceBase
{
  ItestFieldSmplDualObject? As_FieldSmplDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldSmplDualObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
