//HintName: test_constraint-alt-dual+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_dual_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstAltDualInp
  : GqlpModelBase
  , ItestCnstAltDualInp
{
  public ItestRefCnstAltDualInp<ItestAltCnstAltDualInp>? AsRefCnstAltDualInp { get; set; }
  public ItestCnstAltDualInpObject? As_CnstAltDualInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstAltDualInpObject
  : GqlpModelBase
  , ItestCnstAltDualInpObject
{

  public testCnstAltDualInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstAltDualInp<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDualInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefCnstAltDualInpObject<TRef>? As_RefCnstAltDualInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstAltDualInpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDualInpObject<TRef>
{

  public testRefCnstAltDualInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntCnstAltDualInp
  : GqlpModelBase
  , ItestPrntCnstAltDualInp
{
  public string? AsString { get; set; }
  public ItestPrntCnstAltDualInpObject? As_PrntCnstAltDualInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntCnstAltDualInpObject
  : GqlpModelBase
  , ItestPrntCnstAltDualInpObject
{

  public testPrntCnstAltDualInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltCnstAltDualInp
  : testPrntCnstAltDualInp
  , ItestAltCnstAltDualInp
{
  public ItestAltCnstAltDualInpObject? As_AltCnstAltDualInp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltCnstAltDualInpObject
  : testPrntCnstAltDualInpObject
  , ItestAltCnstAltDualInpObject
{
  public decimal Alt { get; set; }

  public testAltCnstAltDualInpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
