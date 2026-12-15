//HintName: test_input-field-Enum_Intf.gen.cs
// Generated from {CurrentDirectory}input-field-Enum.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Enum;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldEnum
  : IGqlpInterfaceBase
{
  ItestInpFieldEnumObject? As_InpFieldEnum { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldEnumObject
  : IGqlpInterfaceBase
{
  testEnumInpFieldEnum Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumInpFieldEnum
{
  inpFieldEnum,
}
