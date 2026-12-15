//HintName: test_alt+Dual_Model.gen.cs
// Generated from {CurrentDirectory}alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltDual
  : GqlpModelBase
  , ItestAltDual
{
  public ItestAltAltDual? AsAltAltDual { get; set; }
  public ItestAltDualObject? As_AltDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltDualObject
  : GqlpModelBase
  , ItestAltDualObject
{

  public testAltDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltAltDual
  : GqlpModelBase
  , ItestAltAltDual
{
  public string? AsString { get; set; }
  public ItestAltAltDualObject? As_AltAltDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltAltDualObject
  : GqlpModelBase
  , ItestAltAltDualObject
{
  public decimal Alt { get; set; }

  public testAltAltDualObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
