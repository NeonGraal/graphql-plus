//HintName: test_field-mod-Enum+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldModEnumDual
  : IGqlpInterfaceBase
{
  ItestFieldModEnumDualObject? As_FieldModEnumDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFieldModEnumDualObject
  : IGqlpInterfaceBase
{
  IDictionary<testEnumFieldModEnumDual, string> Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumFieldModEnumDual
{
  value,
}
