//HintName: test_alt+Input_Model.gen.cs
// Generated from {CurrentDirectory}alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltInp
  : GqlpModelBase
  , ItestAltInp
{
  public ItestAltAltInp? AsAltAltInp { get; set; }
  public ItestAltInpObject? As_AltInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltInpObject
  : GqlpModelBase
  , ItestAltInpObject
{

  public testAltInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltInp
  : GqlpModelBase
  , ItestAltAltInp
{
  public string? AsString { get; set; }
  public ItestAltAltInpObject? As_AltAltInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltAltInpObject
  : GqlpModelBase
  , ItestAltAltInpObject
{
  public decimal Alt { get; set; }

  public testAltAltInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
