//HintName: test_domain-enum-exclude_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-exclude.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_exclude;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumExcl
  : IGqlpDomainEnum
{
  new testEnumDmnEnumExcl? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumExcl
{
  dmnEnumExcl,
  enum_dmnEnumExcl,
  dmnEnumExclValue,
}
