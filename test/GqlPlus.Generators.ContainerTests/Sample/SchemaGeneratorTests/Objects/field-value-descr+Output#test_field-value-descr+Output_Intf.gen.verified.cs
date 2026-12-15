//HintName: test_field-value-descr+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDescrOutp
  : IGqlpInterfaceBase
{
  ItestFieldValueDescrOutpObject? As_FieldValueDescrOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDescrOutpObject
  : IGqlpInterfaceBase
{
  testEnumFieldValueDescrOutp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldValueDescrOutp
{
  fieldValueDescrOutp,
}
