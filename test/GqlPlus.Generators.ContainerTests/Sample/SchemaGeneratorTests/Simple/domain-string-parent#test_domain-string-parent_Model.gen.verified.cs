//HintName: test_domain-string-parent_Model.gen.cs
// Generated from {CurrentDirectory}domain-string-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDmnStrPrnt
  : testPrntDmnStrPrnt
  , ItestDmnStrPrnt
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDmnStrPrnt
  : GqlpDomainString
  , ItestPrntDmnStrPrnt
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRegexDmnStrPrnt
  : GqlpDomainString
  , ItestRegexDmnStrPrnt
{
}
