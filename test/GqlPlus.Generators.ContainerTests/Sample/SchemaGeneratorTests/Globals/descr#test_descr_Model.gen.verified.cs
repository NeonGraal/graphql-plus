//HintName: test_descr_Model.gen.cs
// Generated from {CurrentDirectory}descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescr
  : GqlpModelBase
  , ItestDescr
{
  public ItestDescrObject? As_Descr { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDescrObject
  : GqlpModelBase
  , ItestDescrObject
{

  public testDescrObject
    ()
  {
  }
}
