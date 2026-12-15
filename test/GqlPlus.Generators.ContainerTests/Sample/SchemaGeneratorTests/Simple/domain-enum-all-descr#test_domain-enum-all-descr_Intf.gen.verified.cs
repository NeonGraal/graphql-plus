//HintName: test_domain-enum-all-descr_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-all-descr.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumAllDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAllDescr? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumAllDescr
{
  dmnEnumAllDescr,
  enum_dmnEnumAllDescr,
  dmnEnumAllDescrValue,
}
