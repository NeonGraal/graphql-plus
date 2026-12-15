//HintName: test_domain-enum-parent_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-parent.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumPrnt
  : ItestPrntDmnEnumPrnt
{
  new testEnumDmnEnumPrnt? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnEnumPrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumPrnt? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumPrnt
{
  enum_dmnEnumPrnt,
  prnt_dmnEnumPrnt,
}
