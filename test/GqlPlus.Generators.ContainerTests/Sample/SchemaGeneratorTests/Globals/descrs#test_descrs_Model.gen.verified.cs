//HintName: test_descrs_Model.gen.cs
// Generated from {CurrentDirectory}descrs.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_descrs;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDscrs
  : GqlpModelBase
  , ItestDscrs
{
  public ItestDscrsObject? As_Dscrs { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDscrsObject
  : GqlpModelBase
  , ItestDscrsObject
{

  public testDscrsObject
    ()
  {
  }
}
