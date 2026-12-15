//HintName: test_domain-enum-value_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-value.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_value;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testDmnEnumValue
  : GqlpDomainEnum
  , ItestDmnEnumValue
{
  public new testEnumDmnEnumValue? Value { get; set; }
}
