//HintName: test_alt-descr+Output_Model.gen.cs
// Generated from {CurrentDirectory}alt-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_descr_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltDescrOutp
  : GqlpModelBase
  , ItestAltDescrOutp
{
  public string? AsString { get; set; }
  public ItestAltDescrOutpObject? As_AltDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltDescrOutpObject
  : GqlpModelBase
  , ItestAltDescrOutpObject
{

  public testAltDescrOutpObject
    ()
  {
  }
}
