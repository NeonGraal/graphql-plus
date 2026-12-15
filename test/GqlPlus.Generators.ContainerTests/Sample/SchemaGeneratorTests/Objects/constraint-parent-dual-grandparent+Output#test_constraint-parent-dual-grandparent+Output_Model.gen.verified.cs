//HintName: test_constraint-parent-dual-grandparent+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-dual-grandparent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_dual_grandparent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualGrndOutp
  : testRefCnstPrntDualGrndOutp<ItestAltCnstPrntDualGrndOutp>
  , ItestCnstPrntDualGrndOutp
{
  public ItestCnstPrntDualGrndOutpObject? As_CnstPrntDualGrndOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntDualGrndOutpObject
  : testRefCnstPrntDualGrndOutpObject<ItestAltCnstPrntDualGrndOutp>
  , ItestCnstPrntDualGrndOutpObject
{

  public testCnstPrntDualGrndOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualGrndOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualGrndOutp<TRef>
{
  public TRef? As_Parent { get; set; }
  public ItestRefCnstPrntDualGrndOutpObject<TRef>? As_RefCnstPrntDualGrndOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntDualGrndOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstPrntDualGrndOutpObject<TRef>
{

  public testRefCnstPrntDualGrndOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGrndCnstPrntDualGrndOutp
  : GqlpModelBase
  , ItestGrndCnstPrntDualGrndOutp
{
  public string? AsString { get; set; }
  public ItestGrndCnstPrntDualGrndOutpObject? As_GrndCnstPrntDualGrndOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGrndCnstPrntDualGrndOutpObject
  : GqlpModelBase
  , ItestGrndCnstPrntDualGrndOutpObject
{

  public testGrndCnstPrntDualGrndOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualGrndOutp
  : testGrndCnstPrntDualGrndOutp
  , ItestPrntCnstPrntDualGrndOutp
{
  public ItestPrntCnstPrntDualGrndOutpObject? As_PrntCnstPrntDualGrndOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntCnstPrntDualGrndOutpObject
  : testGrndCnstPrntDualGrndOutpObject
  , ItestPrntCnstPrntDualGrndOutpObject
{

  public testPrntCnstPrntDualGrndOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualGrndOutp
  : testPrntCnstPrntDualGrndOutp
  , ItestAltCnstPrntDualGrndOutp
{
  public ItestAltCnstPrntDualGrndOutpObject? As_AltCnstPrntDualGrndOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testAltCnstPrntDualGrndOutpObject
  : testPrntCnstPrntDualGrndOutpObject
  , ItestAltCnstPrntDualGrndOutpObject
{
  public decimal Alt { get; set; }

  public testAltCnstPrntDualGrndOutpObject
    ( decimal palt
    )
  {
    Alt = palt;
  }
}
