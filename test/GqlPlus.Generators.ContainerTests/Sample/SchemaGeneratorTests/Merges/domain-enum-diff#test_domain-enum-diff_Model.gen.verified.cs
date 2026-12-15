//HintName: test_domain-enum-diff_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDmnEnumDiff
  : GqlpDomainEnum
  , ItestDmnEnumDiff
{
  public new bool? Value { get; set; }
}
