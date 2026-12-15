//HintName: test_field-value-descr+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDescrInp
  : IGqlpInterfaceBase
{
  ItestFieldValueDescrInpObject? As_FieldValueDescrInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldValueDescrInpObject
  : IGqlpInterfaceBase
{
  testEnumFieldValueDescrInp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldValueDescrInp
{
  fieldValueDescrInp,
}
