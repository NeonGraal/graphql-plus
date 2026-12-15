//HintName: test_constraint-parent-dual-parent+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-dual-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_dual_parent_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstPrntDualPrntOutp
  : testRefCnstPrntDualPrntOutp<ItestAltCnstPrntDualPrntOutp>
  , ItestCnstPrntDualPrntOutp
{
  public ItestCnstPrntDualPrntOutpObject? As_CnstPrntDualPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testCnstPrntDualPrntOutpObject
  : testRefCnstPrntDualPrntOutpObject<ItestAltCnstPrntDualPrntOutp>
  , ItestCnstPrntDualPrntOutpObject
{

  public testCnstPrntDualPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstPrntDualPrntOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualPrntOutp<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefCnstPrntDualPrntOutpObject<TRef>? As_RefCnstPrntDualPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefCnstPrntDualPrntOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualPrntOutpObject<TRef>
{

  public testRefCnstPrntDualPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntCnstPrntDualPrntOutp
  : GqlpModelBase
  , ItestPrntCnstPrntDualPrntOutp
{
  public string? AsString { get; set; }
  public ItestPrntCnstPrntDualPrntOutpObject? As_PrntCnstPrntDualPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntCnstPrntDualPrntOutpObject
  : GqlpModelBase
  , ItestPrntCnstPrntDualPrntOutpObject
{

  public testPrntCnstPrntDualPrntOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltCnstPrntDualPrntOutp
  : testPrntCnstPrntDualPrntOutp
  , ItestAltCnstPrntDualPrntOutp
{
  public ItestAltCnstPrntDualPrntOutpObject? As_AltCnstPrntDualPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testAltCnstPrntDualPrntOutpObject
  : testPrntCnstPrntDualPrntOutpObject
  , ItestAltCnstPrntDualPrntOutpObject
{
  public decimal Alt { get; set; }

  public testAltCnstPrntDualPrntOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
