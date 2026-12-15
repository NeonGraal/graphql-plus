//HintName: test_domain-enum-label_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-label.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_label;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumLabel
  : IGqlpDomainEnum
{
  new testEnumDmnEnumLabel? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumLabel
{
  dmnEnumLabel,
}
