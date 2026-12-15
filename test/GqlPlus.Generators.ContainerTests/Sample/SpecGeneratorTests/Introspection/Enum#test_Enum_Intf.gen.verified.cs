//HintName: test_Enum_Intf.gen.cs
// Generated from {CurrentDirectory}Enum.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Enum;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumLabel
  : Itest_Aliased
{
  Itest_EnumLabelObject? As__EnumLabel { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumLabelObject
  : Itest_AliasedObject
{
  Itest_Name EnumType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumValue
  : Itest_TypeRef<Itest_TypeKind>
{
  Itest_EnumValueObject? As__EnumValue { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_EnumValueObject
  : Itest_TypeRefObject<Itest_TypeKind>
{
  Itest_Name Label { get; }
}
