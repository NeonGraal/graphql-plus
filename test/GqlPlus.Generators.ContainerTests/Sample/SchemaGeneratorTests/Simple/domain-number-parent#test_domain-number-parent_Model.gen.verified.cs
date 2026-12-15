//HintName: test_domain-number-parent_Model.gen.cs
// Generated from {CurrentDirectory}domain-number-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_parent;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testDmnNmbrPrnt
  : testPrntDmnNmbrPrnt
  , ItestDmnNmbrPrnt
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntDmnNmbrPrnt
  : GqlpDomainNumber
  , ItestPrntDmnNmbrPrnt
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRegexDmnNmbrPrnt
  : GqlpDomainNumber
  , ItestRegexDmnNmbrPrnt
{
}
