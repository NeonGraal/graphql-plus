//HintName: test_field-value-descr+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDescrDual
  : IGqlpInterfaceBase
{
  ItestFieldValueDescrDualObject? As_FieldValueDescrDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDescrDualObject
  : IGqlpInterfaceBase
{
  testEnumFieldValueDescrDual Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldValueDescrDual
{
  fieldValueDescrDual,
}
