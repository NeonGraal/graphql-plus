//HintName: test_domain-enum-parent-descr_Model.gen.cs
// Generated from {CurrentDirectory}domain-enum-parent-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_parent_descr;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testDmnEnumPrntDescr
  : testPrntDmnEnumPrntDescr
  , ItestDmnEnumPrntDescr
{
  public new testEnumDmnEnumPrntDescr? Value { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntDmnEnumPrntDescr
  : GqlpDomainEnum
  , ItestPrntDmnEnumPrntDescr
{
  public new testEnumDmnEnumPrntDescr? Value { get; set; }
}
