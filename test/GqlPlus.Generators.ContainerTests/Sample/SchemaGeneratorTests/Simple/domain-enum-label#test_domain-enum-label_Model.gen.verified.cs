//HintName: test_domain-enum-label_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-label.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_label;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testDmnEnumLabel
  : GqlpDomainEnum
  , ItestDmnEnumLabel
{
  public new testEnumDmnEnumLabel? Value { get; set; }
}
