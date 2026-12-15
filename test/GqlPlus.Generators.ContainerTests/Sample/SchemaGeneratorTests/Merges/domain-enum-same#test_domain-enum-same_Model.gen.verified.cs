//HintName: test_domain-enum-same_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDmnEnumSame
  : GqlpDomainEnum
  , ItestDmnEnumSame
{
  public new bool? Value { get; set; }
}
