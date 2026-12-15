//HintName: test_field-mod-Enum+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldModEnumOutp
  : IGqlpInterfaceBase
{
  ItestFieldModEnumOutpObject? As_FieldModEnumOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldModEnumOutpObject
  : IGqlpInterfaceBase
{
  IDictionary<testEnumFieldModEnumOutp, string> Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumFieldModEnumOutp
{
  value,
}
