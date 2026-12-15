//HintName: test_domain-enum-exclude_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-exclude.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_exclude;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testDmnEnumExcl
  : GqlpDomainEnum
  , ItestDmnEnumExcl
{
  public new testEnumDmnEnumExcl? Value { get; set; }
}
