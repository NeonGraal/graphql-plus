//HintName: test_domain-enum-all-parent_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-all-parent.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all_parent;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumAllPrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAllPrnt? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumAllPrnt
{
  prnt_dmnEnumAllPrnt = testPrntDmnEnumAllPrnt.prnt_dmnEnumAllPrnt,
  dmnEnumAllPrntPrnt = testPrntDmnEnumAllPrnt.dmnEnumAllPrntPrnt,
  dmnEnumAllPrnt,
  dmnEnumAllPrntValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntDmnEnumAllPrnt
{
  prnt_dmnEnumAllPrnt,
  dmnEnumAllPrntPrnt,
}
