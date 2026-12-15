//HintName: test_field-value+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-value+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDual
  : IGqlpInterfaceBase
{
  ItestFieldValueDualObject? As_FieldValueDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDualObject
  : IGqlpInterfaceBase
{
  testEnumFieldValueDual Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldValueDual
{
  fieldValueDual,
}
