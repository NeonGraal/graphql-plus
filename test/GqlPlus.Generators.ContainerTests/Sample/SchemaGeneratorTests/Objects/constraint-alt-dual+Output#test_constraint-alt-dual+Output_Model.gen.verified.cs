//HintName: test_constraint-alt-dual+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDualOutp
  : GqlpModelBase
  , ItestCnstAltDualOutp
{
  public ItestRefCnstAltDualOutp<ItestAltCnstAltDualOutp>? AsRefCnstAltDualOutp { get; set; }
  public ItestCnstAltDualOutpObject? As_CnstAltDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDualOutpObject
  : GqlpModelBase
  , ItestCnstAltDualOutpObject
{

  public testCnstAltDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDualOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDualOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefCnstAltDualOutpObject<TRef>? As_RefCnstAltDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDualOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDualOutpObject<TRef>
{

  public testRefCnstAltDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstAltDualOutp
  : GqlpModelBase
  , ItestPrntCnstAltDualOutp
{
  public string? AsString { get; set; }
  public ItestPrntCnstAltDualOutpObject? As_PrntCnstAltDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstAltDualOutpObject
  : GqlpModelBase
  , ItestPrntCnstAltDualOutpObject
{

  public testPrntCnstAltDualOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstAltDualOutp
  : testPrntCnstAltDualOutp
  , ItestAltCnstAltDualOutp
{
  public ItestAltCnstAltDualOutpObject? As_AltCnstAltDualOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstAltDualOutpObject
  : testPrntCnstAltDualOutpObject
  , ItestAltCnstAltDualOutpObject
{
  public decimal Alt { get; set; }

  public testAltCnstAltDualOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
