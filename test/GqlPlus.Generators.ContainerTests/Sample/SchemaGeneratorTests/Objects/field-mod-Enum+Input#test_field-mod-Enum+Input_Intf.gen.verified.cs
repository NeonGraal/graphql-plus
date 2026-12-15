//HintName: test_field-mod-Enum+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldModEnumInp
  : IGqlpInterfaceBase
{
  ItestFieldModEnumInpObject? As_FieldModEnumInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldModEnumInpObject
  : IGqlpInterfaceBase
{
  IDictionary<testEnumFieldModEnumInp, string> Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumFieldModEnumInp
{
  value,
}
