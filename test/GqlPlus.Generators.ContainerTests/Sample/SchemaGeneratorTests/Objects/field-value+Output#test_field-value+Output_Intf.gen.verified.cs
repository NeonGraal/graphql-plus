//HintName: test_field-value+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-value+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueOutp
  : IGqlpInterfaceBase
{
  ItestFieldValueOutpObject? As_FieldValueOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueOutpObject
  : IGqlpInterfaceBase
{
  testEnumFieldValueOutp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldValueOutp
{
  fieldValueOutp,
}
