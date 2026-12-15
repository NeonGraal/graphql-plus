//HintName: test_field-enum-parent+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-enum-parent+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_parent_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldEnumPrntOutp
  : IGqlpInterfaceBase
{
  ItestFieldEnumPrntOutpObject? As_FieldEnumPrntOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldEnumPrntOutpObject
  : IGqlpInterfaceBase
{
  testEnumFieldEnumPrntOutp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumFieldEnumPrntOutp
{
  prnt_fieldEnumPrntOutp = testPrntFieldEnumPrntOutp.prnt_fieldEnumPrntOutp,
  fieldEnumPrntOutp,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntFieldEnumPrntOutp
{
  prnt_fieldEnumPrntOutp,
}
