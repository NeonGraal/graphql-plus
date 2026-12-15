//HintName: test_alt-simple+Output_Model.gen.cs
// Generated from {CurrentDirectory}alt-simple+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltSmplOutp
  : GqlpModelBase
  , ItestAltSmplOutp
{
  public string? AsString { get; set; }
  public ItestAltSmplOutpObject? As_AltSmplOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltSmplOutpObject
  : GqlpModelBase
  , ItestAltSmplOutpObject
{

  public testAltSmplOutpObject
    ()
  {
  }
}
