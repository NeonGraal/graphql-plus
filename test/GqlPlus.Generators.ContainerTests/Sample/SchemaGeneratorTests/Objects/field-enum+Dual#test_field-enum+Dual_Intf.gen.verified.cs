//HintName: test_field-enum+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumDual
  : IGqlpInterfaceBase
{
  ItestFieldEnumDualObject? As_FieldEnumDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldEnumDualObject
  : IGqlpInterfaceBase
{
  testEnumFieldEnumDual Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumFieldEnumDual
{
  fieldEnumDual,
}
