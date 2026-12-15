//HintName: test_field-enum-parent+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-enum-parent+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumPrntInp
  : IGqlpInterfaceBase
{
  ItestFieldEnumPrntInpObject? As_FieldEnumPrntInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumPrntInpObject
  : IGqlpInterfaceBase
{
  testEnumFieldEnumPrntInp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldEnumPrntInp
{
  prnt_fieldEnumPrntInp = testPrntFieldEnumPrntInp.prnt_fieldEnumPrntInp,
  fieldEnumPrntInp,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntFieldEnumPrntInp
{
  prnt_fieldEnumPrntInp,
}
