//HintName: test_alt+Output_Model.gen.cs
// Generated from {CurrentDirectory}alt+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltOutp
  : GqlpModelBase
  , ItestAltOutp
{
  public ItestAltAltOutp? AsAltAltOutp { get; set; }
  public ItestAltOutpObject? As_AltOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltOutpObject
  : GqlpModelBase
  , ItestAltOutpObject
{

  public testAltOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltOutp
  : GqlpModelBase
  , ItestAltAltOutp
{
  public string? AsString { get; set; }
  public ItestAltAltOutpObject? As_AltAltOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltOutpObject
  : GqlpModelBase
  , ItestAltAltOutpObject
{
  public decimal Alt { get; set; }

  public testAltAltOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
