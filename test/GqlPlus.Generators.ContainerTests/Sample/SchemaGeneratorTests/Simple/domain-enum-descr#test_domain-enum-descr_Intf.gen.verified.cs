//HintName: test_domain-enum-descr_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-descr.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumDescr? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumDescr
{
  dmnEnumDescr,
}
