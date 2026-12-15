//HintName: test_domain-enum-same_Intf.gen.cs
// Generated from {CurrentDirectory}domain-enum-same.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumSame
  : IGqlpDomainEnum
{
  new bool? Value { get; }
}
