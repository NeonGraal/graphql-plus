//HintName: test_domain-string-parent_Model.gen.cs
// Generated from {CurrentDirectory}domain-string-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_parent;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testDmnStrPrnt
  : testPrntDmnStrPrnt
  , ItestDmnStrPrnt
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntDmnStrPrnt
  : GqlpDomainString
  , ItestPrntDmnStrPrnt
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRegexDmnStrPrnt
  : GqlpDomainString
  , ItestRegexDmnStrPrnt
{
}
