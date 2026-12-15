//HintName: test_field-enum+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-enum+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumOutp
  : IGqlpInterfaceBase
{
  ItestFieldEnumOutpObject? As_FieldEnumOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumOutpObject
  : IGqlpInterfaceBase
{
  testEnumFieldEnumOutp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldEnumOutp
{
  fieldEnumOutp,
}
