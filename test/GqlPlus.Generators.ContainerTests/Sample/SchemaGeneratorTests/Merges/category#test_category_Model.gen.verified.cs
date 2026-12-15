//HintName: test_category_Model.gen.cs
// Generated from {CurrentDirectory}category.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgr
  : GqlpModelBase
  , ItestCtgr
{
  public ItestCtgrObject? As_Ctgr { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgrObject
  : GqlpModelBase
  , ItestCtgrObject
{

  public testCtgrObject
    ()
  {
  }
}
