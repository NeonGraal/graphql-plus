//HintName: test_alt-dual+Output_Model.gen.cs
// Generated from {CurrentDirectory}alt-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltDualOutp
  : GqlpModelBase
  , ItestAltDualOutp
{
  public ItestObjDualAltDualOutp? AsObjDualAltDualOutp { get; set; }
  public ItestAltDualOutpObject? As_AltDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltDualOutpObject
  : GqlpModelBase
  , ItestAltDualOutpObject
{

  public testAltDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjDualAltDualOutp
  : GqlpModelBase
  , ItestObjDualAltDualOutp
{
  public string? AsString { get; set; }
  public ItestObjDualAltDualOutpObject? As_ObjDualAltDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjDualAltDualOutpObject
  : GqlpModelBase
  , ItestObjDualAltDualOutpObject
{
  public decimal Alt { get; set; }

  public testObjDualAltDualOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
