//HintName: test_field-value+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-value+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldValueInp
  : IGqlpInterfaceBase
{
  ItestFieldValueInpObject? As_FieldValueInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldValueInpObject
  : IGqlpInterfaceBase
{
  testEnumFieldValueInp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumFieldValueInp
{
  fieldValueInp,
}
