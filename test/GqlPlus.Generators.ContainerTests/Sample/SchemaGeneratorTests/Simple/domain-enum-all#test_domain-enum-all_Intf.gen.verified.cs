//HintName: test_domain-enum-all_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-all.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumAll
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAll? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumAll
{
  dmnEnumAll,
  enum_dmnEnumAll,
  dmnEnumAllValue,
}
