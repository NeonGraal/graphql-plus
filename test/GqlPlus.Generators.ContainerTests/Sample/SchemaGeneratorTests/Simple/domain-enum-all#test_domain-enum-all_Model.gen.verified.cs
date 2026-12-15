//HintName: test_domain-enum-all_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-all.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDmnEnumAll
  : GqlpDomainEnum
  , ItestDmnEnumAll
{
  public new testEnumDmnEnumAll? Value { get; set; }
}
