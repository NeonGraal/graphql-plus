//HintName: test_domain-enum-value_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-value.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_value;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumValue
  : IGqlpDomainEnum
{
  new testEnumDmnEnumValue? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumValue
{
  dmnEnumValue,
}
