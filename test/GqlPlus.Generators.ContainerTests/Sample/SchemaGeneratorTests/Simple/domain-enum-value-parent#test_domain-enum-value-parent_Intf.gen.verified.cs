//HintName: test_domain-enum-value-parent_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-value-parent.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_value_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumValuePrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumValuePrnt? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumValuePrnt
{
  prnt_dmnEnumValuePrnt = testPrntDmnEnumValuePrnt.prnt_dmnEnumValuePrnt,
  dmnEnumValuePrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntDmnEnumValuePrnt
{
  prnt_dmnEnumValuePrnt,
}
