//HintName: test_domain-enum-descr_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDmnEnumDescr
  : GqlpDomainEnum
  , ItestDmnEnumDescr
{
  public new testEnumDmnEnumDescr? Value { get; set; }
}
