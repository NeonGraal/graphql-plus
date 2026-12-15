//HintName: test_field-enum+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-enum+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumInp
  : IGqlpInterfaceBase
{
  ItestFieldEnumInpObject? As_FieldEnumInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumInpObject
  : IGqlpInterfaceBase
{
  testEnumFieldEnumInp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldEnumInp
{
  fieldEnumInp,
}
