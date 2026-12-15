//HintName: test_domain-enum-unique-parent_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-unique-parent.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_unique_parent;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumUnqPrnt
  : IGqlpDomainEnum
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt = testPrntDmnEnumUnqPrnt.dmnEnumUnqPrnt,
  prnt_dmnEnumUnqPrnt = testPrntDmnEnumUnqPrnt.prnt_dmnEnumUnqPrnt,
  dmnEnumUnqPrntPrnt = testPrntDmnEnumUnqPrnt.dmnEnumUnqPrntPrnt,
  enum_dmnEnumUnqPrnt,
  dmnEnumUnqPrntValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt,
  prnt_dmnEnumUnqPrnt,
  dmnEnumUnqPrntPrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testDupDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt,
  dup_dmnEnumUnqPrnt,
  dmnEnumUnqPrntDup,
}
