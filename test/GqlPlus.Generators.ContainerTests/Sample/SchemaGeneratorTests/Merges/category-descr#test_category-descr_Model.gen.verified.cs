//HintName: test_category-descr_Model.gen.cs
// Generated from {CurrentDirectory}category-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgrDescr
  : GqlpModelBase
  , ItestCtgrDescr
{
  public ItestCtgrDescrObject? As_CtgrDescr { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgrDescrObject
  : GqlpModelBase
  , ItestCtgrDescrObject
{

  public testCtgrDescrObject
    ()
  {
  }
}
