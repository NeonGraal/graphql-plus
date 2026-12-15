//HintName: test_field-enum-parent+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-enum-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_parent_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldEnumPrntDual
  : IGqlpInterfaceBase
{
  ItestFieldEnumPrntDualObject? As_FieldEnumPrntDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldEnumPrntDualObject
  : IGqlpInterfaceBase
{
  testEnumFieldEnumPrntDual Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumFieldEnumPrntDual
{
  prnt_fieldEnumPrntDual = testPrntFieldEnumPrntDual.prnt_fieldEnumPrntDual,
  fieldEnumPrntDual,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntFieldEnumPrntDual
{
  prnt_fieldEnumPrntDual,
}
