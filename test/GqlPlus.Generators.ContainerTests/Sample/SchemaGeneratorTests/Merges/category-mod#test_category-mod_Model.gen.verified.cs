//HintName: test_category-mod_Model.gen.cs
// Generated from {CurrentDirectory}category-mod.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_mod;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgrMod
  : GqlpModelBase
  , ItestCtgrMod
{
  public ItestCtgrModObject? As_CtgrMod { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCtgrModObject
  : GqlpModelBase
  , ItestCtgrModObject
{

  public testCtgrModObject
    ()
  {
  }
}
