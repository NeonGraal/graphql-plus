//HintName: test_category-alias_Model.gen.cs
// Generated from {CurrentDirectory}category-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgrAlias
  : GqlpModelBase
  , ItestCtgrAlias
{
  public ItestCtgrAliasObject? As_CtgrAlias { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgrAliasObject
  : GqlpModelBase
  , ItestCtgrAliasObject
{

  public testCtgrAliasObject
    ()
  {
  }
}
